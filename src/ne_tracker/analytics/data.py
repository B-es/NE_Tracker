from __future__ import annotations

from dataclasses import dataclass
from datetime import date, datetime
from pathlib import Path

import pandas as pd

from ..config import database_path
from ..db import Database
from ..models import STAGE_ORDER, Stage
from ..timeutil import from_iso


@dataclass(slots=True)
class AnalyticsFrames:
    sessions: pd.DataFrame
    attempts: pd.DataFrame


SESSION_COLUMNS = [
    "session_id",
    "started_at",
    "ended_at",
    "status",
    "pre_state",
    "post_note",
    "started_local",
    "ended_local",
    "duration_s",
    "session_label",
]
ATTEMPT_COLUMNS = [
    "attempt_id",
    "session_id",
    "ordinal",
    "started_at",
    "duration_s",
    "stage",
    "stage_label",
    "stage_rank",
    "extra_lives",
    "cause_sequence",
    "saved_at",
    "session_started_at",
    "session_status",
    "pre_state",
    "post_note",
    "session_label",
    "attempt_number",
]


def _local(value: str) -> datetime:
    return from_iso(value).astimezone()


def load_frames(path: Path | str | None = None) -> AnalyticsFrames:
    path = Path(path or database_path())
    if not path.is_file():
        return AnalyticsFrames(pd.DataFrame(columns=SESSION_COLUMNS), pd.DataFrame(columns=ATTEMPT_COLUMNS))
    database = Database(path)
    try:
        with database.reader(read_only=True) as connection:
            session_rows = connection.execute(
                "SELECT * FROM sessions ORDER BY started_at, id"
            ).fetchall()
            attempt_rows = connection.execute(
                """
                SELECT a.*, s.started_at AS session_started_at,
                       s.status AS session_status, s.pre_state, s.post_note
                FROM attempts a
                JOIN sessions s ON s.id = a.session_id
                ORDER BY s.started_at, a.ordinal
                """
            ).fetchall()
    except Exception:
        return AnalyticsFrames(pd.DataFrame(columns=SESSION_COLUMNS), pd.DataFrame(columns=ATTEMPT_COLUMNS))

    sessions_data = []
    for row in session_rows:
        started = _local(row["started_at"])
        ended = _local(row["ended_at"]) if row["ended_at"] else None
        duration = max(0, int((ended - started).total_seconds())) if ended else None
        sessions_data.append(
            {
                "session_id": int(row["id"]),
                "started_at": row["started_at"],
                "ended_at": row["ended_at"],
                "status": row["status"],
                "pre_state": row["pre_state"],
                "post_note": row["post_note"],
                "started_local": started,
                "ended_local": ended,
                "duration_s": duration,
                "session_label": f"{started:%d.%m.%Y %H:%M} · #{row['id']}",
            }
        )
    sessions = pd.DataFrame(sessions_data, columns=SESSION_COLUMNS)

    attempts_data = []
    for row in attempt_rows:
        stage = Stage.from_db(row["stage"])
        started = _local(row["started_at"])
        attempts_data.append(
            {
                "attempt_id": int(row["id"]),
                "session_id": int(row["session_id"]),
                "ordinal": int(row["ordinal"]),
                "started_at": row["started_at"],
                "duration_s": int(row["duration_s"]),
                "stage": stage.value,
                "stage_label": stage.label,
                "stage_rank": stage.rank,
                "extra_lives": int(row["extra_lives"]),
                "cause_sequence": row["cause_sequence"],
                "saved_at": row["saved_at"],
                "session_started_at": row["session_started_at"],
                "session_status": row["session_status"],
                "pre_state": row["pre_state"],
                "post_note": row["post_note"],
                "session_label": f"{_local(row['session_started_at']):%d.%m.%Y %H:%M} · #{row['session_id']}",
                "attempt_number": int(row["ordinal"]),
            }
        )
    attempts = pd.DataFrame(attempts_data, columns=ATTEMPT_COLUMNS)
    return AnalyticsFrames(sessions, attempts)


