using DaireApplication.Enums;
using System;

namespace DaireApplication.Services.Timers.Interfacase;

public interface ITimerManager
{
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
}

/// <summary>
/// Represents the state of a timer
/// </summary>
public enum TimerState
{
    Stopped,
    Running,
    Paused
}
