from __future__ import annotations

from dataclasses import dataclass
from datetime import datetime
from enum import StrEnum


class SessionStatus(StrEnum):
    ACTIVE = "active"
    COMPLETED = "completed"
    RECOVERED = "recovered"


class Stage(StrEnum):
    P = "P"
    T = "T"
    S = "S"
    ST = "ST"

    @property
    def label(self) -> str:
        return "Р" if self is Stage.P else self.value

    @property
    def rank(self) -> int:
        return {Stage.P: 1, Stage.T: 2, Stage.S: 3, Stage.ST: 4}[self]

    @classmethod
    def from_db(cls, value: str) -> Stage:
        normalized = value.strip().upper().replace("Р", "P")
        return cls(normalized)

    @classmethod
    def from_rank(cls, rank: int) -> Stage | None:
        return {0: None, 1: Stage.P, 2: Stage.T, 3: Stage.S, 4: Stage.ST}.get(rank)


class Cause(StrEnum):
    M = "M"
    O = "O"
    N = "N"

    @property
    def label(self) -> str:
        return {"M": "М", "O": "О", "N": "Н"}[self.value]

    @classmethod
    def from_key(cls, value: str) -> Cause:
        normalized = value.strip().upper().replace("М", "M").replace("О", "O").replace("Н", "N")
        return cls(normalized)


STAGE_ORDER = (Stage.P, Stage.T, Stage.S, Stage.ST)
MAX_CAUSE_LENGTH = 3


def normalize_cause_sequence(value: str) -> str:
    normalized = []
    for char in value:
        if char.strip():
            normalized.append(Cause.from_key(char).value)
    result = "".join(normalized)
    if len(result) > MAX_CAUSE_LENGTH:
        raise ValueError(f"Цепочка причин не может быть длиннее {MAX_CAUSE_LENGTH} символов")
    return result


@dataclass(frozen=True, slots=True)
class Session:
    id: int
    started_at: datetime
    ended_at: datetime | None
    pre_state: str
    post_note: str
    status: SessionStatus


@dataclass(frozen=True, slots=True)
class Attempt:
    id: int
    session_id: int
    ordinal: int
    started_at: datetime
    duration_s: int
    stage: Stage
    extra_lives: int
    cause_sequence: str
    saved_at: datetime


@dataclass(frozen=True, slots=True)
class SessionSummary:
    session: Session
    attempt_count: int
    best_stage: Stage | None


@dataclass(frozen=True, slots=True)
class AttemptDraftData:
    session_id: int
    started_at: datetime
    duration_s: int
    stage: Stage | None
    extra_lives: int | None
    cause_sequence: str
    chain_confirmed: bool
