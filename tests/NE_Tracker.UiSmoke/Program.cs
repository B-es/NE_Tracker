using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using NeTracker;
using NeTracker.Charts;
using NeTracker.Controls;
using NeTracker.Data;
using NeTracker.Hotkeys;
using NeTracker.Services;
using NeTracker.Themes;

internal static partial class Program
{
    [STAThread]
    private static void Main()
    {
        try
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            SQLitePCL.Batteries_V2.Init();
            var root = Path.Combine(Path.GetTempPath(), "ne_tracker_ui_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            Environment.SetEnvironmentVariable("NE_TRACKER_DATA_DIR", root);
            var database = new Database(Path.Combine(root, "test.db"));
            database.Initialize();
            var repository = new Repository(database);
            var session = repository.CreateSession(TimeUtil.NowLocal(), "ui");
            repository.SaveAttempt(session.Id, TimeUtil.NowLocal(), 42, Stage.S, 1, "mo");
            repository.FinishSession(session.Id, TimeUtil.NowLocal(), "done");
            CheckCsvExport(database);

            var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            app.Resources.MergedDictionaries.Add(new ResourceDictionary
            {
                Source = new Uri("pack://application:,,,/NE_Tracker;component/Themes/Theme.xaml")
            });

            if (!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("NE_TRACKER_SCREENSHOT_DIR")))
            {
                CaptureScreens(repository, database);
                app.Shutdown();
                return;
            }

            var paths = new AppPaths();
            var main = new MainWindow(repository, new SessionService(repository),
                new AttemptService(repository), new BackupService(database, paths), paths);
            main.Show();
            main.Dispatcher.Invoke(() => { }, DispatcherPriority.Loaded);
            CheckLocalization(main);
            CheckTooltipColors(main);
            var newButton = (FrameworkElement)main.FindName("NewButton");
            var timerRing = (FrameworkElement)main.FindName("TimerRing");
            var buttonY = newButton.TranslatePoint(new Point(0, 0), main).Y;
            var ringY = timerRing.TranslatePoint(new Point(0, 0), main).Y;
            var ringBottom = ringY + timerRing.ActualHeight;
            Console.WriteLine($"layout: timer_bottom={ringBottom:0.0} button_top={buttonY:0.0}");
            if (buttonY < ringBottom) throw new Exception("action buttons overlap the timer");

            var listenerButton = (FrameworkElement)main.FindName("ListenerButton");
            var settingsButton = (FrameworkElement)main.FindName("HotkeySettingsButton");
            var listenerRight = listenerButton
                .TranslatePoint(new Point(listenerButton.ActualWidth, 0), main).X;
            var settingsLeft = settingsButton
                .TranslatePoint(new Point(0, 0), main).X;
            var hotkeyGap = settingsLeft - listenerRight;
            Console.WriteLine($"layout: hotkey_gap={hotkeyGap:0.0}");
            if (hotkeyGap < 6)
                throw new Exception("hotkey buttons are not separated");
            CheckEnglishWindows(repository, database);
            main.Close();

            var owner = new Window { Width = 1, Height = 1, ShowInTaskbar = false };
            owner.Show();
            var window = new AnalyticsWindow(repository, owner);
            window.Show();
            CheckDateFilter(window);
            CheckCalendarLanguage(window);
            CheckAnalyticsLetters(window);
            CheckLineChartHover();
            CheckTimerRing();
            CheckScrollBar();
            CheckHotkeys();
            CheckRawInputHotkeys();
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

    private static void CheckLocalization(Window window)
    {
        var version = typeof(MainWindow).Assembly.GetName().Version;
        var expectedTitle = "NE_Tracker " + (version is null ? string.Empty : version.ToString(3));

        if (window.Title != expectedTitle)
            throw new Exception($"window title is '{window.Title}', expected '{expectedTitle}'");

        var sessionText = (TextBlock)window.FindName("SessionText")!;
        var languageButton = (Button)window.FindName("LanguageButton")!;
        var newButton = (Button)window.FindName("NewButton")!;

        if (sessionText.Text != "Нет активной сессии")
            throw new Exception("default UI language is not Russian");

        // The single toggle names the language that is active right now.
        if (RenderedText(languageButton) != "RU")
            throw new Exception("language toggle does not show the active language");

        Pump(window);
        var ruPixels = Render(languageButton);

        languageButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        window.Dispatcher.Invoke(() => { }, DispatcherPriority.DataBind);

        if (sessionText.Text != "No active session")
            throw new Exception("English UI language is not applied");

        if (!Equals(newButton.Content, "New session"))
            throw new Exception("button content is not translated");

        if (RenderedText(languageButton) != "EN")
            throw new Exception("language toggle caption is not repainted after switching to English");

        Pump(window);

        if (Render(languageButton).SequenceEqual(ruPixels))
            throw new Exception("language toggle pixels are not repainted after switching to English");

        if (!Equals(languageButton.ToolTip, "Switch to Russian"))
            throw new Exception("language toggle tooltip is not translated");

        // The toggle ignores a second click within half a second to swallow
        // duplicate events from one physical press, so the test waits it out.
        System.Threading.Thread.Sleep(600);
        languageButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        window.Dispatcher.Invoke(() => { }, DispatcherPriority.DataBind);

        if (sessionText.Text != "Нет активной сессии")
            throw new Exception("Russian UI language is not restored");

        if (RenderedText(languageButton) != "RU")
            throw new Exception("language toggle caption is not repainted after switching back");

        Pump(window);

        if (!Render(languageButton).SequenceEqual(ruPixels))
            throw new Exception("language toggle pixels did not return to the Russian caption");

        var elevationBar = (FrameworkElement)window.FindName("ElevationBar");
        var elevated = new System.Security.Principal.WindowsPrincipal(
                System.Security.Principal.WindowsIdentity.GetCurrent())
            .IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);

        if ((elevationBar.Visibility == Visibility.Visible) == elevated)
            throw new Exception("elevation hint does not match the process rights");

        Console.WriteLine($"layout: elevation_bar={elevationBar.ActualHeight:0.0}");

        if (elevationBar.Visibility == Visibility.Visible)
        {
            var hint = new List<string>();
            CollectText(elevationBar, hint);

            if (!hint.Any(text => text.Contains("администратор")))
                throw new Exception("elevation hint has no explanation");
        }
    }

