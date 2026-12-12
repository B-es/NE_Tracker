
using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace NeTracker.Themes;

/// <summary>
/// Attached helpers for DatePicker:
/// numeric date entry with automatic dd/MM/yyyy formatting.
/// </summary>
public static class DateInput
{
    private const int DateLength = 8;

    public static readonly DependencyProperty HintProperty =
        DependencyProperty.RegisterAttached(
            "Hint",
            typeof(string),
            typeof(DateInput),
            new FrameworkPropertyMetadata(string.Empty));

    public static readonly DependencyProperty DigitsOnlyProperty =
        DependencyProperty.RegisterAttached(
            "DigitsOnly",
            typeof(bool),
            typeof(DateInput),
            new PropertyMetadata(false, OnDigitsOnlyChanged));

    private static readonly CultureInfo DateCulture =
        CultureInfo.InvariantCulture;

    public static void SetHint(DependencyObject element, string value) =>
        element.SetValue(HintProperty, value);

    public static string GetHint(DependencyObject element) =>
        (string)element.GetValue(HintProperty);

    public static void SetDigitsOnly(DependencyObject element, bool value) =>
        element.SetValue(DigitsOnlyProperty, value);

    public static bool GetDigitsOnly(DependencyObject element) =>
        (bool)element.GetValue(DigitsOnlyProperty);

    private static void OnDigitsOnlyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is not DatePicker picker)
            return;

        picker.PreviewTextInput -= OnPreviewTextInput;
        picker.PreviewKeyDown -= OnPreviewKeyDown;

        if (e.NewValue is true)
        {
            picker.PreviewTextInput += OnPreviewTextInput;
            picker.PreviewKeyDown += OnPreviewKeyDown;
        }
    }

    private static void OnPreviewTextInput(
        object sender,
        TextCompositionEventArgs e)
    {
        if (sender is not DatePicker picker ||
            e.OriginalSource is not TextBox textBox)
            return;

        e.Handled = true;

        var digits = ExtractDigits(textBox.Text);
        var selectionStart = textBox.SelectionStart;
        var selectionLength = textBox.SelectionLength;

        var startDigit = CountDigits(textBox.Text, selectionStart);
        var endDigit = CountDigits(
            textBox.Text,
            selectionStart + selectionLength);

        digits = digits.Remove(
            startDigit,
            Math.Max(0, endDigit - startDigit));

        var inserted = ExtractDigits(e.Text);

        if (inserted.Length == 0)
            return;

        var available = DateLength - digits.Length;

        if (available <= 0)
            return;

        if (inserted.Length > available)
            inserted = inserted.Substring(0, available);

        digits = digits.Insert(startDigit, inserted);

        UpdateText(picker, textBox, digits, startDigit + inserted.Length);
    }

    private static void OnPreviewKeyDown(
        object sender,
        KeyEventArgs e)
    {
        if (sender is not DatePicker picker ||
            e.OriginalSource is not TextBox textBox)
            return;

        if (e.Key == Key.V &&
            (Keyboard.Modifiers & ModifierKeys.Control) != 0)
        {
            e.Handled = true;
            HandlePaste(picker, textBox);
            return;
        }

        if (e.Key == Key.Back || e.Key == Key.Delete)
        {
            e.Handled = true;
            HandleDelete(picker, textBox, e.Key == Key.Back);
        }
    }

    private static void HandlePaste(DatePicker picker, TextBox textBox)
    {
        string clipboardText;

        try
        {
            clipboardText = Clipboard.ContainsText()
                ? Clipboard.GetText()
                : string.Empty;
        }
        catch (ExternalException)
        {
            return;
        }

        var inserted = ExtractDigits(clipboardText);

        if (inserted.Length == 0)
            return;

        var digits = ExtractDigits(textBox.Text);

        var start = CountDigits(textBox.Text, textBox.SelectionStart);
        var end = CountDigits(
            textBox.Text,
            textBox.SelectionStart + textBox.SelectionLength);

        digits = digits.Remove(start, Math.Max(0, end - start));

        var available = DateLength - digits.Length;

        if (available <= 0)
            return;

        if (inserted.Length > available)
            inserted = inserted.Substring(0, available);

        digits = digits.Insert(start, inserted);

        UpdateText(picker, textBox, digits, start + inserted.Length);
    }

    private static void HandleDelete(
        DatePicker picker,
        TextBox textBox,
        bool backspace)
    {
        var digits = ExtractDigits(textBox.Text);

        var start = CountDigits(textBox.Text, textBox.SelectionStart);
        var end = CountDigits(
            textBox.Text,
            textBox.SelectionStart + textBox.SelectionLength);

        if (start == end)
        {
            if (backspace && start > 0)
                start--;
            else if (!backspace && end < digits.Length)
                end++;
            else
                return;
        }

        digits = digits.Remove(start, end - start);

        UpdateText(picker, textBox, digits, start);
    }

    private static void UpdateText(
        DatePicker picker,
        TextBox textBox,
        string digits,
        int caretDigitPosition)
    {
        var formatted = FormatDate(digits);

        textBox.Text = formatted;
        textBox.CaretIndex = GetCaretPosition(
            formatted,
            caretDigitPosition);

        if (digits.Length == DateLength &&
            DateTime.TryParseExact(
                formatted,
                "dd/MM/yyyy",
                DateCulture,
                DateTimeStyles.None,
                out var date))
        {
            picker.SelectedDate = date;
        }
        else
        {
            picker.SelectedDate = null;
        }
    }

    private static string FormatDate(string digits)
    {
        if (digits.Length <= 2)
            return digits;

        if (digits.Length <= 4)
            return digits.Insert(2, "/");

        return digits.Insert(2, "/").Insert(5, "/");
    }

    private static int GetCaretPosition(
        string formatted,
        int digitPosition)
    {
        var position = 0;
        var digitsFound = 0;

        while (position < formatted.Length &&
               digitsFound < digitPosition)
        {
            if (char.IsDigit(formatted[position]))
                digitsFound++;

            position++;
        }

        if (position < formatted.Length &&
            formatted[position] == '/' &&
            digitPosition == 2 || position < formatted.Length &&
            formatted[position] == '/' &&
            digitPosition == 4)
        {
            position++;
        }

        return Math.Min(position, formatted.Length);
    }

    private static int CountDigits(string text, int characterPosition)
    {
        var count = 0;
        var limit = Math.Min(characterPosition, text.Length);

        for (var i = 0; i < limit; i++)
        {
            if (char.IsDigit(text[i]))
                count++;
        }

        return count;
    }

    private static string ExtractDigits(string text)
    {
        var result = new StringBuilder();

        foreach (var character in text)
        {
            if (char.IsDigit(character))
                result.Append(character);
        }

        return result.ToString();
    }

    /// <summary>
    /// Checks that text contains only digits and date separators.
    /// </summary>
    public static bool IsDateText(string text)
    {
        foreach (var character in text)
        {
            if (!char.IsDigit(character) &&
                character != '/' &&
                !char.IsPunctuation(character) &&
                !char.IsSeparator(character))
            {
                return false;
            }
        }

        return true;
    }
}
