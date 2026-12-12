using System.Collections.Generic;

namespace NeTracker.Hotkeys;

public static class HotkeyMap
{
    public const int VkBack = 0x08;
    public const int VkReturn = 0x0D;
    public const int VkNumpad0 = 0x60;
    public const int VkDecimal = 0x6E;

    public static Dictionary<int, HotkeyAction> BindingsFor(AttemptPhase phase, RegistrationStep? step, bool enabled)
    {
        var result = new Dictionary<int, HotkeyAction>();
        if (!enabled) return result;
        result[VkDecimal] = HotkeyAction.DisableListener;
        if (phase is AttemptPhase.Idle or AttemptPhase.Running)
        {
            result[VkNumpad0] = HotkeyAction.Timer;
            result[VkReturn] = HotkeyAction.Timer;
            return result;
        }
        if (phase != AttemptPhase.Registering) return result;
        if (step == RegistrationStep.Stage)
        {
            result[0x61] = HotkeyAction.StageP;
            result[0x62] = HotkeyAction.StageT;
            result[0x63] = HotkeyAction.StageS;
            result[0x64] = HotkeyAction.StageSt;
        }
        else if (step == RegistrationStep.Lives)
        {
            result[0x61] = HotkeyAction.Lives0;
            result[0x62] = HotkeyAction.Lives1;
            result[0x63] = HotkeyAction.Lives2;
        }
        else if (step == RegistrationStep.Causes)
        {
            result[0x61] = HotkeyAction.CauseM;
            result[0x62] = HotkeyAction.CauseO;
            result[0x63] = HotkeyAction.CauseN;
            result[VkReturn] = HotkeyAction.Enter;
            result[VkBack] = HotkeyAction.Backspace;
        }
        return result;
    }
}
