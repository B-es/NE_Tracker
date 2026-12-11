from __future__ import annotations

from ne_tracker.controller import AttemptPhase, RegistrationStep
from ne_tracker.hotkeys import (
    VK_BACK,
    VK_NUMPAD0,
    VK_NUMPAD1,
    VK_NUMPAD2,
    VK_NUMPAD3,
    VK_NUMPAD4,
    VK_RETURN,
    HotkeyAction,
    bindings_for,
)


def test_game_mode_uses_numpad_zero_and_enter():
    bindings = bindings_for(AttemptPhase.IDLE, None, enabled=True)
    assert bindings == {
        VK_NUMPAD0: HotkeyAction.TIMER,
        VK_RETURN: HotkeyAction.TIMER,
    }
    running = bindings_for(AttemptPhase.RUNNING, None, enabled=True)
    assert running == {
        VK_NUMPAD0: HotkeyAction.TIMER,
        VK_RETURN: HotkeyAction.TIMER,
    }


def test_registration_steps_do_not_register_numpad_zero():
    stage = bindings_for(AttemptPhase.REGISTERING, RegistrationStep.STAGE, enabled=True)
    assert VK_NUMPAD0 not in stage
    assert stage[VK_NUMPAD4] is HotkeyAction.STAGE_ST

    lives = bindings_for(AttemptPhase.REGISTERING, RegistrationStep.LIVES, enabled=True)
    assert VK_NUMPAD4 not in lives
    assert lives[VK_NUMPAD3] is HotkeyAction.LIVES_2

    causes = bindings_for(AttemptPhase.REGISTERING, RegistrationStep.CAUSES, enabled=True)
    assert causes[VK_NUMPAD1] is HotkeyAction.CAUSE_M
    assert causes[VK_NUMPAD2] is HotkeyAction.CAUSE_O
    assert causes[VK_NUMPAD3] is HotkeyAction.CAUSE_N
    assert causes[VK_RETURN] is HotkeyAction.ENTER
    assert causes[VK_BACK] is HotkeyAction.BACKSPACE


def test_disabled_listener_has_no_bindings():
    assert bindings_for(AttemptPhase.REGISTERING, RegistrationStep.CAUSES, enabled=False) == {}
