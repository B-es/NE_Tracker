using System;

namespace NeTracker;

public sealed record Session(
    long Id,
    DateTimeOffset StartedAt,
    DateTimeOffset? EndedAt,
    string PreState,
    string PostNote,
    SessionStatus Status);

public sealed record Attempt(
    long Id,
    long SessionId,
    int Ordinal,
    DateTimeOffset StartedAt,
    int DurationS,
    Stage Stage,
    int ExtraLives,
    string CauseSequence,
    DateTimeOffset SavedAt);

public sealed record SessionSummary(
    Session Session,
    int AttemptCount,
    Stage? BestStage);
