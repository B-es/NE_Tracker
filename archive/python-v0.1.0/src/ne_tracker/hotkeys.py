from __future__ import annotations

import ctypes
import logging
import sys
from ctypes import wintypes
from enum import StrEnum

from PySide6.QtCore import QAbstractNativeEventFilter, QObject, Signal

from .controller import AttemptPhase, RegistrationStep

logger = logging.getLogger(__name__)


class HotkeyAction(StrEnum):
    TIMER = "timer"
    STAGE_P = "stage_p"
    STAGE_T = "stage_t"
    STAGE_S = "stage_s"
    STAGE_ST = "stage_st"
    LIVES_0 = "lives_0"
    LIVES_1 = "lives_1"
    LIVES_2 = "lives_2"
    CAUSE_M = "cause_m"
    CAUSE_O = "cause_o"
    CAUSE_N = "cause_n"
    ENTER = "enter"
    BACKSPACE = "backspace"


VK_BACK = 0x08
VK_RETURN = 0x0D
VK_NUMPAD0 = 0x60
VK_NUMPAD1 = 0x61
VK_NUMPAD2 = 0x62
VK_NUMPAD3 = 0x63
VK_NUMPAD4 = 0x64
WM_HOTKEY = 0x0312
MOD_NOREPEAT = 0x4000


def bindings_for(
    phase: AttemptPhase,
    step: RegistrationStep | None,
    *,
    enabled: bool,
) -> dict[int, HotkeyAction]:
    if not enabled:
        return {}
    if phase in (AttemptPhase.IDLE, AttemptPhase.RUNNING):
        return {
            VK_NUMPAD0: HotkeyAction.TIMER,
            VK_RETURN: HotkeyAction.TIMER,
        }
    if phase is not AttemptPhase.REGISTERING:
        return {}
    if step is RegistrationStep.STAGE:
        return {
            VK_NUMPAD1: HotkeyAction.STAGE_P,
            VK_NUMPAD2: HotkeyAction.STAGE_T,
            VK_NUMPAD3: HotkeyAction.STAGE_S,
            VK_NUMPAD4: HotkeyAction.STAGE_ST,
        }
    if step is RegistrationStep.LIVES:
        return {
            VK_NUMPAD1: HotkeyAction.LIVES_0,
            VK_NUMPAD2: HotkeyAction.LIVES_1,
            VK_NUMPAD3: HotkeyAction.LIVES_2,
        }
    if step is RegistrationStep.CAUSES:
        return {
            VK_NUMPAD1: HotkeyAction.CAUSE_M,
            VK_NUMPAD2: HotkeyAction.CAUSE_O,
            VK_NUMPAD3: HotkeyAction.CAUSE_N,
            VK_RETURN: HotkeyAction.ENTER,
            VK_BACK: HotkeyAction.BACKSPACE,
        }
    return {}


class _Win32HotkeyFilter(QAbstractNativeEventFilter):
    def __init__(self, manager: HotkeyManager):
        super().__init__()
        self.manager = manager

    def nativeEventFilter(self, event_type, message):
        if event_type not in (b"windows_generic_MSG", b"windows_dispatcher_MSG"):
            return False, 0
        try:
            address = int(message)
            msg = wintypes.MSG.from_address(address)
        except (TypeError, ValueError):
            return False, 0
        if msg.message == WM_HOTKEY:
            action = self.manager._registered_actions.get(int(msg.wParam))
            if action is not None:
                self.manager.triggered.emit(action)
                return True, 0
        return False, 0


class HotkeyManager(QObject):
    triggered = Signal(object)
    error = Signal(str)
    enabled_changed = Signal(bool)

    def __init__(self, parent: QObject | None = None):
        super().__init__(parent)
        self._enabled = False
        self._mapping: dict[int, HotkeyAction] = {}
        self._registered_actions: dict[int, HotkeyAction] = {}
        self._ids_by_vk: dict[int, int] = {}
        self._next_id = 0xB000
        self._filter: _Win32HotkeyFilter | None = None
        self._user32 = None
        if sys.platform == "win32":
            self._user32 = ctypes.WinDLL("user32", use_last_error=True)
            self._user32.RegisterHotKey.argtypes = [
                wintypes.HWND,
                ctypes.c_int,
                wintypes.UINT,
                wintypes.UINT,
            ]
            self._user32.RegisterHotKey.restype = wintypes.BOOL
            self._user32.UnregisterHotKey.argtypes = [wintypes.HWND, ctypes.c_int]
            self._user32.UnregisterHotKey.restype = wintypes.BOOL
            self._filter = _Win32HotkeyFilter(self)
            from PySide6.QtCore import QCoreApplication

            QCoreApplication.instance().installNativeEventFilter(self._filter)

    @property
    def enabled(self) -> bool:
        return self._enabled

    def set_bindings(self, mapping: dict[int, HotkeyAction]) -> bool:
        self._mapping = dict(mapping)
        if not self._enabled:
            return True
        return self._apply()

    def set_enabled(self, enabled: bool) -> bool:
        if enabled == self._enabled:
            return True
        if enabled:
            self._enabled = True
            if not self._apply():
                self._enabled = False
                self.enabled_changed.emit(False)
                return False
        else:
            self._unregister_all()
            self._enabled = False
        self.enabled_changed.emit(self._enabled)
        return True

    def _apply(self) -> bool:
        self._unregister_all()
        if self._user32 is None:
            return True
        for vk, action in self._mapping.items():
            hotkey_id = self._next_id
            self._next_id += 1
            if not self._user32.RegisterHotKey(None, hotkey_id, MOD_NOREPEAT, vk):
                code = ctypes.get_last_error()
                self._unregister_all()
                message = f"Не удалось зарегистрировать клавишу (VK {vk}, код {code})"
                logger.error(message)
                self.error.emit(message)
                return False
            self._ids_by_vk[vk] = hotkey_id
            self._registered_actions[hotkey_id] = action
        return True

    def _unregister_all(self) -> None:
        if self._user32 is not None:
            for hotkey_id in self._registered_actions:
                self._user32.UnregisterHotKey(None, hotkey_id)
        self._registered_actions.clear()
        self._ids_by_vk.clear()

    def shutdown(self) -> None:
        self.set_enabled(False)
        if self._filter is not None:
            from PySide6.QtCore import QCoreApplication

            app = QCoreApplication.instance()
            if app is not None:
                app.removeNativeEventFilter(self._filter)
            self._filter = None
