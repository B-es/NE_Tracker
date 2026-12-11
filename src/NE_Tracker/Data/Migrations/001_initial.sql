CREATE TABLE sessions (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    started_at TEXT NOT NULL,
    ended_at TEXT,
    pre_state TEXT NOT NULL DEFAULT '',
    post_note TEXT NOT NULL DEFAULT '',
    status TEXT NOT NULL CHECK (status IN ('active', 'completed', 'recovered')),
    CHECK (
        (status = 'active' AND ended_at IS NULL)
        OR (status IN ('completed', 'recovered') AND ended_at IS NOT NULL)
    ),
    CHECK (ended_at IS NULL OR ended_at >= started_at)
);

CREATE UNIQUE INDEX ux_sessions_one_active
    ON sessions(status)
    WHERE status = 'active';

CREATE INDEX ix_sessions_started_at
    ON sessions(started_at);

CREATE TABLE attempts (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    session_id INTEGER NOT NULL REFERENCES sessions(id) ON DELETE CASCADE,
    ordinal INTEGER NOT NULL CHECK (ordinal > 0),
    started_at TEXT NOT NULL,
    duration_s INTEGER NOT NULL CHECK (duration_s >= 0),
    stage TEXT NOT NULL CHECK (stage IN ('P', 'T', 'S', 'ST')),
    extra_lives INTEGER NOT NULL CHECK (extra_lives BETWEEN 0 AND 2),
    cause_sequence TEXT NOT NULL DEFAULT ''
        CHECK (length(cause_sequence) <= 3)
        CHECK (cause_sequence NOT GLOB '*[^MON]*'),
    saved_at TEXT NOT NULL,
    UNIQUE (session_id, ordinal)
);

CREATE INDEX ix_attempts_session_ordinal
    ON attempts(session_id, ordinal);

PRAGMA user_version = 1;
