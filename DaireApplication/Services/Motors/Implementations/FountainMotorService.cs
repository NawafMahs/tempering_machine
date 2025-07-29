using Avalonia.Media;
using Avalonia.Threading;
using DaireApplication.DataBase;
using DaireApplication.Enums;
using DaireApplication.Services.Motors.Interfaces;
using DaireApplication.Services.Timers.Interfacase;
using System;
using System.Threading.Tasks;

namespace DaireApplication.Services.Motors.Implementations;

internal class FountainMotorService : IFountainMotorService
{
    private readonly IRecipeTimerService _timerService;
    private readonly MachineTable _machine;
    private readonly ITimerManager _timerManager;
    private int _startFountainMotor = -1;
    private int _startFountainMotorFlashing = -1;
    private int _sendComFountainMotor = -1;

    // Properties to expose state to MainWindow
    public int FountainMotorFlashingState
    {
        get => _startFountainMotorFlashing;
        set
        {
            _startFountainMotorFlashing = value;
        }
    }
    public int FountainMotorCommandState
    {
        get => _sendComFountainMotor;
        set
        {
            _sendComFountainMotor = value;
        }
    }
    public int FountainMotorState
    {
        get => _startFountainMotor;
        set
        {
            _startFountainMotor = value;
        }
    }

    public bool IsFountainMotorOn { get; set ; }

    public FountainMotorService(IRecipeTimerService timerService, MachineTable machine, ITimerManager timerManager)
    {
        _timerService = timerService;
        _machine = machine;
        _timerManager = timerManager;
    }

    public void HandleFountainMotorLogic(
     double comTankTemp,
     double recipeCoolingGoal,
     double tankMaxHeat,
     double warningLimit,
     int startFountainMotor,
     bool checkFountainTMT_PMT,
     Func<int> getFountainDelay,
     Func<Task> FountainCallback,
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
                if (startFountainMotor != 1 && !_timerService.IsFountainTimerRunning)
                {
                    if (_timerService.FountainSeconds == 1)
                    {
                        _timerService.SetFountainSeconds(getFountainDelay());
                    }

                    _timerService.StartFountainTimer(async _ =>
                    {
                        _timerService.DecrementFountainSeconds();

                        _timerService.UpdateUi(async () =>
                        {
                            if (_timerService.FountainSeconds <= 0)
                            {
                                _timerService.StopFountainTimer();
                                _startFountainMotorFlashing = 0;
                                _sendComFountainMotor = 1;

                                await FountainCallback();
                            }
                            else if (_startFountainMotorFlashing == 1)
                            {
                                // Start blinking
                                startBlinkingCallback?.Invoke();
                            }
                        });
                    });
                }
            }
            else if (belowCoolingGoal && startFountainMotor == 1)
            {
                _timerService.StartStopFountainTimer(StopFountainTimerCallback, 5);
                _startFountainMotorFlashing = 1;
                // Start blinking when flashing state changes
                startBlinkingCallback?.Invoke();
            }
            else if (startFountainMotor != 1)
            {
                _sendComFountainMotor = 0;
                _startFountainMotorFlashing = 1;
                // Start blinking when flashing state changes
                startBlinkingCallback?.Invoke();
            }
        });
    }
    public void TurnOnFountainMotor()
    {
        IsFountainMotorOn = true;
        FountainMotorState = 1;
    }
    

    private void FountainTimerCallback(object? state)
    {
        _timerService.DecrementFountainSeconds();

        _timerService.UpdateUi(() =>
        {
            // Update UI delay display here if needed
            if (_timerService.FountainSeconds <= 0)
            {
                _timerService.StopFountainTimer();
                _startFountainMotorFlashing = 0;
                _sendComFountainMotor = 1;

                // Optional unified blinking check
            }
            else
            {
                if (_startFountainMotorFlashing == 1)
                {
                    // Start blinking
                }
            }
        });
    }

    public void StopFountainTimerCallback(object? state)
    {
        //_timerService.DecrementStopFountainSeconds();

        //_timerService.UpdateUi(() =>
        //{
        //    if (_timerService.StopFountainSeconds <= 0)
        //    {
        //        _sendComFountainMotor = 0;
        //        _timerService.StopStopFountainTimer();
        //    }
        //});
    }

    public void StartFountainMotorFlashing()
    {
        _startFountainMotorFlashing = 1;
    }

    public void SendFountainOffCommand()
    {
        _sendComFountainMotor = 0;
    }
    public void StartFountainTimer(Action callback)
    {
        _timerManager.StartTimer(TimerType.Fountain, callback, 1000);
    }

    public void TurnOffFountainMotor()
    {
        _startFountainMotorFlashing = 0;
        _sendComFountainMotor = 0;

        // Stop related timers via timer service
        _timerService.StopTimer(TimerType.Fountain);
    }
    public void StopFountainTimer()
    {
        _timerManager.StopTimer(TimerType.Fountain);
    }

    public void ResetFountainMotorFlashing()
    {
        _startFountainMotorFlashing = 0;
        _sendComFountainMotor = 1;
    }

    public void SetFountainMotorState(int state)
    {
        _startFountainMotor = state;
    }

    public bool ShouldMotorBeRunning(double comTankTemp, double tankMaxHeat, double warningLimit)
    {
        bool inTargetRange = comTankTemp >= tankMaxHeat - warningLimit && comTankTemp <= tankMaxHeat + warningLimit;
        return inTargetRange && _startFountainMotor == 1;
    }
    public void HandleFountainBlinking(Settings settings)
    {
        if (FountainMotorFlashingState == 1)
        {
            var label = settings.FountainSP.Children[1] as Avalonia.Controls.Label;
            var rect = settings.FountainSP.Children[2] as Avalonia.Controls.Shapes.Rectangle;

            if (label != null && rect != null)
            {
                if (label.Content?.ToString() == "OFF")
                {
                    label.Content = "";
                    rect.Fill = Brush.Parse("#00000000"); // Transparent
                }
                else
                {
                    label.Content = "OFF";
                    rect.Fill = Brush.Parse("#FF666666"); // Blinking color
                }
            }
        }
    }
}
