using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Media;
using NeTracker.Themes;

namespace NeTracker;

public enum UiLanguage
{
    Ru,
    En
}

/// <summary>
/// Lightweight runtime localization: keeps a RU↔EN dictionary and retranslates
/// existing windows in place when the language changes.
/// </summary>
public static class Loc
{
    private static readonly Dictionary<string, string> En = new(StringComparer.Ordinal);
    private static readonly Dictionary<string, string> Ru = new(StringComparer.Ordinal);
    private static string _settingsPath = string.Empty;

    static Loc()
    {
        Add("Нет активной сессии", "No active session");
        Add("Новая сессия", "New session");
        Add("Завершить", "Finish");
        Add("История", "History");
        Add("Аналитика", "Analytics");
        Add("АНАЛИТИКА", "ANALYTICS");
        Add("Экспорт", "Export");
        Add("Экспорт БД", "Export DB");
        Add("Экспорт CSV", "Export CSV");
        Add("Клавиши вкл", "Keys on");
        Add("Клавиши выкл", "Keys off");
        Add("Настройка клавиш", "Configure keys");
        Add("Глобальные клавиши", "Global keys");
        Add("Перезапустить от администратора", "Restart as administrator");
        Add(
            "Нужно для игры, запущенной от администратора.",
            "Needed for a game running as administrator.");
        Add(
            "Windows не передаёт клавиши приложению с меньшими правами, чем у активного окна.",
            "Windows does not pass keystrokes to an app with fewer rights than the focused window.");
        Add("Не удалось определить путь к NE_Tracker.", "Could not resolve the NE_Tracker path.");
        Add("Не удалось перезапустить с правами администратора: {0}", "Could not restart as administrator: {0}");
        Add("01  ЭТАП", "01  STAGE");
        Add("02  ЖИЗНИ", "02  LIVES");
        Add("03  ПРИЧИНЫ", "03  CAUSES");
        Add("АНАЛИЗ", "ANALYSIS");
        Add("АРХИВ", "ARCHIVE");
        Add("С", "FROM");
        Add("ПО", "TO");
        Add("Показать календарь", "Show calendar");
        Add("Переключить на английский", "Switch to English");
        Add("Переключить на русский", "Switch to Russian");
        Add("Р", "H");
        Add("М", "M");
        Add("О", "O");
        Add("Н", "N");
        Add("попыток:", "attempts:");
        Add("Цепочка подтверждена", "Chain confirmed");
        Add("Регистрация", "Registration");
        Add("Сколько дополнительных жизней?", "How many extra lives?");
        Add("ТЕКУЩАЯ ПОПЫТКА", "CURRENT ATTEMPT");
        Add("ОСТАНОВЛЕН", "STOPPED");
        Add("ИДЁТ", "RUNNING");
        Add("ЭТАП", "STAGE");
        Add("Этап", "Stage");
        Add("ЖИЗНИ", "LIVES");
        Add("Жизни", "Lives");
        Add("ДОПОЛНИТЕЛЬНЫЕ ЖИЗНИ", "EXTRA LIVES");
        Add("ПРИЧИНЫ", "CAUSES");
        Add("Причины", "Causes");
        Add("ЦЕПОЧКА", "CHAIN");
        Add("РЕГИСТРАЦИЯ", "REGISTRATION");
        Add("ВВОД ДАННЫХ", "DATA ENTRY");
        Add("Выберите этап", "Select a stage");
        Add("Введите причины", "Enter causes");
        Add("Сохранить попытку", "Save attempt");
        Add("Отмена", "Cancel");
        Add("Сохранить", "Save");
        Add("Сбросить", "Reset");
        Add("Удалить", "Delete");
        Add("Закрыть", "Close");
        Add("История сессий", "Session history");
        Add("Сессии и зарегистрированные попытки", "Sessions and recorded attempts");
        Add("ДЕТАЛИ СЕССИИ", "SESSION DETAILS");
        Add("Статус", "Status");
        Add("Начало", "Started");
        Add("Длительность", "Duration");
        Add("Лучший этап", "Best stage");
        Add("ЛУЧШИЙ ЭТАП", "BEST STAGE");
        Add("Итог", "Result");
        Add("Состояние до", "State before");
        Add("Попытки выбранной сессии", "Attempts of the selected session");
        Add("Выберите сессию выше", "Select a session above");
        Add("ПЕРИОД", "PERIOD");
        Add("Фильтр данных", "Data filter");
        Add("Применить", "Apply");
        Add("КЛЮЧЕВЫЕ ПОКАЗАТЕЛИ", "KEY METRICS");
        Add("Графики и динамика", "Charts and trends");
        Add("Прогресс и причины", "Progress and causes");
        Add("Статистика попыток и динамика результатов", "Attempt statistics and progress");
        Add("Длительность попыток, секунды", "Attempt duration, seconds");
        Add("Этапы", "Stages");
        Add("Причины потери жизней", "Causes of lost lives");
        Add("Попыток", "Attempts");
        Add("ПОПЫТКИ", "ATTEMPTS");
        Add("Нет данных для отображения", "No data to display");
        Add("↻  Обновить", "↻  Refresh");
        Add("NE_Tracker — аналитика", "NE_Tracker — analytics");
        Add("ГОРЯЧИЕ КЛАВИШИ", "HOTKEYS");
        Add("Горячие клавиши", "Hotkeys");
        Add("Нажмите на клавишу справа и введите новую. Esc — отмена захвата.", "Click the key on the right and press a new one. Esc cancels.");
        Add("Нажмите клавишу…", "Press a key…");
        Add("Таймер", "Timer");
        Add("Таймер: старт / стоп", "Timer: start / stop");
        Add("Таймер: только старт", "Timer: start only");
        Add("Запасные жизни", "Extra lives");
        Add("Служебные", "Utility");
        Add("Жизни 0", "Lives 0");
        Add("Жизни 1", "Lives 1");
        Add("Жизни 2", "Lives 2");
        Add("Этап Р", "Stage H");
        Add("Этап T", "Stage T");
        Add("Этап S", "Stage S");
        Add("Этап ST", "Stage ST");
        Add("Причина М", "Cause M");
        Add("Причина О", "Cause O");
        Add("Причина Н", "Cause N");
        Add("Подтвердить", "Confirm");
        Add("Убрать причину", "Remove cause");
        Add("Выключить клавиши", "Disable keys");
        Add("старт / стоп", "start / stop");
        Add("старт", "start");
        Add("выключить клавиши", "disable keys");
        Add("причины", "causes");
        Add("подтвердить", "confirm");
        Add("удалить", "remove");
        Add("Пробел", "Space");
        Add("Стрелка влево", "Left arrow");
        Add("Стрелка вверх", "Up arrow");
        Add("Стрелка вправо", "Right arrow");
        Add("Стрелка вниз", "Down arrow");
        Add("активна", "active");
        Add("завершена", "completed");
        Add("восстановлена", "recovered");
        Add("Активную сессию нельзя удалить.", "An active session cannot be deleted.");
        Add("Копия сохранена.", "Backup saved.");
        Add("Попытка сохранена.", "Attempt saved.");
        Add("Найдена незавершённая сессия. Продолжить её?", "An unfinished session was found. Continue it?");
        Add("Отменить регистрацию текущей попытки?", "Cancel registration of the current attempt?");
        Add("Текущая попытка не сохранена. Закрыть приложение?", "The current attempt is not saved. Close the app?");
        Add("Глобальные клавиши выключены. Включить можно кнопкой «Клавиши». ", "Global keys are off. Turn them back on with the Keys button.");
        Add("СЕССИИ", "SESSIONS");
        Add("ПОПЫТКИ", "ATTEMPTS");
        Add("ВРЕМЯ", "TIME");
        Add("СРЕДНЯЯ СЕССИЯ", "AVERAGE SESSION");
        Add("Сравнение сессий", "Session comparison");
        Add("Сессия", "Session");
        Add("Ср. жизни", "Avg lives");
        Add("Ср. время", "Avg time");
        Add("Доп. жизни", "Extra lives");
        Add("Удалить сессию #{0} и все её попытки?", "Delete session #{0} and all its attempts?");
        Add("Не удалось запустить NE_Tracker:\n{0}", "Could not start NE_Tracker:\n{0}");
        Add("Ошибка NE_Tracker:\n{0}", "NE_Tracker error:\n{0}");
        Add("Не удалось начать сессию: {0}", "Could not start a session: {0}");
        Add("Не удалось завершить сессию: {0}", "Could not finish the session: {0}");
        Add("Ошибка экспорта CSV: {0}", "CSV export failed: {0}");
        Add("Сессии выгружены: {0}", "Sessions exported: {0}");
        Add("Активную сессию нельзя удалить.", "An active session cannot be deleted.");
    }

