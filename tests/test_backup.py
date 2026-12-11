from __future__ import annotations

import sqlite3

from ne_tracker.models import Stage
from ne_tracker.services import AttemptService, BackupService


def test_backup_is_consistent_and_restorable(repository, db, tmp_path):
    from ne_tracker.timeutil import now_local

    session = repository.create_session(now_local(), "before")
    AttemptService(repository).save(
        session.id,
        started_at=now_local(),
        duration_s=15,
        stage=Stage.S,
        extra_lives=1,
        cause_sequence="MO",
    )
    destination = tmp_path / "backup.db"
    backup = BackupService(db)
    assert backup.create_backup(destination) == destination
    assert BackupService.verify_backup(destination)

    connection = sqlite3.connect(destination)
    try:
        assert connection.execute("SELECT COUNT(*) FROM attempts").fetchone()[0] == 1
        assert connection.execute("SELECT pre_state FROM sessions").fetchone()[0] == "before"
    finally:
        connection.close()

    repository.finish_session(session.id, now_local())
    repository.delete_session(session.id)
    connection = sqlite3.connect(destination)
    try:
        assert connection.execute("SELECT COUNT(*) FROM sessions").fetchone()[0] == 1
    finally:
        connection.close()