def filter_frames(
    frames: AnalyticsFrames,
    session_ids: list[int] | None = None,
    date_range: tuple[date, date] | None = None,
) -> AnalyticsFrames:
    sessions = frames.sessions.copy()
    if session_ids is not None:
        sessions = sessions[sessions["session_id"].isin(session_ids)]
    if date_range is not None:
        start, end = date_range
        dates = sessions["started_local"].dt.date
        sessions = sessions[(dates >= start) & (dates <= end)]
    attempts = frames.attempts[frames.attempts["session_id"].isin(sessions["session_id"])].copy()
    return AnalyticsFrames(sessions.reset_index(drop=True), attempts.reset_index(drop=True))


def overview(sessions: pd.DataFrame, attempts: pd.DataFrame) -> dict[str, object]:
    completed = sessions[sessions["status"] != "active"]
    closed_durations = completed["duration_s"].dropna()
    total_time = int(closed_durations.sum()) if not closed_durations.empty else 0
    average_session = int(closed_durations.mean()) if not closed_durations.empty else 0
    best = None
    if not attempts.empty:
        best = Stage.from_rank(int(attempts["stage_rank"].max()))
    return {
        "sessions": len(sessions),
        "attempts": len(attempts),
        "total_time_s": total_time,
        "average_session_s": average_session,
        "best_stage": best,
        "max_duration_s": int(attempts["duration_s"].max()) if not attempts.empty else 0,
    }


def stage_stats(attempts: pd.DataFrame) -> pd.DataFrame:
    total = len(attempts)
    rows = []
    for stage in STAGE_ORDER:
        exact = int((attempts["stage"] == stage.value).sum()) if total else 0
        reached = int((attempts["stage_rank"] >= stage.rank).sum()) if total else 0
        rows.append(
            {
                "stage": stage.value,
                "stage_label": stage.label,
                "exact": exact,
                "reached": reached,
                "exact_share": exact / total if total else 0.0,
                "reached_share": reached / total if total else 0.0,
            }
        )
    return pd.DataFrame(rows)


def extra_lives_stats(attempts: pd.DataFrame) -> pd.DataFrame:
    counts = attempts["extra_lives"].value_counts().reindex([0, 1, 2], fill_value=0)
    total = int(counts.sum())
    return pd.DataFrame(
        {
            "extra_lives": [0, 1, 2],
            "count": [int(counts.loc[value]) for value in (0, 1, 2)],
            "share": [int(counts.loc[value]) / total if total else 0.0 for value in (0, 1, 2)],
        }
    )


def cause_stats(attempts: pd.DataFrame) -> pd.DataFrame:
    counts = {"M": 0, "O": 0, "N": 0}
    for sequence in attempts["cause_sequence"].fillna(""):
        for char in str(sequence):
            if char in counts:
                counts[char] += 1
    total = sum(counts.values())
    labels = {"M": "М", "O": "О", "N": "Н"}
    return pd.DataFrame(
        {
            "cause": list(counts),
            "label": [labels[key] for key in counts],
            "count": list(counts.values()),
            "share": [value / total if total else 0.0 for value in counts.values()],
        }
    )


def sequence_stats(attempts: pd.DataFrame) -> pd.DataFrame:
    if attempts.empty:
        return pd.DataFrame(columns=["sequence", "count"])
    sequences = attempts["cause_sequence"].fillna("").replace("", "—")
    counts = sequences.value_counts().rename_axis("sequence").reset_index(name="count")
    return counts.sort_values(["count", "sequence"], ascending=[False, True]).reset_index(drop=True)


def session_comparison(sessions: pd.DataFrame, attempts: pd.DataFrame) -> pd.DataFrame:
    rows = []
    for row in sessions.itertuples(index=False):
        session_attempts = attempts[attempts["session_id"] == row.session_id]
        late = int((session_attempts["stage_rank"] >= Stage.S.rank).sum())
        rows.append(
            {
                "session_id": row.session_id,
                "session": row.session_label,
                "attempts": len(session_attempts),
                "late_share": late / len(session_attempts) if len(session_attempts) else 0.0,
                "average_lives": float(session_attempts["extra_lives"].mean())
                if len(session_attempts)
                else 0.0,
                "average_duration_s": float(session_attempts["duration_s"].mean())
                if len(session_attempts)
                else 0.0,
                "pre_state": row.pre_state,
                "post_note": row.post_note,
            }
        )
    return pd.DataFrame(rows)
