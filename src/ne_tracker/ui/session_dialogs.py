from __future__ import annotations

from datetime import datetime

from PySide6.QtCore import QDateTime
from PySide6.QtWidgets import (
    QDateTimeEdit,
    QDialog,
    QHBoxLayout,
    QLabel,
    QPushButton,
    QTextEdit,
    QVBoxLayout,
    QWidget,
)

from ..models import Session
from ..timeutil import format_datetime, now_local


class SessionCreateDialog(QDialog):
    def __init__(self, parent: QWidget | None = None):
        super().__init__(parent)
        self.setWindowTitle("Новая сессия")
        self.setModal(True)
        self.setMinimumWidth(390)
        layout = QVBoxLayout(self)
        layout.setContentsMargins(18, 16, 18, 16)
        layout.setSpacing(10)

        title = QLabel("Новая игровая сессия")
        title.setObjectName("title")
        layout.addWidget(title)
        subtitle = QLabel("Свободно опишите состояние перед игрой. Позже эти заметки помогут сравнить сессии.")
        subtitle.setObjectName("hint")
        subtitle.setWordWrap(True)
        layout.addWidget(subtitle)

        date_label = QLabel("ФАКТИЧЕСКОЕ ВРЕМЯ НАЧАЛА")
        date_label.setObjectName("eyebrow")
        layout.addWidget(date_label)
        self.started_edit = QDateTimeEdit(QDateTime.currentDateTime())
        self.started_edit.setCalendarPopup(True)
        self.started_edit.setDisplayFormat("dd.MM.yyyy HH:mm:ss")
        layout.addWidget(self.started_edit)

        state_label = QLabel("СОСТОЯНИЕ ПЕРЕД ИГРОЙ")
        state_label.setObjectName("eyebrow")
        layout.addWidget(state_label)
        self.state_edit = QTextEdit()
        self.state_edit.setPlaceholderText("Сон, самочувствие, питание, настроение, усталость…")
        self.state_edit.setMinimumHeight(105)
        layout.addWidget(self.state_edit)

        buttons = QHBoxLayout()
        cancel = QPushButton("Отмена")
        cancel.setObjectName("quiet")
        cancel.clicked.connect(self.reject)
        start = QPushButton("Начать сессию")
        start.setObjectName("primary")
        start.clicked.connect(self.accept)
        buttons.addWidget(cancel)
        buttons.addStretch(1)
        buttons.addWidget(start)
        layout.addLayout(buttons)

    def values(self) -> tuple[datetime, str]:
        value = self.started_edit.dateTime().toPython()
        if value.tzinfo is None:
            value = value.astimezone()
        return value, self.state_edit.toPlainText().strip()


class SessionFinishDialog(QDialog):
    def __init__(self, session: Session, attempt_count: int, parent: QWidget | None = None):
        super().__init__(parent)
        self.setWindowTitle("Завершение сессии")
        self.setModal(True)
        self.setMinimumWidth(390)
        ended_at = now_local()
        layout = QVBoxLayout(self)
        layout.setContentsMargins(18, 16, 18, 16)
        layout.setSpacing(9)

        title = QLabel("Завершить сессию?")
        title.setObjectName("title")
        layout.addWidget(title)
        info = QLabel(
            f"Начало: {format_datetime(session.started_at)}\n"
            f"Окончание: {format_datetime(ended_at)}\n"
            f"Попыток: {attempt_count}"
        )
        info.setObjectName("session")
        layout.addWidget(info)

        label = QLabel("ИТОГОВАЯ ЗАМЕТКА")
        label.setObjectName("eyebrow")
        layout.addWidget(label)
        self.note_edit = QTextEdit()
        self.note_edit.setPlaceholderText("Что изменилось в тактике, самочувствии или результате?")
        self.note_edit.setMinimumHeight(95)
        layout.addWidget(self.note_edit)

        buttons = QHBoxLayout()
        cancel = QPushButton("Отмена")
        cancel.setObjectName("quiet")
        cancel.clicked.connect(self.reject)
        finish = QPushButton("Завершить")
        finish.setObjectName("primary")
        finish.clicked.connect(self.accept)
        buttons.addWidget(cancel)
        buttons.addStretch(1)
        buttons.addWidget(finish)
        layout.addLayout(buttons)

    def note(self) -> str:
        return self.note_edit.toPlainText().strip()


def confirm_registration_cancel(parent: QWidget | None = None) -> bool:
    from PySide6.QtWidgets import QMessageBox

    box = QMessageBox(parent)
    box.setWindowTitle("Отменить результат?")
    box.setText("Введённый результат попытки не сохранён.")
    box.setInformativeText("После отмены данные этой попытки будут потеряны.")
    box.setIcon(QMessageBox.Icon.Warning)
    discard = box.addButton("Отменить попытку", QMessageBox.ButtonRole.DestructiveRole)
    keep = box.addButton("Вернуться", QMessageBox.ButtonRole.RejectRole)
    box.setDefaultButton(keep)
    box.exec()
    return box.clickedButton() is discard


def confirm_finish_while_active(parent: QWidget | None = None) -> str:
    from PySide6.QtWidgets import QMessageBox

    box = QMessageBox(parent)
    box.setWindowTitle("Активная сессия")
    box.setText("Сессия ещё не завершена.")
    box.setInformativeText("Завершить её сейчас или закрыть окно и продолжить позже?")
    box.setIcon(QMessageBox.Icon.Question)
    finish = box.addButton("Завершить сессию", QMessageBox.ButtonRole.AcceptRole)
    later = box.addButton("Закрыть и продолжить позже", QMessageBox.ButtonRole.RejectRole)
    cancel = box.addButton("Отмена", QMessageBox.ButtonRole.RejectRole)
    box.setDefaultButton(cancel)
    box.exec()
    if box.clickedButton() is finish:
        return "finish"
    if box.clickedButton() is later:
        return "later"
    return "cancel"
