from __future__ import annotations

import time
from collections.abc import Callable
from datetime import datetime

from .timeutil import format_duration, now_local


class AttemptTimer:
    def __init__(
        self,
        *,
        wall_clock: Callable[[], datetime] = now_local,
        monotonic_clock: Callable[[], float] = time.monotonic,
    ):
        self._wall_clock = wall_clock
        self._monotonic_clock = monotonic_clock
        self._started_at: datetime | None = None
        self._started_mono: float | None = None
        self._duration_s: int | None = None

    @property
    def running(self) -> bool:
        return self._started_mono is not None

    @property
    def started_at(self) -> datetime | None:
        return self._started_at

    @property
    def duration_s(self) -> int:
        if self._duration_s is not None:
            return self._duration_s
        if self._started_mono is None:
            return 0
        return max(0, int(self._monotonic_clock() - self._started_mono))

    def start(self) -> datetime:
        if self.running:
            raise RuntimeError("Таймер уже запущен")
        self._started_at = self._wall_clock()
        self._started_mono = self._monotonic_clock()
        self._duration_s = None
        return self._started_at

    def stop(self) -> int:
        if not self.running:
            raise RuntimeError("Таймер не запущен")
        assert self._started_mono is not None
        self._duration_s = max(0, int(self._monotonic_clock() - self._started_mono))
        self._started_mono = None
        return self._duration_s

    def reset(self) -> None:
        self._started_at = None
        self._started_mono = None
        self._duration_s = None

    def display(self) -> str:
        return format_duration(self.duration_s)
