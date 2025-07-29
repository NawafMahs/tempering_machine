using System;

namespace DaireApplication.Services.Timers.Interfacase;

public interface IFountainTimerService
{
    int FountainSeconds { get; set; }
    int StopFountainSeconds { get; set; }

    /// <summary>
    /// Call this method on each fountain timer tick.
    /// It manages countdown, firing callbacks to update UI or trigger actions.
    /// </summary>
    /// <param name="comPumpTemp"></param>
    /// <param name="recipeCoolingGoal"></param>
    /// <param name="pumbDelay"></param>
    /// <param name="startFountainMotorFlashing">Passed by reference to allow updates.</param>
    /// <param name="updateFountainDelayDisplay">Callback to update UI delay display (seconds, isVisible).</param>
    /// <param name="stopUnifiedBlinkingTimer">Callback to stop unified blinking timer.</param>
    /// <param name="startUnifiedBlinkingTimer">Callback to start unified blinking timer.</param>
    /// <param name="stopFountainTimer">Callback to stop the fountain timer.</param>
    /// <param name="isRecipeRunningAndNotPaused">Func to check if recipe is running and not paused.</param>
    /// <param name="startPumbOn">Callback to start PumbOn state.</param>
    /// <param name="isPedalActive">Func to check if pedal is active.</param>
    /// <param name="pedalMotorOn">Callback to turn pedal motor on.</param>
    /// <param name="pedalMotorOff">Callback to turn pedal motor off.</param>
    void FountainTimerTick(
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
        Action pedalMotorOff);

    /// <summary>
    /// Call this method on each stop fountain timer tick.
    /// </summary>
    /// <param name="comPumpTemp"></param>
    /// <param name="recipeCoolingGoal"></param>
    /// <param name="stopFountainTimer">Callback to stop the fountain timer.</param>
    /// <param name="resetSendComFountainMotor">Callback to reset sendComFountainMotor flag.</param>
    /// <param name="stopFountainSeconds">Passed by reference to allow updates.</param>
    void StopFountainTimerTick(
        float comPumpTemp,
        float recipeCoolingGoal,
        Action stopFountainTimer,
        Action resetSendComFountainMotor,
        ref int stopFountainSeconds);
}