    public static UiLanguage Current { get; private set; } = UiLanguage.Ru;

    public static event Action? LanguageChanged;

    public static void Initialize(string dataDir)
    {
        _settingsPath = Path.Combine(dataDir, "settings.ini");

        try
        {
            if (!File.Exists(_settingsPath))
                return;

            foreach (var line in File.ReadAllLines(_settingsPath))
            {
                var parts = line.Split(new[] { '=' }, 2);

                if (parts.Length == 2 &&
                    parts[0].Trim().Equals("Language", StringComparison.OrdinalIgnoreCase) &&
                    Enum.TryParse<UiLanguage>(parts[1].Trim(), true, out var language))
                {
                    Current = language;
                }
            }
        }
        catch (IOException)
        {
            Current = UiLanguage.Ru;
        }

        // The calendar and date pickers format month and day names from the
        // culture of the thread, not from the window language.
        ApplyCulture();
    }

    private static void ApplyCulture()
    {
        // en-GB keeps English month names with the dd/MM/yyyy date order the
        // date entry mask expects.
        var culture = new CultureInfo(
            Current == UiLanguage.En ? "en-GB" : "ru-RU");

        CultureInfo.DefaultThreadCurrentCulture =
            CultureInfo.CurrentCulture =
                culture;
        CultureInfo.DefaultThreadCurrentUICulture =
            CultureInfo.CurrentUICulture =
                culture;
    }

