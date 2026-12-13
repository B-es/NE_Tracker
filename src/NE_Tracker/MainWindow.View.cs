
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace NeTracker;

public partial class MainWindow
{
    private void SetListenerButton()
    {
        ListenerButton.Content = Loc.Tr(_listenerEnabled
            ? "Клавиши вкл"
            : "Клавиши выкл");
    }

    private void ShowMessage(string message) =>
        MessageText.Text = Loc.Tr(message);

    private void ShowGame()
    {
        GamePanel.Visibility = Visibility.Visible;
        RegistrationPanel.Visibility = Visibility.Collapsed;
        Loc.Apply(this);
    }

    private void ShowRegistration()
    {
        if (_controller is null) return;

        GamePanel.Visibility = Visibility.Collapsed;
        RegistrationPanel.Visibility = Visibility.Visible;

        DurationText.Text = _controller.TimerText;

        CauseText.Text =
            _controller.Draft is null ||
            string.IsNullOrEmpty(_controller.Draft.CauseSequence)
                ? "—"
                : CauseSequence.ToDisplay(_controller.Draft.CauseSequence);

        RegistrationTitle.Text = Loc.Tr(_controller.Step switch
        {
            RegistrationStep.Stage => "Выберите этап",
            RegistrationStep.Lives => "Сколько дополнительных жизней?",
            RegistrationStep.Causes =>
                _controller.Draft?.ChainConfirmed == true
                    ? "Цепочка подтверждена"
                    : "Введите причины",
            _ => "Регистрация"
        });

        SetStep(_controller.Step);
        UpdateSelectionHighlights();
        SaveButton.IsEnabled = _controller.CanSave;
        Loc.Apply(this);
    }

    private void SetStep(RegistrationStep? step)
    {
        var active = (Brush)FindResource("PanelBrush");
        var idle = (Brush)FindResource("PanelAltBrush");
        var activeText = (Brush)FindResource("AccentBrush");
        var idleText = (Brush)FindResource("MutedBrush");

        Step1.Background = step == RegistrationStep.Stage ? active : idle;
        Step2.Background = step == RegistrationStep.Lives ? active : idle;
        Step3.Background = step == RegistrationStep.Causes ? active : idle;

        Step1Text.Foreground =
            step == RegistrationStep.Stage ? activeText : idleText;
        Step2Text.Foreground =
            step == RegistrationStep.Lives ? activeText : idleText;
        Step3Text.Foreground =
            step == RegistrationStep.Causes ? activeText : idleText;
    }

    private void UpdateSelectionHighlights()
    {
        var draft = _controller?.Draft;
        SetSelected(StagePButton, draft?.Stage == Stage.P);
        SetSelected(StageTButton, draft?.Stage == Stage.T);
        SetSelected(StageSButton, draft?.Stage == Stage.S);
        SetSelected(StageStButton, draft?.Stage == Stage.ST);
        SetSelected(Lives0Button, draft?.ExtraLives == 0);
        SetSelected(Lives1Button, draft?.ExtraLives == 1);
        SetSelected(Lives2Button, draft?.ExtraLives == 2);
        SetSelected(CauseMButton, draft?.CauseSequence.Contains("M") == true);
        SetSelected(CauseOButton, draft?.CauseSequence.Contains("O") == true);
        SetSelected(CauseNButton, draft?.CauseSequence.Contains("N") == true);
    }

    private void SetSelected(Button button, bool selected)
    {
        if (selected)
        {
            button.Background = (Brush)FindResource("AccentBrush");
            button.BorderBrush = (Brush)FindResource("AccentHoverBrush");
            button.Foreground = Brushes.White;
            return;
        }
        button.ClearValue(Control.BackgroundProperty);
        button.ClearValue(Control.BorderBrushProperty);
        button.ClearValue(Control.ForegroundProperty);
    }

    private void UpdateTimer()
    {
        if (_controller is null) return;

        TimerText.Text = _controller.TimerText;

        var running = _controller.Phase == AttemptPhase.Running;

        StateText.Text = Loc.Tr(running ? "ИДЁТ" : "ОСТАНОВЛЕН");
        StateText.Foreground = (Brush)FindResource(
            running ? "AccentBrush" : "MutedBrush");

        TimerRing.Active = running;
        TimerRing.Progress = Math.Min(
            1,
            _controller.Timer.DurationS / 300.0);

        TimerRing.InvalidateVisual();

        if (_controller.Phase == AttemptPhase.Registering)
        {
            DurationText.Text = _controller.TimerText;
        }
    }
}
