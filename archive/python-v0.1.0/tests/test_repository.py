from __future__ import annotations

from datetime import datetime, timedelta

from ne_tracker.models import Stage
from ne_tracker.repository import Repository
from ne_tracker.services import AttemptService


def test_repository_ordinals_finish_and_summary(repository: Repository):
    started = datetime(2026, 1, 1, 10, 0, 0).astimezone()
    session = repository.create_session(started, "sleep")
    service = AttemptService(repository)
    for index, stage in enumerate((Stage.P, Stage.T, Stage.S), start=1):
        attempt = service.save(
            session.id,
            started_at=started,
            duration_s=index,
            stage=stage,
            extra_lives=index - 1,
            cause_sequence="",
        )
        assert attempt.ordinal == index
    summaries = repository.list_sessions()
    assert summaries[0].attempt_count == 3
    assert summaries[0].best_stage is Stage.S
    finished = repository.finish_session(session.id, started + timedelta(minutes=10), "done")
    assert finished.status.value == "completed"
    assert repository.get_active_session() is None


def test_cannot_save_into_finished_session(repository: Repository):
    started = datetime(2026, 1, 1, 10, 0, 0).astimezone()
    session = repository.create_session(started)
    repository.finish_session(session.id, started + timedelta(minutes=1))
    try:
        AttemptService(repository).save(
            session.id,
            started_at=started,
            duration_s=3,
            stage=Stage.P,
            extra_lives=0,
            cause_sequence="",
        )
    except Exception as exc:
        assert "завершённую" in str(exc)
    else:
        raise AssertionError("save into finished session should fail")
