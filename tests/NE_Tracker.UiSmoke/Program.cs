using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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
        CheckCalendar(window);
        CheckDateText();
    }

    private static void CheckHint(Window window, string name, string expected)
    {
        var picker = (DatePicker)window.FindName(name);
        picker.ApplyTemplate();
        var hint = (TextBlock)picker.Template.FindName("DateHint", picker);
        var textBox = (DatePickerTextBox)picker.Template.FindName("PART_TextBox", picker);
        textBox.ApplyTemplate();

        if (textBox.Template.FindName("PART_Watermark", textBox) != null)
            throw new Exception($"{name} still renders the default date watermark");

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

    private static void CheckCalendar(Window window)
    {
        var picker = (DatePicker)window.FindName("StartDate");
        picker.IsDropDownOpen = true;
        window.Dispatcher.Invoke(() => { }, DispatcherPriority.Loaded);

        var calendar = (Calendar)picker.Template.FindName("PART_Calendar", picker);
        calendar.ApplyTemplate();
        var item = (CalendarItem)calendar.Template.FindName("PART_CalendarItem", calendar);
        item.ApplyTemplate();

        foreach (var part in new[]
                 {
                     "PART_Root", "PART_HeaderButton", "PART_PreviousButton",
                     "PART_NextButton", "PART_MonthView", "PART_YearView"
                 })
        {
            if (item.Template.FindName(part, item) == null)
                throw new Exception($"calendar part {part} is missing");
        }

        var header = (Button)item.Template.FindName("PART_HeaderButton", item);
        if (string.IsNullOrWhiteSpace(header.Content as string))
            throw new Exception("calendar header is empty");

        var monthView = (Grid)item.Template.FindName("PART_MonthView", item);
        var days = monthView.Children.OfType<CalendarDayButton>().ToList();
        if (days.Count < 28)
            throw new Exception("calendar days are not rendered");

        calendar.UpdateLayout();
        item.Measure(new Size(320, 320));
        item.Arrange(new Rect(0, 0, 320, 320));
        item.UpdateLayout();
        monthView.UpdateLayout();

        if (calendar.Style == null || item.Style == null)
            throw new Exception("calendar theme is not applied");

        if (monthView.RowDefinitions.Count != 7 || monthView.ColumnDefinitions.Count != 7)
            throw new Exception("calendar month grid is not laid out");

        var day = days.First(cell => cell.Visibility == Visibility.Visible && cell.IsEnabled);
        if (day.Style == null)
            throw new Exception("calendar day style is not applied");

        if (day.ActualWidth < 24 || day.ActualHeight < 24)
            throw new Exception($"calendar day is collapsed to {day.ActualWidth:0}x{day.ActualHeight:0}");

        calendar.SelectedDate = new DateTime(2025, 12, 20);
        window.Dispatcher.Invoke(() => { }, DispatcherPriority.DataBind);
        if (picker.SelectedDate?.Day != 20)
            throw new Exception("calendar selection does not reach the date picker");

        picker.SelectedDate = null;
        picker.IsDropDownOpen = false;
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
