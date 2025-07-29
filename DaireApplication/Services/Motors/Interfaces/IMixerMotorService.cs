using System;
using System.Threading.Tasks;

namespace DaireApplication.Services.Motors.Interfaces;

public interface IMixerMotorService
{
    // Properties to expose state to MainWindow
    int MixerMotorFlashingState { get; set; }
    int MixerMotorCommandState { get; set; }
    int MixerMotorState { get; set; }

    void HandleMixerMotorLogic(
        double comTankTemp,
        double recipeCoolingGoal,
        double tankMaxHeat,
        double warningLimit,
        int startMixerMotor,
        bool checkMixerTMT_PMT,
        Func<int> getMixerDelay,
        Func<Task> mixerCallback,
        Func<object> getContentAreaContent = null,
        Action startBlinkingCallback = null
    );

    void StartMixerMotorFlashing();
    void SendMixerOffCommand();
    void TurnOffMixerMotor();
    void StartMixerTimer(Action callback);
    void StopMixerTimer();
    void ResetMixerMotorFlashing();
    void SetMixerMotorState(int state);
    bool ShouldMotorBeRunning(double comTankTemp, double tankMaxHeat, double warningLimit);
}

