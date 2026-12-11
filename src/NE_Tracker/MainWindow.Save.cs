using System;
using System.Windows;

namespace NeTracker;

public partial class MainWindow
{
    private void HandleEnter()
    {
        if (_controller is null) return;
        var result = _controller.Enter();
        if (result == EnterResult.Saved)
        {
            RefreshSession(_listenerEnabled);
            ShowGame();
            ShowMessage("Попытка сохранена.");
        }
        else
        {
            ShowRegistration();
            ConfigureHotkeys();
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (_controller?.Save() is null)
            {
                ShowMessage("Сначала выберите этап, жизни и подтвердите цепочку.");
                return;
            }
            RefreshSession(_listenerEnabled);
            ShowGame();
            ShowMessage("Попытка сохранена.");
        }
        catch (Exception ex) { ShowMessage(ex.Message); }
    }

    private void Backspace_Click(object sender, RoutedEventArgs e)
    {
        _controller?.Backspace();
        ShowRegistration();
    }

    private void CancelRegistration_Click(object sender, RoutedEventArgs e)
    {
        if (MessageBox.Show("Отменить регистрацию текущей попытки?", "NE_Tracker",
            MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        _controller?.CancelRegistration();
        ShowGame();
        ConfigureHotkeys();
    }
}
