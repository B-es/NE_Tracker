using System;
using System.Windows;
using System.Windows.Threading;
using NeTracker.Data;
using NeTracker.Hotkeys;
using NeTracker.Services;
using NeTracker.Themes;

namespace NeTracker;

public partial class MainWindow : Window
{
    private readonly Repository _repository;
    private readonly SessionService _sessionService;
    private readonly AttemptService _attemptService;
    private readonly BackupService _backupService;
    private readonly AppPaths _paths;
    private readonly HotkeyManager _hotkeys = new();
    private readonly DispatcherTimer _uiTimer;
    private HotkeySettings _hotkeySettings;
    private Session? _session;
    private AttemptController? _controller;
    private bool _listenerEnabled;

    public MainWindow(
        Repository repository,
        SessionService sessions,
        AttemptService attempts,
        BackupService backups,
        AppPaths paths)
    {
        InitializeComponent();
        WindowTheme.Apply(this);
        UpdateElevationBar();
        _repository = repository;
        _sessionService = sessions;
        _attemptService = attempts;
        _backupService = backups;
        _paths = paths;
        _hotkeySettings = LoadHotkeySettings();
        Loc.LanguageChanged += OnLanguageChanged;
        Closed += (_, _) => Loc.LanguageChanged -= OnLanguageChanged;
        UpdateLanguageButton();
        _hotkeys.Triggered += HandleHotkey;
        _hotkeys.Error += message => ShowMessage(message);
        _uiTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
        _uiTimer.Tick += (_, _) => UpdateTimer();
        _uiTimer.Start();
        Loaded += OnLoaded;
        SourceInitialized += (_, _) => _hotkeys.Attach(this);
        Closing += OnClosing;
        UpdateHotkeyHints();
        RefreshSession(false);
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (_session is null) return;
        var answer = MessageBox.Show(
            "Найдена незавершённая сессия. Продолжить её?",
            "NE_Tracker", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer == MessageBoxResult.No)
        {
            try { _sessionService.FinishRecovered(_session); _session = null; }
            catch (Exception ex) { ShowMessage($"Не удалось завершить сессию: {ex.Message}"); }
        }
        RefreshSession(answer == MessageBoxResult.Yes);
    }

    private void RefreshSession(bool enableListener)
    {
        _session = _sessionService.ActiveSession();
        UpdateSessionText();
        NewButton.Visibility = _session is null ? Visibility.Visible : Visibility.Collapsed;
        FinishButton.Visibility = _session is null ? Visibility.Collapsed : Visibility.Visible;
        ListenerButton.IsEnabled = _session is not null;
        if (_session is null)
        {
            _controller = null;
            _listenerEnabled = false;
            SetListenerButton();
            ShowGame();
            _hotkeys.SetBindings(new());
            _hotkeys.SetEnabled(false);
            return;
        }
        if (_controller is null || _controller.Session.Id != _session.Id)
            _controller = new AttemptController(_session, _attemptService);
        _listenerEnabled = enableListener;
        SetListenerButton();
        ShowGame();
        ConfigureHotkeys();
        Loc.Apply(this);
    }

    private void UpdateSessionText()
    {
        SessionText.Text = _session is null
            ? Loc.Tr("Нет активной сессии")
            : $"{Loc.Tr("Сессия")} #{_session.Id} · " +
              $"{TimeUtil.FormatDateTime(_session.StartedAt)} · " +
              $"{Loc.Tr("попыток:")} {_repository.AttemptCount(_session.Id)}";
    }
}
