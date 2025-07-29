using DaireApplication.DataBase;
using DaireApplication.Enums;
using DaireApplication.Services.Timers.Interfacase;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DaireApplication.Services.Timers.Implementations;

/// <summary>
/// Unified timer service that manages all application timers
/// </summary>
public class UnifiedTimerService : IUnifiedTimerService
{
    private readonly ITimerManager _timerManager;
    private readonly MachineTable _machine;
    
    // Timer seconds tracking
    private readonly Dictionary<TimerType, int> _timerSeconds = new();
    
    // Events
    public event Action<TimerType>? TimerStarted;
    public event Action<TimerType>? TimerStopped;
    public event Action<TimerType>? TimerPaused;
    public event Action<TimerType>? TimerResumed;

    public UnifiedTimerService(ITimerManager timerManager, MachineTable machine)
    {
        _timerManager = timerManager;
        _machine = machine;
        InitializeTimerSeconds();
    }
    public UnifiedTimerService()
    {
        
    }

    private void InitializeTimerSeconds()
    {
        // Initialize recipe timers with machine defaults
        _timerSeconds[TimerType.Heating] = _machine?.HeatingDelay ?? 0;
        _timerSeconds[TimerType.Cooling] = _machine?.CoolingDelay ?? 0;
        _timerSeconds[TimerType.Pouring] = _machine?.PouringDelay ?? 0;
        
        // Initialize other timers with defaults
        _timerSeconds[TimerType.FountainPause] = 10;
        _timerSeconds[TimerType.Fountain] = 1;
        _timerSeconds[TimerType.Mixer] = 1;
        _timerSeconds[TimerType.PreMixer] = 1;
        _timerSeconds[TimerType.PedalOff] = 0;
        _timerSeconds[TimerType.PedalOn] = 0;
        _timerSeconds[TimerType.StopFountain] = 0;
        _timerSeconds[TimerType.StopMixer] = 0;
        _timerSeconds[TimerType.NoChoiceChosen] = 0;
        _timerSeconds[TimerType.UnifiedBlinking] = 0;
    }

    #region Timer Management

    public void StartTimer(TimerType type, Action callback, int intervalMs = 1000)
    {
        if (_timerManager != null)
        {
            _timerManager.StartTimer(type, callback, intervalMs);
            TimerStarted?.Invoke(type);
        }
        else
        {
            System.Diagnostics.Debug.WriteLine($"Warning: TimerManager is null when trying to start timer {type}");
        }
    }

    public void StopTimer(TimerType type)
    {
        if (_timerManager != null)
        {
            _timerManager.StopTimer(type);
            TimerStopped?.Invoke(type);
        }
        else
        {
            // Log warning when timer manager is null
            System.Diagnostics.Debug.WriteLine($"Warning: TimerManager is null when trying to stop timer {type}");
        }
    }

    public bool IsTimerRunning(TimerType type)
    {
        return _timerManager?.IsTimerRunning(type) ?? false;
    }

    public void StopAllTimers()
    {
        if (_timerManager != null)
        {
            _timerManager.StopAllTimers();
            foreach (TimerType timerType in Enum.GetValues(typeof(TimerType)))
            {
                TimerStopped?.Invoke(timerType);
            }
        }
        else
        {
            System.Diagnostics.Debug.WriteLine("Warning: TimerManager is null when trying to stop all timers");
        }
    }

    public TimerState GetTimerState(TimerType type)
    {
        return _timerManager?.GetTimerState(type) ?? TimerState.Stopped;
    }

    #endregion

    #region Timer State Management

    public void PauseTimer(TimerType type)
    {
        if (_timerManager != null)
        {
            _timerManager.PauseTimer(type);
            TimerPaused?.Invoke(type);
        }
        else
        {
            System.Diagnostics.Debug.WriteLine($"Warning: TimerManager is null when trying to pause timer {type}");
        }
    }

    public void ResumeTimer(TimerType type)
    {
        if (_timerManager != null)
        {
            _timerManager.ResumeTimer(type);
            TimerResumed?.Invoke(type);
        }
        else
        {
            System.Diagnostics.Debug.WriteLine($"Warning: TimerManager is null when trying to resume timer {type}");
        }
    }

