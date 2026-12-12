
using System;
using System.Windows;
using NeTracker.Themes;

namespace NeTracker;

public partial class PromptWindow : Window
{
    public PromptWindow(
        string title,
        string message,
        string initial,
        Window owner)
    {
        InitializeComponent();

        WindowTheme.Apply(this);

        Title = title;
        MessageText.Text = message;
        ValueBox.Text = initial;

        Owner = owner
            ?? throw new ArgumentNullException(nameof(owner));

        Loaded += (_, _) =>
        {
            ValueBox.Focus();
            ValueBox.CaretIndex = ValueBox.Text.Length;
        };
    }

    public string Value => ValueBox.Text.Trim();

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
