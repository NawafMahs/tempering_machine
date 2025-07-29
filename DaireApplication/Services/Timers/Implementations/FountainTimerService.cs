using DaireApplication.Services.Timers.Interfacase;
using System;

namespace DaireApplication.Services.Timers.Implementations;
/// <summary>
/// Manages fountain operation timers for temperature-controlled systems.
/// Implements <see cref="IFountainTimerService"/> for fountain control operations.
/// Handles both fountain activation and deactivation sequences based on temperature thresholds.
/// </summary>
internal class FountainTimerService : IFountainTimerService
{
    public FountainTimerService()
    {
        
    }
    private int _fountainSeconds;
    private int _stopFountainSeconds;

    /// <summary>
    /// Gets or sets the countdown duration for fountain activation (seconds)
    /// </summary>
    public int FountainSeconds
    {
        get => _fountainSeconds;
        set => _fountainSeconds = value;
    }

    /// <summary>
    /// Gets or sets the countdown duration for fountain deactivation (seconds)
    /// </summary>
    public int StopFountainSeconds
    {
        get => _stopFountainSeconds;
        set => _stopFountainSeconds = value;
    }

    /// <summary>
    /// Processes fountain activation timer ticks
    /// </summary>
    /// <param name="comPumpTemp">Current pump temperature</param>
    /// <param name="recipeCoolingGoal">Target cooling temperature</param>
    /// <param name="pumbDelay">Visual alert threshold (seconds)</param>
    /// <param name="startFountainMotorFlashing">Blinking state (passed by reference)</param>
    /// <param name="updateFountainDelayDisplay">UI update callback (seconds, visibility)</param>
    /// <param name="stopUnifiedBlinkingTimer">Action to stop blinking timer</param>
    /// <param name="startUnifiedBlinkingTimer">Action to start blinking timer</param>
    /// <param name="stopFountainTimer">Action to stop fountain timer</param>
    /// <param name="isRecipeRunningAndNotPaused">Recipe status checker</param>
    /// <param name="startPumbOn">Pump activation action</param>
    /// <param name="isPedalActive">Pedal status checker</param>
    /// <param name="pedalMotorOn">Action to enable pedal motor</param>
    /// <param name="pedalMotorOff">Action to disable pedal motor</param>
    /// <remarks>
    /// Behavior:
    /// 1. Counts down when temperature within 3°C of target
    /// 2. At expiration:
    ///    - Updates UI and stops timers
    ///    - Activates pump
    ///    - Manages pedal motor based on current state
    ///    - Stops blinking if conditions met
    /// 3. Shows countdown and blinking when time <= pump delay
    /// </remarks>
    public void FountainTimerTick(
        float comPumpTemp,
        float recipeCoolingGoal,
        int pumbDelay,
        ref int startFountainMotorFlashing,
        Action<int, bool> updateFountainDelayDisplay,
        Action stopUnifiedBlinkingTimer,
        Action startUnifiedBlinkingTimer,
        Action stopFountainTimer,
        Func<bool> isRecipeRunningAndNotPaused,
        Action startPumbOn,
        Func<bool> isPedalActive,
        Action pedalMotorOn,
        Action pedalMotorOff)
    {
        // Count down only when close to target temperature
        if (comPumpTemp >= recipeCoolingGoal - 3)
        {
            _fountainSeconds--;
        }

        // Handle timer expiration
        if (_fountainSeconds <= 0)
        {
            // Update UI and control state
            updateFountainDelayDisplay(0, false);
            stopFountainTimer();
            startFountainMotorFlashing = 0;
            startPumbOn();

            // Conditionally stop blinking timer
            if (startFountainMotorFlashing == 0 && !isPedalActive())
            {
                stopUnifiedBlinkingTimer();
            }

            // Manage pedal motor based on recipe state
            if (isRecipeRunningAndNotPaused())
            {
                if (isPedalActive())
                    pedalMotorOff();
                else
                    pedalMotorOn();
            }

            return;
        }

        // Final countdown phase handling
        if (_fountainSeconds <= pumbDelay)
        {
            // Show visible countdown
            updateFountainDelayDisplay(_fountainSeconds, true);

            // Start blinking alert if enabled
            if (startFountainMotorFlashing == 1)
            {
                startUnifiedBlinkingTimer();
            }
        }
    }

    /// <summary>
    /// Processes fountain deactivation timer ticks
    /// </summary>
    /// <param name="comPumpTemp">Current pump temperature</param>
    /// <param name="recipeCoolingGoal">Target cooling temperature</param>
    /// <param name="stopFountainTimer">Action to stop this timer</param>
    /// <param name="resetSendComFountainMotor">Action to reset motor control</param>
    /// <param name="stopFountainSeconds">Countdown reference (passed by reference)</param>
    /// <remarks>
    /// Behavior:
    /// 1. Counts down when temperature is 3°C+ below target
    /// 2. At expiration:
    ///    - Resets fountain motor control
    ///    - Stops timer
    /// </remarks>
    public void StopFountainTimerTick(
        float comPumpTemp,
        float recipeCoolingGoal,
        Action stopFountainTimer,
        Action resetSendComFountainMotor,
        ref int stopFountainSeconds)
    {
        // Count down only when sufficiently below target
        if (comPumpTemp <= recipeCoolingGoal - 3)
        {
            stopFountainSeconds--;
        }

        // Handle timer expiration
        if (stopFountainSeconds <= 0)
        {
            resetSendComFountainMotor();
            stopFountainTimer();
        }
    }
}

