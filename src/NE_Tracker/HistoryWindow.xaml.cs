
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using NeTracker.Data;
using NeTracker.Services;
using NeTracker.Themes;

namespace NeTracker;

public partial class HistoryWindow : Window
{
    private readonly Repository _repository;
    private readonly SessionService _sessions;
    private readonly BackupService _backups;
    private readonly List<SessionSummary> _items = new();

    public HistoryWindow(
        Repository repository,
        SessionService sessions,
        BackupService backups,
        Window owner)
    {
        InitializeComponent();

        WindowTheme.Apply(this);

        _repository = repository
            ?? throw new ArgumentNullException(nameof(repository));

        _sessions = sessions
            ?? throw new ArgumentNullException(nameof(sessions));

        _backups = backups
            ?? throw new ArgumentNullException(nameof(backups));

        Owner = owner;

        LoadSessions();
    }

    private void LoadSessions()
    {
        _items.Clear();
        _items.AddRange(_sessions.ListSessions());

        SessionsGrid.ItemsSource = _items.ConvertAll(item => new SessionRow
        {
            Id = item.Session.Id,
            Started = TimeUtil.FormatDateTime(item.Session.StartedAt),
            Attempts = item.AttemptCount,
            BestStage = item.BestStage?.Label() ?? "—",
            PreState = item.Session.PreState,
            PostNote = item.Session.PostNote,
            Status = item.Session.Status.ToString(),
            Summary = item
        });

        AttemptsGrid.ItemsSource = null;
        Loc.Apply(this);
    }

    private void Sessions_SelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (SessionsGrid.SelectedItem is not SessionRow row)
            return;

        AttemptsGrid.ItemsSource = _repository
            .AttemptsForSession(row.Id)
            .ConvertAll(attempt => new AttemptRow
            {
                Ordinal = attempt.Ordinal,
                Stage = attempt.Stage.Label(),
                Lives = attempt.ExtraLives,
                Causes = CauseSequence.ToDisplay(attempt.CauseSequence)
                    is { Length: > 0 } text
                        ? text
                        : "—",
                Duration = TimeUtil.FormatDuration(attempt.DurationS)
            });

        Loc.Apply(this);
    }
}
