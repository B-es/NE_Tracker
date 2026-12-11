from __future__ import annotations

from collections.abc import Iterable
from datetime import datetime

from .db import Database
from .models import (
    MAX_CAUSE_LENGTH,
    Attempt,
    Session,
    SessionStatus,
    SessionSummary,
    Stage,
    normalize_cause_sequence,
)
from .timeutil import now_local, to_iso


class RepositoryError(RuntimeError):
    pass


class NotFoundError(RepositoryError):
    pass


class ConflictError(RepositoryError):
    pass


class ValidationError(RepositoryError):
    pass


def _session_from_row(row) -> Session:
    return Session(
        id=int(row["id"]),
        started_at=datetime.fromisoformat(row["started_at"]),
        ended_at=datetime.fromisoformat(row["ended_at"]) if row["ended_at"] else None,
        pre_state=row["pre_state"],
        post_note=row["post_note"],
        status=SessionStatus(row["status"]),
    )


def _attempt_from_row(row) -> Attempt:
    return Attempt(
        id=int(row["id"]),
        session_id=int(row["session_id"]),
        ordinal=int(row["ordinal"]),
        started_at=datetime.fromisoformat(row["started_at"]),
        duration_s=int(row["duration_s"]),
        stage=Stage.from_db(row["stage"]),
        extra_lives=int(row["extra_lives"]),
        cause_sequence=row["cause_sequence"],
        saved_at=datetime.fromisoformat(row["saved_at"]),
    )


