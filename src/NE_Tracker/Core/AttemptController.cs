using NeTracker.Services;

namespace NeTracker;

public partial class AttemptController
{
    private readonly AttemptService _attemptService;
    private bool _saving;

    public AttemptController(Session session, AttemptService service, AttemptTimer? timer = null)
    {
        Session = session;
        _attemptService = service;
        Timer = timer ?? new AttemptTimer();
    }

    public Session Session { get; }
    public AttemptTimer Timer { get; }
    public AttemptPhase Phase { get; private set; } = AttemptPhase.Idle;
    public AttemptDraft? Draft { get; private set; }
    public Attempt? LastSaved { get; private set; }
    public RegistrationStep? Step => Draft?.Step;
    public string TimerText => Timer.Display();

    public AttemptPhase ToggleTimer()
    {
        if (Phase == AttemptPhase.Idle)
        {
            var startedAt = Timer.Start();
            Draft = new AttemptDraft { SessionId = Session.Id, StartedAt = startedAt };
            Phase = AttemptPhase.Running;
        }
        else if (Phase == AttemptPhase.Running)
        {
            var duration = Timer.Stop();
            if (Draft is not null)
            {
                Draft.DurationS = duration;
                Draft.Step = RegistrationStep.Stage;
            }
            Phase = AttemptPhase.Registering;
        }
        return Phase;
    }
}
