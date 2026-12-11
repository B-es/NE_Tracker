from __future__ import annotations

from PySide6.QtCore import Signal
from PySide6.QtWidgets import (
    QFrame,
    QHBoxLayout,
    QLabel,
    QPushButton,
    QVBoxLayout,
    QWidget,
)

from ..controller import AttemptController, RegistrationStep
from ..models import Stage


class ResultView(QWidget):
    stage_selected = Signal(object)
    lives_selected = Signal(int)
    save_requested = Signal()
    cancel_requested = Signal()

    def __init__(self, parent: QWidget | None = None):
        super().__init__(parent)
        self._stage_buttons: dict[Stage, QPushButton] = {}
        self._life_buttons: dict[int, QPushButton] = {}
        self._build()

    def _build(self) -> None:
        layout = QVBoxLayout(self)
        layout.setContentsMargins(16, 14, 16, 14)
        layout.setSpacing(9)

        header = QHBoxLayout()
        title = QLabel("Результат попытки")
        title.setObjectName("title")
        self.duration_label = QLabel("00:00:00")
        self.duration_label.setObjectName("eyebrow")
        header.addWidget(title)
        header.addStretch(1)
        header.addWidget(self.duration_label)
        layout.addLayout(header)

        self.stage_panel = self._make_step_panel("1 · ЭТАП", "NumPad 1–4")
        stage_row = QHBoxLayout()
        stage_row.setSpacing(6)
        for index, stage in enumerate((Stage.P, Stage.T, Stage.S, Stage.ST), start=1):
            button = QPushButton(stage.label)
            button.setObjectName("choice")
            button.setCheckable(True)
            button.setAutoExclusive(True)
            button.setToolTip(f"NumPad {index}")
            button.clicked.connect(lambda _checked=False, value=stage: self.stage_selected.emit(value))
            stage_row.addWidget(button)
            self._stage_buttons[stage] = button
        self.stage_panel.layout().addLayout(stage_row)
        layout.addWidget(self.stage_panel)

        self.lives_panel = self._make_step_panel("2 · ДОПОЛНИТЕЛЬНЫЕ ЖИЗНИ", "Num 1–3 = 0/1/2")
        lives_row = QHBoxLayout()
        lives_row.setSpacing(6)
        for index, value in enumerate((0, 1, 2), start=1):
            button = QPushButton(f"{value} · Num {index}")
            button.setObjectName("choice")
            button.setCheckable(True)
            button.setAutoExclusive(True)
            button.clicked.connect(lambda _checked=False, count=value: self.lives_selected.emit(count))
            lives_row.addWidget(button)
            self._life_buttons[value] = button
        self.lives_panel.layout().addLayout(lives_row)
        layout.addWidget(self.lives_panel)

        self.causes_panel = self._make_step_panel("3 · ПРИЧИНЫ", "1/2/3 = М/О/Н · Enter")
        cause_row = QHBoxLayout()
        self.chain_label = QLabel("—")
        self.chain_label.setObjectName("chain")
        self.chain_state = QLabel("НЕ ПОДТВЕРЖДЕНА")
        self.chain_state.setObjectName("hint")
        cause_row.addWidget(self.chain_label)
        cause_row.addStretch(1)
        cause_row.addWidget(self.chain_state)
        self.causes_panel.layout().addLayout(cause_row)
        layout.addWidget(self.causes_panel)

        self.error_label = QLabel("")
        self.error_label.setObjectName("error")
        self.error_label.setWordWrap(True)
        layout.addWidget(self.error_label)

        controls = QHBoxLayout()
        self.cancel_button = QPushButton("Отмена")
        self.cancel_button.setObjectName("quiet")
        self.cancel_button.clicked.connect(self.cancel_requested.emit)
        self.save_button = QPushButton("Сохранить · Enter")
        self.save_button.setObjectName("primary")
        self.save_button.clicked.connect(self.save_requested.emit)
        controls.addWidget(self.cancel_button)
        controls.addStretch(1)
        controls.addWidget(self.save_button)
        layout.addLayout(controls)

    @staticmethod
    def _make_step_panel(title: str, hint: str) -> QFrame:
        panel = QFrame()
        panel.setObjectName("subtlePanel")
        panel_layout = QVBoxLayout(panel)
        panel_layout.setContentsMargins(12, 9, 12, 9)
        panel_layout.setSpacing(5)
        header = QHBoxLayout()
        title_label = QLabel(title)
        title_label.setObjectName("eyebrow")
        hint_label = QLabel(hint)
        hint_label.setObjectName("hint")
        hint_label.setWordWrap(True)
        header.addWidget(title_label)
        header.addStretch(1)
        header.addWidget(hint_label, 1)
        panel_layout.addLayout(header)
        return panel

    def render(self, controller: AttemptController) -> None:
        draft = controller.draft
        if draft is None:
            return
        self.duration_label.setText(f"Зафиксировано: {controller.timer_text}")
        for stage, button in self._stage_buttons.items():
            button.setChecked(draft.stage is stage)
        for value, button in self._life_buttons.items():
            button.setChecked(draft.extra_lives == value)
        labels = {"M": "М", "O": "О", "N": "Н"}
        chain = " → ".join(labels.get(char, char) for char in draft.cause_sequence) or "—"
        self.chain_label.setText(chain)
        self.chain_label.setObjectName("chainConfirmed" if draft.chain_confirmed else "chainPending")
        self.chain_state.setText("ПОДТВЕРЖДЕНА" if draft.chain_confirmed else "НЕ ПОДТВЕРЖДЕНА")
        self.save_button.setEnabled(controller.can_save)
        self._set_current_step(draft.step)
        for label in (self.chain_label,):
            label.style().unpolish(label)
            label.style().polish(label)

    def _set_current_step(self, step: RegistrationStep) -> None:
        mapping = {
            RegistrationStep.STAGE: self.stage_panel,
            RegistrationStep.LIVES: self.lives_panel,
            RegistrationStep.CAUSES: self.causes_panel,
        }
        for panel in mapping.values():
            panel.setProperty("current", panel is mapping[step])
            panel.style().unpolish(panel)
            panel.style().polish(panel)

    def show_error(self, message: str) -> None:
        self.error_label.setText(message)

    def clear_error(self) -> None:
        self.error_label.setText("")
