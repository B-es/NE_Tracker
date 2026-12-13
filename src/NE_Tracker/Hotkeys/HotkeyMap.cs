using System.Collections.Generic;

namespace NeTracker.Hotkeys;

public static class HotkeyMap
{
    public static Dictionary<int, HotkeyAction> BindingsFor(
        AttemptPhase phase,
        RegistrationStep? step,
        bool enabled,
        HotkeySettings? settings = null)
    {
        var result = new Dictionary<int, HotkeyAction>();

        if (!enabled)
            return result;

        settings ??= HotkeySettings.Defaults();

        Add(result, settings[HotkeyAction.DisableListener], HotkeyAction.DisableListener);

        if (phase is AttemptPhase.Idle or AttemptPhase.Running)
        {
            Add(result, settings[HotkeyAction.Timer], HotkeyAction.Timer);

            // Enter starts the stopwatch, but never stops it and never confirms results.
            if (phase == AttemptPhase.Idle)
                Add(result, settings[HotkeyAction.TimerStart], HotkeyAction.TimerStart);

            return result;
        }

        if (phase != AttemptPhase.Registering)
            return result;

        if (step == RegistrationStep.Stage)
        {
            Add(result, settings[HotkeyAction.StageP], HotkeyAction.StageP);
            Add(result, settings[HotkeyAction.StageT], HotkeyAction.StageT);
            Add(result, settings[HotkeyAction.StageS], HotkeyAction.StageS);
            Add(result, settings[HotkeyAction.StageSt], HotkeyAction.StageSt);
        }
        else if (step == RegistrationStep.Lives)
        {
            Add(result, settings[HotkeyAction.Lives0], HotkeyAction.Lives0);
            Add(result, settings[HotkeyAction.Lives1], HotkeyAction.Lives1);
            Add(result, settings[HotkeyAction.Lives2], HotkeyAction.Lives2);
        }
        else if (step == RegistrationStep.Causes)
        {
            Add(result, settings[HotkeyAction.CauseM], HotkeyAction.CauseM);
            Add(result, settings[HotkeyAction.CauseO], HotkeyAction.CauseO);
            Add(result, settings[HotkeyAction.CauseN], HotkeyAction.CauseN);
            Add(result, settings[HotkeyAction.Confirm], HotkeyAction.Confirm);
            Add(result, settings[HotkeyAction.Backspace], HotkeyAction.Backspace);
        }

        return result;
    }

    private static void Add(
        Dictionary<int, HotkeyAction> map,
        int virtualKey,
        HotkeyAction action)
    {
        map[virtualKey] = action;
    }
}
