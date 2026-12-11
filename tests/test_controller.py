from __future__ import annotations

from datetime import datetime

from ne_tracker.controller import (
    AttemptController,
    AttemptPhase,
    EnterResult,
    RegistrationStep,
)
from ne_tracker.models import Cause, Stage
from ne_tracker.repository import Repository
from ne_tracker.services import AttemptService
from ne_tracker.timer import AttemptTimer


class FakeClock:
    def __init__(self):
        self.monotonic = 0.0
        self.wall = datetime(2026, 1, 1, 10, 0, 0).astimezone()

    def advance(self, seconds: float):
        self.monotonic += seconds
        self.wall = self.wall.fromtimestamp(self.wall.timestamp() + seconds, tz=self.wall.tzinfo)


def make_controller(repository: Repository):
    session = repository.create_session(FakeClock().wall)
    clock = FakeClock()
    timer = AttemptTimer(wall_clock=lambda: clock.wall, monotonic_clock=lambda: clock.monotonic)
    controller = AttemptController(session, AttemptService(repository), timer)
    return controller, clock


def test_full_registration_flow(repository: Repository):
    controller, clock = make_controller(repository)
    assert controller.toggle_timer() is AttemptPhase.RUNNING
    clock.advance(125)
    assert controller.toggle_timer() is AttemptPhase.REGISTERING
    assert controller.draft is not None
    assert controller.draft.duration_s == 125
    assert controller.step is RegistrationStep.STAGE

    assert controller.select_stage(Stage.T)
    assert controller.step is RegistrationStep.LIVES
    assert controller.select_extra_lives(1)
    assert controller.step is RegistrationStep.CAUSES
    assert controller.add_cause(Cause.M)
    assert controller.add_cause(Cause.O)
    assert controller.enter() is EnterResult.CONFIRMED
    assert controller.can_save
    assert controller.enter() is EnterResult.SAVED
    assert controller.phase is AttemptPhase.IDLE
    attempts = repository.attempts_for_session(controller.session.id)
    assert len(attempts) == 1
    assert attempts[0].stage is Stage.T
    assert attempts[0].extra_lives == 1
    assert attempts[0].cause_sequence == "MO"
    assert attempts[0].duration_s == 125


def test_chain_limit_and_backspace(repository: Repository):
    controller, _clock = make_controller(repository)
    controller.toggle_timer()
    controller.toggle_timer()
    controller.select_stage(Stage.P)
    controller.select_extra_lives(0)
    assert controller.add_cause(Cause.M)
    assert controller.add_cause(Cause.O)
    assert controller.add_cause(Cause.N)
    assert not controller.add_cause(Cause.M)
    assert controller.backspace()
    assert controller.draft.cause_sequence == "MO"
    assert controller.enter() is EnterResult.CONFIRMED
    assert controller.save() is not None
    assert controller.save() is None


def test_stage_and_lives_do_not_need_enter(repository: Repository):
    controller, _clock = make_controller(repository)
    controller.toggle_timer()
    controller.toggle_timer()
    assert controller.select_stage(Stage.ST)
    assert controller.step is RegistrationStep.LIVES
    assert controller.select_extra_lives(2)
    assert controller.step is RegistrationStep.CAUSES


def test_cancel_registration_clears_draft(repository: Repository):
    controller, _clock = make_controller(repository)
    controller.toggle_timer()
    controller.toggle_timer()
    controller.cancel_registration()
    assert controller.phase is AttemptPhase.IDLE
    assert controller.draft is None
