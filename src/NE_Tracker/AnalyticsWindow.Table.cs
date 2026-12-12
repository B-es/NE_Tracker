
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Data;
using NeTracker.Analytics;

namespace NeTracker;

public partial class AnalyticsWindow
{
    private void RenderSessionTable(AnalyticsSnapshot snapshot, Brush accent)
    {
        ContentPanel.Children.Add(new TextBlock
        {
            Text = "Сравнение сессий",
            Style = (Style)FindResource("Eyebrow"),
            Margin = new Thickness(0, 4, 0, 6)
        });

        var grid = new DataGrid
        {
            Height = 220,
            Margin = new Thickness(0, 0, 0, 10),
            AutoGenerateColumns = false,
            IsReadOnly = true,
            CanUserAddRows = false,
            CanUserDeleteRows = false,
            CanUserReorderColumns = false,
            CanUserResizeRows = false,
            SelectionMode = DataGridSelectionMode.Single,
            SelectionUnit = DataGridSelectionUnit.FullRow,
            Background = (Brush)FindResource("PanelBrush"),
            Foreground = (Brush)FindResource("TextBrush"),
            BorderBrush = (Brush)FindResource("BorderBrush"),
            RowBackground = (Brush)FindResource("PanelBrush"),
            AlternatingRowBackground = (Brush)FindResource("PanelAltBrush"),
            GridLinesVisibility = DataGridGridLinesVisibility.Horizontal,
            HorizontalGridLinesBrush = (Brush)FindResource("BorderBrush"),
            VerticalGridLinesBrush = Brushes.Transparent
        };

        grid.Columns.Add(new DataGridTextColumn
        {
            Header = "Сессия",
            Binding = new Binding("Session"),
            Width = new DataGridLength(1, DataGridLengthUnitType.Star)
        });

        grid.Columns.Add(new DataGridTextColumn
        {
            Header = "Попыток",
            Binding = new Binding("Attempts"),
            Width = 80
        });

        grid.Columns.Add(new DataGridTextColumn
        {
            Header = "S/ST",
            Binding = new Binding("LateShare"),
            Width = 80
        });

        grid.Columns.Add(new DataGridTextColumn
        {
            Header = "Ср. жизни",
            Binding = new Binding("AverageLives"),
            Width = 90
        });

        grid.Columns.Add(new DataGridTextColumn
        {
            Header = "Ср. время",
            Binding = new Binding("AverageDuration"),
            Width = 100
        });

        grid.ItemsSource = snapshot.Sessions
            .Select(summary => BuildRow(summary, snapshot))
            .ToList();

        ContentPanel.Children.Add(grid);
    }
}
