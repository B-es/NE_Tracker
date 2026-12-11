from __future__ import annotations

from datetime import datetime

from ne_tracker.timer import AttemptTimer


def test_timer_uses_monotonic_clock_and_freezes_duration():
    wall = datetime(2026, 1, 1, 10, 0, 0).astimezone()
    monotonic = [100.0]
    timer = AttemptTimer(wall_clock=lambda: wall, monotonic_clock=lambda: monotonic[0])
    assert timer.display() == "00:00:00"
    assert timer.start() == wall
    monotonic[0] += 65.4
    assert timer.duration_s == 65
    assert timer.stop() == 65
    monotonic[0] += 30
    assert timer.duration_s == 65
    assert timer.display() == "00:01:05"
    timer.reset()
    assert timer.display() == "00:00:00"
