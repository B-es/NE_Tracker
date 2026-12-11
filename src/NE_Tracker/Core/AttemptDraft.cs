using System;

namespace NeTracker;

public sealed class AttemptDraft
{
    public long SessionId { get; init; }
    public DateTimeOffset StartedAt { get; init; }
    public int DurationS { get; set; }
    public Stage? Stage { get; set; }
    public int? ExtraLives { get; set; }
    public string CauseSequence { get; set; } = string.Empty;
    public bool ChainConfirmed { get; set; }
    public RegistrationStep Step { get; set; } = RegistrationStep.Stage;
}
