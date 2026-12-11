namespace NeTracker;

public partial class AttemptController
{
    public Attempt? Save()
    {
        if (!CanSave || Draft?.Stage is null || Draft.ExtraLives is null) return null;
        _saving = true;
        try
        {
            LastSaved = _attemptService.Save(
                Draft.SessionId,
                Draft.StartedAt,
                Draft.DurationS,
                Draft.Stage.Value,
                Draft.ExtraLives.Value,
                Draft.CauseSequence);
        }
        finally
        {
            _saving = false;
        }
        Phase = AttemptPhase.Idle;
        Draft = null;
        Timer.Reset();
        return LastSaved;
    }

    public void CancelRegistration()
    {
        if (Phase != AttemptPhase.Registering) return;
        Phase = AttemptPhase.Idle;
        Draft = null;
        Timer.Reset();
    }
}
