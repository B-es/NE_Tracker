using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using NeTracker.Hotkeys;
using NeTracker.Themes;

namespace NeTracker;

public partial class HotkeySettingsWindow : Window
{
    private readonly Dictionary<HotkeyAction, Button> _buttons = new();
    private HotkeySettings _working;
    private HotkeyAction? _capture;

    public HotkeySettingsWindow(HotkeySettings current)
    {
        InitializeComponent();
        WindowTheme.Apply(this);

        _working = current.Clone();
        Result = current.Clone();

        BuildRows();
        RefreshButtons();
        PreviewKeyDown += OnPreviewKeyDown;
    }

    public HotkeySettings Result { get; private set; }

    private void BuildRows()
    {
        AddGroup("Таймер");
        AddRow(HotkeyAction.Timer);
        AddRow(HotkeyAction.TimerStart);

        AddGroup("Этапы");
        AddRow(HotkeyAction.StageP);
        AddRow(HotkeyAction.StageT);
        AddRow(HotkeyAction.StageS);
        AddRow(HotkeyAction.StageSt);

        AddGroup("Запасные жизни");
        AddRow(HotkeyAction.Lives0);
        AddRow(HotkeyAction.Lives1);
        AddRow(HotkeyAction.Lives2);

        AddGroup("Причины");
        AddRow(HotkeyAction.CauseM);
        AddRow(HotkeyAction.CauseO);
        AddRow(HotkeyAction.CauseN);

        AddGroup("Служебные");
        AddRow(HotkeyAction.Confirm);
        AddRow(HotkeyAction.Backspace);
        AddRow(HotkeyAction.DisableListener);
    }

    private void AddGroup(string title)
    {
        RowsPanel.Children.Add(new TextBlock
        {
            Text = Loc.Tr(title).ToUpperInvariant(),
            Foreground = (Brush)FindResource("MutedBrush"),
            FontSize = 10,
            FontWeight = FontWeights.SemiBold,
            Margin = new Thickness(2, 14, 0, 6)
        });
    }

    private void AddRow(HotkeyAction action)
    {
        var grid = new Grid { Margin = new Thickness(0, 0, 0, 5) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var label = new TextBlock
        {
            Text = Loc.Tr(HotkeySettings.ActionName(action)),
            VerticalAlignment = VerticalAlignment.Center,
            FontSize = 12
        };

        var button = new Button
        {
            Content = Loc.Tr(HotkeySettings.KeyName(_working[action])),
            Width = 170,
            Padding = new Thickness(10, 6, 10, 6),
            HorizontalAlignment = HorizontalAlignment.Right
        };

        button.Click += (_, _) => BeginCapture(action, button);

        Grid.SetColumn(label, 0);
        Grid.SetColumn(button, 1);
        grid.Children.Add(label);
        grid.Children.Add(button);
        RowsPanel.Children.Add(grid);

        _buttons[action] = button;
    }

    private void BeginCapture(HotkeyAction action, Button button)
    {
        _capture = action;

        foreach (var pair in _buttons)
            pair.Value.IsEnabled = pair.Key == action;

        button.Content = Loc.Tr("Нажмите клавишу…");
        button.Focus();
    }

    private void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (_capture is null)
            return;

        e.Handled = true;

        var key = e.Key == Key.System ? e.SystemKey : e.Key;

        if (key == Key.Escape)
        {
            EndCapture();
            return;
        }

        var virtualKey = KeyInterop.VirtualKeyFromKey(key);

        if (virtualKey == 0 || !HotkeySettings.IsAllowedKey(virtualKey))
            return;

        _working.Set(_capture.Value, virtualKey);
        EndCapture();
    }

    private void EndCapture()
    {
        _capture = null;

        foreach (var button in _buttons.Values)
            button.IsEnabled = true;

        RefreshButtons();
    }

    private void RefreshButtons()
    {
        foreach (var pair in _buttons)
            pair.Value.Content = Loc.Tr(HotkeySettings.KeyName(_working[pair.Key]));
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        _capture = null;
        _working = HotkeySettings.Defaults();
        ErrorText.Text = string.Empty;

        foreach (var button in _buttons.Values)
            button.IsEnabled = true;

        RefreshButtons();
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var error = _working.Validate();

        if (error is not null)
        {
            ErrorText.Text = error;
            return;
        }

        Result = _working.Clone();
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
