using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using NeTracker;
using NeTracker.Data;
using NeTracker.Hotkeys;
using NeTracker.Services;

internal static partial class Program
{
    private static void CaptureScreens(Repository repository, Database database)
    {
        var target = Environment.GetEnvironmentVariable("NE_TRACKER_SCREENSHOT_DIR");

        if (string.IsNullOrWhiteSpace(target))
            return;

        Directory.CreateDirectory(target);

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
