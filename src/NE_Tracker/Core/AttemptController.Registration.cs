namespace NeTracker;

public partial class AttemptController
{
    public bool CanSave => Draft is { Stage: not null, ExtraLives: not null, ChainConfirmed: true } && !_saving;

    public bool SelectStage(Stage stage)
    {
        if (Phase != AttemptPhase.Registering || Draft is null) return false;
        Draft.Stage = stage;
        Draft.ChainConfirmed = false;
        Draft.Step = RegistrationStep.Lives;
        return true;
    }

    public bool SelectLives(int count)
    {
        if (Phase != AttemptPhase.Registering || Draft is null || Draft.Stage is null || count is < 0 or > 2)
            return false;
        Draft.ExtraLives = count;
        Draft.ChainConfirmed = false;
        Draft.Step = RegistrationStep.Causes;
        return true;
    }

    public bool AddCause(Cause cause)
    {
        if (Phase != AttemptPhase.Registering || Draft is null || Draft.Step != RegistrationStep.Causes)
            return false;
        if (Draft.CauseSequence.Length >= CauseSequence.MaxLength) return false;
        Draft.ChainConfirmed = false;
        Draft.CauseSequence += cause.ToString();
        return true;
    }

    public bool Backspace()
    {
        if (Phase != AttemptPhase.Registering || Draft is null || Draft.Step != RegistrationStep.Causes)
            return false;
        if (Draft.CauseSequence.Length == 0) return false;
        Draft.ChainConfirmed = false;
        Draft.CauseSequence = Draft.CauseSequence.Substring(0, Draft.CauseSequence.Length - 1);
        return true;
    }

    public bool ConfirmChain()
    {
        if (Phase != AttemptPhase.Registering || Draft is null || Draft.Step != RegistrationStep.Causes || Draft.ChainConfirmed)
            return false;
        Draft.ChainConfirmed = true;
        return true;
    }

    public EnterResult Enter()
    {
        if (Phase != AttemptPhase.Registering || Draft is null) return EnterResult.Ignored;
        if (!Draft.ChainConfirmed) return ConfirmChain() ? EnterResult.Confirmed : EnterResult.Ignored;
        return Save() is not null ? EnterResult.Saved : EnterResult.Ignored;
    }
}
