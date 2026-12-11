from __future__ import annotations

import logging
import socket
import sys
import webbrowser
from enum import StrEnum
from pathlib import Path

from PySide6.QtCore import (
    QCoreApplication,
    QObject,
    QProcess,
    QProcessEnvironment,
    QTimer,
    QUrl,
    Signal,
)
from PySide6.QtNetwork import QNetworkAccessManager, QNetworkReply, QNetworkRequest

from ..config import data_dir, database_path, is_compiled, logs_dir

logger = logging.getLogger(__name__)


class AnalyticsState(StrEnum):
    STOPPED = "stopped"
    STARTING = "starting"
    RUNNING = "running"
    ERROR = "error"


def find_free_port() -> int:
    with socket.socket(socket.AF_INET, socket.SOCK_STREAM) as sock:
        sock.bind(("127.0.0.1", 0))
        return int(sock.getsockname()[1])


def resolve_program(application_file: str | None = None) -> str:
    """Find the real executable, not Nuitka's synthetic python.exe path."""
    candidates = [application_file]
    if sys.argv:
        candidates.append(sys.argv[0])
    candidates.append(sys.executable)
    for candidate in candidates:
        if not candidate:
            continue
        path = Path(candidate)
        if path.is_file():
            return str(path.resolve())
    return sys.executable


def build_command(
    port: int,
    *,
    compiled: bool | None = None,
    executable: str | Path | None = None,
) -> tuple[str, list[str]]:
    if compiled is None:
        compiled = is_compiled()
    program = str(executable) if executable is not None else sys.executable
    if compiled:
        return program, ["--analytics-server", "--port", str(port)]
    return program, ["-m", "ne_tracker", "--analytics-server", "--port", str(port)]


