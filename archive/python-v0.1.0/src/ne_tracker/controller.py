from __future__ import annotations

from dataclasses import dataclass
from datetime import datetime
from enum import StrEnum

from .models import Attempt, Cause, Session, Stage
from .services import AttemptService
from .timer import AttemptTimer


class AttemptPhase(StrEnum):
    IDLE = "idle"
    RUNNING = "running"
    REGISTERING = "registering"


class RegistrationStep(StrEnum):
    STAGE = "stage"
    LIVES = "lives"
    CAUSES = "causes"


class EnterResult(StrEnum):
    IGNORED = "ignored"
    CONFIRMED = "confirmed"
    SAVED = "saved"


@dataclass(slots=True)
class AttemptDraft:
    session_id: int
    started_at: datetime
    duration_s: int
    stage: Stage | None = None
    extra_lives: int | None = None
    cause_sequence: str = ""
    chain_confirmed: bool = False
    step: RegistrationStep = RegistrationStep.STAGE


class AttemptController:
    def __init__(
        self,
        session: Session,
        attempt_service: AttemptService,
        timer: AttemptTimer | None = None,
    ):
        self.session = session
        self.attempt_service = attempt_service
        self.timer = timer or AttemptTimer()
        self.phase = AttemptPhase.IDLE
        self.draft: AttemptDraft | None = None
        self.last_saved: Attempt | None = None
        self._saving = False

    @property
    def step(self) -> RegistrationStep | None:
        return self.draft.step if self.draft else None

    @property
    def can_save(self) -> bool:
        return bool(
            self.draft
            and self.draft.stage is not None
            and self.draft.extra_lives is not None
            and self.draft.chain_confirmed
            and not self._saving
        )

    @property
    def timer_text(self) -> str:
        return self.timer.display()

    def toggle_timer(self) -> AttemptPhase:
        if self.phase is AttemptPhase.IDLE:
            started_at = self.timer.start()
            self.draft = AttemptDraft(
                session_id=self.session.id,
                started_at=started_at,
                duration_s=0,
            )
            self.phase = AttemptPhase.RUNNING
        elif self.phase is AttemptPhase.RUNNING:
            duration_s = self.timer.stop()
            assert self.draft is not None
            self.draft.duration_s = duration_s
            self.draft.step = RegistrationStep.STAGE
            self.phase = AttemptPhase.REGISTERING
        return self.phase

    def select_stage(self, stage: Stage) -> bool:
        if self.phase is not AttemptPhase.REGISTERING or self.draft is None:
            return False
        self.draft.stage = stage
        self.draft.step = RegistrationStep.LIVES
        return True

    def select_extra_lives(self, count: int) -> bool:
        if self.phase is not AttemptPhase.REGISTERING or self.draft is None:
            return False
        if self.draft.stage is None or count not in (0, 1, 2):
            return False
        self.draft.extra_lives = count
        self.draft.step = RegistrationStep.CAUSES
        return True

    def edit_step(self, step: RegistrationStep) -> bool:
        if self.phase is not AttemptPhase.REGISTERING or self.draft is None:
            return False
        if step is RegistrationStep.LIVES and self.draft.stage is None:
            return False
        if step is RegistrationStep.CAUSES and self.draft.extra_lives is None:
            return False
        self.draft.step = step
        return True

    def add_cause(self, cause: Cause) -> bool:
        if self.phase is not AttemptPhase.REGISTERING or self.draft is None:
            return False
        if self.draft.step is not RegistrationStep.CAUSES or self.draft.chain_confirmed:
            return False
        if len(self.draft.cause_sequence) >= 3:
            return False
        self.draft.cause_sequence += cause.value
        return True

    def backspace(self) -> bool:
        if self.phase is not AttemptPhase.REGISTERING or self.draft is None:
            return False
        if self.draft.step is not RegistrationStep.CAUSES or self.draft.chain_confirmed:
            return False
        if not self.draft.cause_sequence:
            return False
        self.draft.cause_sequence = self.draft.cause_sequence[:-1]
        return True

    def confirm_chain(self) -> bool:
        if self.phase is not AttemptPhase.REGISTERING or self.draft is None:
            return False
        if self.draft.step is not RegistrationStep.CAUSES or self.draft.chain_confirmed:
            return False
        self.draft.chain_confirmed = True
        return True

    def enter(self) -> EnterResult:
        if self.phase is not AttemptPhase.REGISTERING or self.draft is None:
            return EnterResult.IGNORED
        if not self.draft.chain_confirmed:
            return EnterResult.CONFIRMED if self.confirm_chain() else EnterResult.IGNORED
        attempt = self.save()
        return EnterResult.SAVED if attempt else EnterResult.IGNORED

    def save(self) -> Attempt | None:
        if not self.can_save or self.draft is None:
            return None
        assert self.draft.stage is not None
        assert self.draft.extra_lives is not None
        self._saving = True
        try:
            attempt = self.attempt_service.save(
                self.draft.session_id,
                started_at=self.draft.started_at,
                duration_s=self.draft.duration_s,
                stage=self.draft.stage,
                extra_lives=self.draft.extra_lives,
                cause_sequence=self.draft.cause_sequence,
            )
        finally:
            self._saving = False
        self.last_saved = attempt
        self.phase = AttemptPhase.IDLE
        self.draft = None
        self.timer.reset()
        return attempt

    def cancel_registration(self) -> None:
        if self.phase is AttemptPhase.REGISTERING:
            self.phase = AttemptPhase.IDLE
            self.draft = None
            self.timer.reset()
