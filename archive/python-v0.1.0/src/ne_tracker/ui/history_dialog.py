from __future__ import annotations

from PySide6.QtWidgets import (
    QDialog,
    QHBoxLayout,
    QLabel,
    QMessageBox,
    QPushButton,
    QTableWidget,
    QTableWidgetItem,
    QVBoxLayout,
    QWidget,
)

from ..models import SessionStatus
from ..services import SessionService
from ..timeutil import format_datetime


class SessionHistoryDialog(QDialog):
    def __init__(
        self,
        session_service: SessionService,
        export_callback=None,
        parent: QWidget | None = None,
    ):
        super().__init__(parent)
        self.session_service = session_service
        self.export_callback = export_callback
        self.setWindowTitle("История сессий")
        self.resize(760, 420)
        self._build()
        self.reload()

    def _build(self) -> None:
        layout = QVBoxLayout(self)
        layout.setContentsMargins(16, 14, 16, 14)
        layout.setSpacing(9)
        title = QLabel("История сессий")
        title.setObjectName("title")
        layout.addWidget(title)
        hint = QLabel("Удалённую сессию нельзя восстановить в приложении; старые резервные копии не изменяются.")
        hint.setObjectName("hint")
        hint.setWordWrap(True)
        layout.addWidget(hint)

        self.table = QTableWidget(0, 5)
        self.table.setHorizontalHeaderLabels(["Начало", "Статус", "Попыток", "Лучший этап", "Заметка"])
        self.table.setSelectionBehavior(QTableWidget.SelectionBehavior.SelectRows)
        self.table.setSelectionMode(QTableWidget.SelectionMode.SingleSelection)
        self.table.setEditTriggers(QTableWidget.EditTrigger.NoEditTriggers)
        self.table.verticalHeader().setVisible(False)
        self.table.horizontalHeader().setStretchLastSection(True)
        self.table.itemSelectionChanged.connect(self._update_actions)
        layout.addWidget(self.table, 1)

        controls = QHBoxLayout()
        self.delete_button = QPushButton("Удалить сессию")
        self.delete_button.setObjectName("primary")
        self.delete_button.setEnabled(False)
        self.delete_button.clicked.connect(self._delete_selected)
        self.export_button = QPushButton("Копия базы")
        self.export_button.setObjectName("quiet")
        self.export_button.setToolTip("Экспортировать резервную копию базы")
        self.export_button.clicked.connect(self._export_backup)
        close = QPushButton("Закрыть")
        close.setObjectName("quiet")
        close.clicked.connect(self.accept)
        controls.addWidget(self.delete_button)
        controls.addWidget(self.export_button)
        controls.addStretch(1)
        controls.addWidget(close)
        layout.addLayout(controls)

    def _export_backup(self) -> None:
        if self.export_callback:
            self.export_callback()

    def reload(self) -> None:
        summaries = self.session_service.list_sessions()
        self._summaries = summaries
        self.table.setRowCount(len(summaries))
        status_labels = {
            SessionStatus.ACTIVE: "активна",
            SessionStatus.COMPLETED: "завершена",
            SessionStatus.RECOVERED: "восстановлена",
        }
        for row, summary in enumerate(summaries):
            session = summary.session
            values = [
                format_datetime(session.started_at),
                status_labels[session.status],
                str(summary.attempt_count),
                summary.best_stage.label if summary.best_stage else "—",
                session.post_note or session.pre_state or "—",
            ]
            for column, value in enumerate(values):
                item = QTableWidgetItem(value)
                if column == 4:
                    item.setToolTip(value)
                self.table.setItem(row, column, item)
        self.table.resizeColumnsToContents()
        self.table.horizontalHeader().setStretchLastSection(True)
        self._update_actions()

    def _selected_summary(self):
        row = self.table.currentRow()
        if 0 <= row < len(self._summaries):
            return self._summaries[row]
        return None

    def _update_actions(self) -> None:
        summary = self._selected_summary()
        self.delete_button.setEnabled(
            summary is not None and summary.session.status is not SessionStatus.ACTIVE
        )

    def _delete_selected(self) -> None:
        summary = self._selected_summary()
        if summary is None:
            return
        if summary.session.status is SessionStatus.ACTIVE:
            return
        box = QMessageBox(self)
        box.setWindowTitle("Удалить сессию?")
        box.setIcon(QMessageBox.Icon.Warning)
        box.setText(
            f"Сессия от {format_datetime(summary.session.started_at)} и все её попытки "
            f"({summary.attempt_count}) будут удалены."
        )
        box.setInformativeText("Это действие необратимо в приложении. Отмена выбрана по умолчанию.")
        delete = box.addButton("Удалить", QMessageBox.ButtonRole.DestructiveRole)
        cancel = box.addButton("Отмена", QMessageBox.ButtonRole.RejectRole)
        box.setDefaultButton(cancel)
        box.exec()
        if box.clickedButton() is not delete:
            return
        try:
            self.session_service.delete(summary.session.id)
        except Exception as exc:
            QMessageBox.critical(self, "Ошибка удаления", str(exc))
            return
        self.reload()
