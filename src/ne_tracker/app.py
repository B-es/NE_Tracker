from __future__ import annotations

import logging
import sys

from PySide6.QtCore import QTimer
from PySide6.QtWidgets import QApplication, QMessageBox

from .config import database_path
from .db import Database
from .logging_config import configure_logging
from .repository import Repository
from .services import AttemptService, BackupService, SessionService
from .theme import apply_theme
from .ui.main_window import MainWindow

logger = logging.getLogger(__name__)


def _install_exception_hook() -> None:
    def handle(exc_type, exc_value, traceback):
        logger.exception("Unhandled exception", exc_info=(exc_type, exc_value, traceback))
        QMessageBox.critical(
            None,
            "Ошибка NE_Tracker",
            f"Произошла непредвиденная ошибка:\n{exc_value}\n\nПодробности записаны в лог.",
        )

    sys.excepthook = handle


def run() -> int:
    configure_logging()
    app = QApplication(sys.argv)
    app.setApplicationName("NE_Tracker")
    app.setOrganizationName("NE_Tracker")
    apply_theme(app)
    _install_exception_hook()

    try:
        database = Database(database_path())
        database.initialize()
    except Exception as exc:
        logger.exception("Database initialization failed")
        QMessageBox.critical(
            None,
            "Не удалось открыть базу",
            f"{exc}\n\nПуть: {database_path()}",
        )
        return 2

    repository = Repository(database)
    window = MainWindow(
        repository=repository,
        session_service=SessionService(repository),
        attempt_service=AttemptService(repository),
        backup_service=BackupService(database),
        db_path=database.path,
    )
    window.show()
    QTimer.singleShot(0, window.startup)
    return app.exec()
