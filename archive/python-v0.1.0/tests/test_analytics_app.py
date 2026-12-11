from __future__ import annotations

from datetime import timedelta
from pathlib import Path

from streamlit.testing.v1 import AppTest

from ne_tracker.models import Stage
from ne_tracker.repository import Repository
from ne_tracker.services import AttemptService
from ne_tracker.timeutil import now_local


def test_streamlit_page_runs_with_data(monkeypatch, repository: Repository):
    started = now_local() - timedelta(minutes=12)
    session = repository.create_session(started, "good sleep")
    AttemptService(repository).save(
        session.id,
        started_at=started,
        duration_s=120,
        stage=Stage.ST,
        extra_lives=1,
        cause_sequence="MO",
    )
    repository.finish_session(session.id, now_local(), "progress")
    monkeypatch.setenv("NE_TRACKER_DB", str(repository.database.path))

    app = AppTest.from_file(
        Path(__file__).resolve().parents[1] / "src" / "ne_tracker" / "analytics" / "app.py",
        default_timeout=20,
    )
    app.run()
    assert not app.exception
    assert app.title
    metrics = {metric.label: metric.value for metric in app.metric}
    assert metrics["Сессии"] == "1"
    assert metrics["Попытки"] == "1"
    assert metrics["Лучший этап"] == "ST"