    private static byte[] Render(FrameworkElement element)
    {
        var width = Math.Max(1, (int)Math.Ceiling(element.ActualWidth));
        var height = Math.Max(1, (int)Math.Ceiling(element.ActualHeight));
        var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(element);

        var stride = width * 4;
        var pixels = new byte[stride * height];
        bitmap.CopyPixels(pixels, stride, 0);

        return pixels;
    }

    private static string RenderedText(Button button)
    {
        var texts = new List<string>();
        CollectText(button, texts);
        return texts.FirstOrDefault() ?? string.Empty;
    }

    private static void CheckCalendarLanguage(Window window)
    {
        var start = (DatePicker)window.FindName("StartDate");
        start.SelectedDate = new DateTime(2026, 11, 15);

        foreach (var language in new[] { UiLanguage.En, UiLanguage.Ru })
        {
            Loc.SetLanguage(language);
            Pump(window);

            start.IsDropDownOpen = true;
            Pump(window);

            var popup = FindByName<Popup>(start, "PART_Popup");
            var calendar = popup?.Child as Calendar;
            calendar?.UpdateLayout();
            var header = Describe(FindByName<Button>(calendar, "PART_HeaderButton"));
            var expectedHeader = language == UiLanguage.En ? "November 2026" : "Ноябрь 2026";

            Console.WriteLine($"[{language}] calendar header='{header}' date='{start.Text}'");

            if (header != expectedHeader)
                throw new Exception($"calendar header in {language} is '{header}'");

            start.IsDropDownOpen = false;
            Pump(window);
        }
    }

    private static string Describe(object element) => element switch
    {
        ContentControl control => control.Content is string text
            ? text
            : Describe(control.Content),
        TextBlock text => text.Text,
        string text => text,
        null => "<null>",
        _ => element.GetType().Name
    };

    private static T FindByName<T>(DependencyObject root, string name)
        where T : FrameworkElement
    {
        if (root is null)
            return null;

        if (root is T typed && typed.Name == name)
            return typed;

        if (root is not Visual visual)
            return null;

        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(visual); i++)
        {
            var found = FindByName<T>(VisualTreeHelper.GetChild(visual, i), name);

            if (found != null)
                return found;
        }

