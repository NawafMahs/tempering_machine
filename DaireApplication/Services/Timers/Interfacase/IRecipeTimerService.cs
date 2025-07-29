using DaireApplication.Enums;
using System;
using System.Threading;

namespace DaireApplication.Services.Timers.Interfacase;

public interface IRecipeTimerService
{
    int HeatingSeconds { get; }
    bool IsHeatingTimerRunning { get; }
    void SetMixerSeconds(int seconds);
    void StartHeatingTimer(TimerCallback callback, int dueTime = 0, int interval = 1000);
    void StopHeatingTimer();
    void DecrementHeatingSeconds();

    int CoolingSeconds { get; }
    bool IsCoolingTimerRunning { get; }
    void StartCoolingTimer(TimerCallback callback, int dueTime = 0, int interval = 1000);
    void StopCoolingTimer();
    void DecrementCoolingSeconds();

    int PouringSeconds { get; }
    bool IsPouringTimerRunning { get; }
    void StartPouringTimer(TimerCallback callback, int dueTime = 0, int interval = 1000);
    void StopPouringTimer();
    void DecrementPouringSeconds();

    int PedalOffSeconds { get; }
    bool IsPedalOffTimerRunning { get; }
    void StartPedalOffTimer(TimerCallback callback, int dueTime = 0, int interval = 1000);
    void StopPedalOffTimer();
    void DecrementPedalOffSeconds();

    int PedalOnSeconds { get; }
    bool IsPedalOnTimerRunning { get; }
    void StartPedalOnTimer(TimerCallback callback, int dueTime = 0, int interval = 1000);
    void StopPedalOnTimer();
    void DecrementPedalOnSeconds();

    int FountainPauseSeconds { get; }
    bool IsFountainPauseTimerRunning { get; }
    void StartFountainPauseTimer(TimerCallback callback, int dueTime = 0, int interval = 1000);
    void SetFountainSeconds(int seconds);
    void StopFountainPauseTimer();
    void DecrementFountainPauseSeconds();

    int FountainSeconds { get; }
    bool IsFountainTimerRunning { get; }
    void StartFountainTimer(TimerCallback callback, int dueTime = 0, int interval = 1000);
    void StopFountainTimer();
    void DecrementFountainSeconds();

    int MixerSeconds { get; set; }
    bool IsMixerTimerRunning { get; }
    void StartMixerTimer(TimerCallback callback, int dueTime = 0, int interval = 1000);
    void StopMixerTimer();
    void DecrementMixerSeconds();

    int StopMixerSeconds { get; }
    bool IsStopMixerTimerRunning { get; }
    void StartStopMixerTimer(TimerCallback callback, int seconds, int interval = 1000);
    void StopStopMixerTimer();
    void DecrementStopMixerSeconds();

    int StopFountainSeconds { get; }
    bool IsStopFountainTimerRunning { get; }
    void StartStopFountainTimer(TimerCallback callback, int dueTime = 0, int interval = 1000);
    void StopStopFountainTimer();
    void DecrementStopFountainSeconds();

    void ResetAll();
    void UpdateUi(Action uiAction);

    void StopTimer(TimerType type);
}
