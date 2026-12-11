from __future__ import annotations

from datetime import datetime


def now_local() -> datetime:
    return datetime.now().astimezone().replace(microsecond=0)


def to_iso(value: datetime) -> str:
    if value.tzinfo is None:
        value = value.astimezone()
    return value.replace(microsecond=0).isoformat()


def from_iso(value: str) -> datetime:
    return datetime.fromisoformat(value)


def format_duration(total_seconds: int) -> str:
    seconds = max(0, int(total_seconds))
    hours, remainder = divmod(seconds, 3600)
    minutes, seconds = divmod(remainder, 60)
    return f"{hours:02d}:{minutes:02d}:{seconds:02d}"


def format_datetime(value: str | datetime) -> str:
    dt = from_iso(value) if isinstance(value, str) else value
    return dt.astimezone().strftime("%d.%m.%Y %H:%M:%S")
