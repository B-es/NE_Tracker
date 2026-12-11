namespace NeTracker;

public enum SessionStatus
{
    Active,
    Completed,
    Recovered,
}

public enum Stage
{
    P,
    T,
    S,
    ST,
}

public enum Cause
{
    M,
    O,
    N,
}

public enum AttemptPhase
{
    Idle,
    Running,
    Registering,
}

public enum RegistrationStep
{
    Stage,
    Lives,
    Causes,
}

public enum EnterResult
{
    Ignored,
    Confirmed,
    Saved,
}
