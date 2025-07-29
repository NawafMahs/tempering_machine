using Avalonia.Threading;
using DaireApplication;
using DaireApplication.DataBase;
using DaireApplication.Enums;
using DaireApplication.Services.Motors.Interfaces;
using DaireApplication.Services.Timers.Implementations;
using DaireApplication.Services.Timers.Interfacase;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DaireApplication.Services.Motors.Implementations;

public class MixerMotorService : IMixerMotorService
{
    private readonly IRecipeTimerService _timerService;
    private readonly MachineTable _machine;
    private readonly ITimerManager _timerManager;
    private int _startMixerMotor = -1;
    private int _startMixerMotorFlashing = -1;
    private int _sendComMixerMotor = -1;

    // Properties to expose state to MainWindow
    public int MixerMotorFlashingState
    {
        get => _startMixerMotorFlashing;
        set
        {
            _startMixerMotorFlashing = value;
        }
    }
    public int MixerMotorCommandState
    {
        get => _sendComMixerMotor;
        set
        {
            _sendComMixerMotor = value;
        }
    }
    public int MixerMotorState
    {
        get => _startMixerMotor;
        set
        {
            _startMixerMotor = value;
        }
    }

    public MixerMotorService(IRecipeTimerService timerService, MachineTable machine, ITimerManager timerManager)
    {
        _timerService = timerService;
        _machine = machine;
        _timerManager = timerManager;
    }

    public void HandleMixerMotorLogic(
     double comTankTemp,
     double recipeCoolingGoal,
     double tankMaxHeat,
     double warningLimit,
     int startMixerMotor,
     bool checkMixerTMT_PMT,
     Func<int> getMixerDelay,
     Func<Task> mixerCallback,
     Func<object> getContentAreaContent = null,
     Action startBlinkingCallback = null)
    {
        Dispatcher.UIThread.Post(async () =>
        {
            // Get recipe goals from Settings content if available
            double currentRecipeCoolingGoal = recipeCoolingGoal;
            if (getContentAreaContent != null)
            {
                var content = getContentAreaContent();
                if (content is Settings result)
                {
                    currentRecipeCoolingGoal = result._recipeTable.CoolingGoal;
                }
            }

            bool inTargetRange = comTankTemp >= tankMaxHeat - warningLimit && comTankTemp <= tankMaxHeat + warningLimit;
            bool belowCoolingGoal = comTankTemp <= currentRecipeCoolingGoal - 3;

            if (inTargetRange)
            {
                if (startMixerMotor != 1 && !_timerService.IsMixerTimerRunning)
                {
                    if (_timerService.MixerSeconds == 1)
                    {
                        _timerService.SetMixerSeconds(getMixerDelay());
                    }

                    _timerService.StartMixerTimer(async _ =>
                    {
                        _timerService.DecrementMixerSeconds();

                        _timerService.UpdateUi(async () =>
                        {
                            if (_timerService.MixerSeconds <= 0)
                            {
                                _timerService.StopMixerTimer();
                                _startMixerMotorFlashing = 0;
                                _sendComMixerMotor = 1;

                                await mixerCallback();
                            }
                            else if (_startMixerMotorFlashing == 1)
                            {
                                // Start blinking
                                startBlinkingCallback?.Invoke();
                            }
                        });
                    });
                }
            }
            else if (belowCoolingGoal && startMixerMotor == 1)
            {
                _timerService.StartStopMixerTimer(StopMixerTimerCallback, 5);
                _startMixerMotorFlashing = 1;
                // Start blinking when flashing state changes
                startBlinkingCallback?.Invoke();
            }
            else if (startMixerMotor != 1)
            {
                _sendComMixerMotor = 0;
                _startMixerMotorFlashing = 1;
                // Start blinking when flashing state changes
                startBlinkingCallback?.Invoke();
            }
        });
    }

    private void MixerTimerCallback(object? state)
    {
        _timerService.DecrementMixerSeconds();

        _timerService.UpdateUi(() =>
        {
            // Update UI delay display here if needed
            if (_timerService.MixerSeconds <= 0)
            {
                _timerService.StopMixerTimer();
                _startMixerMotorFlashing = 0;
                _sendComMixerMotor = 1;

                // Optional unified blinking check
            }
            else
            {
                if (_startMixerMotorFlashing == 1)
                {
                    // Start blinking
                }
            }
        });
    }

    public void StopMixerTimerCallback(object? state)
    {
        //_timerService.DecrementStopMixerSeconds();

        //_timerService.UpdateUi(() =>
        //{
        //    if (_timerService.StopMixerSeconds <= 0)
        //    {
        //        _sendComMixerMotor = 0;
        //        _timerService.StopStopMixerTimer();
        //    }
        //});
    }

    public void StartMixerMotorFlashing()
    {
        _startMixerMotorFlashing = 1;
    }

    public void SendMixerOffCommand()
    {
        _sendComMixerMotor = 0;
    }
    public void StartMixerTimer(Action callback)
    {
        _timerManager.StartTimer(TimerType.Mixer, callback, 1000);
    }

    public void TurnOffMixerMotor()
    {
        _startMixerMotorFlashing = 0;
        _sendComMixerMotor = 0;

        // Stop related timers via timer service
        _timerService.StopTimer(TimerType.Mixer);
    }
    public void StopMixerTimer()
    {
        _timerManager.StopTimer(TimerType.Mixer);
    }

    public void ResetMixerMotorFlashing()
    {
        _startMixerMotorFlashing = 0;
        _sendComMixerMotor = 1;
    }

    public void SetMixerMotorState(int state)
    {
        _startMixerMotor = state;
    }

    public bool ShouldMotorBeRunning(double comTankTemp, double tankMaxHeat, double warningLimit)
    {
        bool inTargetRange = comTankTemp >= tankMaxHeat - warningLimit && comTankTemp <= tankMaxHeat + warningLimit;
        return inTargetRange && _startMixerMotor == 1;
    }
}
