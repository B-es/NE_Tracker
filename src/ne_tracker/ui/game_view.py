from __future__ import annotations

from PySide6.QtCore import Qt, QTimer, Signal
from PySide6.QtWidgets import (
    QFrame,
    QHBoxLayout,
    QLabel,
    QPushButton,
    QSizePolicy,
    QVBoxLayout,
    QWidget,
)

from ..models import Session, SessionStatus
from ..timeutil import format_datetime


class GameView(QWidget):
    new_session_requested = Signal()
    finish_session_requested = Signal()
    history_requested = Signal()
    analytics_requested = Signal()
    listener_toggled = Signal(bool)

    def __init__(self, parent: QWidget | None = None):
        super().__init__(parent)
        self._message_timer = QTimer(self)
        self._message_timer.setSingleShot(True)
        self._message_timer.timeout.connect(self.clear_message)
        self._build()

    def _build(self) -> None:
        layout = QVBoxLayout(self)
        layout.setContentsMargins(18, 16, 18, 16)
        layout.setSpacing(10)

        header = QHBoxLayout()
        title_column = QVBoxLayout()
        title_column.setSpacing(1)
        eyebrow = QLabel("NE_TRACKER")
        eyebrow.setObjectName("eyebrow")
        self.session_label = QLabel("Нет активной сессии")
        self.session_label.setObjectName("session")
        self.session_label.setWordWrap(True)
        self.session_label.setSizePolicy(QSizePolicy.Policy.Ignored, QSizePolicy.Policy.Preferred)
        title_column.addWidget(eyebrow)
        title_column.addWidget(self.session_label)
        header.addLayout(title_column, 1)

        self.analytics_button = QPushButton("Аналитика")
        self.analytics_button.setObjectName("analytics")
        self.analytics_button.setToolTip("Запустить локальный Streamlit-сервер и открыть отчёт")
        self.analytics_button.clicked.connect(self.analytics_requested.emit)
        header.addWidget(self.analytics_button)
        layout.addLayout(header)

        panel = QFrame()
        panel.setObjectName("panel")
        panel_layout = QVBoxLayout(panel)
        panel_layout.setContentsMargins(18, 14, 18, 14)
        panel_layout.setSpacing(4)
        timer_header = QHBoxLayout()
        timer_label = QLabel("ТЕКУЩАЯ ПОПЫТКА")
        timer_label.setObjectName("eyebrow")
        self.state_label = QLabel("ОСТАНОВЛЕН")
        self.state_label.setObjectName("state")
        timer_header.addWidget(timer_label)
        timer_header.addStretch(1)
        timer_header.addWidget(self.state_label)
        panel_layout.addLayout(timer_header)
        self.timer_label = QLabel("00:00:00")
        self.timer_label.setObjectName("timerStopped")
        self.timer_label.setAlignment(Qt.AlignmentFlag.AlignCenter)
        self.timer_label.setSizePolicy(QSizePolicy.Policy.Expanding, QSizePolicy.Policy.Fixed)
        panel_layout.addWidget(self.timer_label)
        self.hint_label = QLabel("Num 0 / Enter — старт/стоп · 1–4 — этап · Enter — далее")
        self.hint_label.setObjectName("hint")
        self.hint_label.setAlignment(Qt.AlignmentFlag.AlignCenter)
        self.hint_label.setWordWrap(True)
        self.hint_label.setSizePolicy(QSizePolicy.Policy.Ignored, QSizePolicy.Policy.Preferred)
        panel_layout.addWidget(self.hint_label)
        layout.addWidget(panel)

        self.message_label = QLabel("")
        self.message_label.setObjectName("hint")
        self.message_label.setWordWrap(True)
        layout.addWidget(self.message_label)

        controls = QHBoxLayout()
        controls.setSpacing(7)
        self.new_button = QPushButton("Новая")
        self.new_button.setObjectName("primary")
        self.new_button.setToolTip("Создать новую сессию")
        self.new_button.clicked.connect(self.new_session_requested.emit)
        self.finish_button = QPushButton("Завершить")
        self.finish_button.clicked.connect(self.finish_session_requested.emit)
        self.history_button = QPushButton("История")
        self.history_button.clicked.connect(self.history_requested.emit)
        self.listener_button = QPushButton("Клавиши")
        self.listener_button.setObjectName("listener")
        self.listener_button.setCheckable(True)
        self.listener_button.toggled.connect(self.listener_toggled.emit)
        self.listener_button.setToolTip(
            "Включить или приостановить глобальное прослушивание NumPad и Enter"
        )
        controls.addWidget(self.new_button)
        controls.addWidget(self.finish_button)
        controls.addWidget(self.history_button)
        controls.addStretch(1)
        controls.addWidget(self.listener_button)
        layout.addLayout(controls)

    def set_session(self, session: Session | None, attempt_count: int = 0) -> None:
        active = session is not None and session.status is SessionStatus.ACTIVE
        if active:
            self.session_label.setText(
                f"Сессия #{session.id} · {format_datetime(session.started_at)} · попыток: {attempt_count}"
            )
        else:
            self.session_label.setText("Нет активной сессии")
        self.new_button.setVisible(not active)
        self.finish_button.setVisible(active)
        self.listener_button.setEnabled(active)

    def set_timer(self, text: str, running: bool) -> None:
        self.timer_label.setText(text)
        self.timer_label.setObjectName("timerRunning" if running else "timerStopped")
        self.state_label.setText("ИДЁТ" if running else "ОСТАНОВЛЕН")
        self.state_label.setObjectName("stateActive" if running else "state")
        for widget in (self.timer_label, self.state_label):
            widget.style().unpolish(widget)
            widget.style().polish(widget)

    def set_listener(self, enabled: bool, available: bool = True) -> None:
        self.listener_button.blockSignals(True)
        self.listener_button.setChecked(enabled)
        self.listener_button.setText("Клавиши вкл" if enabled else "Клавиши выкл")
        self.listener_button.setEnabled(available)
        self.listener_button.blockSignals(False)

    def set_analytics_state(self, state: str, url: str | None = None) -> None:
        labels = {
            "stopped": "Аналитика",
            "starting": "Запускаю…",
            "running": "Открыть аналитику",
            "error": "Аналитика: ошибка",
        }
        self.analytics_button.setText(labels.get(state, "Аналитика"))
        self.analytics_button.setProperty("serverState", state)
        if url:
            self.analytics_button.setToolTip(url)
        self.analytics_button.style().unpolish(self.analytics_button)
        self.analytics_button.style().polish(self.analytics_button)

    def show_message(self, message: str, *, error: bool = False, timeout_ms: int = 5000) -> None:
        self.message_label.setText(message)
        self.message_label.setObjectName("error" if error else "success")
        self.message_label.style().unpolish(self.message_label)
        self.message_label.style().polish(self.message_label)
        self._message_timer.start(timeout_ms)

    def clear_message(self) -> None:
        self.message_label.setText("")
