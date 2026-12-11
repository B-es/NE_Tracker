using System;

namespace NeTracker.Data;

public partial class Repository
{
    public Attempt SaveAttempt(long sessionId, DateTimeOffset startedAt, int durationS,
        Stage stage, int extraLives, string causeSequence, DateTimeOffset? savedAt = null)
    {
        if (durationS < 0) throw new ValidationException("Длительность не может быть отрицательной");
        if (extraLives is < 0 or > 2) throw new ValidationException("Количество жизней должно быть 0, 1 или 2");
        string causes;
        try { causes = CauseSequence.Normalize(causeSequence); }
        catch (ArgumentException ex) { throw new ValidationException(ex.Message); }
        return InsertAttempt(sessionId, startedAt, durationS, stage, extraLives, causes, savedAt ?? TimeUtil.NowLocal());
    }
}