    public TimeSpan GetElapsedTime(TimerType type)
    {
        return _timerManager?.GetElapsedTime(type) ?? TimeSpan.Zero;
    }

    #endregion

    #region Recipe Timer Operations

    public void StartRecipeTimer(TimerType type, Action callback)
    {
        if (IsRecipeTimer(type))
        {
            StartTimer(type, callback);
        }
    }

    public void StopRecipeTimer(TimerType type)
    {
        if (IsRecipeTimer(type))
        {
            StopTimer(type);
        }
    }

    public int GetRecipeTimerSeconds(TimerType type)
    {
        return _timerSeconds.ContainsKey(type) ? _timerSeconds[type] : 0;
    }

    public void SetRecipeTimerSeconds(TimerType type, int seconds)
    {
        if (_timerSeconds.ContainsKey(type))
        {
            _timerSeconds[type] = Math.Max(0, seconds);
        }
    }

    public void DecrementRecipeTimer(TimerType type)
    {
        if (_timerSeconds.ContainsKey(type))
        {
            _timerSeconds[type] = Math.Max(0, _timerSeconds[type] - 1);
        }
    }

    private bool IsRecipeTimer(TimerType type)
    {
        return type == TimerType.Heating || type == TimerType.Cooling || type == TimerType.Pouring;
    }

    #endregion

    #region Motor Timer Operations

    public void StartMotorTimer(TimerType type, Action callback)
    {
        if (IsMotorTimer(type))
        {
            StartTimer(type, callback);
        }
    }

    public void StopMotorTimer(TimerType type)
    {
        if (IsMotorTimer(type))
        {
            StopTimer(type);
        }
    }

    public int GetMotorTimerSeconds(TimerType type)
    {
        return _timerSeconds.ContainsKey(type) ? _timerSeconds[type] : 0;
    }

    public void SetMotorTimerSeconds(TimerType type, int seconds)
    {
        if (_timerSeconds.ContainsKey(type))
        {
            _timerSeconds[type] = Math.Max(0, seconds);
        }
    }

    private bool IsMotorTimer(TimerType type)
    {
        return type == TimerType.Mixer || type == TimerType.Fountain || type == TimerType.PreMixer ||
               type == TimerType.StopMixer || type == TimerType.StopFountain;
    }

    #endregion

    #region Utility Methods

    public void ResetAllTimers()
    {
        StopAllTimers();
        
        // Reset recipe timers to machine defaults
        _timerSeconds[TimerType.Heating] = _machine?.HeatingDelay ?? 0;
        _timerSeconds[TimerType.Cooling] = _machine?.CoolingDelay ?? 0;
        _timerSeconds[TimerType.Pouring] = _machine?.PouringDelay ?? 0;
        
        // Reset other timers to defaults
        _timerSeconds[TimerType.FountainPause] = 10;
        _timerSeconds[TimerType.Fountain] = 1;
        _timerSeconds[TimerType.Mixer] = 1;
        _timerSeconds[TimerType.PreMixer] = 1;
        _timerSeconds[TimerType.PedalOff] = 0;
        _timerSeconds[TimerType.PedalOn] = 0;
        _timerSeconds[TimerType.StopFountain] = 0;
        _timerSeconds[TimerType.StopMixer] = 0;
        _timerSeconds[TimerType.NoChoiceChosen] = 0;
        _timerSeconds[TimerType.UnifiedBlinking] = 0;
    }

    public void PauseAllTimers()
    {
        foreach (TimerType timerType in Enum.GetValues(typeof(TimerType)))
        {
            if (IsTimerRunning(timerType))
            {
                PauseTimer(timerType);
            }
        }
    }

    public void ResumeAllTimers()
    {
        foreach (TimerType timerType in Enum.GetValues(typeof(TimerType)))
        {
            if (GetTimerState(timerType) == TimerState.Paused)
            {
                ResumeTimer(timerType);
            }
        }
    }

    #endregion
} 