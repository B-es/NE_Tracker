from __future__ import annotations

from datetime import datetime, timedelta

from ne_tracker.analytics.data import (
    cause_stats,
    extra_lives_stats,
    filter_frames,
    load_frames,
    overview,
    sequence_stats,
    session_comparison,
    stage_stats,
)
from ne_tracker.models import Stage
from ne_tracker.repository import Repository
from ne_tracker.services import AttemptService


def _seed(repository: Repository):
    started = datetime(2026, 1, 1, 10, 0, 0).astimezone()
    first = repository.create_session(started, "good sleep")
    service = AttemptService(repository)
    service.save(
        first.id,
        started_at=started,
        duration_s=60,
        stage=Stage.P,
        extra_lives=0,
        cause_sequence="M",
    )
    service.save(
        first.id,
        started_at=started,
        duration_s=120,
        stage=Stage.S,
        extra_lives=1,
        cause_sequence="MO",
    )
    repository.finish_session(first.id, started + timedelta(minutes=10), "tired")

    second_started = started + timedelta(days=1)
    second = repository.create_session(second_started, "fresh")
    service.save(
        second.id,
        started_at=second_started,
        duration_s=90,
        stage=Stage.ST,
        extra_lives=2,
        cause_sequence="N",
    )
    repository.finish_session(second.id, second_started + timedelta(minutes=5), "better")
    return first, second


def test_load_metrics_and_filters(repository: Repository):
    first, second = _seed(repository)
    frames = load_frames(repository.database.path)
    assert len(frames.sessions) == 2
    assert len(frames.attempts) == 3

    metrics = overview(frames.sessions, frames.attempts)
    assert metrics["sessions"] == 2
    assert metrics["attempts"] == 3
    assert metrics["total_time_s"] == 900
    assert metrics["average_session_s"] == 450
    assert metrics["best_stage"] is Stage.ST

    stages = stage_stats(frames.attempts)
    assert stages.set_index("stage").loc["P", "exact"] == 1
    assert stages.set_index("stage").loc["P", "reached"] == 3
    assert stages.set_index("stage").loc["S", "exact"] == 1

    lives = extra_lives_stats(frames.attempts)
    assert lives.set_index("extra_lives").loc[2, "count"] == 1

    causes = cause_stats(frames.attempts)
    assert causes.set_index("cause").loc["M", "count"] == 2
    assert causes.set_index("cause").loc["O", "count"] == 1
    assert causes.set_index("cause").loc["N", "count"] == 1

    sequences = sequence_stats(frames.attempts)
    assert "MO" in set(sequences["sequence"])

    filtered = filter_frames(frames, [second.id], None)
    assert len(filtered.sessions) == 1
    assert len(filtered.attempts) == 1
    assert filtered.attempts.iloc[0]["stage"] == "ST"

    date_filtered = filter_frames(
        frames,
        None,
        (first.started_at.date(), first.started_at.date()),
    )
    assert len(date_filtered.sessions) == 1
    assert len(date_filtered.attempts) == 2

    comparison = session_comparison(frames.sessions, frames.attempts)
    assert len(comparison) == 2
    assert comparison.loc[comparison["session_id"] == second.id, "late_share"].iloc[0] == 1.0
