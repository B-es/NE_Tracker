from __future__ import annotations

from pathlib import Path

import pytest

from ne_tracker.db import Database
from ne_tracker.repository import Repository
from ne_tracker.services import AttemptService, BackupService, SessionService


@pytest.fixture
def db(tmp_path: Path) -> Database:
    database = Database(tmp_path / "ne_tracker.db")
    database.initialize()
    return database


@pytest.fixture
def repository(db: Database) -> Repository:
    return Repository(db)


@pytest.fixture
def services(repository: Repository, db: Database):
    return (
        SessionService(repository),
        AttemptService(repository),
        BackupService(db),
    )
