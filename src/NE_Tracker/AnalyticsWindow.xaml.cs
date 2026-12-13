
using System;
using System.Windows;
using System.Windows.Controls;
using NeTracker.Analytics;
using NeTracker.Data;
using NeTracker.Themes;

namespace NeTracker;

public partial class AnalyticsWindow : Window
{
    private readonly Repository _repository;

    public AnalyticsWindow(Repository repository, Window owner)
    {
        InitializeComponent();

        WindowTheme.Apply(this);

        _repository = repository
            ?? throw new ArgumentNullException(nameof(repository));

        Owner = owner;

        Loc.LanguageChanged += OnLanguageChanged;
        Closed += (_, _) => Loc.LanguageChanged -= OnLanguageChanged;

        Refresh();
    }

    private void OnLanguageChanged()
    {
        // Chart labels are painted, not hosted in TextBlocks, so a language
        // switch has to rebuild them instead of retranslating in place.
        Refresh();
    }

    private void Refresh_Click(object sender, RoutedEventArgs e)
    {
        Refresh();
    }

    private void Refresh()
    {
        var snapshot = AnalyticsData.Load(
            _repository,
            StartDate.SelectedDate,
            EndDate.SelectedDate);

        RenderKpi(snapshot);
        RenderContent(snapshot);
        Loc.Apply(this);
    }
}
