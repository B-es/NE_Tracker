using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using NeTracker;
using NeTracker.Data;
using NeTracker.Hotkeys;
using NeTracker.Services;

internal static partial class Program
{
    private static void CheckEnglishWindows(Repository repository, Database database)
    {
        Loc.SetLanguage(UiLanguage.En);
        File.Delete(Path.Combine(Path.GetTempPath(), "ne_tracker_untranslated.txt"));

        var paths = new AppPaths();
        var backups = new BackupService(database, paths);
        var owner = new Window { Width = 1, Height = 1, ShowInTaskbar = false };
        owner.Show();

        var history = new HistoryWindow(repository, new SessionService(repository), backups, owner);
        history.Show();
        Pump(history);

        if (!HasButton(history, "Export CSV"))
            throw new Exception("history window has no CSV export button");

        CheckNoRussian(history, "history");
        history.Close();

        var analytics = new AnalyticsWindow(repository, owner);
        analytics.Show();
        Pump(analytics);
        CheckNoRussian(analytics, "analytics");
        analytics.Close();

        owner.Close();
        Loc.SetLanguage(UiLanguage.Ru);
    }

    private static bool HasButton(DependencyObject node, string content)
    {
        if (node is Button button && Equals(button.Content, content))
            return true;

        if (node is not Visual)
            return false;

        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(node); i++)
        {
            if (HasButton(VisualTreeHelper.GetChild(node, i), content))
                return true;
        }

        return false;
    }

    private static void CheckNoRussian(Window window, string name)
    {
        var leftovers = new List<string>();
        CollectText(window, leftovers);

        var bad = leftovers
            .Where(text => Regex.IsMatch(text, "[А-Яа-яЁё]"))
            .Distinct()
            .ToList();

        if (bad.Count > 0)
        {
            var dump = Path.Combine(Path.GetTempPath(), "ne_tracker_untranslated.txt");
            File.AppendAllText(
                dump,
                name + ":\r\n" + string.Join("\r\n", bad) + "\r\n\r\n",
                Encoding.UTF8);

            throw new Exception($"{name} has {bad.Count} untranslated strings, see {dump}");
        }
    }

    private static void CollectText(DependencyObject node, List<string> text)
    {
        switch (node)
        {
            case DataGrid grid:
                foreach (var column in grid.Columns)
                {
                    if (column.Header is string header)
                        text.Add(header);
                }

                return; // grid cells contain user data

            case TextBlock block when !string.IsNullOrWhiteSpace(block.Text):
                text.Add(block.Text);
                break;

            case ContentControl content when content.Content is string value:
                text.Add(value);
                break;

            case Window window when !string.IsNullOrWhiteSpace(window.Title):
                text.Add(window.Title);
                break;
        }

        if (node is not Visual)
            return;

        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(node); i++)
            CollectText(VisualTreeHelper.GetChild(node, i), text);
    }

    private static void CaptureScreens(Repository repository, Database database)
    {
        var target = Environment.GetEnvironmentVariable("NE_TRACKER_SCREENSHOT_DIR");

        if (string.IsNullOrWhiteSpace(target))
            return;

        Directory.CreateDirectory(target);

        if (string.Equals(
                Environment.GetEnvironmentVariable("NE_TRACKER_SCREENSHOT_LANG"),
                "en",
                StringComparison.OrdinalIgnoreCase))
        {
            Loc.SetLanguage(UiLanguage.En);
        }

        var paths = new AppPaths();
        var sessions = new SessionService(repository);
        var attempts = new AttemptService(repository);
        var backups = new BackupService(database, paths);

        var main = new MainWindow(repository, sessions, attempts, backups, paths);
        main.Show();
        Pump(main);
        Capture(main, Path.Combine(target, "main.png"));

        var history = new HistoryWindow(repository, sessions, backups, main);
        history.Show();
        Pump(history);
        Capture(history, Path.Combine(target, "history.png"));
        history.Close();

        var analytics = new AnalyticsWindow(repository, main);
        analytics.Show();
        Pump(analytics);
        Capture(analytics, Path.Combine(target, "analytics.png"));
        analytics.Close();

        var hotkeys = new HotkeySettingsWindow(HotkeySettings.Defaults());
        hotkeys.Show();
        Pump(hotkeys);
        Capture(hotkeys, Path.Combine(target, "hotkeys.png"));
        hotkeys.Close();

        main.Close();
        Console.WriteLine("screenshots saved to " + target);
    }

    private static void Pump(Window window)
    {
        window.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
        window.UpdateLayout();
        window.Dispatcher.Invoke(() => { }, DispatcherPriority.Render);
    }

    private static void Capture(Window window, string path)
    {
        var width = Math.Max(1, (int)Math.Ceiling(window.ActualWidth));
        var height = Math.Max(1, (int)Math.Ceiling(window.ActualHeight));
        var bitmap = new RenderTargetBitmap(width * 2, height * 2, 192, 192, PixelFormats.Pbgra32);
        bitmap.Render(window);

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));

        using var stream = File.Create(path);
        encoder.Save(stream);
    }
}