class AnalyticsLauncher(QObject):
    state_changed = Signal(object)
    error = Signal(str)
    url_ready = Signal(str)

    def __init__(self, db_path: Path | str | None = None, parent: QObject | None = None):
        super().__init__(parent)
        self._db_path = Path(db_path or database_path()).resolve()
        self._state = AnalyticsState.STOPPED
        self._port: int | None = None
        self._url: str | None = None
        self._stopping = False
        self._pending_reply: QNetworkReply | None = None

        self._process = QProcess(self)
        self._process.setProcessChannelMode(QProcess.ProcessChannelMode.SeparateChannels)
        self._process.finished.connect(self._on_process_finished)
        self._process.errorOccurred.connect(self._on_process_error)

        self._network = QNetworkAccessManager(self)
        self._health_timer = QTimer(self)
        self._health_timer.setInterval(300)
        self._health_timer.timeout.connect(self._poll_health)
        self._timeout_timer = QTimer(self)
        self._timeout_timer.setSingleShot(True)
        self._timeout_timer.setInterval(20_000)
        self._timeout_timer.timeout.connect(self._on_startup_timeout)

    @property
    def state(self) -> AnalyticsState:
        return self._state

    @property
    def url(self) -> str | None:
        return self._url

    def start_or_open(self) -> bool:
        if self._state is AnalyticsState.RUNNING and self._url:
            self._open_browser()
            return True
        if self._state is AnalyticsState.STARTING:
            return True

        if self._process.state() != QProcess.ProcessState.NotRunning:
            self._process.kill()
            self._process.waitForFinished(1000)

        try:
            self._port = find_free_port()
            self._url = f"http://127.0.0.1:{self._port}"
            self._prepare_process()
            self._set_state(AnalyticsState.STARTING)
            self._health_timer.start()
            self._timeout_timer.start()
            self._process.start()
            logger.info("Starting analytics: %s %s", self._process.program(), self._process.arguments())
            return True
        except Exception as exc:
            self._fail(f"Не удалось запустить аналитику: {exc}")
            return False

    def _prepare_process(self) -> None:
        assert self._port is not None
        application_file = QCoreApplication.applicationFilePath()
        program = resolve_program(application_file)
        if not program or not Path(program).is_file():
            raise FileNotFoundError(
                "Не найден исполняемый файл для запуска аналитики: "
                f"{program or '<пусто>'}"
            )
        program, arguments = build_command(self._port, executable=program)
        logger.info(
            "Analytics runtime resolved: application_file=%s sys.executable=%s -> %s",
            application_file,
            sys.executable,
            program,
        )
        log_folder = logs_dir()
        log_folder.mkdir(parents=True, exist_ok=True)
        self._process.setProgram(program)
        self._process.setArguments(arguments)
        self._process.setWorkingDirectory(str(data_dir()))
        environment = QProcessEnvironment.systemEnvironment()
        environment.insert("NE_TRACKER_DB", str(self._db_path))
        environment.insert("NE_TRACKER_DATA_DIR", str(data_dir()))
        environment.insert("PYTHONUNBUFFERED", "1")
        self._process.setProcessEnvironment(environment)
        self._process.setStandardOutputFile(str(log_folder / "analytics.out.log"))
        self._process.setStandardErrorFile(str(log_folder / "analytics.err.log"))

    def _set_state(self, state: AnalyticsState) -> None:
        self._state = state
        self.state_changed.emit(state)

    def _poll_health(self) -> None:
        if self._state is not AnalyticsState.STARTING or not self._url:
            return
        if self._pending_reply is not None:
            return
        request = QNetworkRequest(QUrl(f"{self._url}/_stcore/health"))
        request.setTransferTimeout(1000)
        reply = self._network.get(request)
        self._pending_reply = reply
        reply.finished.connect(lambda current=reply: self._on_health_finished(current))

    def _on_health_finished(self, reply: QNetworkReply) -> None:
        if reply is self._pending_reply:
            self._pending_reply = None
        status = reply.attribute(QNetworkRequest.Attribute.HttpStatusCodeAttribute)
        if (
            reply.error() == QNetworkReply.NetworkError.NoError
            and int(status or 0) == 200
            and self._state is AnalyticsState.STARTING
        ):
            self._health_timer.stop()
            self._timeout_timer.stop()
            self._set_state(AnalyticsState.RUNNING)
            logger.info("Analytics ready at %s", self._url)
            assert self._url is not None
            self.url_ready.emit(self._url)
            self._open_browser()
        reply.deleteLater()

    def _open_browser(self) -> None:
        if not self._url:
            return
        try:
            opened = webbrowser.open(self._url)
            if not opened:
                logger.warning("Browser did not report success for %s", self._url)
        except Exception as exc:
            logger.warning("Could not open browser: %s", exc)

    def _on_startup_timeout(self) -> None:
        if self._state is AnalyticsState.STARTING:
            self._fail("Streamlit не ответил за 20 секунд. Проверьте лог аналитики.")

    def _on_process_finished(self, exit_code: int, exit_status: QProcess.ExitStatus) -> None:
        if self._stopping:
            return
        if self._state in (AnalyticsState.STARTING, AnalyticsState.RUNNING):
            self._fail(f"Streamlit завершился (код {exit_code}). Проверьте лог аналитики.")

    def _on_process_error(self, error: QProcess.ProcessError) -> None:
        if self._stopping:
            return
        if self._state in (AnalyticsState.STARTING, AnalyticsState.RUNNING):
            self._fail(f"Ошибка процесса аналитики: {self._process.errorString()}")

    def _fail(self, message: str) -> None:
        self._health_timer.stop()
        self._timeout_timer.stop()
        self._stop_process()
        self._set_state(AnalyticsState.ERROR)
        self.error.emit(message)
        logger.error(message)

    def _stop_process(self) -> None:
        self._stopping = True
        if self._process.state() != QProcess.ProcessState.NotRunning:
            self._process.terminate()
            if not self._process.waitForFinished(2500):
                self._process.kill()
                self._process.waitForFinished(1000)
        self._stopping = False

    def stop(self) -> None:
        self._health_timer.stop()
        self._timeout_timer.stop()
        if self._pending_reply is not None:
            self._pending_reply.abort()
            self._pending_reply = None
        self._stop_process()
        self._set_state(AnalyticsState.STOPPED)

    def shutdown(self) -> None:
        self.stop()

    def window_title(self) -> str:
        if self._state is AnalyticsState.RUNNING:
            return "Открыть аналитику"
        if self._state is AnalyticsState.STARTING:
            return "Запускаю аналитику…"
        return "Аналитика"
