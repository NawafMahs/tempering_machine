using DaireApplication.Enums;
using DaireApplication.Services.Timers.Interfacase;
using System;
using System.Collections.Concurrent;
using System.Threading;

namespace DaireApplication.Services.Timers.Implementations;

public class TimerManager : ITimerManager
{

    private readonly ConcurrentDictionary<TimerType, Timer?> _timers = new();
    private readonly ConcurrentDictionary<TimerType, TimerState> _timerStates = new();
    private readonly ConcurrentDictionary<TimerType, DateTime> _startTimes = new();

    public void StartTimer(TimerType type, Action callback, int intervalMs = 1000)
    {
        StopTimer(type); // Make sure only one timer is running per type

        var timer = new Timer(_ =>
        {
            callback();
        }, null, 0, intervalMs);

        _timers[type] = timer;
        _timerStates[type] = TimerState.Running;
        _startTimes[type] = DateTime.Now;
    }

    public void StopTimer(TimerType type)
    {
        if (_timers.TryRemove(type, out var timer))
        {
            timer?.Dispose();
        }

        _timerStates[type] = TimerState.Stopped;
        _startTimes.TryRemove(type, out _);
    }

    public bool IsTimerRunning(TimerType type)
    {
        return _timerStates.TryGetValue(type, out var state) && state == TimerState.Running;
    }

    public void StopAllTimers()
    {
        foreach (var type in _timers.Keys)
        {
            StopTimer(type);
        }
    }

    public TimerState GetTimerState(TimerType type)
    {
        return _timerStates.TryGetValue(type, out var state) ? state : TimerState.Stopped;
    }

    public void PauseTimer(TimerType type)
    {
        if (_timers.TryGetValue(type, out var timer))
        {
            timer?.Change(Timeout.Infinite, Timeout.Infinite);
            _timerStates[type] = TimerState.Paused;
        }
    }

    public void ResumeTimer(TimerType type)
    {
        if (_timers.TryGetValue(type, out var timer) &&
            _timerStates.TryGetValue(type, out var state) && state == TimerState.Paused)
        {
            timer?.Change(0, 1000); // Resume with default interval
            _timerStates[type] = TimerState.Running;
        }
    }

    public TimeSpan GetElapsedTime(TimerType type)
    {
        return _startTimes.TryGetValue(type, out var startTime)
            ? DateTime.Now - startTime
            : TimeSpan.Zero;
    }
}
