from __future__ import annotations

import logging
from pathlib import Path

from PySide6.QtCore import QSettings, QTimer
from PySide6.QtGui import QCloseEvent, QGuiApplication
from PySide6.QtWidgets import (
    QApplication,
    QDialog,
    QFileDialog,
    QMainWindow,
    QMessageBox,
    QStackedWidget,
)

from ..analytics.launcher import AnalyticsLauncher, AnalyticsState
from ..controller import AttemptController, AttemptPhase, EnterResult
from ..hotkeys import HotkeyAction, HotkeyManager, bindings_for
from ..models import Cause, Session, Stage
from ..repository import Repository
from ..services import AttemptService, BackupService, SessionService
from .game_view import GameView
from .history_dialog import SessionHistoryDialog
from .result_view import ResultView
from .session_dialogs import (
    SessionCreateDialog,
    SessionFinishDialog,
    confirm_finish_while_active,
    confirm_registration_cancel,
)

logger = logging.getLogger(__name__)


class MainWindow(QMainWindow):
    def __init__(
        self,
        *,
        repository: Repository,
        session_service: SessionService,
        attempt_service: AttemptService,
        backup_service: BackupService,
        db_path: Path,
    ):
        super().__init__()
        self.repository = repository
        self.session_service = session_service
        self.attempt_service = attempt_service
        self.backup_service = backup_service
        self.db_path = db_path
        self.session: Session | None = None
        self.controller: AttemptController | None = None
        self.listener_enabled = False
        self._closing = False
        self._finishing = False
        self.settings = QSettings("NE_Tracker", "NE_Tracker")

        self.setWindowTitle("NE_Tracker")
        self.setMinimumSize(400, 300)
        self.resize(460, 350)

        self.stack = QStackedWidget()
        self.game_view = GameView()
        self.result_view = ResultView()
        self.stack.addWidget(self.game_view)
        self.stack.addWidget(self.result_view)
        self.setCentralWidget(self.stack)

        self._connect_signals()
        self.hotkeys = HotkeyManager(self)
        self.hotkeys.triggered.connect(self._on_hotkey)
        self.hotkeys.error.connect(self._on_hotkey_error)
        self.analytics = AnalyticsLauncher(db_path, self)
        self.analytics.state_changed.connect(self._on_analytics_state)
        self.analytics.error.connect(self._on_analytics_error)
        self.analytics.url_ready.connect(self._on_analytics_ready)

        self.ui_timer = QTimer(self)
        self.ui_timer.setInterval(200)
        self.ui_timer.timeout.connect(self._update_timer)
        self.ui_timer.start()

        self._restore_geometry()
        self.refresh_session(enable_listener=False)
        self._update_analytics_button()

    def _connect_signals(self) -> None:
        self.game_view.new_session_requested.connect(self.new_session)
        self.game_view.finish_session_requested.connect(self.finish_session)
        self.game_view.history_requested.connect(self.open_history)
        self.game_view.analytics_requested.connect(self.start_analytics)
        self.game_view.listener_toggled.connect(self._set_listener_enabled)
        self.result_view.stage_selected.connect(self._select_stage)
        self.result_view.lives_selected.connect(self._select_lives)
        self.result_view.save_requested.connect(self._save_from_button)
        self.result_view.cancel_requested.connect(self._cancel_registration)

    # ----- lifecycle -----

    def startup(self) -> None:
        if self.session is None:
            return
        box = QMessageBox(self)
        box.setWindowTitle("Незавершённая сессия")
        box.setText("Найдена незавершённая сессия.")
        box.setInformativeText("Продолжить её или завершить сейчас?")
        resume = box.addButton("Продолжить", QMessageBox.ButtonRole.AcceptRole)
        finish = box.addButton("Завершить", QMessageBox.ButtonRole.RejectRole)
        box.setDefaultButton(resume)
        box.exec()
        if box.clickedButton() is finish:
            self._finish_active(recovered=True)
            return
        self._set_listener_enabled(True)
        self.refresh_session(enable_listener=True)

    def closeEvent(self, event: QCloseEvent) -> None:
        if self._closing:
            self.hotkeys.shutdown()
            self.analytics.shutdown()
            event.accept()
            return
        if self.controller is not None and self.controller.phase in (
            AttemptPhase.RUNNING,
            AttemptPhase.REGISTERING,
        ):
            answer = QMessageBox.question(
                self,
                "Попытка не сохранена",
                "Текущая попытка не сохранена. Закрыть приложение без неё?",
                QMessageBox.StandardButton.Cancel | QMessageBox.StandardButton.Discard,
                QMessageBox.StandardButton.Cancel,
            )
            if answer != QMessageBox.StandardButton.Discard:
                event.ignore()
                return
        elif self.session is not None:
            choice = confirm_finish_while_active(self)
            if choice == "cancel":
                event.ignore()
                return
            if choice == "finish":
                if not self._finish_active():
                    event.ignore()
                    return

        self._closing = True
        self._save_geometry()
        self.ui_timer.stop()
        self.hotkeys.shutdown()
        self.analytics.shutdown()
        event.accept()

    def refresh_session(self, *, enable_listener: bool | None = None) -> None:
        self.session = self.session_service.active_session()
        if self.session is None:
            self.controller = None
            self.listener_enabled = False
            self.game_view.set_session(None)
            self.game_view.set_listener(False, available=False)
            self.game_view.set_timer("00:00:00", False)
            self.hotkeys.set_bindings({})
            self.hotkeys.set_enabled(False)
            self.stack.setCurrentWidget(self.game_view)
            return

        count = self.repository.attempt_count(self.session.id)
        if self.controller is None or self.controller.session.id != self.session.id:
            self.controller = AttemptController(self.session, self.attempt_service)
        self.game_view.set_session(self.session, count)
        self.game_view.set_listener(self.listener_enabled, available=True)
        self.stack.setCurrentWidget(self.game_view)
        if enable_listener is True:
            self._set_listener_enabled(True)
        else:
            self._configure_hotkeys()
        self._update_timer()

    # ----- sessions -----

    def new_session(self) -> None:
        if self.session is not None:
            self.game_view.show_message("Сначала завершите текущую сессию.", error=True)
            return
        dialog = SessionCreateDialog(self)
        if dialog.exec() != QDialog.DialogCode.Accepted:
            return
        started_at, pre_state = dialog.values()
        try:
            session = self.session_service.start(started_at, pre_state)
        except Exception as exc:
            QMessageBox.critical(self, "Не удалось начать сессию", str(exc))
            return
        self.session = session
        self.controller = AttemptController(session, self.attempt_service)
        self.listener_enabled = True
        self.refresh_session(enable_listener=True)
        self.game_view.show_message("Сессия начата. NumPad 0 или Enter запускает таймер.")

    def finish_session(self) -> None:
        if self.session is None:
            return
        if self.controller is not None and self.controller.phase is not AttemptPhase.IDLE:
            self.game_view.show_message(
                "Сначала сохраните или отмените текущую попытку.", error=True
            )
            return
        self._finish_active(recovered=False)

    def _finish_active(self, *, recovered: bool = False) -> bool:
        if self.session is None or self._finishing:
            return True
        self._finishing = True
        was_listener = self.listener_enabled
        self._set_listener_enabled(False)
        try:
            attempt_count = self.repository.attempt_count(self.session.id)
            dialog = SessionFinishDialog(self.session, attempt_count, self)
            if dialog.exec() != QDialog.DialogCode.Accepted:
                self._set_listener_enabled(was_listener)
                return False
            try:
                if recovered:
                    self.session_service.finish_recovered(self.session, dialog.note())
                else:
                    self.session_service.finish(self.session, dialog.note())
            except Exception as exc:
                QMessageBox.critical(self, "Не удалось завершить сессию", str(exc))
                self._set_listener_enabled(was_listener)
                return False
            backup_warning = ""
            try:
                backup = self.backup_service.create_backup()
                backup_warning = f" Резервная копия: {backup.name}."
            except Exception as exc:
                logger.exception("Backup failed")
                backup_warning = f" Не удалось создать резервную копию: {exc}."
            self._set_listener_enabled(False)
            self.refresh_session(enable_listener=False)
            self.game_view.show_message("Сессия завершена." + backup_warning)
            return True
        finally:
            self._finishing = False

    def open_history(self) -> None:
        was_listener = self.listener_enabled
        self._set_listener_enabled(False)
        try:
            dialog = SessionHistoryDialog(self.session_service, self.export_backup, self)
            dialog.exec()
        finally:
            self.refresh_session(enable_listener=False)
            if self.session is not None and was_listener:
                self._set_listener_enabled(True)

    def export_backup(self) -> None:
        parent = QApplication.activeModalWidget() or self
        default_name = Path.home() / "ne_tracker_backup.db"
        filename, _filter = QFileDialog.getSaveFileName(
            parent,
            "Экспорт резервной копии",
            str(default_name),
            "SQLite database (*.db)",
        )
        if not filename:
            return
        try:
            destination = self.backup_service.create_backup(Path(filename))
        except Exception as exc:
            QMessageBox.critical(parent, "Ошибка резервного копирования", str(exc))
            return
        QMessageBox.information(
            parent,
            "Резервная копия",
            f"Копия сохранена:\n{destination}",
        )

    # ----- attempts -----

    def _set_listener_enabled(self, enabled: bool) -> None:
        if self.session is None:
            enabled = False
        self.listener_enabled = bool(enabled)
        self.game_view.set_listener(
            self.listener_enabled,
            available=self.session is not None,
        )
        self._configure_hotkeys()

    def _configure_hotkeys(self) -> None:
        if self.controller is None or self.session is None or not self.listener_enabled:
            self.hotkeys.set_bindings({})
            self.hotkeys.set_enabled(False)
            return
        mapping = bindings_for(
            self.controller.phase,
            self.controller.step,
            enabled=True,
        )
        if not self.hotkeys.set_enabled(True):
            self.listener_enabled = False
            self.game_view.set_listener(False, available=True)
            self.hotkeys.set_bindings({})
            return
        if not self.hotkeys.set_bindings(mapping):
            self.listener_enabled = False
            self.game_view.set_listener(False, available=True)

    def _on_hotkey(self, action: HotkeyAction) -> None:
        if self.controller is None:
            return
        self.game_view.clear_message()
        try:
            self._handle_hotkey(action)
        except Exception as exc:
            logger.exception("Hotkey action failed")
            if self.stack.currentWidget() is self.result_view:
                self.result_view.show_error(str(exc))
            else:
                self.game_view.show_message(str(exc), error=True, timeout_ms=7000)

    def _handle_hotkey(self, action: HotkeyAction) -> None:
        assert self.controller is not None
        if action is HotkeyAction.TIMER:
            self.controller.toggle_timer()
            if self.controller.phase is AttemptPhase.REGISTERING:
                self._show_registration()
            else:
                self._update_timer()
            self._configure_hotkeys()
            return

        if action in (
            HotkeyAction.STAGE_P,
            HotkeyAction.STAGE_T,
            HotkeyAction.STAGE_S,
            HotkeyAction.STAGE_ST,
        ):
            stage = {
                HotkeyAction.STAGE_P: Stage.P,
                HotkeyAction.STAGE_T: Stage.T,
                HotkeyAction.STAGE_S: Stage.S,
                HotkeyAction.STAGE_ST: Stage.ST,
            }[action]
            self.controller.select_stage(stage)
            self._show_registration()
            return

        if action in (HotkeyAction.LIVES_0, HotkeyAction.LIVES_1, HotkeyAction.LIVES_2):
            count = {
                HotkeyAction.LIVES_0: 0,
                HotkeyAction.LIVES_1: 1,
                HotkeyAction.LIVES_2: 2,
            }[action]
            self.controller.select_extra_lives(count)
            self._show_registration()
            return

        if action in (HotkeyAction.CAUSE_M, HotkeyAction.CAUSE_O, HotkeyAction.CAUSE_N):
            cause = {
                HotkeyAction.CAUSE_M: Cause.M,
                HotkeyAction.CAUSE_O: Cause.O,
                HotkeyAction.CAUSE_N: Cause.N,
            }[action]
            added = self.controller.add_cause(cause)
            self._show_registration()
            if not added and (
                self.controller.draft is not None
                and len(self.controller.draft.cause_sequence) >= 3
            ):
                self.result_view.show_error("В цепочке уже три причины. Нажмите Enter.")
            return

        if action is HotkeyAction.BACKSPACE:
            self.controller.backspace()
            self._show_registration()
            return

        if action is HotkeyAction.ENTER:
            result = self.controller.enter()
            if result is EnterResult.SAVED:
                self._on_attempt_saved()
            else:
                self._show_registration()

    def _show_registration(self) -> None:
        if self.controller is None:
            return
        self.stack.setCurrentWidget(self.result_view)
        self.result_view.clear_error()
        self.result_view.render(self.controller)
        self._configure_hotkeys()

    def _select_stage(self, stage: Stage) -> None:
        if self.controller and self.controller.select_stage(stage):
            self._show_registration()

    def _select_lives(self, count: int) -> None:
        if self.controller and self.controller.select_extra_lives(count):
            self._show_registration()

    def _save_from_button(self) -> None:
        if self.controller is None:
            return
        try:
            attempt = self.controller.save()
        except Exception as exc:
            self.result_view.show_error(str(exc))
            return
        if attempt is not None:
            self._on_attempt_saved()

    def _on_attempt_saved(self) -> None:
        assert self.controller is not None
        attempt = self.controller.last_saved
        number = attempt.ordinal if attempt else "—"
        was_listener = self.listener_enabled
        self.refresh_session(enable_listener=False)
        if was_listener and self.session is not None:
            self._set_listener_enabled(True)
        self.stack.setCurrentWidget(self.game_view)
        self.game_view.show_message(f"Попытка #{number} сохранена.")
        self._update_timer()
        self._configure_hotkeys()

    def _cancel_registration(self) -> None:
        if self.controller is None:
            return
        if not confirm_registration_cancel(self):
            return
        self.controller.cancel_registration()
        self.stack.setCurrentWidget(self.game_view)
        self._update_timer()
        self._configure_hotkeys()
        self.game_view.show_message("Регистрация попытки отменена.")

    def _update_timer(self) -> None:
        if self.controller is None:
            self.game_view.set_timer("00:00:00", False)
            return
        if self.controller.phase is AttemptPhase.RUNNING:
            self.game_view.set_timer(self.controller.timer_text, True)
        else:
            self.game_view.set_timer("00:00:00", False)
        if self.stack.currentWidget() is self.result_view:
            self.result_view.render(self.controller)

    # ----- analytics -----

    def start_analytics(self) -> None:
        self.analytics.start_or_open()

    def _on_analytics_state(self, state: AnalyticsState) -> None:
        self.game_view.set_analytics_state(
            state.value,
            self.analytics.url,
        )
        if state is AnalyticsState.STARTING:
            self.game_view.show_message("Запускаю локальный Streamlit…")
        elif state is AnalyticsState.STOPPED:
            self.game_view.show_message("Сервер аналитики остановлен.")

    def _on_analytics_ready(self, url: str) -> None:
        self.game_view.set_analytics_state("running", url)
        self.game_view.show_message(f"Аналитика открыта: {url}")

    def _on_analytics_error(self, message: str) -> None:
        self.game_view.set_analytics_state("error", self.analytics.url)
        self.game_view.show_message(message, error=True, timeout_ms=8000)

    def _update_analytics_button(self) -> None:
        self.game_view.set_analytics_state(self.analytics.state.value, self.analytics.url)

    def _on_hotkey_error(self, message: str) -> None:
        self.listener_enabled = False
        self.game_view.set_listener(False, available=self.session is not None)
        self.game_view.show_message(message, error=True, timeout_ms=8000)

    # ----- window geometry -----

    def _restore_geometry(self) -> None:
        saved = self.settings.value("window/geometry")
        if saved is not None:
            self.restoreGeometry(saved)
        screen = QGuiApplication.screenAt(self.frameGeometry().center())
        if screen is None:
            screen = QGuiApplication.primaryScreen()
        if screen is None:
            return
        available = screen.availableGeometry()
        frame = self.frameGeometry()
        if not available.intersects(frame):
            self.move(available.center() - self.rect().center())
        else:
            x = min(max(self.x(), available.left()), available.right() - self.width() + 1)
            y = min(max(self.y(), available.top()), available.bottom() - self.height() + 1)
            self.move(x, y)

    def _save_geometry(self) -> None:
        self.settings.setValue("window/geometry", self.saveGeometry())
        self.settings.sync()
