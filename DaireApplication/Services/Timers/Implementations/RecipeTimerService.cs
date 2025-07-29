using Avalonia.Threading;
using DaireApplication.DataBase;
using DaireApplication.Enums;
using DaireApplication.Services.Timers.Interfacase;
using System;
using System.Threading;

namespace DaireApplication.Services.Timers.Implementations;
public class RecipeTimerService : IRecipeTimerService
{
    private Timer? heatingTimer;
    private Timer? coolingTimer;
    private Timer? pouringTimer;
    private Timer? pedalOffTimer;
    private Timer? pedalOnTimer;
    private Timer? fountainPauseTimer;
    private Timer? fountainTimer;
    private Timer? mixerTimer;
    private Timer? stopMixerTimer;
    private Timer? stopFountainTimer;
    private Timer? unifiedBlinkingTimer;

    private readonly MachineTable _machine;

    public int HeatingSeconds { get; private set; }
    public int CoolingSeconds { get; private set; }
    public int PouringSeconds { get; private set; }
    public int PedalOffSeconds { get; private set; }
    public int PedalOnSeconds { get; private set; }
    public int FountainPauseSeconds { get; private set; }
    public int FountainSeconds { get; private set; }
    public int MixerSeconds { get; set; }
    public int StopMixerSeconds { get; private set; }
    public int StopFountainSeconds { get; private set; }

    public RecipeTimerService(MachineTable machine)
    {
        _machine = machine;

        HeatingSeconds = _machine.HeatingDelay;
        CoolingSeconds = _machine.CoolingDelay;
        PouringSeconds = _machine.PouringDelay;
        FountainPauseSeconds = 10;
        FountainSeconds = 1;
        MixerSeconds = 1;
        StopMixerSeconds = 0;
        StopFountainSeconds = 0;
    }

    private void StopTimer(ref Timer? timer)
    {
        if (timer != null)
        {
            timer.Change(Timeout.Infinite, Timeout.Infinite);
            timer.Dispose();
            timer = null;
        }
    }

    public void ResetAll()
    {
        StopTimer(ref heatingTimer);
        HeatingSeconds = _machine.HeatingDelay;

        StopTimer(ref coolingTimer);
        CoolingSeconds = _machine.CoolingDelay;

        StopTimer(ref pouringTimer);
        PouringSeconds = _machine.PouringDelay;

        StopTimer(ref pedalOffTimer);
        PedalOffSeconds = 0;

        StopTimer(ref pedalOnTimer);
        PedalOnSeconds = 0;

        StopTimer(ref fountainPauseTimer);
        FountainPauseSeconds = 10;

        StopTimer(ref fountainTimer);
        FountainSeconds = 1;

        StopTimer(ref mixerTimer);
        MixerSeconds = 1;

        StopTimer(ref stopMixerTimer);
        StopMixerSeconds = 0;

        StopTimer(ref stopFountainTimer);
        StopFountainSeconds = 0;

        StopTimer(ref unifiedBlinkingTimer);
    }

    public void UpdateUi(Action uiAction)
    {
        Dispatcher.UIThread.Post(uiAction);
    }

    // ---- Timer Helpers ---- //

    public bool IsHeatingTimerRunning => heatingTimer != null;
    public void SetMixerSeconds(int seconds)
    {
        MixerSeconds = seconds;
    }
    public void SetFountainSeconds(int seconds)
    {
        MixerSeconds = seconds;
    }
    public void StartHeatingTimer(TimerCallback callback, int dueTime = 0, int interval = 1000)
        => heatingTimer = new Timer(callback, null, dueTime, interval);
    public void StopHeatingTimer() => StopTimer(ref heatingTimer);
    public void DecrementHeatingSeconds() => HeatingSeconds = Math.Max(0, HeatingSeconds - 1);

    public bool IsCoolingTimerRunning => coolingTimer != null;
    public void StartCoolingTimer(TimerCallback callback, int dueTime = 0, int interval = 1000)
        => coolingTimer = new Timer(callback, null, dueTime, interval);
    public void StopCoolingTimer() => StopTimer(ref coolingTimer);
    public void DecrementCoolingSeconds() => CoolingSeconds = Math.Max(0, CoolingSeconds - 1);

