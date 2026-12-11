from __future__ import annotations

import sqlite3

import pytest

from ne_tracker.db import Database
from ne_tracker.models import Stage
from ne_tracker.repository import ConflictError, Repository, ValidationError
from ne_tracker.services import AttemptService
from ne_tracker.timeutil import now_local


def _session(repository: Repository):
    return repository.create_session(now_local())


def test_only_one_active_session(repository: Repository):
    _session(repository)
    with pytest.raises(ConflictError):
        _session(repository)


def test_schema_rejects_invalid_stage_and_causes(repository: Repository, db: Database):
    session = _session(repository)
    connection = db.connect()
    try:
        with pytest.raises(sqlite3.IntegrityError):
            connection.execute(
                "INSERT INTO attempts(session_id, ordinal, started_at, duration_s, stage, extra_lives, cause_sequence, saved_at) VALUES (?, 1, ?, 1, 'X', 0, '', ?)",
                (session.id, "2026-01-01T00:00:00+03:00", "2026-01-01T00:00:01+03:00"),
            )
        with pytest.raises(sqlite3.IntegrityError):
            connection.execute(
                "INSERT INTO attempts(session_id, ordinal, started_at, duration_s, stage, extra_lives, cause_sequence, saved_at) VALUES (?, 1, ?, 1, 'P', 0, 'MONX', ?)",
                (session.id, "2026-01-01T00:00:00+03:00", "2026-01-01T00:00:01+03:00"),
            )
        with pytest.raises(sqlite3.IntegrityError):
            connection.execute(
                "INSERT INTO attempts(session_id, ordinal, started_at, duration_s, stage, extra_lives, cause_sequence, saved_at) VALUES (?, 1, ?, 1, 'P', 3, '', ?)",
                (session.id, "2026-01-01T00:00:00+03:00", "2026-01-01T00:00:01+03:00"),
            )
    finally:
        connection.close()


def test_duplicate_ordinal_is_rejected(repository: Repository):
    session = _session(repository)
    with repository.database.transaction() as connection:
        connection.execute(
            "INSERT INTO attempts(session_id, ordinal, started_at, duration_s, stage, extra_lives, cause_sequence, saved_at) VALUES (?, 1, ?, 1, 'P', 0, '', ?)",
            (session.id, "2026-01-01T00:00:00+03:00", "2026-01-01T00:00:01+03:00"),
        )
    with pytest.raises(Exception):
        with repository.database.transaction() as connection:
            connection.execute(
                "INSERT INTO attempts(session_id, ordinal, started_at, duration_s, stage, extra_lives, cause_sequence, saved_at) VALUES (?, 1, ?, 1, 'T', 0, '', ?)",
                (session.id, "2026-01-01T00:00:00+03:00", "2026-01-01T00:00:01+03:00"),
            )


def test_attempts_cascade_when_session_deleted(repository: Repository, services):
    session_service, attempt_service, _ = services
    session = _session(repository)
    attempt_service.save(
        session.id,
        started_at=now_local(),
        duration_s=10,
        stage=Stage.P,
        extra_lives=0,
        cause_sequence="",
    )
    session = repository.finish_session(session.id, now_local())
    session_service.delete(session.id)
    assert repository.attempt_count(session.id) == 0


def test_active_session_cannot_be_deleted(repository: Repository):
    session = _session(repository)
    with pytest.raises(ConflictError):
        repository.delete_session(session.id)


def test_invalid_cause_sequence_rejected_by_service(repository: Repository):
    session = _session(repository)
    attempt_service = AttemptService(repository)
    with pytest.raises(ValidationError):
        attempt_service.save(
            session.id,
            started_at=now_local(),
            duration_s=5,
            stage=Stage.P,
            extra_lives=0,
            cause_sequence="MONX",
        )
