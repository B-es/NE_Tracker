using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using NeTracker;
using NeTracker.Data;
using NeTracker.Services;
using NeTracker.Themes;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        try
        {
            SQLitePCL.Batteries_V2.Init();
            var root = Path.Combine(Path.GetTempPath(), "ne_tracker_ui_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            var database = new Database(Path.Combine(root, "test.db"));
            database.Initialize();
            var repository = new Repository(database);
            var session = repository.CreateSession(TimeUtil.NowLocal(), "ui");
            repository.SaveAttempt(session.Id, TimeUtil.NowLocal(), 42, Stage.S, 1, "mo");
            repository.FinishSession(session.Id, TimeUtil.NowLocal(), "done");

            var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            app.Resources.MergedDictionaries.Add(new ResourceDictionary
            {
                Source = new Uri("pack://application:,,,/NE_Tracker;component/Themes/Theme.xaml")
            });

            var main = new MainWindow(repository, new SessionService(repository),
                new AttemptService(repository), new BackupService(database, new AppPaths()));
            main.Show();
            main.Dispatcher.Invoke(() => { }, DispatcherPriority.Loaded);
            var newButton = (FrameworkElement)main.FindName("NewButton");
            var timerRing = (FrameworkElement)main.FindName("TimerRing");
            var buttonY = newButton.TranslatePoint(new Point(0, 0), main).Y;
            var ringY = timerRing.TranslatePoint(new Point(0, 0), main).Y;
            var ringBottom = ringY + timerRing.ActualHeight;
            Console.WriteLine($"layout: timer_bottom={ringBottom:0.0} button_top={buttonY:0.0}");
            if (buttonY < ringBottom) throw new Exception("action buttons overlap the timer");
            main.Close();

            var owner = new Window { Width = 1, Height = 1, ShowInTaskbar = false };
            owner.Show();
            var window = new AnalyticsWindow(repository, owner);
            window.Show();
            CheckDateFilter(window);
            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(800) };
            timer.Tick += (_, _) => { timer.Stop(); window.Close(); app.Shutdown(); };
            timer.Start();
            app.Run();
            Console.WriteLine("ui smoke ok");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
            Environment.ExitCode = 1;
        }
    }

    private static void CheckDateFilter(Window window)
    {
        CheckHint(window, "StartDate", "С");
        CheckHint(window, "EndDate", "ПО");
        CheckDateText();
    }

    private static void CheckHint(Window window, string name, string expected)
    {
        var picker = (DatePicker)window.FindName(name);
        picker.ApplyTemplate();
        var hint = (TextBlock)picker.Template.FindName("DateHint", picker);

        if (hint.Text != expected || hint.Visibility != Visibility.Visible)
            throw new Exception($"{name} hint '{expected}' is not shown in an empty field");

        if (!DateInput.GetDigitsOnly(picker))
            throw new Exception($"{name} accepts arbitrary text");

        picker.SelectedDate = new DateTime(2025, 12, 12);
        window.Dispatcher.Invoke(() => { }, DispatcherPriority.DataBind);
        if (hint.Visibility != Visibility.Collapsed)
            throw new Exception($"{name} hint stays visible over a selected date");
        picker.SelectedDate = null;
    }

    private static void CheckDateText()
    {
        if (DateInput.IsDateText("abc") || DateInput.IsDateText("12 мар"))
            throw new Exception("date filter accepts letters");

        foreach (var text in new[] { "12.12.2025", "12/12/2025", "12 12 2025", "12122025" })
        {
            if (!DateInput.IsDateText(text))
                throw new Exception($"date filter rejects '{text}'");
        }
    }
}