        return null;
    }

    private static void CheckAnalyticsLetters(Window window)
    {
        Loc.SetLanguage(UiLanguage.En);
        Pump(window);

        AssertChartLetters(window, "Stages", "H", "T", "S", "ST");
        AssertChartLetters(window, "Causes of lost lives", "M", "O", "N");

        // Chart labels are painted, so a live language switch has to rebuild them.
        Loc.SetLanguage(UiLanguage.Ru);
        Pump(window);

        AssertChartLetters(window, "Этапы", "Р", "T", "S", "ST");
        AssertChartLetters(window, "Причины потери жизней", "М", "О", "Н");

        Loc.SetLanguage(UiLanguage.En);
        Pump(window);

        AssertChartLetters(window, "Stages", "H", "T", "S", "ST");

        Loc.SetLanguage(UiLanguage.Ru);
        Pump(window);
    }

    private static void AssertChartLetters(
        Window window,
        string caption,
        params string[] expected)
    {
        var chart = FindCharts(window).FirstOrDefault(c => c.Caption == caption);

        if (chart is null)
            throw new Exception($"analytics chart '{caption}' is missing");

        var actual = chart.Items.Select(item => item.Label).ToArray();

        if (!actual.SequenceEqual(expected))
            throw new Exception(
                $"analytics chart '{caption}' shows {string.Join("/", actual)}");
    }

    private static List<BarChart> FindCharts(DependencyObject node)
    {
        var charts = new List<BarChart>();

        if (node is BarChart chart)
            charts.Add(chart);

        if (node is not Visual visual)
            return charts;

        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(visual); i++)
            charts.AddRange(FindCharts(VisualTreeHelper.GetChild(visual, i)));

        return charts;
    }

    private static void CheckHotkeys()
    {
        var idle = HotkeyMap.BindingsFor(AttemptPhase.Idle, null, true);

        if (!idle.TryGetValue(HotkeySettings.VkNumpad0, out var timer) ||
            timer != HotkeyAction.Timer)
            throw new Exception("NumPad0 is not the timer key");

        if (!idle.TryGetValue(HotkeySettings.VkReturn, out var start) ||
            start != HotkeyAction.TimerStart)
            throw new Exception("Enter does not start the timer");

        var running = HotkeyMap.BindingsFor(AttemptPhase.Running, null, true);

        if (running.ContainsKey(HotkeySettings.VkReturn))
            throw new Exception("Enter still stops the timer");

        var causes = HotkeyMap.BindingsFor(
            AttemptPhase.Registering, RegistrationStep.Causes, true);

        if (!causes.TryGetValue(HotkeySettings.VkNumpad0, out var confirm) ||
            confirm != HotkeyAction.Confirm)
            throw new Exception("NumPad0 does not confirm the cause chain");

        if (causes.ContainsKey(HotkeySettings.VkReturn))
            throw new Exception("Enter still confirms the cause chain");

        var settings = HotkeySettings.Defaults();
        settings.Set(HotkeyAction.Timer, 0x61);
        var custom = HotkeyMap.BindingsFor(AttemptPhase.Idle, null, true, settings);

        if (!custom.TryGetValue(0x61, out var customTimer) || customTimer != HotkeyAction.Timer)
            throw new Exception("custom timer binding is ignored");

        var path = Path.Combine(Path.GetTempPath(), "ne_tracker_hotkeys_" + Guid.NewGuid().ToString("N") + ".ini");

        try
        {
            settings.Save(path);
            var loaded = HotkeySettings.Load(path);

            if (loaded[HotkeyAction.Timer] != 0x61)
                throw new Exception("hotkey settings are not persisted");
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
        }

        var broken = HotkeySettings.Defaults();
        broken.Set(HotkeyAction.Timer, HotkeySettings.VkReturn);

        if (broken.Validate() is null)
            throw new Exception("duplicate timer keys are not rejected");
    }

    private static void CheckTooltipColors(Window window)
    {
        var tooltip = new ToolTip
        {
            Content = "probe",
            PlacementTarget = window,
            Placement = PlacementMode.Center
        };

        tooltip.IsOpen = true;
        window.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);

        var background = (tooltip.Background as SolidColorBrush)?.Color;
        var foreground = (tooltip.Foreground as SolidColorBrush)?.Color;

        tooltip.IsOpen = false;

        if (background != Color.FromRgb(0x22, 0x23, 0x29))
            throw new Exception($"tooltip background is {background}");

        if (foreground != Color.FromRgb(0xEA, 0xE8, 0xE6))
            throw new Exception($"tooltip foreground is {foreground}");
    }

    private static void CheckRawInputHotkeys()
    {
        var window = new Window
        {
            Width = 240,
            Height = 120,
            ShowInTaskbar = false,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            Title = "raw input probe"
        };

        window.Show();
        window.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);

        var manager = new HotkeyManager();
        manager.Attach(window);
        manager.SetBindings(new Dictionary<int, HotkeyAction>
        {
            [HotkeySettings.VkNumpad0] = HotkeyAction.Timer
        });

        if (!manager.SetEnabled(true))
            throw new Exception("raw input listener could not start");

        if (!manager.SetEnabled(false))
            throw new Exception("raw input listener could not stop");

        manager.Shutdown();
        window.Close();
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

    private static void CheckCsvExport(Database database)
    {
        var backup = new BackupService(database, new AppPaths());
        var path = Path.Combine(
            Path.GetTempPath(),
            "ne_tracker_csv_" + Guid.NewGuid().ToString("N") + ".csv");

        try
        {
            var written = backup.ExportSessionsCsv(path);
            var bytes = File.ReadAllBytes(written);

            if (bytes.Length < 3 || bytes[0] != 0xEF || bytes[1] != 0xBB || bytes[2] != 0xBF)
                throw new Exception("csv export has no UTF-8 BOM");

            var lines = File.ReadAllLines(written, Encoding.UTF8);

            if (lines.Length < 2)
                throw new Exception("csv export has no data rows");

            if (!lines[0].StartsWith("ID сессии;", StringComparison.Ordinal))
                throw new Exception("csv export has an unexpected header");

            var row = lines[1].Split(';');

            if (row.Length != 13)
                throw new Exception($"csv export row has {row.Length} columns");

            if (row[3] != "завершена" || row[7] != "S" || row[9] != "М/О")
                throw new Exception($"csv export row is wrong: {lines[1]}");

            if (row[10] != "ui" || row[11] != "done" || string.IsNullOrWhiteSpace(row[12]))
                throw new Exception($"csv export misses session details: {lines[1]}");
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }

    private static void CheckLineChartHover()
    {
        var chart = new LineChart { Width = 360, Height = 180 };
        chart.SetData(
            new[] { new LinePoint(1, 10, "#1", Brushes.OrangeRed, "Этап S") },
            "Тест");
        chart.Measure(new Size(360, 180));
        chart.Arrange(new Rect(0, 0, 360, 180));
        chart.UpdateLayout();

        var plain = Capture(chart, 360, 180);

        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var markers = (IList)typeof(LineChart)
            .GetField("_markers", flags)!
            .GetValue(chart)!;

        if (markers.Count != 1)
            throw new Exception("line chart does not track its markers");

        typeof(LineChart)
            .GetField("_hovered", flags)!
            .SetValue(chart, 0);

        chart.InvalidateVisual();
        chart.UpdateLayout();

        var hovered = Capture(chart, 360, 180);

        if (Pixels(plain).SequenceEqual(Pixels(hovered)))
            throw new Exception("hover tooltip is not drawn");
    }

    private static void CheckScrollBar()
    {
        var viewer = new ScrollViewer
        {
            Width = 220,
            Height = 140,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Content = new Border { Height = 800, Background = Brushes.Transparent }
        };

        var host = new Window
        {
            Width = 240,
            Height = 160,
            ShowInTaskbar = false,
            Content = viewer
        };

        host.Show();
        host.UpdateLayout();

        var bar = FindChild<ScrollBar>(viewer);

        if (bar == null)
            throw new Exception("scroll bar is missing");

        if (bar.ActualWidth < 4 || bar.ActualWidth > 10.5)
            throw new Exception($"scroll bar width is {bar.ActualWidth:0.#}");

        if (bar.Template == null)
            throw new Exception("scroll bar template is not applied");

        host.Close();
    }

    private static T FindChild<T>(DependencyObject parent)
        where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);

            if (child is T match)
                return match;

            var nested = FindChild<T>(child);

            if (nested != null)
                return nested;
        }

        return null;
    }

    private static void CheckTimerRing()
    {
        // 0.75 is 270 degrees: the accent must reach the left side and must not
        // cut across the upper-left quadrant.
        var threeQuarters = Pixels(RenderRing(0.75));
        var left = ColorAt(threeQuarters, 200, 10, 100);
        var upperLeft = ColorAt(threeQuarters, 200, 35, 35);

        if (left.R < 150)
            throw new Exception($"timer ring stops short of the left side: {left}");

        if (upperLeft.R > 120)
            throw new Exception($"timer ring draws an arc inside the circle: {upperLeft}");

        // 0.25 is 90 degrees: the accent covers the top-right quadrant only.
        var quarter = Pixels(RenderRing(0.25));
        var right = ColorAt(quarter, 200, 190, 100);
        var bottom = ColorAt(quarter, 200, 100, 190);

        if (right.R < 150)
            throw new Exception($"timer ring does not follow the circumference: {right}");

        if (bottom.R > 120)
            throw new Exception($"timer ring paints more than a quarter: {bottom}");
    }

    private static RenderTargetBitmap RenderRing(double progress)
    {
        var ring = new TimerRing
        {
            Width = 200,
            Height = 200,
            Progress = progress,
            Active = true
        };

        ring.Measure(new Size(200, 200));
        ring.Arrange(new Rect(0, 0, 200, 200));
        ring.UpdateLayout();

        return Capture(ring, 200, 200);
    }

    private static Color ColorAt(byte[] pixels, int width, int x, int y)
    {
        var index = (y * width + x) * 4;
        return Color.FromRgb(pixels[index + 2], pixels[index + 1], pixels[index]);
    }

    private static RenderTargetBitmap Capture(Visual visual, int width, int height)
    {
        var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        return bitmap;
    }

    private static byte[] Pixels(BitmapSource bitmap)
    {
        var stride = bitmap.PixelWidth * 4;
        var data = new byte[stride * bitmap.PixelHeight];
        bitmap.CopyPixels(data, stride, 0);
        return data;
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
