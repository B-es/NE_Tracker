from __future__ import annotations

from ne_tracker.controller import AttemptPhase, RegistrationStep
from ne_tracker.hotkeys import HotkeyAction
from ne_tracker.models import Stage
from ne_tracker.ui.main_window import MainWindow


def test_main_window_attempt_flow(qtbot, repository, services, db):
    session_service, attempt_service, backup_service = services
    session = session_service.start(None, "well rested")
    window = MainWindow(
        repository=repository,
        session_service=session_service,
        attempt_service=attempt_service,
        backup_service=backup_service,
        db_path=db.path,
    )
    qtbot.addWidget(window)
    window.refresh_session(enable_listener=False)
    assert window.session is not None
    assert window.session.id == session.id

    window._on_hotkey(HotkeyAction.TIMER)
    assert window.controller is not None
    assert window.controller.phase is AttemptPhase.RUNNING
    window._on_hotkey(HotkeyAction.TIMER)
    assert window.controller.phase is AttemptPhase.REGISTERING
    assert window.controller.step is RegistrationStep.STAGE
    assert window.stack.currentWidget() is window.result_view

    window._on_hotkey(HotkeyAction.STAGE_S)
    assert window.controller.step is RegistrationStep.LIVES
    window._on_hotkey(HotkeyAction.LIVES_1)
    assert window.controller.step is RegistrationStep.CAUSES
    window._on_hotkey(HotkeyAction.CAUSE_M)
    window._on_hotkey(HotkeyAction.CAUSE_O)
    assert window.controller.draft.cause_sequence == "MO"
    window._on_hotkey(HotkeyAction.BACKSPACE)
    assert window.controller.draft.cause_sequence == "M"
    window._on_hotkey(HotkeyAction.CAUSE_N)
    assert window.controller.draft.cause_sequence == "MN"
    window._on_hotkey(HotkeyAction.ENTER)
    assert window.controller.draft.chain_confirmed
    window._on_hotkey(HotkeyAction.ENTER)

    attempts = repository.attempts_for_session(session.id)
    assert len(attempts) == 1
    assert attempts[0].stage is Stage.S
    assert attempts[0].extra_lives == 1
    assert attempts[0].cause_sequence == "MN"
    assert window.stack.currentWidget() is window.game_view

    window._closing = True
    window.close()
