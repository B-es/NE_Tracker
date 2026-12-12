using System;
using System.Windows;
using System.ComponentModel;
using Microsoft.Win32;

namespace NeTracker;

public partial class MainWindow
{
    private void History_Click(object sender, RoutedEventArgs e)
    {
        new HistoryWindow(_repository, _sessionService, _backupService, this).ShowDialog();
        RefreshSession(_listenerEnabled);
    }

    private void Export_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog { Filter = "SQLite database (*.db)|*.db", FileName = "ne_tracker_backup.db" };
        if (dialog.ShowDialog(this) != true) return;
        try { ShowMessage($"Копия сохранена: {_backupService.CreateBackup(dialog.FileName)}"); }
        catch (Exception ex) { ShowMessage($"Ошибка резервного копирования: {ex.Message}"); }
    }

    private void ExportCsv_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Filter = "CSV (*.csv)|*.csv",
            FileName = $"ne_tracker_sessions_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
            DefaultExt = ".csv",
            AddExtension = true
        };
        if (dialog.ShowDialog(this) != true) return;
        try { ShowMessage($"Сессии выгружены: {_backupService.ExportSessionsCsv(dialog.FileName)}"); }
        catch (Exception ex) { ShowMessage($"Ошибка экспорта CSV: {ex.Message}"); }
    }

    private void Listener_Click(object sender, RoutedEventArgs e)
    {
        _listenerEnabled = !_listenerEnabled;
        SetListenerButton();
        ConfigureHotkeys();
    }

    private void OnClosing(object? sender, CancelEventArgs e)
    {
        if (_controller?.Phase is AttemptPhase.Running or AttemptPhase.Registering)
        {
            var answer = MessageBox.Show("Текущая попытка не сохранена. Закрыть приложение?", "NE_Tracker",
                MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (answer != MessageBoxResult.Yes) { e.Cancel = true; return; }
        }
        _hotkeys.Shutdown();
        _uiTimer.Stop();
    }
}
