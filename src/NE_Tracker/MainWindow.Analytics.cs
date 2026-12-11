using System.Windows;

namespace NeTracker;

public partial class MainWindow
{
    private void Analytics_Click(object sender, RoutedEventArgs e)
    {
        new AnalyticsWindow(_repository, this).ShowDialog();
    }
}
