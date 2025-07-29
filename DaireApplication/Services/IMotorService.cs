using System;
using System.Threading.Tasks;

namespace DaireApplication.Services;

public interface IMotorService<TMotorType>
{
    int MotorFlashingState { get; }
    int MotorCommandState { get; }
    int MotorState { get; }

    void HandleMotorLogic(
        double comTankTemp,
        double recipeCoolingGoal,
        double tankMaxHeat,
        double warningLimit,
        int startMotor,
        bool checkTMT_PMT,
        Func<int> getMotorDelay,
        Func<Task> motorCallback,
        Func<object> getContentAreaContent = null,
        Action startBlinkingCallback = null
    );

    void StartMotorFlashing();
    void SendMotorOffCommand();
    void TurnOffMotor();
    void StartMotorTimer(Action callback);
    void StopMotorTimer();
    void ResetMotorFlashing();
    void SetMotorState(int state);
    bool ShouldMotorBeRunning(double comTankTemp, double tankMaxHeat, double warningLimit);
}
