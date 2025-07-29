using Avalonia.Controls;
using Avalonia.Media;
using DaireApplication.DataBase;
using DaireApplication.Enums;
using DaireApplication.Helpers;
using DaireApplication.Services.Motors.Interfaces;
using DaireApplication.Services.Timers.Interfacase;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DaireApplication.Services;

public class MotorBlinkingService : IMotorBlinkingService
{
    private bool isBlinkingVisible = true;
    private bool isMixerBlinkingVisible = true;
    private readonly Dictionary<TimerType, bool> _blinkingStates = new();

    private readonly IUnifiedTimerService _timerService;
    private readonly IMixerMotorService _mixerService;
    private readonly MachineTable _machine;
    private readonly IFountainMotorService _fountainService;

    public MotorBlinkingService(
        IUnifiedTimerService timerService,
        IMixerMotorService mixerService,
        MachineTable machine,
        IFountainMotorService fountainService)
    {
        _timerService = timerService;
        _mixerService = mixerService;
        _machine = machine;
        _fountainService = fountainService;
    }

    public void ToggleBlinkingVisibility()
    {
        isBlinkingVisible = !isBlinkingVisible;
        Logger.Info($"[Blinking] Visibility: {isBlinkingVisible}");
    }

    public Task HandleUnifiedBlinking(Settings settings)
    {
        ToggleBlinkingVisibility();

        // Only update motor delay for mixer if it's actually blinking
        // This prevents interference with temperature display when mixer is OFF
        if (_mixerService.MixerMotorFlashingState == 1)
        {
            UpdateMotorDelay(settings, TimerType.Mixer, _machine.MixerDelay);
        }
        if (_fountainService.FountainMotorFlashingState== 1)
        {
            UpdateMotorDelay(settings, TimerType.Fountain, _machine.MixerDelay);
        }
        // UpdateMotorDelay(settings, TimerType.Fountain, _machine.FountainDelay);
        //UpdateMotorDelay(settings, TimerType.PedalOn, _machine.PedalDelay);

        HandleButtonTextBlinking(settings);
        return Task.CompletedTask;
    }

    public void UpdateMotorDelay(Settings settings, TimerType type, int delay)
    {
        int currentSeconds = _timerService.GetRecipeTimerSeconds(type);

        var flashing = type switch
        {
            TimerType.Mixer => _mixerService.MixerMotorFlashingState == 1,
            TimerType.Fountain => _fountainService.FountainMotorFlashingState == 1,
            _ => false
        };

        if (flashing)
        {
            if (currentSeconds <= delay && currentSeconds > 0)
            {
                // For mixer and fountain, don't make the temperature display blink when they're in OFF state
                // Keep them visible and stable
                if (type == TimerType.Mixer || type == TimerType.Fountain)
                {
                    settings.ShowMotorDelay(type, true); // Always show, don't blink
                }
                else
                {
                    settings.ShowMotorDelay(type, isBlinkingVisible);
                }
            }
            else
            {
                settings.HideMotorDelay(type);
            }
        }
    }

    public void HandleButtonTextBlinking(Settings settings)
    {
        //settings.mixerBtn.Opacity = settings.mixerBtn.Opacity == 1 ? 0.4 : 1;
        if (_mixerService.MixerMotorFlashingState == 1)
        {
            BlinkMotorButtonText(settings.MixerSP, TimerType.Mixer);
        }

        if (_fountainService.FountainMotorFlashingState == 1)
        {
            BlinkMotorButtonText(settings.FountainSP, TimerType.Fountain);
        }
    }

    public void BlinkMotorButtonText(Panel motorPanel, TimerType motorType, int labelIndex = 1, int rectIndex = 2, Brush textColor = null, string passiveColor = "#666666")
    {
        if (motorPanel == null)
        {
            Logger.Info($"[Blinking] Panel for {motorType} is null");
            return;
        }

        if (!_blinkingStates.ContainsKey(motorType))
            _blinkingStates[motorType] = true;

        _blinkingStates[motorType] = !_blinkingStates[motorType];
        bool isVisible = _blinkingStates[motorType];

        Label label = motorPanel.Children.ElementAtOrDefault(labelIndex) as Label;
        var rect = motorPanel.Children.ElementAtOrDefault(rectIndex) as Avalonia.Controls.Shapes.Rectangle;

        if (label != null)
        {
            label.Foreground = isVisible
                ? (textColor ?? ColorConstants.PrimaryTextBrush)
                : Brushes.Transparent;
        }

        if (rect != null)
        {
            rect.IsVisible = true;
            rect.Fill = Brush.Parse(passiveColor);
        }

        Logger.Info($"[Blinking] {motorType} text visibility toggled to: {isVisible}");
    }



    public void BlinkFountain(Settings settings)
    {
        // Similar logic for Fountain button text
    }

    public void BlinkMixer(Settings settings)
    {
        throw new System.NotImplementedException();
    }
}

