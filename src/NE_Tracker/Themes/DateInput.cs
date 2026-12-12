using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace NeTracker.Themes;

/// <summary>
/// Attached helpers for <see cref="DatePicker"/>: an in-field hint shown while
/// the date is empty, and a guard that keeps manual entry numeric.
/// </summary>
public static class DateInput
{
    public static readonly DependencyProperty HintProperty = DependencyProperty.RegisterAttached(
        "Hint",
        typeof(string),
        typeof(DateInput),
        new FrameworkPropertyMetadata(string.Empty));

    public static readonly DependencyProperty DigitsOnlyProperty = DependencyProperty.RegisterAttached(
        "DigitsOnly",
        typeof(bool),
        typeof(DateInput),
        new PropertyMetadata(false, OnDigitsOnlyChanged));

    public static void SetHint(DependencyObject element, string value) => element.SetValue(HintProperty, value);

    public static string GetHint(DependencyObject element) => (string)element.GetValue(HintProperty);

    public static void SetDigitsOnly(DependencyObject element, bool value) => element.SetValue(DigitsOnlyProperty, value);

    public static bool GetDigitsOnly(DependencyObject element) => (bool)element.GetValue(DigitsOnlyProperty);

    private static void OnDigitsOnlyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not DatePicker picker)
            return;

        if (e.NewValue is true)
        {
            picker.PreviewTextInput += OnPreviewTextInput;
            picker.PreviewKeyDown += OnPreviewKeyDown;
        }
        else
        {
            picker.PreviewTextInput -= OnPreviewTextInput;
            picker.PreviewKeyDown -= OnPreviewKeyDown;
        }
    }

    private static void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        if (!IsDateText(e.Text))
            e.Handled = true;
    }

    private static void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        var isPaste = e.Key == Key.V && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;
        if (isPaste && !IsDateText(ReadClipboardText()))
            e.Handled = true;
    }

    private static string ReadClipboardText()
    {
        try
        {
            return Clipboard.ContainsText() ? Clipboard.GetText() : string.Empty;
        }
        catch (ExternalException)
        {
            return string.Empty;
        }
    }

    /// <summary>
    /// True when <paramref name="text"/> holds only digits and separators of the
    /// current culture's date format (dots, slashes, spaces and the like).
    /// </summary>
    public static bool IsDateText(string text)
    {
        foreach (var value in text)
        {
            if (!IsDateCharacter(value))
                return false;
        }

        return true;
    }

    // The pattern may contain literals the culture separator does not cover, so
    // any punctuation or whitespace is allowed and letters stay blocked.
    private static bool IsDateCharacter(char value)
    {
        if (char.IsDigit(value))
            return true;

        var separator = CultureInfo.CurrentCulture.DateTimeFormat.DateSeparator;
        if (separator.Length > 0 && value == separator[0])
            return true;

        return char.IsPunctuation(value) || char.IsSeparator(value);
    }
}
