using System;
using NeTracker.Data;

namespace NeTracker.Services;

public sealed class AttemptService
{
    private readonly Repository _repository;
    public AttemptService(Repository repository) => _repository = repository;

    public Attempt Save(long sessionId, DateTimeOffset startedAt, int durationS,
        Stage stage, int extraLives, string causeSequence) =>
        _repository.SaveAttempt(sessionId, startedAt, durationS, stage, extraLives, causeSequence);
}
