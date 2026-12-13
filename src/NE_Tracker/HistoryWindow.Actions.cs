using System;
using System.Windows;
using Microsoft.Win32;
using NeTracker.Data;

namespace NeTracker;

public partial class HistoryWindow
{
    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (SessionsGrid.SelectedItem is not SessionRow row) return;
        if (row.Summary.Session.Status == SessionStatus.Active)
        {
            MessageBox.Show("Активную сессию нельзя удалить.", "NE_Tracker", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (MessageBox.Show($"Удалить сессию #{row.Id} и все её попытки?", "NE_Tracker",
            MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        try { _sessions.Delete(row.Id); LoadSessions(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "NE_Tracker", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private void Export_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog { Filter = "SQLite database (*.db)|*.db", FileName = "ne_tracker_backup.db" };
        if (dialog.ShowDialog(this) != true) return;
        try { _backups.CreateBackup(dialog.FileName); MessageBox.Show("Копия сохранена.", "NE_Tracker"); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "NE_Tracker", MessageBoxButton.OK, MessageBoxImage.Error); }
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

        if (dialog.ShowDialog(this) != true)
            return;

        try
        {
            var path = _backups.ExportSessionsCsv(dialog.FileName);
            MessageBox.Show(Loc.Format("Сессии выгружены: {0}", path), "NE_Tracker");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                Loc.Format("Ошибка экспорта CSV: {0}", ex.Message),
                "NE_Tracker",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
