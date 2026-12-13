using NeTracker.Hotkeys;

namespace NeTracker;

public partial class MainWindow
{
    private void HandleRegistrationHotkey(HotkeyAction action)
    {
        if (_controller is null) return;
        switch (action)
        {
            case HotkeyAction.StageP: SelectStage(Stage.P); break;
            case HotkeyAction.StageT: SelectStage(Stage.T); break;
            case HotkeyAction.StageS: SelectStage(Stage.S); break;
            case HotkeyAction.StageSt: SelectStage(Stage.ST); break;
            case HotkeyAction.Lives0: SelectLives(0); break;
            case HotkeyAction.Lives1: SelectLives(1); break;
            case HotkeyAction.Lives2: SelectLives(2); break;
            case HotkeyAction.CauseM: SelectCause(Cause.M); break;
            case HotkeyAction.CauseO: SelectCause(Cause.O); break;
            case HotkeyAction.CauseN: SelectCause(Cause.N); break;
            case HotkeyAction.Backspace: _controller.Backspace(); ShowRegistration(); break;
            case HotkeyAction.Confirm: HandleEnter(); break;
        }
    }
}