class Repository:
    def __init__(self, database: Database):
        self.database = database

    def get_active_session(self) -> Session | None:
        with self.database.reader() as connection:
            row = connection.execute(
                "SELECT * FROM sessions WHERE status = 'active' LIMIT 1"
            ).fetchone()
        return _session_from_row(row) if row else None

    def get_session(self, session_id: int) -> Session:
        with self.database.reader() as connection:
            row = connection.execute(
                "SELECT * FROM sessions WHERE id = ?", (session_id,)
            ).fetchone()
        if row is None:
            raise NotFoundError("Сессия не найдена")
        return _session_from_row(row)

    def create_session(
        self,
        started_at: datetime,
        pre_state: str = "",
        *,
        status: SessionStatus = SessionStatus.ACTIVE,
    ) -> Session:
        if status is not SessionStatus.ACTIVE:
            raise ValidationError("Новая сессия должна быть активной")
        with self.database.transaction(immediate=True) as connection:
            active = connection.execute(
                "SELECT id FROM sessions WHERE status = 'active' LIMIT 1"
            ).fetchone()
            if active:
                raise ConflictError("Уже есть активная сессия")
            cursor = connection.execute(
                """
                INSERT INTO sessions(started_at, ended_at, pre_state, post_note, status)
                VALUES (?, NULL, ?, '', 'active')
                """,
                (to_iso(started_at), pre_state.strip()),
            )
            session_id = int(cursor.lastrowid)
        return self.get_session(session_id)

    def finish_session(
        self,
        session_id: int,
        ended_at: datetime,
        post_note: str = "",
        *,
        recovered: bool = False,
    ) -> Session:
        session = self.get_session(session_id)
        if session.status is not SessionStatus.ACTIVE:
            raise ConflictError("Сессия уже завершена")
        if ended_at < session.started_at:
            raise ValidationError("Время завершения раньше времени начала")
        status = SessionStatus.RECOVERED if recovered else SessionStatus.COMPLETED
        with self.database.transaction(immediate=True) as connection:
            cursor = connection.execute(
                """
                UPDATE sessions
                SET ended_at = ?, post_note = ?, status = ?
                WHERE id = ? AND status = 'active'
                """,
                (to_iso(ended_at), post_note.strip(), status.value, session_id),
            )
            if cursor.rowcount != 1:
                raise ConflictError("Не удалось завершить сессию")
        return self.get_session(session_id)

    def delete_session(self, session_id: int) -> None:
        session = self.get_session(session_id)
        if session.status is SessionStatus.ACTIVE:
            raise ConflictError("Активную сессию нельзя удалить")
        with self.database.transaction(immediate=True) as connection:
            cursor = connection.execute("DELETE FROM sessions WHERE id = ?", (session_id,))
            if cursor.rowcount != 1:
                raise NotFoundError("Сессия не найдена")

    def list_sessions(self) -> list[SessionSummary]:
        with self.database.reader() as connection:
            rows = connection.execute(
                """
                SELECT s.*,
                       COUNT(a.id) AS attempt_count,
                       COALESCE(MAX(
                           CASE a.stage
                               WHEN 'P' THEN 1
                               WHEN 'T' THEN 2
                               WHEN 'S' THEN 3
                               WHEN 'ST' THEN 4
                               ELSE 0
                           END
                       ), 0) AS best_rank
                FROM sessions s
                LEFT JOIN attempts a ON a.session_id = s.id
                GROUP BY s.id
                ORDER BY s.started_at DESC, s.id DESC
                """
            ).fetchall()
        return [
            SessionSummary(
                session=_session_from_row(row),
                attempt_count=int(row["attempt_count"]),
                best_stage=Stage.from_rank(int(row["best_rank"])),
            )
            for row in rows
        ]

    def attempts_for_session(self, session_id: int) -> list[Attempt]:
        with self.database.reader() as connection:
            rows = connection.execute(
                "SELECT * FROM attempts WHERE session_id = ? ORDER BY ordinal",
                (session_id,),
            ).fetchall()
        return [_attempt_from_row(row) for row in rows]

    def attempt_count(self, session_id: int) -> int:
        with self.database.reader() as connection:
            row = connection.execute(
                "SELECT COUNT(*) AS count FROM attempts WHERE session_id = ?",
                (session_id,),
            ).fetchone()
        return int(row["count"])

    def save_attempt(
        self,
        session_id: int,
        *,
        started_at: datetime,
        duration_s: int,
        stage: Stage,
        extra_lives: int,
        cause_sequence: str | Iterable[str] = "",
        saved_at: datetime | None = None,
    ) -> Attempt:
        try:
            stage_value = Stage.from_db(str(stage)).value
        except ValueError as exc:
            raise ValidationError("Недопустимый этап") from exc
        if duration_s < 0:
            raise ValidationError("Длительность не может быть отрицательной")
        if extra_lives not in (0, 1, 2):
            raise ValidationError("Количество жизней должно быть 0, 1 или 2")
        if not isinstance(cause_sequence, str):
            cause_sequence = "".join(cause_sequence)
        try:
            normalized_causes = normalize_cause_sequence(cause_sequence)
        except ValueError as exc:
            raise ValidationError(str(exc)) from exc
        if len(normalized_causes) > MAX_CAUSE_LENGTH:
            raise ValidationError("Слишком длинная цепочка причин")

        saved_at = saved_at or now_local()
        with self.database.transaction(immediate=True) as connection:
            session = connection.execute(
                "SELECT status FROM sessions WHERE id = ?", (session_id,)
            ).fetchone()
            if session is None:
                raise NotFoundError("Сессия не найдена")
            if session["status"] != SessionStatus.ACTIVE.value:
                raise ConflictError("Нельзя сохранить попытку в завершённую сессию")
            next_ordinal = int(
                connection.execute(
                    "SELECT COALESCE(MAX(ordinal), 0) + 1 FROM attempts WHERE session_id = ?",
                    (session_id,),
                ).fetchone()[0]
            )
            cursor = connection.execute(
                """
                INSERT INTO attempts(
                    session_id, ordinal, started_at, duration_s,
                    stage, extra_lives, cause_sequence, saved_at
                )
                VALUES (?, ?, ?, ?, ?, ?, ?, ?)
                """,
                (
                    session_id,
                    next_ordinal,
                    to_iso(started_at),
                    int(duration_s),
                    stage_value,
                    int(extra_lives),
                    normalized_causes,
                    to_iso(saved_at),
                ),
            )
            attempt_id = int(cursor.lastrowid)
        with self.database.reader() as connection:
            row = connection.execute(
                "SELECT * FROM attempts WHERE id = ?", (attempt_id,)
            ).fetchone()
        if row is None:
            raise RepositoryError("Попытка не сохранилась")
        return _attempt_from_row(row)
