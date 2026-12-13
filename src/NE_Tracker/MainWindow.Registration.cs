using System.Windows;
using System.Windows.Controls;
using NeTracker.Hotkeys;

namespace NeTracker;

public partial class MainWindow
{
    private void Stage_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string tag } && System.Enum.TryParse<Stage>(tag, out var stage))
            SelectStage(stage);
    }

    private void Lives_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string tag } && int.TryParse(tag, out var count))
            SelectLives(count);
    }

    private void Cause_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string tag } && tag.Length == 1)
            SelectCause(CauseInfo.FromKey(tag[0]));
    }

    private void SelectStage(Stage stage)
    {
        if (_controller?.SelectStage(stage) == true)
        {
            ShowRegistration();
            ConfigureHotkeys();
        }
    }

    private void SelectLives(int count)
    {
        if (_controller?.SelectLives(count) == true)
        {
            ShowRegistration();
            ConfigureHotkeys();
        }
    }

    private void SelectCause(Cause cause)
    {
        if (_controller is null) return;
        var added = _controller.AddCause(cause);
        ShowRegistration();
        if (!added && _controller.Draft is { ChainConfirmed: false } && _controller.Draft.CauseSequence.Length >= 3)
            ShowMessage($"В цепочке уже три причины. Нажмите {HotkeySettings.KeyName(_hotkeySettings[HotkeyAction.Confirm])}.");
    }
}
