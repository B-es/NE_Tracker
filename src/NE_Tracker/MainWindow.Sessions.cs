using System;
using System.Windows;
using Microsoft.Win32;
using NeTracker.Hotkeys;

namespace NeTracker;

public partial class MainWindow
{
    private void NewSession_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new PromptWindow("Новая сессия", "Состояние перед игрой", "", this);
        if (dialog.ShowDialog() != true) return;
        try
        {
            _sessionService.Start(null, dialog.Value);
            _listenerEnabled = true;
            RefreshSession(true);
            ShowMessage($"Сессия начата. {HotkeySettings.KeyName(_hotkeySettings[HotkeyAction.Timer])} — старт / стоп, " +
                        $"{HotkeySettings.KeyName(_hotkeySettings[HotkeyAction.TimerStart])} — только старт.");
        }
        catch (Exception ex) { ShowMessage($"Не удалось начать сессию: {ex.Message}"); }
    }

    private void FinishSession_Click(object sender, RoutedEventArgs e)
    {
        if (_session is null) return;
        if (_controller is not null && _controller.Phase != AttemptPhase.Idle)
        {
            ShowMessage("Сначала сохраните или отмените текущую попытку.");
            return;
        }
        var dialog = new PromptWindow("Завершить сессию", "Итоговая заметка", "", this);
        if (dialog.ShowDialog() != true) return;
        try
        {
            _sessionService.Finish(_session, dialog.Value);
            _backupService.CreateBackup();
            RefreshSession(false);
            ShowMessage("Сессия завершена, резервная копия создана.");
        }
        catch (Exception ex) { ShowMessage($"Не удалось завершить сессию: {ex.Message}"); }
    }
}