    public bool IsPouringTimerRunning => pouringTimer != null;
    public void StartPouringTimer(TimerCallback callback, int dueTime = 0, int interval = 1000)
        => pouringTimer = new Timer(callback, null, dueTime, interval);
    public void StopPouringTimer() => StopTimer(ref pouringTimer);
    public void DecrementPouringSeconds() => PouringSeconds = Math.Max(0, PouringSeconds - 1);

    public bool IsPedalOffTimerRunning => pedalOffTimer != null;
    public void StartPedalOffTimer(TimerCallback callback, int dueTime = 0, int interval = 1000)
        => pedalOffTimer = new Timer(callback, null, dueTime, interval);
    public void StopPedalOffTimer() => StopTimer(ref pedalOffTimer);
    public void DecrementPedalOffSeconds() => PedalOffSeconds = Math.Max(0, PedalOffSeconds - 1);

    public bool IsPedalOnTimerRunning => pedalOnTimer != null;
    public void StartPedalOnTimer(TimerCallback callback, int dueTime = 0, int interval = 1000)
        => pedalOnTimer = new Timer(callback, null, dueTime, interval);
    public void StopPedalOnTimer() => StopTimer(ref pedalOnTimer);
    public void DecrementPedalOnSeconds() => PedalOnSeconds = Math.Max(0, PedalOnSeconds - 1);

    public bool IsFountainPauseTimerRunning => fountainPauseTimer != null;
    public void StartFountainPauseTimer(TimerCallback callback, int dueTime = 0, int interval = 1000)
        => fountainPauseTimer = new Timer(callback, null, dueTime, interval);
    public void StopFountainPauseTimer() => StopTimer(ref fountainPauseTimer);
    public void DecrementFountainPauseSeconds() => FountainPauseSeconds = Math.Max(0, FountainPauseSeconds - 1);

    public bool IsFountainTimerRunning => fountainTimer != null;
    public void StartFountainTimer(TimerCallback callback, int dueTime = 0, int interval = 1000)
        => fountainTimer = new Timer(callback, null, dueTime, interval);
    public void StopFountainTimer() => StopTimer(ref fountainTimer);
    public void DecrementFountainSeconds() => FountainSeconds = Math.Max(0, FountainSeconds - 1);

    public bool IsMixerTimerRunning => mixerTimer != null;
    public void StartMixerTimer(TimerCallback callback, int dueTime = 0, int interval = 1000)
        => mixerTimer = new Timer(callback, null, dueTime, interval);
    public void StopMixerTimer() => StopTimer(ref mixerTimer);
    public void DecrementMixerSeconds() => MixerSeconds = Math.Max(0, MixerSeconds - 1);

    public bool IsStopMixerTimerRunning => stopMixerTimer != null;
    public void StartStopMixerTimer(TimerCallback callback, int seconds, int interval = 1000)
    {
        StopMixerSeconds = seconds;
        stopMixerTimer = new Timer(callback, null, 0, interval);
    }
    public void StopStopMixerTimer() => StopTimer(ref stopMixerTimer);
    public void DecrementStopMixerSeconds() => StopMixerSeconds = Math.Max(0, StopMixerSeconds - 1);

    public bool IsStopFountainTimerRunning => stopFountainTimer != null;
    public void StartStopFountainTimer(TimerCallback callback, int dueTime = 0, int interval = 1000)
        => stopFountainTimer = new Timer(callback, null, dueTime, interval);
    public void StopStopFountainTimer() => StopTimer(ref stopFountainTimer);
    public void DecrementStopFountainSeconds() => StopFountainSeconds = Math.Max(0, StopFountainSeconds - 1);

    public void StopTimer(TimerType type)
    {
        switch (type)
        {
            case TimerType.Mixer:
                StopMixerTimer();
                break;
            case TimerType.Heating:
                StopHeatingTimer();
                break;
            case TimerType.Cooling:
                StopCoolingTimer();
                break;
            case TimerType.Pouring:
                StopPouringTimer();
                break;
            case TimerType.PedalOn:
                StopPedalOnTimer();
                break;
            case TimerType.PedalOff:
                StopPedalOffTimer();
                break;
            case TimerType.Fountain:
                StopFountainTimer();
                break;
            case TimerType.FountainPause:
                StopFountainPauseTimer();
                break;
            case TimerType.StopMixer:
                StopStopMixerTimer();
                break;
            case TimerType.StopFountain:
                StopStopFountainTimer();
                break;
            default:
                break;
        }
    }

}
