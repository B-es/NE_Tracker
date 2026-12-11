from __future__ import annotations

import sys

from ne_tracker.analytics.launcher import AnalyticsState, build_command, find_free_port


def test_free_port_is_local_and_usable():
    port = find_free_port()
    assert 1024 <= port <= 65535


def test_development_command_uses_module_entrypoint():
    program, arguments = build_command(4321, compiled=False)
    assert program == sys.executable
    assert arguments == ["-m", "ne_tracker", "--analytics-server", "--port", "4321"]


def test_compiled_command_reuses_the_same_executable():
    program, arguments = build_command(4321, compiled=True)
    assert program == sys.executable
    assert arguments == ["--analytics-server", "--port", "4321"]


def test_state_values_are_stable():
    assert {state.value for state in AnalyticsState} == {
        "stopped",
        "starting",
        "running",
        "error",
    }