    private static bool _refreshCalendars;

    /// <summary>
    /// Month and day names are baked into the calendar template when it is
    /// applied, so a language switch has to rebuild the popup calendar.
    /// </summary>
    private static void RefreshCalendar(DatePicker picker)
    {
        var popup = FindChild<Popup>(picker, "PART_Popup");

        if (popup?.Child is not System.Windows.Controls.Calendar calendar)
            return;

        var template = calendar.Template;

        if (template is null)
            return;

        calendar.Template = null;
        calendar.Template = template;
    }

    private static T? FindChild<T>(DependencyObject node, string name)
        where T : FrameworkElement
    {
        if (node is T typed && typed.Name == name)
            return typed;

        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(node); i++)
        {
            var found = FindChild<T>(VisualTreeHelper.GetChild(node, i), name);

            if (found != null)
                return found;
        }

        return null;
    }

    public static void Toggle() =>
        SetLanguage(Current == UiLanguage.Ru ? UiLanguage.En : UiLanguage.Ru);

    public static void SetLanguage(UiLanguage language)
    {
        if (Current == language)
            return;

        Current = language;
        var culture = new CultureInfo(
            language == UiLanguage.En ? "en-GB" : "ru-RU");

        CultureInfo.DefaultThreadCurrentUICulture =
            CultureInfo.CurrentUICulture =
                culture;
        CultureInfo.DefaultThreadCurrentCulture =
            CultureInfo.CurrentCulture =
                culture;
        Save();

        _refreshCalendars = true;

        try
        {
            ApplyAll();
        }
        finally
        {
            _refreshCalendars = false;
        }

        LanguageToggle.Instance.Refresh();
        LanguageChanged?.Invoke();
    }

    public static string Tr(string text)
    {
        if (string.IsNullOrEmpty(text))
            return text ?? string.Empty;

        if (Current == UiLanguage.En)
            return En.TryGetValue(text, out var english) ? english : text;

        return Ru.TryGetValue(text, out var russian) ? russian : text;
    }

    public static string Format(string template, params object[] args) =>
        string.Format(Tr(template), args);

    public static void Apply(Window window)
    {
        if (window is null)
            return;

        try
        {
            window.Language = XmlLanguage.GetLanguage(
                Current == UiLanguage.En ? "en-GB" : "ru-RU");

            // The toggle names the language that is active right now; it is bound
            // to LanguageToggle, so no manual assignment is needed here.

            ApplyNode(window);
        }
        catch (InvalidOperationException)
        {
            // Some logical children (grid definitions) are not visuals; skip them.
        }
    }

    public static void ApplyAll()
    {
        if (Application.Current is null)
            return;

        foreach (Window window in Application.Current.Windows)
            Apply(window);
    }

    private static void ApplyNode(DependencyObject node)
    {
        // Grid definitions and other logical-only objects are not visuals and
        // cannot be walked with VisualTreeHelper.
        if (node is not Visual)
            return;

        switch (node)
        {
            case Window window:
                window.Title = Tr(window.Title);
                break;
            case HeaderedContentControl headered when headered.Header is string header:
                headered.Header = Tr(header);
                break;
            case ContentControl content
                when content.Content is string text &&
                     !BindingOperations.IsDataBound(content, ContentControl.ContentProperty):
                content.Content = Tr(text);
                break;
            case TextBlock block
                when !string.IsNullOrEmpty(block.Text) &&
                     !BindingOperations.IsDataBound(block, TextBlock.TextProperty):
                block.Text = Tr(block.Text);
                break;
            case DatePicker picker:
                var hint = DateInput.GetHint(picker);

                if (!string.IsNullOrEmpty(hint))
                    DateInput.SetHint(picker, Tr(hint));

                if (_refreshCalendars)
                    RefreshCalendar(picker);

                break;
            case DataGrid grid:
                foreach (var column in grid.Columns)
                {
                    if (column.Header is string columnHeader)
                        column.Header = Tr(columnHeader);
                }
                break;
        }

        if (node is FrameworkElement element &&
            element.ToolTip is string tooltip &&
            !BindingOperations.IsDataBound(element, FrameworkElement.ToolTipProperty))
            element.ToolTip = Tr(tooltip);

        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(node); i++)
            ApplyNode(VisualTreeHelper.GetChild(node, i));

        foreach (var child in LogicalTreeHelper.GetChildren(node).OfType<DependencyObject>())
            ApplyNode(child);
    }

    private static void Add(string russian, string english)
    {
        En[russian] = english;

        if (!Ru.ContainsKey(english))
            Ru[english] = russian;
    }

    private static void Save()
    {
        if (string.IsNullOrEmpty(_settingsPath))
            return;

        try
        {
            File.WriteAllLines(_settingsPath, new[] { $"Language={Current.ToString().ToLowerInvariant()}" });
        }
        catch (IOException)
        {
            // Language switching must never break the app because of a read-only profile.
        }
    }
}
