using DaireApplication.Enums;
using System;

namespace DaireApplication.Services.Timers.Interfacase;

/// <summary>
/// Unified timer service interface that manages all application timers
/// </summary>
public interface IUnifiedTimerService
{
    // Events
    event Action<TimerType>? TimerStarted;
    event Action<TimerType>? TimerStopped;
    event Action<TimerType>? TimerPaused;
    event Action<TimerType>? TimerResumed;

    #region Timer Management

    /// <summary>
    /// Starts a timer with the specified type and callback
    /// </summary>
    void StartTimer(TimerType type, Action callback, int intervalMs = 1000);

    /// <summary>
    /// Stops a specific timer
    /// </summary>
    void StopTimer(TimerType type);

    /// <summary>
    /// Checks if a specific timer is running
    /// </summary>
    bool IsTimerRunning(TimerType type);

    /// <summary>
    /// Stops all timers
    /// </summary>
    void StopAllTimers();

    /// <summary>
    /// Gets the current state of a timer (running/stopped)
    /// </summary>
    TimerState GetTimerState(TimerType type);

    #endregion

    #region Timer State Management

    /// <summary>
    /// Pauses a specific timer
    /// </summary>
    void PauseTimer(TimerType type);

    /// <summary>
    /// Resumes a paused timer
    /// </summary>
    void ResumeTimer(TimerType type);

    /// <summary>
    /// Gets the elapsed time for a specific timer
    /// </summary>
    TimeSpan GetElapsedTime(TimerType type);

    #endregion

    #region Recipe Timer Operations

    /// <summary>
    /// Starts a recipe timer
    /// </summary>
    void StartRecipeTimer(TimerType type, Action callback);

    /// <summary>
    /// Stops a recipe timer
    /// </summary>
    void StopRecipeTimer(TimerType type);

    /// <summary>
    /// Gets the current seconds for a recipe timer
    /// </summary>
    int GetRecipeTimerSeconds(TimerType type);

    /// <summary>
    /// Sets the seconds for a recipe timer
    /// </summary>
    void SetRecipeTimerSeconds(TimerType type, int seconds);

    /// <summary>
    /// Decrements a recipe timer
    /// </summary>
    void DecrementRecipeTimer(TimerType type);

    #endregion

    #region Motor Timer Operations

    /// <summary>
    /// Starts a motor timer
    /// </summary>
    void StartMotorTimer(TimerType type, Action callback);

    /// <summary>
    /// Stops a motor timer
    /// </summary>
    void StopMotorTimer(TimerType type);

    /// <summary>
    /// Gets the current seconds for a motor timer
    /// </summary>
    int GetMotorTimerSeconds(TimerType type);

    /// <summary>
    /// Sets the seconds for a motor timer
    /// </summary>
    void SetMotorTimerSeconds(TimerType type, int seconds);

    #endregion

    #region Utility Methods

    /// <summary>
    /// Resets all timers to their default values
    /// </summary>
    void ResetAllTimers();

    /// <summary>
    /// Pauses all running timers
    /// </summary>
    void PauseAllTimers();

    /// <summary>
    /// Resumes all paused timers
    /// </summary>
    void ResumeAllTimers();

    #endregion
} 