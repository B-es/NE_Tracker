from __future__ import annotations

import sqlite3
from datetime import datetime
from pathlib import Path

from .config import backups_dir
from .db import Database
from .models import Attempt, Session, Stage
from .repository import Repository
from .timeutil import now_local


class SessionService:
    def __init__(self, repository: Repository):
        self.repository = repository

    def active_session(self) -> Session | None:
        return self.repository.get_active_session()

    def start(self, started_at: datetime | None, pre_state: str) -> Session:
        return self.repository.create_session(started_at or now_local(), pre_state)

    def finish(self, session: Session, post_note: str) -> Session:
        return self.repository.finish_session(session.id, now_local(), post_note)

    def finish_recovered(self, session: Session, post_note: str = "") -> Session:
        return self.repository.finish_session(
            session.id,
            now_local(),
            post_note,
            recovered=True,
        )

    def delete(self, session_id: int) -> None:
        self.repository.delete_session(session_id)

    def list_sessions(self):
        return self.repository.list_sessions()


class AttemptService:
    def __init__(self, repository: Repository):
        self.repository = repository

    def save(
        self,
        session_id: int,
        *,
        started_at: datetime,
        duration_s: int,
        stage: Stage,
        extra_lives: int,
        cause_sequence: str,
    ) -> Attempt:
        return self.repository.save_attempt(
            session_id,
            started_at=started_at,
            duration_s=duration_s,
            stage=stage,
            extra_lives=extra_lives,
            cause_sequence=cause_sequence,
        )


class BackupService:
    def __init__(self, database: Database):
        self.database = database

    def create_backup(self, destination: Path | None = None) -> Path:
        if destination is None:
            folder = backups_dir()
            folder.mkdir(parents=True, exist_ok=True)
            stamp = now_local().strftime("%Y%m%d_%H%M%S")
            destination = folder / f"ne_tracker_{stamp}.db"
        else:
            destination = Path(destination)
            if destination.is_dir():
                stamp = now_local().strftime("%Y%m%d_%H%M%S")
                destination = destination / f"ne_tracker_{stamp}.db"
            destination.parent.mkdir(parents=True, exist_ok=True)
        if destination.resolve() == self.database.path.resolve():
            raise ValueError("Нельзя перезаписать активную базу резервной копией")

        source = self.database.connect()
        temp_path = destination.with_name(destination.name + ".tmp")
        if temp_path.exists():
            temp_path.unlink()
        target = sqlite3.connect(str(temp_path))
        try:
            source.backup(target)
            target.execute("PRAGMA wal_checkpoint(TRUNCATE)")
            result = target.execute("PRAGMA integrity_check").fetchone()
            if not result or result[0] != "ok":
                raise RuntimeError("Резервная копия не прошла проверку целостности")
        except Exception:
            target.close()
            source.close()
            temp_path.unlink(missing_ok=True)
            raise
        target.close()
        source.close()
        temp_path.replace(destination)
        return destination

    @staticmethod
    def verify_backup(path: Path | str) -> bool:
        connection = sqlite3.connect(str(path))
        try:
            result = connection.execute("PRAGMA integrity_check").fetchone()
            return bool(result and result[0] == "ok")
        finally:
            connection.close()
