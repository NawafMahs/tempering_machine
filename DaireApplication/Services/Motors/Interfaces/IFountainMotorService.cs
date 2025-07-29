using System;
using System.Threading.Tasks;

namespace DaireApplication.Services.Motors.Interfaces;

public interface IFountainMotorService
{
    // Current fountain motor states
    int FountainMotorFlashingState { get; set; }
    int FountainMotorCommandState { get; set; }
    int FountainMotorState { get; set; }
    bool IsFountainMotorOn { get; set; }

    // Logic handler
    void HandleFountainMotorLogic(
        double comTankTemp,
        double recipeCoolingGoal,
        double tankMaxHeat,
        double warningLimit,
        int startFountainMotor,
        bool checkFountainTMT_PMT,
        Func<int> getFountainDelay,
        Func<Task> FountainCallback,
        Func<object> getContentAreaContent = null,
        Action startBlinkingCallback = null
    );

    // New: Handle blinking display like the Mixer
    void HandleFountainBlinking(Settings settings);

    // Blinking & timer controls
    void StartFountainMotorFlashing();
    void ResetFountainMotorFlashing();
    void SendFountainOffCommand();
    void TurnOffFountainMotor();

    void StartFountainTimer(Action callback);
    void StopFountainTimer();

    // Set final state
    void SetFountainMotorState(int state);

    // Validation
    bool ShouldMotorBeRunning(double comTankTemp, double tankMaxHeat, double warningLimit);

    void TurnOnFountainMotor();
}

