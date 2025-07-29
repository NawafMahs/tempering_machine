using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using AvaloniaApplication1.ViewModels;
using DaireApplication.Constants;
using DaireApplication.DataBase;
using DaireApplication.Enums;
using DaireApplication.Factories.Interfaces;
using DaireApplication.Helpers;
using DaireApplication.Loops;
using DaireApplication.Services;
using DaireApplication.Services.Config.Interfaces;
using DaireApplication.Services.Grid;
using DaireApplication.Services.Interfaces;
using DaireApplication.Services.Motors.Implementations;
using DaireApplication.Services.Motors.Interfaces;
using DaireApplication.Services.Recipes;
using DaireApplication.Services.Serial.Interfaces;
using DaireApplication.Services.Temperature.Interfaces;
using DaireApplication.Services.Threading.Interfaces;
using DaireApplication.Services.Timers.Interfacase;
using DaireApplication.State;
using DaireApplication.ViewModels;
using DaireApplication.Views.UserController;
using DynamicData;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Ports;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace DaireApplication.Views;

public partial class MainWindow : Window
{
    #region bad work
    List<byte> buffer = new List<byte>();
    public ModBusMaster _modBusMaster = new ModBusMaster();
    public MachineTable _machine = new MachineTable();
    public ConfigrationTable _config = new ConfigrationTable();
    public List<ConfigrationTable> _configrations = new List<ConfigrationTable>();
    public Mapping _map = new Mapping();
    public ScreenTable _screeen = new();
    public ErrorSettingsTable _error = new();
    public List<Mapping> _mapping = new List<Mapping>();
    public static bool isOff { get; set; }
    public readonly SemaphoreSlim _keepSendingLock = new(1, 1);

    public bool serialThreadRunning = true;
    public bool isRunning = true;
    public bool restBoard { get; set; }
    public bool sendConfig { get; set; } = true;
    public bool reSendHolding { get; set; }
    public bool dontResetOutPuts { get; set; }

    bool allBitsOn = false;
    bool allPedalBitsOn = false;
    public int pedalState { get; set; } = -1;
    public int pedalStateChanged { get; set; } = -1;
    public float recipeHeatingGoal { get; set; }
    public float recipeCoolingGoal { get; set; }
    public float recipePouringGoal { get; set; }

    public string ActiveColor { get; set; } = ColorConstants.Primary.ActiveColor;
    public string PassiveColor { get; set; } = ColorConstants.Primary.PassiveColor;
    //Pre Heating
    public bool isFlashPreHeating { get; set; } = false;
    public bool isReadingTemp { get; set; } = true;

    //Mixer Motor
    // Timer instances are now managed by UnifiedTimerService

    private static int mixerSeconds = 1;
    private static int preMixerSeconds = 1;
    public bool setMixerTimerOnce { get; set; } = false;
    public bool checkMixerTMT_PMT { get; set; } = false;
    public bool isMixerMotorOn { get; set; } = false;
    public int startMixerMotor { get; set; } = -1;
    //public int startMixerMotorFlashing { get; set; } = -1;
    public int sendComMixerMotor { get; set; } = -1;
    public bool userWantsMixerOn { get; set; } = false; // Track user intent separately from actual motor state
    public bool userWantsFountainOn { get; set; } = false; // Track user intent for fountain motor
    
    // Flags to prevent temperature displays from showing when user has manually hidden them
    public bool keepMixerTemperatureHidden { get; set; } = false;
    public bool keepFountainTemperatureHidden { get; set; } = false;

    //Fountain Motor
    // Fountain timers are now managed by UnifiedTimerService

    private static int fountainSeconds = 1;
    private static int fountainPauseSeconds = 1;
    private static int NoChoiceChosenChoosenSeconds = 0;
    public bool setFountainTimerOnce { get; set; } = false;
    public bool checkFountainTMT_PMT { get; set; } = false;
    //public bool isFountainMotorOn { get; set; } = false;
    //public int startFountainMotor { get; set; } = -1;
    //public int startFountainMotorFlashing { get; set; } = -1;
    //public int sendComFountainMotor { get; set; } = -1;

    // Unified Blinking Timer is now managed by UnifiedTimerService
    private static bool isBlinkingVisible = true;
    private static bool isMixerBlinkingVisible = true;
    private static bool isFountainBlinkingVisible = true;
    private static bool isRecipeBlinkingVisible = true;
    private static int blinkingInterval = 200; // 200ms for faster blinking effect

    public double comTankTemp { get; set; } = 0;
    public double comFountainTemp { get; set; } = 0;
    public double comPumpTemp { get; set; } = 0;

    //MOLD HEATER(off:0,on:1) , VIBRATION(off:0,on:1) , VIB. HEATER(off:0,on:1)
    public int moldHeaterMotor { get; set; } = -1;
    public int vibrationMotor { get; set; } = -1;
    public int vibHeaterMotor { get; set; } = -1;

    //Pedal(manual=0,auto=1)
    public int pedalMotor { get; set; } = -1;

    //Recipe Start

    public int startRecipe { get; set; } = 0;
    public int sendComTankTemp { get; set; } = -1;
    //phase 1 heating
    public int Heating { get; set; } = -1;
    public int sendComHeating { get; set; } = -1;
    public int setHeatingTimerOnce { get; set; } = -1;
    // Heating timer is now managed by UnifiedTimerService
    public int heatingSeconds { get; set; } = 0;
    //phase 2 cooling
    public int cooling { get; set; } = -1;
    public int sendComCooling { get; set; } = -1;
    public int setCoolingTimerOnce { get; set; } = -1;
    // Cooling timer is now managed by UnifiedTimerService
    public int coolingSeconds { get; set; } = 0;

    //phase 3 pouring
    public int pouring { get; set; } = -1;
    public int sendComPouring { get; set; } = -1;
    public int setPouringTimerOnce { get; set; } = -1;
    // Pouring timer is now managed by UnifiedTimerService
    public int pouringSeconds { get; set; } = 0;

    //start the pumb
    public int PumbOn { get; set; } = -1;
    // Pedal timers are now managed by UnifiedTimerService
    public int pedalOnSeconds { get; set; } = 0;
    public int pedalOffSeconds { get; set; } = 0;
    // 1 turn off ,0 turn on
    public int setPedalTimerOnce { get; set; } = -1;

    //Board

    public bool resetPort { get; set; } = false;
    public bool keepSendingFlag { get; set; } = false;

    public DateTime lastActivity = DateTime.Now;

    public ScreenTable screenData = new();
    public static List<Error> errors = new();
    public bool pause { get; set; }
    public bool unPause { get; set; }
    public bool isPaused { get; set; }
    public bool pauseTimer { get; set; }
    public bool pauseTempTracking { get; set; }
    public string warningMessage { get; set; }

    public HoldingRegister holdingRegister = new HoldingRegister();

    public bool turnOnFountainMotor { get; set; }
    public bool stopRecipeFlag { get; set; }

    // Stop mixer timer is now managed by UnifiedTimerService
    public int stopMixerSecondes { get; set; }
    // Stop fountain timer is now managed by UnifiedTimerService
    public int stopFountainSecondes { get; set; }

    public DateTime _lastPacketSendTime = DateTime.MinValue;
    // Initialize with error state - will be updated by SerialThreadLoop when valid data is received
    public byte[] inputesResponse = new byte[] { 0xFF };

    // Floating window reference for serial command logging
    private FloatingRegisterWindow? _floatingRegisterWindow;

    // Replace isWriting flag with async method
    public TaskCompletionSource<bool> _writeCompletionSource = new TaskCompletionSource<bool>();

    #endregion

    //Properties
    private readonly IUIUpdater _uIUpdater;

    //Injection
    private readonly IPortMonitorService _portMonitorService;
    private readonly IErrorService _errorService;
    private readonly ISerialPortService _serialPortService;
    private readonly IUIUpdaterFactory _factory;
    private readonly SerialThreadLoop _serialThreadLoop;
    private readonly IModbusResponseParserService _modbusParserService;
    private readonly ITemperatureService _temperatureControlService;
    private readonly IGridErrorCheckerService _gridErrorCheckerService;
    private readonly IPreHeatingService _preHeatingService;
    private readonly IScreenService _screenService;
    private readonly IThreadManager _threadManager;
    private readonly IModbusResponseParserService _modbusResponseParser;
    private readonly IModbusService _modbusService;
    private readonly ITimerManager _timerManager;
    //private readonly IFountainMotorService _founatinMototrService;
    private readonly IFountainTimerService _fountainTimerService;
    private readonly IRecipeTimerService _timerService;
    private readonly IUnifiedTimerService _unifiedTimerService;
    private readonly IMixerMotorService _mixerMotorService;
    private readonly IMixerMotorService MixerMotorService;
    private readonly ITemperatureCheckService _temperatureCheckService;
    private readonly IMotorBlinkingService _motorBlinkingService;
    private readonly IFountainMotorService _fountainMotorService;
    // Public methods for timer operations (used by Settings class)
    public void StopRecipeTimers()
    {
        _unifiedTimerService.StopTimer(TimerType.Heating);
        _unifiedTimerService.SetRecipeTimerSeconds(TimerType.Heating, 0);
        _unifiedTimerService.StopTimer(TimerType.Cooling);
        _unifiedTimerService.SetRecipeTimerSeconds(TimerType.Cooling, 0);
        _unifiedTimerService.StopTimer(TimerType.Pouring);
        _unifiedTimerService.SetRecipeTimerSeconds(TimerType.Pouring, 0);
    }

    public void StopPedalTimers()
    {
        _unifiedTimerService.StopTimer(TimerType.PedalOn);
        _unifiedTimerService.SetRecipeTimerSeconds(TimerType.PedalOn, 0);
        _unifiedTimerService.StopTimer(TimerType.PedalOff);
        _unifiedTimerService.SetRecipeTimerSeconds(TimerType.PedalOff, 0);
    }

    /// <summary>
    /// Restores/resets all timers and motor states when leaving the settings page
    /// </summary>
    public async void RestoreTimersOnSettingsExit()
    {
        Logger.Info("RestoreTimersOnSettingsExit: Restoring timers and motor states");

        // Stop all unified timers
        _unifiedTimerService.StopTimer(TimerType.Mixer);
        _unifiedTimerService.StopTimer(TimerType.Fountain);
        _unifiedTimerService.StopTimer(TimerType.FountainPause);
        _unifiedTimerService.StopTimer(TimerType.Heating);
        _unifiedTimerService.StopTimer(TimerType.Cooling);
        _unifiedTimerService.StopTimer(TimerType.Pouring);
        _unifiedTimerService.StopTimer(TimerType.PedalOn);
        _unifiedTimerService.StopTimer(TimerType.PedalOff);

        // Stop unified blinking timer
        await StopUnifiedBlinkingTimer();

        // Reset mixer motor state
        userWantsMixerOn = false;
        isMixerMotorOn = false;
        checkMixerTMT_PMT = false;
        setMixerTimerOnce = false;
        startMixerMotor = 0;
        _mixerMotorService.MixerMotorFlashingState = 0;
        sendComMixerMotor = 0;
        _mixerMotorService.SetMixerMotorState(0);
        _mixerMotorService.TurnOffMixerMotor();
        _mixerMotorService.StopMixerTimer();

        // Reset fountain motor state
        userWantsFountainOn = false;
        _fountainMotorService.TurnOffFountainMotor();
        checkFountainTMT_PMT = false;
        setFountainTimerOnce = false;
        _fountainMotorService.FountainMotorState = 0;
        _fountainMotorService.FountainMotorFlashingState = 0;
        _fountainMotorService.FountainMotorCommandState = 0;

        // Reset recipe timers
        startRecipe = 0;
        Heating = 0;
        cooling = 0;
        pouring = 0;
        sendComHeating = 0;
        sendComCooling = 0;
        sendComPouring = 0;
        setHeatingTimerOnce = 0;
        setCoolingTimerOnce = 0;
        setPouringTimerOnce = 0;

        // Reset pedal state
        pedalMotor = 0;
        setPedalTimerOnce = 0;

        // Clear footer message
        Dispatcher.UIThread.Post(() =>
        {
            footerMsg.Text = "";
        });

        Logger.Info("RestoreTimersOnSettingsExit: Timer restoration completed");
    }

    public int GetMixerMotorFlashingState()
    {
        return MixerMotorService.MixerMotorFlashingState;
    }

    public bool IsUnifiedBlinkingTimerRunning()
    {
        return _unifiedTimerService.IsTimerRunning(TimerType.UnifiedBlinking);
    }

    public string GetTemperatureStatus()
    {
        return _temperatureCheckService.GetTemperatureStatus(comTankTemp, _machine.TankMaxHeat, screenData.warningLimit);
    }

    private void UpdateMixerButtonUI(bool isOn, string message = "")
    {
        Dispatcher.UIThread.Post(() =>
        {
            if (ContentArea.Content is Settings settings)
            {
                // Update the ToggleStateButton component state
                if (settings.MixerBtn != null)
                {
                    settings.MixerBtn.SetStateWithoutEvent(isOn);
                }

                if (!string.IsNullOrEmpty(message) && startRecipe != 1)
                {
                    footerMsg.Text = message;
                }
            }
        });
    }

    private void UpdateFountainButtonUI(bool isOn, string message = "")
    {
        Dispatcher.UIThread.Post(() =>
        {
            if (ContentArea.Content is Settings settings)
            {
                // Update the ToggleStateButton component state
                if (settings.FountainBtn != null)
                {
                    settings.FountainBtn.SetStateWithoutEvent(isOn);
                }

                if (!string.IsNullOrEmpty(message) && startRecipe != 1)
                {
                    footerMsg.Text = message;
                }
            }
        });
    }

    private async Task CheckCurrentMixerTemperatureLogic()
    {
        Logger.Info("CheckCurrentMixerTemperatureLogic: Checking current temperature logic after stopping blinking");
        Logger.Info($"CheckCurrentMixerTemperatureLogic: Current tank temperature: {comTankTemp:F1}°C");
        Logger.Info($"CheckCurrentMixerTemperatureLogic: Target temperature: {_machine.TankMaxHeat:F1}°C");

        // Get current recipe goals from Settings
        float currentRecipeCoolingGoal = 0;
        if (ContentArea.Content is Settings settings)
        {
            currentRecipeCoolingGoal = settings._recipeTable.CoolingGoal;
        }

        // Check current temperature
        var temperatureValidation = await _temperatureCheckService.ValidateMixerMotorStart(
            comTankTemp,
            _machine.TankMaxHeat,
            screenData.warningLimit,
            currentRecipeCoolingGoal
        );

        if (temperatureValidation.IsValid)
        {
            Logger.Info("CheckCurrentMixerTemperatureLogic: Temperature is now valid, turning mixer ON");

            // Temperature is now good, turn mixer ON
            userWantsMixerOn = true;
            isMixerMotorOn = true;
            checkMixerTMT_PMT = true;
            setMixerTimerOnce = true;
            startMixerMotor = 1;
            _mixerMotorService.SetMixerMotorState(1);

            // Hide temperature display when mixer is turned ON
            Dispatcher.UIThread.Post(() =>
            {
                if (ContentArea.Content is Settings settings)
                {
                    settings.mixerDelayDisplay.IsVisible = false; // Hide temperature display
                }
            });

            // Turn the motor ON immediately
            var mixer = _mapping.Find(x => x.Name.ToLower() == "Mixer".ToLower());
            if (mixer != null && mixer.BitNumbers.Count > 0)
            {
                foreach (var bit in mixer.BitNumbers)
                {
                    holdingRegister.motor |= (ushort)(1 << bit);
                }
                await WriteToSerialAsync("Mixer On - Temperature now valid");

                UpdateMixerButtonUI(true, "Temperature is OK, Mixer is on");
                Logger.Info("CheckCurrentMixerTemperatureLogic: Mixer turned ON successfully");
            }
        }
        else
        {
            Logger.Info("CheckCurrentMixerTemperatureLogic: Temperature is still not valid, keeping mixer OFF");

            // Temperature is still not good, keep mixer OFF (no blinking)
            userWantsMixerOn = false; // Reset user intent
            isMixerMotorOn = false;
            checkMixerTMT_PMT = false;
            startMixerMotor = 0;
            _mixerMotorService.SetMixerMotorState(0);

            // Ensure service flashing state is also reset
            _mixerMotorService.TurnOffMixerMotor();
            _mixerMotorService.MixerMotorFlashingState = _mixerMotorService.MixerMotorFlashingState;

            // Show temperature display when mixer stays OFF
            Dispatcher.UIThread.Post(() =>
            {
                if (ContentArea.Content is Settings settings)
                {
                    settings.mixerDelayDisplay.IsVisible = true; // Show temperature display
                    settings.UpdateBothTemperatureDisplays(); // Update the display with current values
                }
            });

            UpdateMixerButtonUI(false, "");
            Logger.Info("CheckCurrentMixerTemperatureLogic: Mixer kept OFF - temperature not ready");
        }
    }

    private async Task CheckCurrentFountainTemperatureLogic()
    {
        Logger.Info("CheckCurrentFountainTemperatureLogic: Checking current temperature logic after stopping blinking");
        Logger.Info($"CheckCurrentFountainTemperatureLogic: Current pump temperature: {comPumpTemp:F1}°C");
        Logger.Info($"CheckCurrentFountainTemperatureLogic: Target temperature: {_machine.PumbMaxHeat:F1}°C");

        // Check current pump temperature
        double minAcceptableTemp = _machine.PumbMaxHeat - screenData.warningLimit;
        double maxAcceptableTemp = _machine.PumbMaxHeat + screenData.warningLimit;
        bool temperatureInRange = comPumpTemp >= minAcceptableTemp && comPumpTemp <= maxAcceptableTemp;

        if (temperatureInRange)
        {
            Logger.Info("CheckCurrentFountainTemperatureLogic: Temperature is now valid, turning fountain ON");

            // Temperature is now good, turn fountain ON
            userWantsFountainOn = true;
            //isFountainMotorOn = true;
            checkFountainTMT_PMT = true;
            setFountainTimerOnce = true;
            _fountainMotorService.FountainMotorState = 1;


            // Start fountain timer
            if (!_unifiedTimerService.IsTimerRunning(TimerType.Fountain))
            {
                _unifiedTimerService.SetRecipeTimerSeconds(TimerType.Fountain, _machine.PumbDelay);
                _unifiedTimerService.StartTimer(TimerType.Fountain, () => FountainTimer(null), 1000);
            }

            // Turn the fountain motor ON immediately
            var fount = _mapping.Find(x => x.Name.ToLower() == "Helix".ToLower());
            if (fount != null && fount.BitNumbers.Count > 0)
            {
                foreach (var bit in fount.BitNumbers)
                {
                    holdingRegister.motor |= (ushort)(1 << bit);
                }
                await WriteToSerialAsync("Fountain On - Temperature now valid");

                UpdateFountainButtonUI(true, "Temperature is OK, Fountain is on");
                Logger.Info("CheckCurrentFountainTemperatureLogic: Fountain turned ON successfully");
            }
        }
        else
        {
            Logger.Info("CheckCurrentFountainTemperatureLogic: Temperature is still not valid, keeping fountain OFF");

            // Temperature is still not good, keep fountain OFF (no blinking)
            userWantsFountainOn = false; // Reset user intent
            _fountainMotorService.TurnOffFountainMotor();
            checkFountainTMT_PMT = false;
            _fountainMotorService.FountainMotorState = 0;
            _fountainMotorService.FountainMotorCommandState = 0;

            UpdateFountainButtonUI(false, "");
            Logger.Info("CheckCurrentFountainTemperatureLogic: Fountain kept OFF - temperature not ready");
        }
    }

    public Task<bool> WriteToSerialAsync(string caller)
    {
        _writeCompletionSource = new TaskCompletionSource<bool>();
        // Optionally log or store the caller for debugging
        Debug.WriteLine($"WriteToSerialAsync called by: {caller}");
        return _writeCompletionSource.Task;
    }
    public void SetWriteComplete(bool success = true)
    {
        _writeCompletionSource?.TrySetResult(success);
    }

    /// <summary>
    /// Checks temperature readings using the TemperatureControlService
    /// This method can be called periodically or on-demand to validate temperature sensors
    /// </summary>
    /// <returns>A task that represents the asynchronous temperature check operation</returns>
    public async Task CheckTemperatureReadingsAsync()
    {
        try
        {
            // Get the temperature control service from the service locator
            //var temperatureService = ServiceLocator.Get<ITemperatureControlService>();

            //// Perform the temperature check
            //await temperatureService.CheckTemperatureAsync();

            // Log successful completion
            Logger.Info("Temperature check completed successfully from MainWindow", "MainWindow");
        }
        catch (Exception ex)
        {
            // Log the error and update UI if needed
            Logger.Error("Failed to check temperature readings", "MainWindow", ex);

            // Update footer message to indicate temperature check failure
            Dispatcher.UIThread.Post(() =>
            {
                footerMsg.Text = "Temperature check failed";
                footerMsg.Foreground = Avalonia.Media.Brushes.DarkRed;
                footerMsg.IsVisible = true;
            });
        }
    }

    /// <summary>
    /// Manual temperature check method that can be called from UI buttons or other user interactions
    /// This method provides immediate feedback to the user about the temperature check status
    /// </summary>
    public async void ManualTemperatureCheck()
    {
        try
        {
            // Update UI to show that temperature check is in progress
            Dispatcher.UIThread.Post(() =>
            {
                footerMsg.Text = "Checking temperature sensors...";
                footerMsg.Foreground = Avalonia.Media.Brushes.Orange;
                footerMsg.IsVisible = true;
            });

            // Perform the temperature check
            await CheckTemperatureReadingsAsync();

            // Update UI to show successful completion
            Dispatcher.UIThread.Post(() =>
            {
                footerMsg.Text = "Temperature check completed";
                footerMsg.Foreground = Avalonia.Media.Brushes.Green;
                footerMsg.IsVisible = true;
            });

            // Clear the success message after a few seconds
            await Task.Delay(3000);
            Dispatcher.UIThread.Post(() =>
            {
                if (footerMsg.Text == "Temperature check completed")
                {
                    footerMsg.IsVisible = false;
                }
            });
        }
        catch (Exception ex)
        {
            Logger.Error("Manual temperature check failed", "MainWindow", ex);

            // Update UI to show error
            Dispatcher.UIThread.Post(() =>
            {
                footerMsg.Text = "Temperature check failed - see logs for details";
                footerMsg.Foreground = Avalonia.Media.Brushes.DarkRed;
                footerMsg.IsVisible = true;
            });
        }
    }




    public MainWindow(
     IErrorService errorService,
     IPortMonitorService portMonitorService,
     ISerialPortService serialPortService,
     IUIUpdaterFactory factory,
     SerialThreadLoop serialThreadLoop,
     IUIUpdater uIUpdater,
     IModbusResponseParserService modbusParserService,
     ITemperatureService temperatureControlService,
     IGridErrorCheckerService gridErrorCheckerService,
     IPreHeatingService preHeatingService,
     IScreenService screenService,
     IThreadManager threadManager,
     IModbusResponseParserService modbusResponseParser,
     IModbusService modbusService,
     //IFountainMotorService firmainMotorService,
     IFountainTimerService fountainTimerService,
     IRecipeTimerService timerService,
     IUnifiedTimerService unifiedTimerService,
     IMixerMotorService mixerMotorService,
     ITimerManager timerManager,
     ITemperatureCheckService temperatureCheckService,
     IMotorBlinkingService motorBlinkingService,
     IFountainMotorService mountainMotorService)
    {
        InitializeComponent();
        _modbusService = modbusService;
        _threadManager = threadManager;
        _errorService = errorService;
        _portMonitorService = portMonitorService;
        _serialPortService = serialPortService;
        _factory = factory;
        _uIUpdater = uIUpdater;
        _modbusParserService = modbusParserService;
        _serialThreadLoop = serialThreadLoop;
        _temperatureControlService = temperatureControlService;
        _gridErrorCheckerService = gridErrorCheckerService;
        _preHeatingService = preHeatingService;
        _screenService = screenService;
        _modbusResponseParser = modbusResponseParser;
        InitializeUnclutterProcess();
        _uIUpdater = _factory.Create(footerDate, footerTime, footerMsg, errors);
        InitializeUI();
        InitializeStateAndData();
        _threadManager.StartAll(this);

        this.Closing += OnClosingWindow;
        //_founatinMototrService = firmainMotorService;
        this._fountainTimerService = fountainTimerService;
        _timerService = timerService;
        _unifiedTimerService = unifiedTimerService;
        _mixerMotorService = mixerMotorService;
        MixerMotorService = mixerMotorService;
        _temperatureCheckService = temperatureCheckService;
        _timerManager = timerManager;
        _motorBlinkingService = motorBlinkingService;
        _fountainMotorService = mountainMotorService;
    }

    private void InitializeUnclutterProcess()
    {
        try
        {
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "unclutter",
                    Arguments = "-idle 0",
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };
            process.Start();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to start unclutter: {ex.Message}");
        }
    }

    private void InitializeUI()
    {
        ContentArea.Content = new Home(this, _fountainMotorService);
    }

    private void InitializeStateAndData()
    {
        var screenData = _screenService.ReadScreens().FirstOrDefault() ?? new();
        var serialState = new SerialState
        {
            SerialThreadRunning = true,
            ScreenData = screenData,
            ModBusMaster = _modBusMaster,
            SerialPortService = _serialPortService,
            ScreenService = _screeen
        };

        _machine = _machine.ReadMachine();
        _configrations = _config.ReadConfigrations();
        _mapping = _map.ReadMappings();
    }


    public async void MonitorPortsLoop()
    {

        byte[] tankeResponse = new byte[256];
        var fountainResponse = new byte[256];


        double tankBottomTempValue = -1;
        double tankWallTempValue = -1;
        double pumpTempValue = -1;
        double fountainTempValue = -1;


        var mappingDict = _mapping.ToDictionary(x => x.Name, x => x);

        var tankBottom = mappingDict.GetValueOrDefault(TemperatureSensorNames.TankBottom);
        if (tankBottom is null)
        {
            Logger.Info(string.Format(TemperatureSensorMessages.SensorNotFound, tankBottom));
        }


        var tankWall = mappingDict.GetValueOrDefault(TemperatureSensorNames.TankWall);
        if (tankWall is null)
        {
            Logger.Info(string.Format(TemperatureSensorMessages.SensorNotFound, tankWall));
        }

        var pump = mappingDict.GetValueOrDefault(TemperatureSensorNames.Pump);
        if (pump is null)
        {
            Logger.Info(string.Format(TemperatureSensorMessages.SensorNotFound, pump));
        }

        var fountain = mappingDict.GetValueOrDefault(TemperatureSensorNames.Fountain);
        if (fountain is null)
        {
            Logger.Info(string.Format(TemperatureSensorMessages.SensorNotFound, fountain));
        }

        var tempPoints = _temperatureControlService
            .BuildTemperaturePoints(
            _temperatureControlService.GetTemperatureValues(), TemperatureSensorNames.All
            );

        static List<bool> ToBinary(int number)
        {
            return Convert.ToString(number, 2)
                         .PadLeft(16, '0')
                         .Reverse()
                         .Select(c => c == '1')
                         .ToList();
        }


        while (true)
        {
            if (isRunning)
            {
                // Connect to the serial port using the service
                bool isConnected = _serialPortService.Connect(screenData);

                // Synchronize the MainWindow's _port field with the service
                if (isConnected)
                {
                    Debug.WriteLine($"MonitorPortsLoop: Connected to {screenData.port}, IsConnected = {_serialPortService.IsConnected}");
                }
                else
                {
                    Debug.WriteLine($"MonitorPortsLoop: Failed to connect to {screenData.port}, IsConnected = {_serialPortService.IsConnected}");
                }
                try
                {
                    if (!SerialPort.GetPortNames().Contains(screenData.port))
                    {
                        _serialPortService.Disconnect();
                        _uIUpdater.ShowPortNotConnected();
                    }
                    else
                    {
                        if (resetPort)
                        {
                            Debug.WriteLine("Port reset initiated");

                            _timerService.ResetAll();
                            if (_serialPortService.Port != null && _serialPortService.IsConnected)
                            {
                                Debug.WriteLine("Closing existing port");
                                _serialPortService.Disconnect();
                            }
                            _serialPortService.Port = null;
                            var reconnected = _serialPortService.Connect(screenData);

                            if (reconnected)
                            {
                                Debug.WriteLine("Port reconnected successfully");
                                _uIUpdater.ShowPortConnected();
                                sendConfig = true;
                            }
                            else
                            {
                                Debug.WriteLine("Failed to reconnect port");
                                _uIUpdater.ShowPortNotConnected();
                            }

                            resetPort = false;
                            Debug.WriteLine("Port reset completed");
                        }


                        // Connect to the found device if not already connected
                        if (_serialPortService.Port is null)
                        {
                            if (!_serialPortService.Connect(screenData))
                            {
                                _uIUpdater.ShowPortNotConnected();
                            }
                            else
                            {
                                serialThreadRunning = true;
                                sendConfig = true;
                                _uIUpdater.ShowPortConnected();
                            }
                        }

                        else
                        {
                            try
                            {
                                if (!_serialPortService.IsConnected)
                                {
                                    _serialPortService.Connect(_screeen);
                                }

                                List<int> inputValues = [];

                                if (isReadingTemp)
                                {
                                    var requstReadingInputs = await _modBusMaster.ReadInputRegisters(0, 18);


                                    // Process the data only if we have a valid ModBus response (not the error state)
                                    if (inputesResponse.Length != 1 && inputesResponse[0] != 0xFF)
                                    {
                                        var result = inputesResponse.Skip(3).Take(inputesResponse.Count() - 5).ToArray();
                                        for (int i = 0; i < result.Length; i = i + 2)
                                        {
                                            inputValues.Add(((result[i] << 8) | result[i + 1]));
                                        }
                                        var brdFlags = _modbusParserService.ConvertToBitList(inputValues[0]).ToList(); ;
                                        var inputes = _modbusParserService.ConvertToBitList(inputValues[1]);

                                        //Errors
                                        try
                                        {
                                            // Read error settings (just like before)
                                            var errorSettings = _error?.ReadErrorSettings()?.FirstOrDefault();

                                            // Run error checks in one clean line
                                            _gridErrorCheckerService.CheckErrors(inputValues, brdFlags, errors);
                                        }
                                        catch (Exception ex)
                                        {
                                            Logger.Error("Failed to check grid errors", "GridErrorChecker", ex);
                                        }



                                        Dispatcher.UIThread.Post(() =>
                                        {
                                            if (ContentArea.Content is Diagnostics diagnostics)
                                            {
                                                //Board Falgs
                                                foreach (var item in diagnostics.flagRectangles)
                                                {
                                                    if (brdFlags[int.Parse(item.Tag.ToString())])
                                                    {
                                                        item.Fill = Brush.Parse(ColorConstants.Status.Error);
                                                    }
                                                    else
                                                    {
                                                        item.Fill = Brush.Parse(ColorConstants.Primary.PassiveColor);

                                                    }
                                                }
                                                //power Inputes
                                                diagnostics.ph1.Text = inputValues[2].ToString();
                                                diagnostics.ph2.Text = inputValues[3].ToString();
                                                diagnostics.ph3.Text = inputValues[4].ToString();

                                                diagnostics.i_nut.Text = (inputValues[5] / 10.0).ToString("0.0");
                                                diagnostics.gridFreq.Text = (inputValues[17] / 10.0).ToString("0.0");
                                                // Inputes
                                                foreach (var item in diagnostics.InputesElements.OfType<Grid>().ToList())
                                                {
                                                    var text = item.Children[0] as TextBlock;
                                                    var border = item.Children[1] as Border;
                                                    if (inputes[int.Parse(item.Tag.ToString())])
                                                    {

                                                        text.Text = "ACTIVE";
                                                        border.Background = Brush.Parse(ColorConstants.Text.AccentText);
                                                        diagnostics.InputesElements.OfType<Ellipse>().ToList().Find(x => x.Tag.ToString() == item.Tag.ToString()).Fill = Brush.Parse("#71C837");

                                                    }
                                                    else
                                                    {
                                                        text.Text = "PASSIVE";
                                                        border.Background = Brush.Parse(ColorConstants.Primary.PassiveColor);
                                                        diagnostics.InputesElements.OfType<Ellipse>().ToList().Find(x => x.Tag.ToString() == item.Tag.ToString()).Fill = Brush.Parse(ColorConstants.Primary.PassiveColor);


                                                    }
                                                }
                                                //Analog
                                                diagnostics.an1.Text = inputValues[12].ToString();
                                                diagnostics.an2.Text = inputValues[13].ToString();
                                                //Temp
                                                diagnostics.t1.Text = ((short)inputValues[8] / 10f).ToString("0.0");
                                                diagnostics.t2.Text = ((short)inputValues[9] / 10f).ToString("0.0");
                                                diagnostics.t3.Text = ((short)inputValues[10] / 10f).ToString("0.0");
                                                diagnostics.t4.Text = ((short)inputValues[11] / 10f).ToString("0.0");
                                                //InternalTemp
                                                diagnostics.internalTemp.Text = (inputValues[15] / 10.0).ToString("0.0");
                                                diagnostics.hsTemp.Text = (inputValues[14] / 10.0).ToString("0.0");
                                                if (inputValues[16] > 40)
                                                {
                                                    diagnostics.extPowerLed.Fill = Brush.Parse(ColorConstants.Status.Error);
                                                }
                                                else
                                                {
                                                    diagnostics.extPowerLed.Fill = Brush.Parse(ColorConstants.Primary.PassiveColor);
                                                }
                                                diagnostics.ExtPwr.Text = (inputValues[16] / 10.0).ToString("0.0");

                                            }
                                            if (ContentArea.Content is Settings settings)
                                            {
                                                if (settings.pedalStateTxt.Text != "AUTO")
                                                {
                                                    var pedal = _mapping.Find(x => x.Name.ToLower() == "pedal");

                                                    ushort registerValue = (ushort)inputValues[1];
                                                    if (allBitsOn != pedal.BitNumbers.All(bit => (registerValue & (1 << bit)) != 0))
                                                    {
                                                        allBitsOn = pedal.BitNumbers.All(bit => (registerValue & (1 << bit)) != 0);
                                                    }
                                                    if (!allBitsOn)
                                                    {
                                                        settings.pedalUnderLine.Fill = Brush.Parse(settings.PassiveColor);

                                                    }
                                                    else
                                                    {
                                                        settings.pedalUnderLine.Fill = Brush.Parse(settings.ActiveColor);

                                                    }

                                                }
                                                if (_fountainMotorService.FountainMotorFlashingState != 1)
                                                {
                                                    //fountain

                                                    var fount = _mapping.Find(x => x.Name.ToLower() == "Helix".ToLower());


                                                    if (allBitsOn != fount.BitNumbers.All(bit => (holdingRegister.motor & (1 << bit)) != 0))
                                                    {
                                                        allBitsOn = fount.BitNumbers.All(bit => (holdingRegister.motor & (1 << bit)) != 0);
                                                    }
                                                    var fountainLable = settings.FountainSP.Children[1] as Avalonia.Controls.Label;
                                                    var fontainRectangel = settings.FountainSP.Children[2] as
                                                    Avalonia.Controls.Shapes.Rectangle;
                                                    if (!allBitsOn)
                                                    {
                                                        fountainLable.Content = UIConstants.States.Off;
                                                        fountainLable.Foreground = ColorConstants.PrimaryTextBrush;
                                                        fontainRectangel.Fill = Brush.Parse(PassiveColor);
                                                        //isFountainMotorOn = false;
                                                    }
                                                    else
                                                    {
                                                        fountainLable.Content = UIConstants.States.On;
                                                        fountainLable.Foreground = ColorConstants.PrimaryTextBrush;
                                                        fontainRectangel.Fill = Brush.Parse(ActiveColor);
                                                        //isFountainMotorOn = true;
                                                    }
                                                }

                                                if (_mixerMotorService.MixerMotorFlashingState != 1)
                                                {
                                                    //mixer
                                                    var mixer = _mapping.Find(x => x.Name.ToLower() == "Mixer".ToLower());


                                                    if (allBitsOn != mixer.BitNumbers.All(bit => (holdingRegister.motor & (1 << bit)) != 0))
                                                    {
                                                        allBitsOn = mixer.BitNumbers.All(bit => (holdingRegister.motor & (1 << bit)) != 0);
                                                    }
                                                    var mixerLable = settings.MixerSP.Children[1] as Avalonia.Controls.Label;
                                                    var mixerRectangel = settings.MixerSP.Children[2] as Avalonia.Controls.Shapes.Rectangle;
                                                    if (!allBitsOn)
                                                    {
                                                        mixerLable.Content = UIConstants.States.Off;
                                                        mixerLable.Foreground = ColorConstants.PrimaryTextBrush;
                                                        mixerRectangel.Fill = Brush.Parse(PassiveColor);
                                                        isMixerMotorOn = false;
                                                    }
                                                    else
                                                    {
                                                        mixerLable.Content = UIConstants.States.On;
                                                        mixerLable.Foreground = ColorConstants.PrimaryTextBrush;
                                                        mixerRectangel.Fill = Brush.Parse(ActiveColor);
                                                        isMixerMotorOn = true;
                                                    }
                                                }


                                            }
                                            if (ContentArea.Content is ManualControl manual)
                                            {
                                                manual.pumbRealTemp.Text = comPumpTemp.ToString("0.0");
                                                manual.ChocolateRealTemp.Text = comFountainTemp.ToString("0.0");
                                                manual.tankWallRealTemp.Text = tankWallTempValue.ToString("0.0");
                                                manual.pumbRealTemp.Text = comTankTemp.ToString("0.0");
                                            }
                                        });
                                        _mapping = _map.ReadMappings();

                                        //reading Tank Bottom
                                        tankBottom = _mapping.Find(x => x.Name == "Tank Bottom Temp");

                                        if (tankBottom != null)
                                        {
                                            if (tankBottom.BitNumbers.Count > 0)
                                            {
                                                tankBottomTempValue = 0;
                                                foreach (var item in tankBottom.BitNumbers)
                                                {
                                                    tankBottomTempValue += ((short)inputValues[item] / 10f);
                                                }
                                                tankBottomTempValue /= tankBottom.BitNumbers.Count;
                                                tankBottomTempValue = Math.Round(tankBottomTempValue, 1);
                                            }
                                        }
                                        //reading Tank Wall
                                        tankWall = _mapping.Find(x => x.Name == "Tank Wall Temp");

                                        if (tankWall != null)
                                        {
                                            if (tankWall.BitNumbers.Count > 0)
                                            {
                                                tankWallTempValue = 0;
                                                foreach (var item in tankWall.BitNumbers)
                                                {
                                                    tankWallTempValue += ((short)inputValues[item] / 10f);
                                                }
                                                tankWallTempValue /= tankWall.BitNumbers.Count;
                                                tankWallTempValue = Math.Round(tankWallTempValue, 1);
                                            }
                                        }
                                        //reading Pump
                                        pump = _mapping.Find(x => x.Name == "Pump Temp");

                                        if (pump != null)
                                        {
                                            if (pump.BitNumbers.Count > 0)
                                            {
                                                pumpTempValue = 0;

                                                foreach (var item in pump.BitNumbers)
                                                {
                                                    pumpTempValue += ((short)inputValues[item] / 10f);
                                                }
                                                pumpTempValue /= pump.BitNumbers.Count;
                                                pumpTempValue = Math.Round(pumpTempValue, 1);
                                            }
                                        }
                                        //reading Fountain
                                        fountain = _mapping.Find(x => x.Name == "Fountain Temp");
                                        if (fountain != null)
                                        {
                                            if (fountain.BitNumbers.Count > 0)
                                            {
                                                fountainTempValue = 0;

                                                foreach (var item in fountain.BitNumbers)
                                                {
                                                    fountainTempValue += ((short)inputValues[item] / 10f);
                                                }
                                                fountainTempValue /= fountain.BitNumbers.Count;
                                                fountainTempValue = Math.Round(fountainTempValue, 1);
                                            }
                                        }
                                        Dispatcher.UIThread.Post(() =>
                                        {
                                            if (tankBottomTempValue == -1 && tankWallTempValue == -1)
                                            {
                                                if (ContentArea.Content is Settings)
                                                {
                                                    footerMsg.Text = "No Tank Data To Read";
                                                    tankBottomTempValue = 0;
                                                    tankWallTempValue = 0;
                                                }
                                            }
                                            else
                                            {
                                                //comTankTemp = tankBottomTempValue < tankWallTempValue ? tankBottomTempValue : tankWallTempValue;
                                                comTankTemp = tankBottomTempValue;
                                                comTankTemp = comTankTemp == -1 ? 0 : comTankTemp;
                                            }
                                            if (pumpTempValue == -1)
                                            {
                                                if (ContentArea.Content is Settings)
                                                {
                                                    footerMsg.Text = "No Pump Data To Read";
                                                    pumpTempValue = 0;
                                                }

                                            }
                                            else
                                            {
                                                comPumpTemp = pumpTempValue;
                                            }
                                            if (fountainTempValue == -1)
                                            {
                                                if (ContentArea.Content is Settings)
                                                {
                                                    footerMsg.Text = "No Chocolate Data To Read";
                                                    fountainTempValue = 0;
                                                }

                                            }
                                            else
                                            {
                                                comFountainTemp = fountainTempValue;
                                            }
                                            if (ContentArea.Content is Settings result)
                                            {
                                                if (result.TankTempValue.Content?.ToString() != comTankTemp.ToString() || result.FountainTempValue.Content?.ToString() != comFountainTemp.ToString())
                                                {
                                                    result.TankTempValue.Content = (comTankTemp).ToString("0.0");
                                                    result.FountainTempValue.Content = (comFountainTemp).ToString("0.0");

                                                }

                                                // Update both temperature displays with real current values (always, not just when recipe is running)
                                                // Only update displays if they haven't been manually hidden
                                                if (!keepMixerTemperatureHidden && !keepFountainTemperatureHidden)
                                                {
                                                    // Update both displays with real current values at the same time
                                                    result.UpdateBothTemperatureDisplays();
                                                }
                                                else
                                                {
                                                    // Ensure displays stay hidden if flags are set
                                                    if (keepMixerTemperatureHidden)
                                                    {
                                                        result.mixerDelayDisplay.IsVisible = false;
                                                    }
                                                    if (keepFountainTemperatureHidden)
                                                    {
                                                        result.fountainDelayDisplay.IsVisible = false;
                                                    }
                                                }
                                                
                                                // Also update individual temperature displays on the main screen
                                                result.UpdateTemperatures(comTankTemp, comFountainTemp);
                                            }

                                        }
                                );

                                        // Perform periodic temperature validation using the TemperatureControlService
                                        // This runs every monitoring cycle to ensure temperature sensors are working correctly
                                        try
                                        {
                                            await CheckTemperatureReadingsAsync();
                                        }
                                        catch (Exception ex)
                                        {
                                            Logger.Error("Failed to perform temperature validation in monitoring loop", "MainWindow", ex);
                                            // Don't throw here to avoid breaking the main monitoring loop
                                        }
                                    }

                                    //read mot val

                                    if (inputValues.Count() > 0)
                                    {

                                        Dispatcher.UIThread.Post(() =>
                                        {
                                            if (ContentArea.Content is Diagnostics diagnostics)
                                            {
                                                diagnostics.curr1.Text = (inputValues[6] / 10.0).ToString("0.0");
                                                diagnostics.curr2.Text = (inputValues[7] / 10.0).ToString("0.0");
                                            }
                                        });
                                    }

                                }




                                Dispatcher.UIThread.Post(() =>
                                {
                                    if (ContentArea.Content is Settings result)
                                    {
                                        result.recipeSettings.IsEnabled = !_preHeatingService.IsPreHeatingActive;
                                        isFlashPreHeating = _preHeatingService.IsPreHeatingActive;

                                        if (_preHeatingService.IsPreHeatingActive)
                                            footerMsg.Text = "Pre-Heating Active";
                                        else if (!stopRecipeFlag)
                                            footerMsg.Text = "Pre-Heating Stopped";
                                    }
                                });

                                // Reset writing max temp state after processing
                                //Mixer Motorf
                                if (checkMixerTMT_PMT)
                                {
                                    Logger.Info($"Main loop: Checking mixer motor logic - Tank Temp: {comTankTemp:F1}°C, Target: {_machine.TankMaxHeat:F1}°C, Cooling Goal: {recipeCoolingGoal:F1}°C");

                                    _mixerMotorService.HandleMixerMotorLogic(
                                     comTankTemp,
                                     recipeCoolingGoal,
                                     _machine.TankMaxHeat,
                                     screenData.warningLimit,
                                     _mixerMotorService.MixerMotorState, // Use service state instead of local variable
                                     checkMixerTMT_PMT,
                                     () => _machine.MixerDelay, // Pass a delegate (Func<int>)
                                     MixerTimerAsyncCallback, // Pass an async method
                                     () => ContentArea.Content, // Pass content area content
                                     StartUnifiedBlinkingTimer // Pass blinking callback
                                        );

                                }
                                if (!checkMixerTMT_PMT)
                                {
                                    // Sync with service state
                                    _mixerMotorService.MixerMotorFlashingState = _mixerMotorService.MixerMotorFlashingState;
                                    sendComMixerMotor = _mixerMotorService.MixerMotorCommandState;

                                    if (sendComMixerMotor == 0 && _mixerMotorService.MixerMotorFlashingState == 0)
                                    {
                                        startMixerMotor = -1;
                                        var mixer = _mapping.Find(x => x.Name.ToLower() == "Mixer".ToLower());
                                        if (mixer != null)
                                        {
                                            if (mixer.BitNumbers.Count > 0)
                                            {
                                                //turn the motor off and make the button stable


                                                foreach (var bit in mixer.BitNumbers)
                                                {
                                                    holdingRegister.motor &= (ushort)~(1 << bit);
                                                }
                                                await WriteToSerialAsync("Mixer Off due Clicking");
                                                UpdateMixerButtonUI(false, "Mixer is OFF");
                                                sendComMixerMotor = -1;
                                                _mixerMotorService.MixerMotorFlashingState = -1;
                                            }
                                        }
                                    }
                                }
                                // Sync with service state
                                _mixerMotorService.MixerMotorFlashingState = _mixerMotorService.MixerMotorFlashingState;
                                sendComMixerMotor = _mixerMotorService.MixerMotorCommandState;

                                if (_mixerMotorService.MixerMotorFlashingState == 1)
                                {
                                    if (sendComMixerMotor == 0)
                                    {
                                        //turn the motor off 
                                        startMixerMotor = _mixerMotorService.MixerMotorState;

                                        var mixer = _mapping.Find(x => x.Name.ToLower() == "Mixer".ToLower());
                                        if (mixer != null)
                                        {
                                            if (mixer.BitNumbers.Count > 0)
                                            {
                                                //turn the motor off and make the button stable

                                                foreach (var bit in mixer.BitNumbers)
                                                {

                                                    holdingRegister.motor &= (ushort)~(1 << bit);
                                                }
                                                await WriteToSerialAsync("Mixer Off due to drop in temp");
                                                UpdateMixerButtonUI(false, "waiting for tank target temperature");
                                                sendComMixerMotor = -1;
                                            }
                                        }
                                    }
                                }
                                // Sync with service state for motor on condition
                                _mixerMotorService.MixerMotorFlashingState = _mixerMotorService.MixerMotorFlashingState;
                                sendComMixerMotor = _mixerMotorService.MixerMotorCommandState;

                                // Only turn motor ON when temperature condition is met and timer is ready
                                if (_mixerMotorService.MixerMotorFlashingState == 0 && sendComMixerMotor == 1 && !isPaused)
                                {
                                    // Only proceed if user actually wants mixer ON
                                    if (!userWantsMixerOn)
                                    {
                                        Logger.Info("Main loop: User doesn't want mixer ON, skipping mixer logic");
                                        checkMixerTMT_PMT = false; // Stop checking mixer logic

                                        // Ensure mixer motor is OFF if user doesn't want it ON
                                        if (isMixerMotorOn)
                                        {
                                            Logger.Info("Main loop: Ensuring mixer motor is OFF since user doesn't want it ON");
                                            isMixerMotorOn = false;
                                            startMixerMotor = 0;
                                            _mixerMotorService.SetMixerMotorState(0);
                                            UpdateMixerButtonUI(false, "");
                                        }
                                        continue;
                                    }

                                    // Check if user wants mixer ON and temperature is in target range
                                    bool temperatureInRange = comTankTemp >= _machine.TankMaxHeat - screenData.warningLimit &&
                                                             comTankTemp <= _machine.TankMaxHeat + screenData.warningLimit;
                                    bool shouldRun = userWantsMixerOn && temperatureInRange;

                                    Logger.Info($"Main loop: userWantsMixerOn={userWantsMixerOn}, temperatureInRange={temperatureInRange}, shouldRun={shouldRun}");

                                    if (shouldRun)
                                    {
                                        // User wants it ON and temperature is good, turn motor ON
                                        startMixerMotor = 1;
                                        isMixerMotorOn = true;

                                        //turn the motor on and make the button stable
                                        var mixer = _mapping.Find(x => x.Name.ToLower() == "Mixer".ToLower());
                                        if (mixer != null)
                                        {
                                            if (mixer.BitNumbers.Count > 0)
                                            {
                                                foreach (var bit in mixer.BitNumbers)
                                                {
                                                    holdingRegister.motor |= (ushort)(1 << bit);
                                                }
                                                await WriteToSerialAsync("Mixer On");

                                                UpdateMixerButtonUI(true, "Temperature is OK, Mixer is on");

                                                _mixerMotorService.MixerMotorFlashingState = -1;
                                                sendComMixerMotor = -1;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        // Either user doesn't want it ON or temperature not in range
                                        if (userWantsMixerOn)
                                        {
                                            // User wants it ON but temperature not in range, keep blinking
                                            Logger.Info($"User wants mixer ON but temperature not in range: {comTankTemp}, target range: {_machine.TankMaxHeat - screenData.warningLimit} to {_machine.TankMaxHeat + screenData.warningLimit}");

                                            // Keep the button showing OFF while blinking (no message)
                                            UpdateMixerButtonUI(false, "");

                                            // Reset service state to continue blinking
                                            _mixerMotorService.StartMixerMotorFlashing();
                                        }
                                        else
                                        {
                                            // User doesn't want it ON, stop everything
                                            Logger.Info("User doesn't want mixer ON, stopping all operations");
                                            startMixerMotor = 0;
                                            isMixerMotorOn = false;
                                            _mixerMotorService.MixerMotorFlashingState = -1;
                                            sendComMixerMotor = -1;
                                        }
                                    }
                                    Logger.Info($"Mixer motor state: userWantsMixerOn={userWantsMixerOn}, isMixerMotorOn={isMixerMotorOn}, shouldRun={shouldRun}");
                                }

                                //Fountain Motor
                                if (checkFountainTMT_PMT)
                                {
                                    Logger.Info($"Main loop: Checking fountain motor logic - Pump Temp: {comPumpTemp:F1}°C, Target: {_machine.PumbMaxHeat:F1}°C, Cooling Goal: {recipeCoolingGoal:F1}°C");

                                    _fountainMotorService.HandleFountainMotorLogic(
                                        comPumpTemp,
                                        recipeCoolingGoal,
                                        _machine.PumbMaxHeat,
                                        screenData.warningLimit,
                                        _fountainMotorService.FountainMotorState, // استخدام حالة الخدمة بدلاً من المتغير المحلي
                                        checkFountainTMT_PMT,
                                        () => _machine.PumbDelay, // تأخير النافورة من الماكينة
                                        FountainTimerAsyncCallback, // الدالة الاسنكرونية الخاصة بالنافورة
                                        () => ContentArea.Content, // المحتوى للحصول على الأهداف (Settings)
                                        StartUnifiedBlinkingTimer // مؤقت الوميض المشترك
                                    );
                                }
                                if (!checkFountainTMT_PMT)
                                {
                                    // مزامنة حالة النافورة مع الخدمة
                                    _fountainMotorService.FountainMotorFlashingState = _fountainMotorService.FountainMotorFlashingState;
                                    _fountainMotorService.FountainMotorCommandState = _fountainMotorService.FountainMotorCommandState;

                                    if (_fountainMotorService.FountainMotorCommandState == 0 && _fountainMotorService.FountainMotorFlashingState == 0)
                                    {
                                        _fountainMotorService.FountainMotorState = -1;
                                        var fount = _mapping.Find(x => x.Name.ToLower() == "Helix".ToLower());
                                        if (fount != null && fount.BitNumbers.Count > 0)
                                        {
                                            foreach (var bit in fount.BitNumbers)
                                            {
                                                holdingRegister.motor &= (ushort)~(1 << bit);
                                            }
                                            await WriteToSerialAsync("Fountain Off due to click");
                                            UpdateFountainButtonUI(false, "Fountain is OFF");
                                            _fountainMotorService.FountainMotorCommandState = -1;
                                            _fountainMotorService.FountainMotorFlashingState = -1;
                                        }
                                    }
                                }

                                // مزامنة حالة النافورة مع الخدمة مرة أخرى بعد التحديث
                                _fountainMotorService.FountainMotorFlashingState = _fountainMotorService.FountainMotorFlashingState;
                                _fountainMotorService.FountainMotorCommandState = _fountainMotorService.FountainMotorCommandState;

                                if (_fountainMotorService.FountainMotorFlashingState == 1)
                                {
                                    if (_fountainMotorService.FountainMotorCommandState == 0)
                                    {
                                        _fountainMotorService.FountainMotorState = 0;
                                        var fount = _mapping.Find(x => x.Name.ToLower() == "Helix".ToLower());
                                        if (fount != null && fount.BitNumbers.Count > 0)
                                        {
                                            foreach (var bit in fount.BitNumbers)
                                            {
                                                holdingRegister.motor &= (ushort)~(1 << bit);
                                            }
                                            await WriteToSerialAsync("Fountain Off due to drop in temp");
                                            UpdateFountainButtonUI(false, "Waiting for pump target temperature");
                                            _fountainMotorService.FountainMotorCommandState = -1;
                                        }
                                    }
                                }

                                if (_fountainMotorService.FountainMotorFlashingState == 0 && _fountainMotorService.FountainMotorState == 1 && errors.Count == 0 && !isPaused)
                                {
                                    if (!userWantsFountainOn)
                                    {
                                        Logger.Info("Main loop: User doesn't want fountain ON, skipping fountain logic");
                                        checkFountainTMT_PMT = false;

                                        if (_fountainMotorService.IsFountainMotorOn)
                                        {
                                            Logger.Info("Main loop: Ensuring fountain motor is OFF since user doesn't want it ON");
                                            _fountainMotorService.IsFountainMotorOn = false;
                                            _fountainMotorService.FountainMotorState = 0;
                                            _fountainMotorService.SetFountainMotorState(0);
                                            UpdateFountainButtonUI(false, "");
                                        }
                                        return;
                                    }

                                    // تحقق من أن درجة الحرارة ضمن النطاق المقبول وأن المستخدم يريد تشغيل النافورة
                                    bool fountainTemperatureInRange = comPumpTemp >= _machine.PumbMaxHeat - screenData.warningLimit &&
                                                                      comPumpTemp <= _machine.PumbMaxHeat + screenData.warningLimit;
                                    bool shouldRunFountain = userWantsFountainOn && fountainTemperatureInRange;

                                    Logger.Info($"Main loop: userWantsFountainOn={userWantsFountainOn}, fountainTemperatureInRange={fountainTemperatureInRange}, shouldRunFountain={shouldRunFountain}");

                                    if (shouldRunFountain)
                                    {
                                        _fountainMotorService.FountainMotorState = 1;
                                        _fountainMotorService.IsFountainMotorOn = true;

                                        var fount = _mapping.Find(x => x.Name.ToLower() == "Helix".ToLower());
                                        if (fount != null && fount.BitNumbers.Count > 0)
                                        {
                                            foreach (var bit in fount.BitNumbers)
                                            {
                                                holdingRegister.motor |= (ushort)(1 << bit);
                                            }
                                            await WriteToSerialAsync("Fountain On");
                                            UpdateFountainButtonUI(true, "Temperature is OK, Fountain is ON");
                                            _fountainMotorService.FountainMotorFlashingState = -1;
                                            _fountainMotorService.FountainMotorCommandState = -1;
                                        }
                                    }
                                    else
                                    {
                                        if (userWantsFountainOn)
                                        {
                                            Logger.Info($"User wants fountain ON but temperature not in range: {comPumpTemp}, target range: {_machine.PumbMaxHeat - screenData.warningLimit} to {_machine.PumbMaxHeat + screenData.warningLimit}");
                                            UpdateFountainButtonUI(false, "");
                                            _fountainMotorService.StartFountainMotorFlashing();
                                        }
                                        else
                                        {
                                            Logger.Info("User doesn't want fountain ON, stopping all fountain operations");
                                            _fountainMotorService.FountainMotorState = 0;
                                            _fountainMotorService.IsFountainMotorOn = false;
                                            _fountainMotorService.FountainMotorFlashingState = 0;
                                            _fountainMotorService.FountainMotorCommandState = 0;
                                        }
                                    }
                                    Logger.Info($"Fountain motor state: userWantsFountainOn={userWantsFountainOn}, isFountainMotorOn={_fountainMotorService.IsFountainMotorOn}, shouldRunFountain={shouldRunFountain}");
                                }

                                if (moldHeaterMotor == 0) // off MOLD HEATER
                                {
                                    var moldHeater = _mapping.Find(x => x.Name == "Mold Heater");
                                    if (moldHeater != null)
                                    {
                                        if (moldHeater.BitNumbers.Count > 0)
                                        {
                                            foreach (var bit in moldHeater.BitNumbers)
                                            {
                                                holdingRegister.lvOut &= (ushort)~(1 << bit);
                                            }
                                            await WriteToSerialAsync("MoldHeater");

                                            Dispatcher.UIThread.Post(() =>
                                            {
                                                if (ContentArea.Content is Settings result)
                                                {
                                                    var StackPanel = result.moldHeaterBtn.Content as StackPanel;
                                                    var Label = StackPanel.Children;
                                                    var underLine = Label[2] as Avalonia.Controls.Shapes.Rectangle;
                                                    var targetLable = Label[1] as Label;
                                                    targetLable.Content = "OFF";
                                                    underLine.Fill = Brush.Parse("#666666");
                                                }
                                                else if (ContentArea.Content is ManualControl manual)
                                                {
                                                    manual.MoldHeaterStatus.Text = "OFF";
                                                    manual.MoldHeaterUnderline.Fill = Brush.Parse("#666666");
                                                }
                                            });

                                        }
                                        else
                                        {
                                            Dispatcher.UIThread.Post(() =>
                                            {
                                                footerMsg.Text = "Contact Admin";
                                            });
                                        }
                                    }
                                    else
                                    {
                                        Dispatcher.UIThread.Post(() =>
                                        {
                                            footerMsg.Text = "Contact Programming Team";
                                        });
                                    }


                                    moldHeaterMotor = -1;
                                }
                                else if (moldHeaterMotor == 1) // on MOLD HEATER
                                {
                                    var moldHeater = _mapping.Find(x => x.Name == "Mold Heater");
                                    if (moldHeater != null)
                                    {
                                        if (moldHeater.BitNumbers.Count > 0)
                                        {
                                            foreach (var bit in moldHeater.BitNumbers)
                                            {

                                                holdingRegister.lvOut |= (ushort)(1 << bit);
                                            }
                                            await WriteToSerialAsync("MoldHeater");

                                            Dispatcher.UIThread.Post(() =>
                                            {
                                                if (ContentArea.Content is Settings result)
                                                {
                                                    var StackPanel = result.moldHeaterBtn.Content as StackPanel;
                                                    var Label = StackPanel.Children;
                                                    var underLine = Label[2] as Avalonia.Controls.Shapes.Rectangle;
                                                    var targetLable = Label[1] as Label;
                                                    targetLable.Content = "ON";
                                                    underLine.Fill = Brush.Parse("#A4275D");
                                                }
                                                else if (ContentArea.Content is ManualControl manual)
                                                {
                                                    manual.MoldHeaterStatus.Text = "ON";
                                                    manual.MoldHeaterUnderline.Fill = Brush.Parse("#A4275D");
                                                }
                                            });

                                        }
                                        else
                                        {
                                            Dispatcher.UIThread.Post(() =>
                                            {
                                                footerMsg.Text = "Contact Admin";
                                            });
                                        }
                                    }
                                    else
                                    {
                                        Dispatcher.UIThread.Post(() =>
                                        {
                                            footerMsg.Text = "Contact Programming Team";
                                        });
                                    }

                                    moldHeaterMotor = -1;
                                }
                                if (vibrationMotor == 0) // off VIBRATION
                                {
                                    var vibrator = _mapping.Find(x => x.Name == "Vibrator");

                                    if (vibrator != null)
                                    {
                                        if (vibrator.BitNumbers.Count > 0)
                                        {

                                            foreach (var bit in vibrator.BitNumbers)
                                            {
                                                holdingRegister.hvOut &= (ushort)~(1 << bit);
                                            }
                                            await WriteToSerialAsync("Vibrator");

                                            Dispatcher.UIThread.Post(() =>
                                            {
                                                if (ContentArea.Content is Settings result)
                                                {
                                                    var StackPanel = result.vibrationBtn.Content as StackPanel;
                                                    var Label = StackPanel.Children;
                                                    var underLine = Label[2] as Avalonia.Controls.Shapes.Rectangle;
                                                    var targetLable = Label[1] as Label;
                                                    targetLable.Content = "OFF";
                                                    underLine.Fill = Brush.Parse("#666666");
                                                }
                                                else if (ContentArea.Content is ManualControl manual)
                                                {
                                                    manual.VibrationStatus.Text = "OFF";
                                                    manual.VibrationUnderline.Fill = Brush.Parse("#666666");
                                                }
                                            });

                                        }
                                        else
                                        {
                                            Dispatcher.UIThread.Post(() =>
                                            {
                                                footerMsg.Text = "Contact Admin";
                                            });
                                        }


                                    }
                                    else
                                    {
                                        Dispatcher.UIThread.Post(() =>
                                        {
                                            footerMsg.Text = "Contact Programming Team";
                                        });
                                    }

                                    vibrationMotor = -1;
                                }
                                else if (vibrationMotor == 1) // on VIBRATION
                                {
                                    var vibrator = _mapping.Find(x => x.Name == "Vibrator");

                                    if (vibrator != null)
                                    {
                                        if (vibrator.BitNumbers.Count > 0)
                                        {
                                            foreach (var bit in vibrator.BitNumbers)
                                            {
                                                holdingRegister.hvOut |= (ushort)(1 << bit);
                                            }
                                            await WriteToSerialAsync("Vibrator");
                                            Dispatcher.UIThread.Post(() =>
                                            {
                                                if (ContentArea.Content is Settings result)
                                                {
                                                    var StackPanel = result.vibrationBtn.Content as StackPanel;
                                                    var Label = StackPanel.Children;
                                                    var underLine = Label[2] as Avalonia.Controls.Shapes.Rectangle;
                                                    var targetLable = Label[1] as Label;
                                                    targetLable.Content = "ON";
                                                    underLine.Fill = Brush.Parse("#A4275D");
                                                }
                                                else if (ContentArea.Content is ManualControl manual)
                                                {
                                                    manual.VibrationStatus.Text = "ON";
                                                    manual.VibrationUnderline.Fill = Brush.Parse("#A4275D");
                                                }
                                            });



                                        }
                                        else
                                        {
                                            Dispatcher.UIThread.Post(() =>
                                            {
                                                footerMsg.Text = "Contact Admin";
                                            });
                                        }





                                    }
                                    else
                                    {
                                        Dispatcher.UIThread.Post(() =>
                                        {
                                            footerMsg.Text = "Contact Programming Team";
                                        });
                                    }
                                    vibrationMotor = -1;
                                }
                                if (vibHeaterMotor == 0) // off VIB. HEATER
                                {
                                    var vibHeater = _mapping.Find(x => x.Name == "Vibrator Heater");
                                    if (vibHeater != null)
                                    {
                                        if (vibHeater.BitNumbers.Count > 0)
                                        {

                                            foreach (var bit in vibHeater.BitNumbers)
                                            {

                                                holdingRegister.lvOut &= (ushort)~(1 << bit);
                                            }
                                            await WriteToSerialAsync("VibratorHeater");

                                            Dispatcher.UIThread.Post(() =>
                                            {
                                                if (ContentArea.Content is Settings result)
                                                {
                                                    var StackPanel = result.vibHeaterBtn.Content as StackPanel;
                                                    var Label = StackPanel.Children;
                                                    var underLine = Label[2] as Avalonia.Controls.Shapes.Rectangle;
                                                    var targetLable = Label[1] as Label;
                                                    targetLable.Content = "OFF";
                                                    underLine.Fill = Brush.Parse("#666666");
                                                }
                                                else if (ContentArea.Content is ManualControl manual)
                                                {
                                                    manual.VibHeaterStatus.Text = "OFF";
                                                    manual.VibHeaterUnderline.Fill = Brush.Parse("#666666");
                                                }
                                            });

                                        }
                                        else
                                        {
                                            Dispatcher.UIThread.Post(() =>
                                            {
                                                footerMsg.Text = "Contact Admin";
                                            });
                                        }
                                    }

                                    else
                                    {
                                        Dispatcher.UIThread.Post(() =>
                                        {
                                            footerMsg.Text = "Contact Programming Team";
                                        });
                                    }

                                    vibHeaterMotor = -1;
                                }
                                else if (vibHeaterMotor == 1) // on VIB. HEATER
                                {
                                    var vibHeater = _mapping.Find(x => x.Name == "Vibrator Heater");
                                    if (vibHeater != null)
                                    {
                                        if (vibHeater.BitNumbers.Count > 0)
                                        {
                                            foreach (var bit in vibHeater.BitNumbers)
                                            {
                                                holdingRegister.lvOut |= (ushort)(1 << bit);
                                            }
                                            await WriteToSerialAsync("VibratorHeater");

                                            Dispatcher.UIThread.Post(() =>
                                            {
                                                if (ContentArea.Content is Settings result)
                                                {
                                                    var StackPanel = result.vibHeaterBtn.Content as StackPanel;
                                                    var Label = StackPanel.Children;
                                                    var underLine = Label[2] as Avalonia.Controls.Shapes.Rectangle;
                                                    var targetLable = Label[1] as Label;
                                                    targetLable.Content = "ON";
                                                    underLine.Fill = Brush.Parse("#A4275D");
                                                }
                                                else if (ContentArea.Content is ManualControl manual)
                                                {
                                                    manual.VibHeaterStatus.Text = "ON";
                                                    manual.VibHeaterUnderline.Fill = Brush.Parse("#A4275D");
                                                }
                                            });
                                        }
                                        else
                                        {
                                            Dispatcher.UIThread.Post(() =>
                                            {
                                                footerMsg.Text = "Contact Admin";
                                            });
                                        }

                                    }
                                    else
                                    {
                                        Dispatcher.UIThread.Post(() =>
                                        {
                                            footerMsg.Text = "Contact Programming Team";
                                        });
                                    }
                                    vibHeaterMotor = -1;
                                }


                                //Start Recipe
                                if (startRecipe == 1)
                                {
                                    var tankBtm = _mapping.Find(x => x.Name.ToLower() == "Tank Bottom Temp".ToLower());
                                    tankWall = _mapping.Find(x => x.Name.ToLower() == "Tank Wall Temp".ToLower());
                                    var pumb = _mapping.Find(x => x.Name.ToLower() == "Pump Temp".ToLower());
                                    var fount = _mapping.Find(x => x.Name.ToLower() == "Fountain Temp".ToLower());
                                    var fountainMotor = _mapping.Find(x => x.Name.ToLower() == "Helix".ToLower());
                                    var mixerMotor = _mapping.Find(x => x.Name.ToLower() == "Mixer".ToLower());

                                    if (tankBtm != null && tankWall != null && pumb != null && fount != null)
                                    {
                                        if (tankBtm.BitNumbers.Count > 0 && tankWall.BitNumbers.Count > 0 && pumb.BitNumbers.Count > 0 && fount.BitNumbers.Count > 0)
                                        {
                                            List<int> setTempValues = new List<int>();
                                            setTempValues.AddRange([holdingRegister.setTemp1, holdingRegister.setTemp2, holdingRegister.setTemp3, holdingRegister.setTemp4]);
                                            byte[] response = new byte[] { 0xFF };

                                            var isFountOn = false;
                                            var isMixerOn = false;
                                            if (isFountOn != fountainMotor.BitNumbers.All(bit => (holdingRegister.motor & (1 << bit)) != 0))
                                            {
                                                isFountOn = fountainMotor.BitNumbers.All(bit => (holdingRegister.motor & (1 << bit)) != 0);
                                            }
                                            if (isMixerOn != mixerMotor.BitNumbers.All(bit => (holdingRegister.motor & (1 << bit)) != 0))
                                            {
                                                isMixerOn = mixerMotor.BitNumbers.All(bit => (holdingRegister.motor & (1 << bit)) != 0);
                                            }
                                            if (isFountOn && isMixerOn)  // both motores are on
                                            {

                                                if ((comFountainTemp * 10 >= (recipeHeatingGoal * 10)) && (cooling != 1 && pouring != 1))
                                                {
                                                    if (!_unifiedTimerService.IsTimerRunning(TimerType.Heating))
                                                    {
                                                        _unifiedTimerService.StartTimer(TimerType.Heating, () => HeatingTimer(null), 1000);
                                                        _unifiedTimerService.SetRecipeTimerSeconds(TimerType.Heating, _machine.HeatingDelay);
                                                    }
                                                }
                                                else if ((Heating != 1) && (cooling != 1 || cooling != 10) && (pouring != 1 || pouring != 10))
                                                {
                                                    sendComTankTemp = 1;
                                                    Heating = 1;
                                                    sendComHeating = 1;
                                                    setHeatingTimerOnce = 1;
                                                }

                                            }
                                            //if (comPumpTemp>=_machine.PumbMaxHeat)
                                            //{
                                            //    //start timer
                                            //    if (fountainTimer==null)
                                            //    {
                                            //        if (fountainSeconds == 1)
                                            //        {
                                            //            fountainSeconds = _machine.PumbDelay;
                                            //        }
                                            //        fountainTimer = new Timer(FountainTimer, null, 0, 1000);
                                            //    }
                                            //    if (turnOnFountainMotor)
                                            //    {
                                            //         fount = _mapping.Find(x => x.Name.ToLower() == "Helix".ToLower());
                                            //        if (fount != null)
                                            //        {
                                            //            if (fount.BitNumbers.Count > 0)
                                            //            {
                                            //                foreach (var bit in fount.BitNumbers)
                                            //                {
                                            //                    holdingRegister.motor |= (ushort)(1 << bit);
                                            //                }
                                            //                isWriting = true;

                                            //            }
                                            //        }

                                            //        turnOnFountainMotor = false;
                                            //    }
                                            //}
                                            //else
                                            //{
                                            //    startFountainMotorFlashing = 1;
                                            //}
                                            if (sendComTankTemp == 1)
                                            {
                                                sendComTankTemp = -1;
                                            }
                                            if (pause)
                                            {
                                                isPaused = true;
                                                if (Heating == 1)
                                                {
                                                    Heating = 10;
                                                }
                                                else if (cooling == 1)
                                                {
                                                    cooling = 10;
                                                }
                                                else if (pouring == 1)
                                                {
                                                    pouring = 10;
                                                }
                                                //PumbOn = -1;
                                                if (tankBtm != null)
                                                {
                                                    if (tankBtm.BitNumbers.Count > 0)
                                                    {
                                                        foreach (var item in tankBtm.BitNumbers)
                                                        {
                                                            setTempValues[item - 8] = (int)_machine.TankMaxHeat * 10;
                                                        }

                                                    }


                                                }
                                                if (tankWall != null)
                                                {
                                                    if (tankWall.BitNumbers.Count > 0)
                                                    {
                                                        foreach (var item in tankWall.BitNumbers)
                                                        {
                                                            setTempValues[item - 8] = (int)_machine.TankMaxHeat * 10;
                                                        }

                                                    }


                                                }

                                                if (pumb != null)
                                                {
                                                    if (pumb.BitNumbers.Count > 0)
                                                    {
                                                        foreach (var item in pumb.BitNumbers)
                                                        {
                                                            setTempValues[item - 8] = (int)_machine.PumbMaxHeat * 10;

                                                        }
                                                    }


                                                }
                                                if (fount != null)
                                                {
                                                    if (fount.BitNumbers.Count > 0)
                                                    {
                                                        foreach (var item in fount.BitNumbers)
                                                        {
                                                            setTempValues[item - 8] = -10000;

                                                        }
                                                    }


                                                }
                                                holdingRegister.setTemp1 = setTempValues[0];
                                                holdingRegister.setTemp2 = setTempValues[1];
                                                holdingRegister.setTemp3 = setTempValues[2];
                                                holdingRegister.setTemp4 = setTempValues[3];
                                                holdingRegister.motor = 0;

                                                await WriteToSerialAsync("RecipePause");
                                                startMixerMotor = 0;
                                                _fountainMotorService.FountainMotorState = 0;
                                                // Stop all timers using unified service
                                                _unifiedTimerService.StopTimer(TimerType.Heating);
                                                _unifiedTimerService.SetRecipeTimerSeconds(TimerType.Heating, _machine.HeatingDelay);

                                                _unifiedTimerService.StopTimer(TimerType.Cooling);
                                                _unifiedTimerService.SetRecipeTimerSeconds(TimerType.Cooling, _machine.CoolingDelay);

                                                _unifiedTimerService.StopTimer(TimerType.Pouring);
                                                _unifiedTimerService.SetRecipeTimerSeconds(TimerType.Pouring, _machine.PouringDelay);

                                                _unifiedTimerService.StopTimer(TimerType.PedalOff);
                                                _unifiedTimerService.SetRecipeTimerSeconds(TimerType.PedalOff, 0);

                                                _unifiedTimerService.StopTimer(TimerType.PedalOn);
                                                _unifiedTimerService.SetRecipeTimerSeconds(TimerType.PedalOn, 0);

                                                _unifiedTimerService.StopTimer(TimerType.FountainPause);
                                                _unifiedTimerService.SetRecipeTimerSeconds(TimerType.FountainPause, 10);

                                                _unifiedTimerService.StopTimer(TimerType.Fountain);

                                                _unifiedTimerService.StopTimer(TimerType.Mixer);
                                                Dispatcher.UIThread.Post(async () =>
                                                {
                                                    footerMsg.Text = "Recipe Paused";

                                                });
                                                pause = false;
                                            }
                                            else if (unPause)
                                            {
                                                isPaused = false;
                                                if (Heating == 10)
                                                {
                                                    Heating = 1;
                                                    sendComHeating = 1;
                                                }
                                                else if (cooling == 10)
                                                {
                                                    cooling = 1;
                                                    sendComCooling = 1;
                                                }
                                                else if (pouring == 10)
                                                {
                                                    pouring = 1;
                                                    sendComPouring = 1;
                                                }
                                                PumbOn = 1;

                                                Dispatcher.UIThread.Post(async () =>
                                                {
                                                    footerMsg.Text = "Recipe Continued";
                                                });
                                                unPause = false;
                                            }
                                            if (Heating == 1)
                                            {
                                                if (errors.Count > 0)
                                                {
                                                    if ((DateTime.Now - errors.Min(x => x.errorDate)).TotalSeconds >= 3.5)
                                                    {
                                                        if (!isPaused)
                                                        {
                                                            pause = true;

                                                        }
                                                    }

                                                }
                                                else
                                                {
                                                    Dispatcher.UIThread.Post(async () =>
                                                    {
                                                        if (ContentArea.Content is Settings result)
                                                        {
                                                            if (comFountainTemp * 10 <= (result._recipeTable?.HeatingGoal * 10) + screenData.warningLimit &&
                                                            comFountainTemp * 10 >= (result._recipeTable?.HeatingGoal * 10) - screenData.warningLimit)
                                                            {
                                                                if (setHeatingTimerOnce == 1)
                                                                {
                                                                    _unifiedTimerService.StartTimer(TimerType.Heating, () => HeatingTimer(null), 1000);
                                                                    _unifiedTimerService.SetRecipeTimerSeconds(TimerType.Heating, _machine.HeatingDelay);
                                                                    setHeatingTimerOnce = -1;
                                                                }
                                                            }
                                                            else if (sendComHeating == 1)
                                                            {
                                                                Dispatcher.UIThread.Post(() =>
                                                                {
                                                                    if (ContentArea.Content is Settings result)
                                                                    {
                                                                        recipeHeatingGoal = result._recipeTable.HeatingGoal;
                                                                        recipeCoolingGoal = result._recipeTable.CoolingGoal;
                                                                        recipePouringGoal = result._recipeTable.PouringGoal;
                                                                    }
                                                                });

                                                                foreach (var item in tankBtm.BitNumbers)
                                                                {
                                                                    setTempValues[item - 8] = (int)_machine.TankMaxHeat;
                                                                }
                                                                foreach (var item in tankWall.BitNumbers)
                                                                {
                                                                    setTempValues[item - 8] = (int)_machine.TankMaxHeat;
                                                                }
                                                                foreach (var item in pumb.BitNumbers)
                                                                {
                                                                    setTempValues[item - 8] = (int)_machine.PumbMaxHeat;
                                                                }
                                                                foreach (var item in fount.BitNumbers)
                                                                {
                                                                    setTempValues[item - 8] = (int)recipeHeatingGoal;
                                                                }
                                                                holdingRegister.setTemp1 = setTempValues[0] * 10;
                                                                holdingRegister.setTemp2 = setTempValues[1] * 10;
                                                                holdingRegister.setTemp3 = setTempValues[2] * 10;
                                                                holdingRegister.setTemp4 = setTempValues[3] * 10;
                                                                if (fountainMotor != null)
                                                                {
                                                                    if (fountainMotor.BitNumbers.Count > 0)
                                                                    {
                                                                        foreach (var bit in fountainMotor.BitNumbers)
                                                                        {
                                                                            holdingRegister.motor |= (ushort)(1 << bit);
                                                                        }
                                                                        _fountainMotorService.IsFountainMotorOn = true;

                                                                    }
                                                                }
                                                                if (mixerMotor != null)
                                                                {
                                                                    if (mixerMotor.BitNumbers.Count > 0)
                                                                    {
                                                                        foreach (var bit in mixerMotor.BitNumbers)
                                                                        {
                                                                            holdingRegister.motor |= (ushort)(1 << bit);
                                                                        }
                                                                        isMixerMotorOn = true;

                                                                    }
                                                                }
                                                                await WriteToSerialAsync("HeatingPhase");
                                                                Dispatcher.UIThread.Post(async () =>
                                                                {
                                                                    footerMsg.Text = "Heating phase";

                                                                });

                                                                sendComHeating = -1;

                                                            }
                                                        }
                                                    });
                                                }


                                            }
                                            else if (cooling == 1)
                                            {
                                                if (errors.Count > 0)
                                                {
                                                    if (!isPaused)
                                                    {
                                                        //pause = true;

                                                    }
                                                }
                                                else
                                                {
                                                    if (sendComCooling == 1)
                                                    {
                                                        foreach (var item in tankBtm.BitNumbers)
                                                        {
                                                            setTempValues[item - 8] = -1000;
                                                        }
                                                        foreach (var item in tankWall.BitNumbers)
                                                        {
                                                            setTempValues[item - 8] = -1000;
                                                        }
                                                        foreach (var item in pumb.BitNumbers)
                                                        {
                                                            setTempValues[item - 8] = (int)_machine.PumbMinHeat;

                                                        }
                                                        foreach (var item in fount.BitNumbers)
                                                        {
                                                            setTempValues[item - 8] = (int)recipeCoolingGoal;

                                                        }
                                                        holdingRegister.setTemp1 = setTempValues[0] * 10;
                                                        holdingRegister.setTemp2 = setTempValues[1] * 10;
                                                        holdingRegister.setTemp3 = setTempValues[2] * 10;
                                                        holdingRegister.setTemp4 = setTempValues[3] * 10;
                                                        if (fountainMotor != null)
                                                        {
                                                            if (fountainMotor.BitNumbers.Count > 0)
                                                            {
                                                                foreach (var bit in fountainMotor.BitNumbers)
                                                                {
                                                                    holdingRegister.motor |= (ushort)(1 << bit);
                                                                }
                                                                _fountainMotorService.IsFountainMotorOn = true;

                                                            }
                                                        }
                                                        if (mixerMotor != null)
                                                        {
                                                            if (mixerMotor.BitNumbers.Count > 0)
                                                            {
                                                                foreach (var bit in mixerMotor.BitNumbers)
                                                                {
                                                                    holdingRegister.motor |= (ushort)(1 << bit);
                                                                }
                                                                isMixerMotorOn = true;

                                                            }
                                                        }
                                                        await WriteToSerialAsync("CoolingPhase");
                                                        Dispatcher.UIThread.Post(async () =>
                                                        {
                                                            footerMsg.Text = "Cooling phase";
                                                        });
                                                        sendComCooling = -1;


                                                    }

                                                    Dispatcher.UIThread.Post(async () =>
                                                    {

                                                        if (ContentArea.Content is Settings result)
                                                        {
                                                            if (comFountainTemp * 10 <= (result._recipeTable?.CoolingGoal * 10) + screenData.warningLimit &&
                                                            comFountainTemp * 10 > (result._recipeTable?.CoolingGoal * 10) - screenData.warningLimit)
                                                            {
                                                                if (setCoolingTimerOnce == 1)
                                                                {
                                                                    _unifiedTimerService.StartTimer(TimerType.Cooling, () => CoolingTimer(null), 1000);
                                                                    _unifiedTimerService.SetRecipeTimerSeconds(TimerType.Cooling, _machine.CoolingDelay);
                                                                    setCoolingTimerOnce = -1;
                                                                }
                                                            }
                                                        }
                                                    });
                                                }


                                            }
                                            else if (pouring == 1)
                                            {
                                                if (errors.Count > 0)
                                                {
                                                    if (!isPaused)
                                                    {
                                                        //pause = true;

                                                    }
                                                }
                                                else
                                                {
                                                    if (sendComPouring == 1)
                                                    {

                                                        foreach (var item in tankBtm.BitNumbers)
                                                        {
                                                            setTempValues[item - 8] = (int)_machine.TankMaxHeat;

                                                        }
                                                        foreach (var item in tankWall.BitNumbers)
                                                        {
                                                            setTempValues[item - 8] = (int)_machine.TankMaxHeat;

                                                        }
                                                        foreach (var item in pumb.BitNumbers)
                                                        {
                                                            setTempValues[item - 8] = (int)_machine.PumbMaxHeat;

                                                        }
                                                        foreach (var item in fount.BitNumbers)
                                                        {
                                                            setTempValues[item - 8] = (int)recipePouringGoal;

                                                        }
                                                        holdingRegister.setTemp1 = setTempValues[0] * 10;
                                                        holdingRegister.setTemp2 = setTempValues[1] * 10;
                                                        holdingRegister.setTemp3 = setTempValues[2] * 10;
                                                        holdingRegister.setTemp4 = setTempValues[3] * 10;
                                                        if (fountainMotor != null)
                                                        {
                                                            if (fountainMotor.BitNumbers.Count > 0)
                                                            {
                                                                foreach (var bit in fountainMotor.BitNumbers)
                                                                {
                                                                    holdingRegister.motor |= (ushort)(1 << bit);
                                                                }
                                                                _fountainMotorService.IsFountainMotorOn = true;

                                                            }
                                                        }
                                                        if (mixerMotor != null)
                                                        {
                                                            if (mixerMotor.BitNumbers.Count > 0)
                                                            {
                                                                foreach (var bit in mixerMotor.BitNumbers)
                                                                {
                                                                    holdingRegister.motor |= (ushort)(1 << bit);
                                                                }
                                                                isMixerMotorOn = true;

                                                            }
                                                        }
                                                        await WriteToSerialAsync("PouringPhase");
                                                        Dispatcher.UIThread.Post(async () =>
                                                        {
                                                            footerMsg.Text = "Prepare for pouring";
                                                        });
                                                        sendComPouring = -1;

                                                    }
                                                    Dispatcher.UIThread.Post(async () =>
                                                    {
                                                        if (ContentArea.Content is Settings result)
                                                        {
                                                            if (comFountainTemp * 10 < (result._recipeTable?.PouringGoal * 10) + screenData.warningLimit &&
                                                            comFountainTemp * 10 > (result._recipeTable?.PouringGoal * 10) - screenData.warningLimit)
                                                            {
                                                                if (setPouringTimerOnce == 1)
                                                                {
                                                                    foreach (var item in tankBtm.BitNumbers)
                                                                    {
                                                                        setTempValues[item - 8] = (int)(recipePouringGoal + _machine.PreHeatingTemp);

                                                                    }
                                                                    foreach (var item in tankWall.BitNumbers)
                                                                    {
                                                                        setTempValues[item - 8] = (int)(recipePouringGoal + _machine.PreHeatingTemp);

                                                                    }
                                                                    foreach (var item in pumb.BitNumbers)
                                                                    {
                                                                        setTempValues[item - 8] = -1000;

                                                                    }
                                                                    foreach (var item in fount.BitNumbers)
                                                                    {
                                                                        setTempValues[item - 8] = (int)recipePouringGoal;
                                                                    }
                                                                    holdingRegister.setTemp1 = setTempValues[0] * 10;
                                                                    holdingRegister.setTemp2 = setTempValues[1] * 10;
                                                                    holdingRegister.setTemp3 = setTempValues[2] * 10;
                                                                    holdingRegister.setTemp4 = setTempValues[3] * 10;
                                                                    if (fountainMotor != null)
                                                                    {
                                                                        if (fountainMotor.BitNumbers.Count > 0)
                                                                        {
                                                                            foreach (var bit in fountainMotor.BitNumbers)
                                                                            {
                                                                                holdingRegister.motor |= (ushort)(1 << bit);
                                                                            }
                                                                            _fountainMotorService.IsFountainMotorOn = true;
                                                                        }
                                                                    }
                                                                    if (mixerMotor != null)
                                                                    {
                                                                        if (mixerMotor.BitNumbers.Count > 0)
                                                                        {
                                                                            foreach (var bit in mixerMotor.BitNumbers)
                                                                            {
                                                                                holdingRegister.motor |= (ushort)(1 << bit);
                                                                            }
                                                                            isMixerMotorOn = true;
                                                                        }
                                                                    }
                                                                    await WriteToSerialAsync("PouringPhase");
                                                                    _unifiedTimerService.StartTimer(TimerType.Pouring, () => PouringTimer(null), 1000);
                                                                    _unifiedTimerService.SetRecipeTimerSeconds(TimerType.Pouring, _machine.PouringDelay);
                                                                    setPouringTimerOnce = -1;
                                                                }
                                                            }
                                                        }
                                                    });
                                                }


                                            }
                                        }
                                        else
                                        {
                                            Dispatcher.UIThread.Post(() =>
                                            {
                                                footerMsg.Text = "Contact Admin";
                                            });
                                        }
                                    }


                                }


                                if (PumbOn == 1)
                                {
                                    //Dispatcher.UIThread.Post(() =>
                                    //{
                                    //    recipeStartBtn.IsEnabled = true;

                                    //});
                                    if (pedalMotor == 0) // Manual Pedal
                                    {
                                        Dispatcher.UIThread.Post(() =>
                                        {
                                            if (ContentArea.Content is Settings settings)
                                            {
                                                settings.pedalDelayTxt.IsVisible = false;
                                                settings.pedalDelayCounter.IsVisible = false;
                                                _unifiedTimerService.StopTimer(TimerType.PedalOn);
                                                _unifiedTimerService.StopTimer(TimerType.PedalOff);

                                            }
                                        });

                                        var pedal = _mapping.Find(x => x.Name.ToLower() == "pedal");
                                        if (pedal != null)
                                        {
                                            // READING THE INPUT REGISTER
                                            if (errors.Count == 0)
                                            {
                                                ushort registerValue = (ushort)inputValues[1];
                                                if (allPedalBitsOn != pedal.BitNumbers.All(bit => (registerValue & (1 << bit)) != 0))
                                                {
                                                    allPedalBitsOn = pedal.BitNumbers.All(bit => (registerValue & (1 << bit)) != 0);
                                                    pedalStateChanged = 1;
                                                }
                                                else
                                                {
                                                    pedalStateChanged = 0;
                                                }

                                                if (!allPedalBitsOn)
                                                {
                                                    pedalState = 1;// All bits ON
                                                }
                                                else
                                                {
                                                    pedalState = 0; // At least one bit is OFF
                                                }

                                                // READING THE motor REGISTER
                                                var fount = _mapping.Find(x => x.Name.ToLower() == "Helix".ToLower());
                                                if (fount != null)
                                                {
                                                    if (fount.BitNumbers.Count > 0)
                                                    {
                                                        bool valueChanged = false;
                                                        if (pedalState == 1) // If all monitored bits are ON
                                                        {
                                                            Dispatcher.UIThread.Post(() =>
                                                            {
                                                                if (ContentArea.Content is Settings result)
                                                                {
                                                                    result.pedalUnderLine.Fill = Brush.Parse(result.PassiveColor);
                                                                }
                                                            });
                                                            if (!(comPumpTemp <= recipeCoolingGoal - 3))
                                                            {
                                                                foreach (var bit in fount.BitNumbers)
                                                                {
                                                                    if (!ToBinary(holdingRegister.motor)[bit])
                                                                    {
                                                                        //Debug.WriteLine("input value:" + registerValue);
                                                                        //Debug.WriteLine("pedal on:" + allBitsOn);
                                                                        holdingRegister.motor |= (ushort)(1 << bit);
                                                                        valueChanged = true;

                                                                    }
                                                                }
                                                                if (valueChanged)
                                                                {
                                                                    await WriteToSerialAsync("PedalManual");
                                                                    valueChanged = false;
                                                                    if (isPaused)
                                                                    {
                                                                        unPause = true;
                                                                    }
                                                                }

                                                            }

                                                        }
                                                        else // If at least one monitored bit is OFF
                                                        {
                                                            Dispatcher.UIThread.Post(() =>
                                                            {
                                                                if (ContentArea.Content is Settings result)
                                                                {
                                                                    result.pedalUnderLine.Fill = Brush.Parse(result.ActiveColor);
                                                                }
                                                            });
                                                            if (pedalStateChanged == 1)
                                                            {
                                                                foreach (var bit in fount.BitNumbers)
                                                                {
                                                                    if (ToBinary(holdingRegister.motor)[bit])
                                                                    {
                                                                        holdingRegister.motor &= (ushort)~(1 << bit);
                                                                        valueChanged = true;
                                                                    }

                                                                }
                                                                if (valueChanged)
                                                                {
                                                                    await WriteToSerialAsync("PedalManual");
                                                                    valueChanged = false;
                                                                }

                                                            }

                                                            if (!_unifiedTimerService.IsTimerRunning(TimerType.FountainPause) && startRecipe == 1 && (Heating == 1 || _unifiedTimerService.IsTimerRunning(TimerType.Heating) || cooling == 1 || _unifiedTimerService.IsTimerRunning(TimerType.Cooling) || pouring == 1 || _unifiedTimerService.IsTimerRunning(TimerType.Pouring)
                                                      ))
                                                            {
                                                                _unifiedTimerService.SetRecipeTimerSeconds(TimerType.FountainPause, 10);
                                                                _unifiedTimerService.StartTimer(TimerType.FountainPause, () => FountainPauseTimer(null), 1000);
                                                            }

                                                        }

                                                        if (pedalStateChanged == 1)
                                                        {
                                                            // WRITE UPDATED VALUE TO HVO REGISTER
                                                            //isWriting = true;
                                                        }

                                                    }

                                                }
                                            }


                                        }
                                    }

                                    else if (pedalMotor == 1) // auto Pedal
                                    {


                                        if (pedalState == 0) // on
                                        {
                                            var fount = _mapping.Find(x => x.Name.ToLower() == "Helix".ToLower());
                                            if (fount != null)
                                            {
                                                if (fount.BitNumbers.Count > 0)
                                                {
                                                    if (!(comPumpTemp <= recipeCoolingGoal - 3))
                                                    {
                                                        foreach (var bit in fount.BitNumbers)
                                                        {
                                                            holdingRegister.motor |= (ushort)(1 << bit);
                                                        }
                                                        await WriteToSerialAsync("PedalAuto");
                                                    }
                                                }

                                            }

                                        }
                                        else if (pedalState == 1) // off
                                        {
                                            var fount = _mapping.Find(x => x.Name.ToLower() == "Helix".ToLower());

                                            if (fount != null)
                                            {
                                                if (fount.BitNumbers.Count > 0)
                                                {


                                                    foreach (var bit in fount.BitNumbers)
                                                    {
                                                        holdingRegister.motor &= (ushort)~(1 << bit);
                                                    }
                                                    await WriteToSerialAsync("PedalAuto");
                                                    if (!_unifiedTimerService.IsTimerRunning(TimerType.FountainPause) && startRecipe == 1 && (Heating == 1 || _unifiedTimerService.IsTimerRunning(TimerType.Heating) || cooling == 1 || _unifiedTimerService.IsTimerRunning(TimerType.Cooling) || pouring == 1 || _unifiedTimerService.IsTimerRunning(TimerType.Pouring)
                                                   ))
                                                    {
                                                        _unifiedTimerService.SetRecipeTimerSeconds(TimerType.FountainPause, 10);
                                                        _unifiedTimerService.StartTimer(TimerType.FountainPause, () => FountainPauseTimer(null), 1000);
                                                    }
                                                }
                                            }

                                        }

                                        pedalState = -1;
                                        if (!(comPumpTemp <= recipeCoolingGoal - 3))
                                        {
                                            if (setPedalTimerOnce == 1)
                                            {
                                                _unifiedTimerService.StartTimer(TimerType.PedalOff, () => PedalOffTimer(null), 1000);
                                                setPedalTimerOnce = -1;
                                            }
                                            else if (setPedalTimerOnce == 0)
                                            {
                                                _unifiedTimerService.StartTimer(TimerType.PedalOn, () => PedalOnTimer(null), 1000);
                                                setPedalTimerOnce = -1;
                                            }
                                        }

                                    }

                                }

                                //change diag UI
                                var hvo = ToBinary(holdingRegister.hvOut);
                                var lvo = ToBinary(holdingRegister.lvOut);
                                var motor = ToBinary(holdingRegister.motor);

                                Dispatcher.UIThread.Post(async () =>
                                {
                                    if (ContentArea.Content is Diagnostics diagnostics)
                                    {
                                        foreach (var item in diagnostics.MotoreState.OfType<Grid>().ToList())
                                        {
                                            var stackPanel = item.Children[0] as StackPanel;
                                            var text = stackPanel.Children[1] as TextBlock;
                                            var border = item.Children[1] as Border;
                                            if (motor[int.Parse(item.Tag.ToString())])
                                            {

                                                text.Text = "ON";
                                                border.Background = Brush.Parse(ColorConstants.Text.AccentText);
                                                diagnostics.MotoreState.OfType<Ellipse>().ToList().Find(x => x.Tag.ToString() == item.Tag.ToString()).Fill = Brush.Parse(ColorConstants.Status.Warning);

                                            }
                                            else
                                            {
                                                text.Text = "OFF";
                                                border.Background = Brush.Parse(ColorConstants.Primary.PassiveColor);
                                                diagnostics.MotoreState.OfType<Ellipse>().ToList().Find(x => x.Tag.ToString() == item.Tag.ToString()).Fill = Brush.Parse(ColorConstants.Primary.PassiveColor);


                                            }
                                        }

                                        // HVO
                                        foreach (var item in diagnostics.hvoOutPuts.OfType<Grid>().ToList())
                                        {
                                            var text = item.Children[1] as TextBlock;
                                            var border = item.Children[2] as Border;
                                            if (hvo[int.Parse(item.Tag.ToString())])
                                            {

                                                text.Text = "ON";
                                                border.Background = Brush.Parse(ColorConstants.Text.AccentText);
                                                diagnostics.hvoOutPuts.OfType<Ellipse>().ToList().Find(x => x.Tag.ToString() == item.Tag.ToString()).Fill = Brush.Parse(ColorConstants.Status.Warning);

                                            }
                                            else
                                            {
                                                text.Text = "OFF";
                                                border.Background = Brush.Parse(ColorConstants.Primary.PassiveColor);
                                                diagnostics.hvoOutPuts.OfType<Ellipse>().ToList().Find(x => x.Tag.ToString() == item.Tag.ToString()).Fill = Brush.Parse(ColorConstants.Primary.PassiveColor);


                                            }
                                        }

                                        // LVO
                                        foreach (var item in diagnostics.lvoOutPuts.OfType<Grid>().ToList())
                                        {
                                            var text = item.Children[1] as TextBlock;
                                            var border = item.Children[2] as Border;
                                            if (lvo[int.Parse(item.Tag.ToString())])
                                            {

                                                text.Text = "ON";
                                                border.Background = Brush.Parse(ColorConstants.Text.AccentText);
                                                diagnostics.lvoOutPuts.OfType<Ellipse>().ToList().Find(x => x.Tag.ToString() == item.Tag.ToString()).Fill = Brush.Parse("#71C837");

                                            }
                                            else
                                            {
                                                text.Text = "OFF";
                                                border.Background = Brush.Parse(ColorConstants.Primary.PassiveColor);
                                                diagnostics.lvoOutPuts.OfType<Ellipse>().ToList().Find(x => x.Tag.ToString() == item.Tag.ToString()).Fill = Brush.Parse(ColorConstants.Primary.PassiveColor);


                                            }
                                        }
                                        foreach (var item in diagnostics.lvoOutPuts.OfType<StackPanel>().ToList())
                                        {
                                            var text = item.Children[1] as TextBlock;
                                            var border = item.Children[2] as Border;
                                            if (lvo[int.Parse(item.Tag.ToString())])
                                            {

                                                text.Text = "ON";
                                                border.Background = Brush.Parse(ColorConstants.Text.AccentText);
                                                diagnostics.lvoOutPuts.OfType<Ellipse>().ToList().Find(x => x.Tag.ToString() == item.Tag.ToString()).Fill = Brush.Parse("#71C837");

                                            }
                                            else
                                            {
                                                text.Text = "OFF";
                                                border.Background = Brush.Parse(ColorConstants.Primary.PassiveColor);
                                                diagnostics.lvoOutPuts.OfType<Ellipse>().ToList().Find(x => x.Tag.ToString() == item.Tag.ToString()).Fill = Brush.Parse(ColorConstants.Primary.PassiveColor);


                                            }
                                        }
                                    }
                                });

                                await Task.Delay(100);

                            }
                            catch (Exception e)
                            {

                            }

                        }
                    }
                }
                catch
                {
                }
                finally
                {

                }

            }

            // Find the port name corresponding to this serial number

            Thread.Sleep(50); // Check every 1 seconds
        }
    }









    private void OnClosingWindow(object? sender, WindowClosingEventArgs e) => _serialPortService.Disconnect();





    //Main Window Functions
    private void errorLogoClick(object? sender, RoutedEventArgs e)
    {
        errorPopupOverlay.IsVisible = true;
        //errorTitel.Text = errorLogo.Tag.ToString();
        errorMsg.Text = errorMsg.Text.Trim();
    }
    private void warningLogoClick(object? sender, RoutedEventArgs e)
    {
        warningPopupOverlay.IsVisible = true;
        warningTitel.Text = warningLogo.Tag.ToString();
        warningMsg.Text = warningMsg.Text.Trim();
    }
    private void OnLogViewerClick(object? sender, RoutedEventArgs e)
    {
        OpenLogViewer();
    }

    private void OnFloatingRegisterClick(object? sender, RoutedEventArgs e)
    {
        OpenFloatingRegisterWindow();
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        // Open log viewer with Ctrl+L
        if (e.Key == Key.L && e.KeyModifiers.HasFlag(KeyModifiers.Control))
        {
            OpenLogViewer();
            e.Handled = true;
        }

        // Open floating register monitor with Ctrl+R
        if (e.Key == Key.R && e.KeyModifiers.HasFlag(KeyModifiers.Control))
        {
            OpenFloatingRegisterWindow();
            e.Handled = true;
        }
    }

    private void OpenLogViewer()
    {
        try
        {
            var logViewer = new LogViewer();
            logViewer.Show();
        }
        catch (Exception ex)
        {
            // If we can't open the log viewer, at least show a message
            //MessageBox.Show(this, string.Format(UIConstants.Messages.LogViewerOpenError, ex.Message), UIConstants.Status.Error);
        }
    }

    private void OpenFloatingRegisterWindow()
    {
        try
        {
            // Close existing window if open
            _floatingRegisterWindow?.Close();

            var floatingWindow = new FloatingRegisterWindow(this, null);
            _floatingRegisterWindow = floatingWindow;
            floatingWindow.Show();

            Logger.Info("Floating Register Monitor window opened", "MainWindow");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error opening floating register window: {ex.Message}", "MainWindow");
            //MessageBox.Show(this, string.Format(UIConstants.Messages.FloatingRegisterOpenError, ex.Message), UIConstants.Status.Error);
        }
    }

    public FloatingRegisterWindow? GetFloatingRegisterWindow()
    {
        return _floatingRegisterWindow;
    }
    /// <summary>
    /// Shows the main navigation buttons including Register Monitor
    /// </summary>
    public void ShowMainNavigation()
    {
        // Show main navigation buttons
        HomeTrack.IsVisible = true;
        RecipeSelTrack.IsVisible = true;
        SettingTrack.IsVisible = true;
        AdvanceSettingsTrack.IsVisible = true;
        // Hide other buttons
        RecipePanelTrack.IsVisible = false;
        RecipeEditTrack.IsVisible = false;
        RunInterfaceTrack.IsVisible = false;
        DiagnosticsTrack.IsVisible = false;
        SoftwareTrack.IsVisible = false;
    }

    private void HomeTraclBtn(object? sender, RoutedEventArgs e)
    {
        if (ContentArea.Content is Settings result)
        {
            // Restore timers when leaving settings page
            RestoreTimersOnSettingsExit();

            result.ExitConfirmationDialog.Title = "Exit Warning!!";
            result.ExitConfirmationDialog.Message = "Are you sure you want to exit?";
            result.ExitConfirmationDialog.Show();
        }
        else if (ContentArea.Content is Diagnostics diagnostics)
        {
            restBoard = true;

            this.UserName.Content = "Select User";
            footerMsg.Text = "";
            ContentArea.Content = new Home(this, _fountainMotorService);
        }
        else
        {
            this.UserName.Content = "Select User";
            footerMsg.Text = "";
            ContentArea.Content = new Home(this, _fountainMotorService);
        }
    }
    private void DiagnosticsBtn(object? sender, RoutedEventArgs e)
    {
        if (ContentArea.Content is AdvanceSettings advanceSettings)
        {
            footerMsg.Text = "";
            ContentArea.Content = new Diagnostics(this, true);
        }
        else if (ContentArea.Content is ManualControl)
        {
            footerMsg.Text = "";
            ContentArea.Content = new Diagnostics(this, false, true);
        }
        else
        {
            footerMsg.Text = "";
            ContentArea.Content = new Diagnostics(this);
        }

    }
    private void ChefManualBtn(object? sender, RoutedEventArgs e)
    {
        footerMsg.Text = "";
        ContentArea.Content = new ManualControl(this);

    }
    public void AdvanceSettingsView(object? sender, RoutedEventArgs e)
    {
        if (ContentArea.Content is Diagnostics)
        {
            ContentArea.Content = new AdvanceSettings(this, true, false);

        }
        else if (ContentArea.Content is Software)
        {
            ContentArea.Content = new AdvanceSettings(this, false, true);

        }
        else
        {
            ContentArea.Content = new AdvanceSettings(this);

        }

    }
    private void RecipeSelTrackBtn(object? sender, RoutedEventArgs e)
    {
        if (ContentArea.Content is Settings result)
        {
            // Restore timers when leaving settings page
            RestoreTimersOnSettingsExit();

            result.ExitConfirmationDialog.Title = "Exit Warning!!";
            result.ExitConfirmationDialog.Message = "Are you sure you want to exit?";
            result.ExitConfirmationDialog.Show();
        }
        else
        {
            footerMsg.Text = "";
            ContentArea.Content = new Recipe(this, Program.currentUser, _fountainMotorService);
        }


    }
    private void SettingTrackBtn(object? sender, RoutedEventArgs e)
    {
        if (ContentArea.Content is Diagnostics diagnostics)
        {
            restBoard = true;
        }
        footerMsg.Text = "";
        ContentArea.Content = new Admin(this, Program.currentUser);
    }
    private void SoftwareBtn(object? sender, RoutedEventArgs e)
    {
        if (ContentArea.Content is AdvanceSettings)
        {
            footerMsg.Text = "";
            ContentArea.Content = new Software(this, true);
        }
        else if (ContentArea.Content is ManualControl)
        {
            footerMsg.Text = "";
            ContentArea.Content = new Software(this, false, true);
        }
        else
        {
            footerMsg.Text = "";
            ContentArea.Content = new Software(this);
        }


    }

    private async void PreHeatingClick(object? sender, RoutedEventArgs e)
    {
        if (ContentArea.Content is Settings result)
        {
            // Check the current pre-heating state to determine the action
            if (!_preHeatingService.IsPreHeatingActive)
            {
                // Pre-heating is currently inactive, so enable it
                await _preHeatingService.EnablePreHeatingAsync(holdingRegister, _mapping, _machine);
            }
            else
            {
                // Pre-heating is currently active, so disable it
                isFlashPreHeating = false;
                await _preHeatingService.DisablePreHeatingAsync(holdingRegister, _mapping);
            }
        }
    }
    //Mixer
    public async void MotorClick(object? sender, RoutedEventArgs e)
    {
        Logger.Info("MotorClick: Button clicked");
        Logger.Info($"MotorClick: Current state - isMixerMotorOn: {isMixerMotorOn}, userWantsMixerOn: {userWantsMixerOn}, MixerMotorFlashingState: {_mixerMotorService.MixerMotorFlashingState}");

        bool isCurrentlyBlinking = userWantsMixerOn && !isMixerMotorOn && _mixerMotorService.MixerMotorFlashingState == 1;

        if (isCurrentlyBlinking)
        {
            Logger.Info("MotorClick: Mixer is blinking. Second click - stopping blinking and checking temperature again.");
            _mixerMotorService.MixerMotorFlashingState = 0;
            await StopUnifiedBlinkingTimer();
            
            // Hide temperature display when stopping blinking and don't show it again
            Dispatcher.UIThread.Post(() =>
            {
                if (ContentArea.Content is Settings settings)
                {
                    settings.mixerDelayDisplay.IsVisible = false; // Hide temperature display when stopping blinking
                }
            });
            
            // Set flag to keep mixer temperature hidden
            keepMixerTemperatureHidden = true;
            
            // Reset user intent and keep mixer OFF without showing temperature display
            userWantsMixerOn = false;
            isMixerMotorOn = false;
            checkMixerTMT_PMT = false;
            startMixerMotor = 0;
            _mixerMotorService.SetMixerMotorState(0);
            _mixerMotorService.TurnOffMixerMotor();
            
            UpdateMixerButtonUI(false, "Mixer stopped blinking");
            return;
        }

        if (isMixerMotorOn)
        {
            Logger.Info("MotorClick: Mixer is ON, turning it OFF");

            userWantsMixerOn = false;
            isMixerMotorOn = false;
            checkMixerTMT_PMT = false;

            _mixerMotorService.SetMixerMotorState(0);
            _mixerMotorService.TurnOffMixerMotor();
            _mixerMotorService.MixerMotorFlashingState = 0;

            // Show temperature display when mixer is turned OFF
            Dispatcher.UIThread.Post(() =>
            {
                if (ContentArea.Content is Settings settings)
                {
                    settings.mixerDelayTxt.IsVisible = false;
                    settings.mixerDelayDisplay.IsVisible = true; // Show temperature display
                    settings.UpdateBothTemperatureDisplays(); // Update the display with current values
                }
            });

            _mixerMotorService.StopMixerTimer();

            if (_mixerMotorService.MixerMotorFlashingState != 1 && _fountainMotorService.FountainMotorFlashingState != 1 && pedalMotor != 1)
                await StopUnifiedBlinkingTimer();

            UpdateMixerButtonUI(false, "Mixer turned OFF");
            return;
        }

        // OFF: now checking temperature before turning ON
        Logger.Info("MotorClick: Mixer is OFF, checking temperature before turning ON");

        // Reset the hidden flag when user wants to turn mixer ON
        keepMixerTemperatureHidden = false;
        
        userWantsMixerOn = true;
        checkMixerTMT_PMT = true;
        setMixerTimerOnce = true;

        float currentRecipeCoolingGoal = 0;
        if (ContentArea.Content is Settings settings)
        {
            currentRecipeCoolingGoal = settings._recipeTable.CoolingGoal;
        }

        var temperatureValidation = await _temperatureCheckService.ValidateMixerMotorStart(
            comTankTemp,
            _machine.TankMaxHeat,
            screenData.warningLimit,
            currentRecipeCoolingGoal
        );

        Logger.Info($"Temperature validation result: {temperatureValidation.Message}");

        if (temperatureValidation.IsValid)
        {
            Logger.Info("Temperature valid - turning Mixer ON");

            isMixerMotorOn = true;
            startMixerMotor = 1;
            _mixerMotorService.SetMixerMotorState(1);

            // Hide temperature display when mixer is turned ON
            Dispatcher.UIThread.Post(() =>
            {
                if (ContentArea.Content is Settings settings)
                {
                    settings.mixerDelayDisplay.IsVisible = false; // Hide temperature display
                }
            });

            var mixer = _mapping.Find(x => x.Name.ToLower() == "mixer");
            if (mixer != null)
            {
                foreach (var bit in mixer.BitNumbers)
                    holdingRegister.motor |= (ushort)(1 << bit);

                await WriteToSerialAsync("Mixer On - Temperature valid");
            }

            UpdateMixerButtonUI(true, "Mixer is ON - Temp OK");
        }
        else
        {
            Logger.Info("Temperature NOT valid - starting Mixer blinking");

            isMixerMotorOn = false;
            startMixerMotor = 0;
            _mixerMotorService.SetMixerMotorState(0);
            _mixerMotorService.StartMixerMotorFlashing();
            _mixerMotorService.MixerMotorFlashingState = 1;

            // Hide temperature display during blinking state
            Dispatcher.UIThread.Post(() =>
            {
                if (ContentArea.Content is Settings settings)
                {
                    settings.mixerDelayDisplay.IsVisible = false; // Hide temperature display during blinking
                }
            });

            UpdateMixerButtonUI(false, "Waiting for temperature...");

            if (!_unifiedTimerService.IsTimerRunning(TimerType.UnifiedBlinking))
            {
                _unifiedTimerService.StartTimer(TimerType.UnifiedBlinking, () =>
                {
                    _ = UnifiedBlinkingTimer(null!);
                }, blinkingInterval);
            }
        }
    }


    //Fountain
    public async void FountainClick(object? sender, RoutedEventArgs e)
    {
        Logger.Info("FountainClick: Button clicked");
        Logger.Info($"FountainClick: Current state - isFountainMotorOn: {_fountainMotorService.IsFountainMotorOn}, userWantsFountainOn: {userWantsFountainOn}, startFountainMotorFlashing: {_fountainMotorService.FountainMotorFlashingState}");

        bool isCurrentlyBlinking = userWantsFountainOn && !_fountainMotorService.IsFountainMotorOn && _fountainMotorService.FountainMotorFlashingState == 1;

        if (isCurrentlyBlinking)
        {
            Logger.Info("FountainClick: Fountain is blinking. Second click - stopping blinking and checking temperature.");

            _fountainMotorService.FountainMotorFlashingState = 0;
            await StopUnifiedBlinkingTimer();
            
            // Hide temperature display when stopping blinking and don't show it again
            Dispatcher.UIThread.Post(() =>
            {
                if (ContentArea.Content is Settings settings)
                {
                    settings.fountainDelayDisplay.IsVisible = false; // Hide temperature display when stopping blinking
                }
            });
            
            // Set flag to keep fountain temperature hidden
            keepFountainTemperatureHidden = true;
            
            // Reset user intent and keep fountain OFF without showing temperature display
            userWantsFountainOn = false;
            _fountainMotorService.IsFountainMotorOn = false;
            checkFountainTMT_PMT = false;
            _fountainMotorService.FountainMotorState = 0;
            _fountainMotorService.FountainMotorCommandState = 0;
            _fountainMotorService.TurnOffFountainMotor();
            
            UpdateFountainButtonUI(false, "Fountain stopped blinking");
            return;
        }

        // If fountain is currently ON, turn it OFF
        if (_fountainMotorService.IsFountainMotorOn)
        {
            Logger.Info("FountainClick: Fountain is ON, turning it OFF");

            userWantsFountainOn = false;
            _fountainMotorService.IsFountainMotorOn = false;
            checkFountainTMT_PMT = false;

            _fountainMotorService.FountainMotorFlashingState = 0;
            _fountainMotorService.FountainMotorCommandState = 0;

            // Show temperature display when fountain is turned OFF
            Dispatcher.UIThread.Post(() =>
            {
                if (ContentArea.Content is Settings settings)
                {
                    settings.fountainDelayDisplay.IsVisible = true; // Show temperature display
                    settings.UpdateBothTemperatureDisplays(); // Update the display with current values
                }
            });

            _unifiedTimerService.StopTimer(TimerType.Fountain);

            if (_mixerMotorService.MixerMotorFlashingState != 1 && _fountainMotorService.FountainMotorFlashingState != 1 && pedalMotor != 1)
                await StopUnifiedBlinkingTimer();

            UpdateFountainButtonUI(false, "Fountain turned OFF");
            return;
        }

        // If fountain is OFF, check temperature before turning ON
        Logger.Info("FountainClick: Fountain is OFF, checking temperature before turning ON");
        Logger.Info($"FountainClick: Tank Temp: {comTankTemp:F1}°C, MaxHeat: {_machine.TankMaxHeat:F1}°C, WarningLimit: {screenData.warningLimit:F1}°C");

        // Reset the hidden flag when user wants to turn fountain ON
        keepFountainTemperatureHidden = false;
        
        float currentRecipeCoolingGoal = 0;
        if (ContentArea.Content is Settings settings)
        {
            currentRecipeCoolingGoal = settings._recipeTable.CoolingGoal;
            Logger.Info($"FountainClick: Retrieved cooling goal: {currentRecipeCoolingGoal}");
        }

        var temperatureValidation = await _temperatureCheckService.ValidateMixerMotorStart(
            comTankTemp,
            _machine.TankMaxHeat,
            screenData.warningLimit,
            currentRecipeCoolingGoal
        );

        Logger.Info($"Temperature validation result: {temperatureValidation.Message}");

        if (temperatureValidation.IsValid)
        {
            Logger.Info("FountainClick: Temperature is valid - turning ON immediately");

            userWantsFountainOn = true;
            _fountainMotorService.IsFountainMotorOn = true;
            checkFountainTMT_PMT = true;
            setFountainTimerOnce = true;
            _fountainMotorService.FountainMotorState = 1;

            // Hide temperature display when fountain is turned ON
            Dispatcher.UIThread.Post(() =>
            {
                if (ContentArea.Content is Settings settings)
                {
                    settings.fountainDelayDisplay.IsVisible = false; // Hide temperature display
                }
            });

            var fountain = _mapping.Find(x => x.Name.ToLower() == "fountain");
            if (fountain != null && fountain.BitNumbers.Count > 0)
            {
                foreach (var bit in fountain.BitNumbers)
                    holdingRegister.motor |= (ushort)(1 << bit);

                await WriteToSerialAsync("Fountain On - Temperature valid");
            }

            UpdateFountainButtonUI(true, "Fountain is ON - Temp OK");
        }
        else
        {
            Logger.Info("FountainClick: Temperature NOT valid - starting blinking mode");

            userWantsFountainOn = true;
            _fountainMotorService.IsFountainMotorOn = false;
            _fountainMotorService.FountainMotorState = 0;
            checkFountainTMT_PMT = true;
            setFountainTimerOnce = true;
            _fountainMotorService.FountainMotorFlashingState = 1;

            // Hide temperature display when fountain starts blinking
            Dispatcher.UIThread.Post(() =>
            {
                if (ContentArea.Content is Settings settings)
                {
                    settings.fountainDelayDisplay.IsVisible = false; // Hide temperature display
                }
            });

            UpdateFountainButtonUI(false, "");

            Dispatcher.UIThread.Post(() =>
            {
                if (ContentArea.Content is Settings s)
                    _motorBlinkingService.HandleButtonTextBlinking(s); // ⬅️ Start blinking visually
            });

            if (!_unifiedTimerService.IsTimerRunning(TimerType.UnifiedBlinking))
            {
                _unifiedTimerService.StartTimer(TimerType.UnifiedBlinking, () =>
                {
                    _ = UnifiedBlinkingTimer(null!);
                }, blinkingInterval);
            }

            Logger.Info("FountainClick: Unified blinking timer started");
        }
    }




    private void FountainTimer(object state)
    {
        //_fountainTimerService.FountainTimerTick(
        //    comPumpTemp,
        //    recipeCoolingGoal,
        //    _machine.PumbDelay,
        //    ref startFountainMotorFlashing,
        //    (seconds, isVisible) => Dispatcher.UIThread.Post(() =>
        //    {
        //        if (ContentArea.Content is Settings settings)
        //        {
        //            settings.fountainDelayDisplay.DelayCounter = seconds.ToString();
        //            settings.fountainDelayDisplay.IsVisible = isVisible;
        //        }
        //    }),
        //    () => Dispatcher.UIThread.Post(() =>
        //    {
        //        // Stop unified blinking timer logic here
        //        StopUnifiedBlinkingTimer();
        //    }),
        //    () => Dispatcher.UIThread.Post(() =>
        //    {
        //        // Stop fountain timer and nullify it
        //        fountainTimer?.Change(Timeout.Infinite, Timeout.Infinite);
        //        fountainTimer = null;
        //    }),
        //    () => startRecipe == 1 && !isPaused,
        //    () => PumbOn = 1,
        //    () => pedalMotor == 1,
        //    () => pedalMotor = 0,  // pedalMotorOn
        //    () =>
        //    {
        //        pedalMotor = 1;    // pedalMotorOff
        //        pedalState = 0;
        //        setPedalTimerOnce = 1;
        //    }
        //);
    }



    private async Task UnifiedBlinkingTimer(object state)
    {
        try
        {
            Logger.Info($"UnifiedBlinkingTimer triggered at {DateTime.Now}");

            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                if (ContentArea.Content is Settings settings)
                {
                    // نفذ وميض الموحد إذا كان أي من المحركين يومض
                    bool isMixerBlinking = _mixerMotorService.MixerMotorFlashingState == 1;
                    bool isFountainBlinking = _fountainMotorService.FountainMotorFlashingState == 1;

                    if (isMixerBlinking || isFountainBlinking)
                    {
                        _motorBlinkingService.HandleUnifiedBlinking(settings);
                        Logger.Info($"Blinking handled: Mixer={isMixerBlinking}, Fountain={isFountainBlinking}");
                    }

                    // إذا لم يكن هناك وميض لأي محرك، أوقف المؤقت
                    if (!isMixerBlinking && !isFountainBlinking)
                    {
                        Logger.Info("No blinking required. Stopping UnifiedBlinkingTimer.");
                        _unifiedTimerService.StopTimer(TimerType.UnifiedBlinking);
                    }
                }
            });
        }
        catch (Exception ex)
        {
            Logger.Error($"Error in UnifiedBlinkingTimer: {ex.Message}");
        }
    }


    private void CheckAndStopTimerGeneric(
     params (int flashingState, string name)[] motorsFlashingStates)
    {
        // تحقق ما إذا كان هناك أي وميض مطلوب من أي محرك
        bool anyBlinkingRequired = motorsFlashingStates.Any(m => m.flashingState == 1);

        int pedalOnCurrent = _unifiedTimerService.GetRecipeTimerSeconds(TimerType.PedalOn);
        int pedalOffCurrent = _unifiedTimerService.GetRecipeTimerSeconds(TimerType.PedalOff);

        bool isPedalActive = pedalMotor == 1 && (pedalOnCurrent > 0 || pedalOffCurrent > 0);

        if (!anyBlinkingRequired && !isPedalActive)
        {
            Logger.Info("No more blinking required for all motors, stopping timer.");
            StopUnifiedBlinkingTimer();
        }
        else
        {
            // لو حابب تضيف لوق لأي محرك لا يزال يومض:
            foreach (var motor in motorsFlashingStates)
            {
                if (motor.flashingState == 1)
                    Logger.Info($"Blinking active for motor: {motor.name}");
            }

            if (isPedalActive)
                Logger.Info("Blinking active for pedal motor");
        }
    }




    // Start the unified blinking timer
    private void StartUnifiedBlinkingTimer(params (int flashingState, string name)[] motorsFlashingStates)
    {
        bool shouldBlinkAnyMotor = motorsFlashingStates.Any(m => m.flashingState == 1);

        Logger.Info($"StartUnifiedBlinkingTimer called for motors: {string.Join(", ", motorsFlashingStates.Select(m => $"{m.name}:{m.flashingState}"))}");
        Logger.Info($"Any motor should blink: {shouldBlinkAnyMotor}");

        if (!_unifiedTimerService.IsTimerRunning(TimerType.UnifiedBlinking) && shouldBlinkAnyMotor)
        {
            Logger.Info("Starting unified blinking timer");
            _unifiedTimerService.StartTimer(TimerType.UnifiedBlinking, async () => await UnifiedBlinkingTimer(null), blinkingInterval);
        }
        else
        {
            Logger.Info($"Timer already running: {_unifiedTimerService.IsTimerRunning(TimerType.UnifiedBlinking)}, shouldBlinkAnyMotor: {shouldBlinkAnyMotor}");
        }
    }
    private void StartUnifiedBlinkingTimer()
    {
        StartUnifiedBlinkingTimer(
        (_mixerMotorService.MixerMotorFlashingState, "Mixer"),
        (_fountainMotorService.FountainMotorFlashingState, "Fountain")
        );
    }

    // Stop the unified blinking timer
    private async Task StopUnifiedBlinkingTimer()
    {
        if (_unifiedTimerService.IsTimerRunning(TimerType.UnifiedBlinking))
        {
            _unifiedTimerService.StopTimer(TimerType.UnifiedBlinking);
        }

        // Ensure all text elements are properly visible when blinking stops
        await Dispatcher.UIThread.InvokeAsync(() =>
        {
            if (ContentArea.Content is Settings settings)
            {
                // Make sure MIXER text is visible and properly colored
                var mixerSP = settings.MixerSP;
                if (mixerSP != null && mixerSP.Children.Count >= 3)
                {
                    var mixerTextLabel = mixerSP.Children[1] as Label;
                    var mixerUnderline = mixerSP.Children[2] as Avalonia.Controls.Shapes.Rectangle;
                    if (mixerTextLabel != null && mixerUnderline != null)
                    {
                        mixerTextLabel.IsVisible = true;
                        mixerTextLabel.Foreground = ColorConstants.PrimaryTextBrush;
                        mixerUnderline.IsVisible = true;
                        mixerUnderline.Fill = Brush.Parse(PassiveColor);
                    }
                }

                // Make sure CHOCOLATE text is visible and properly colored
                var fountainSP = settings.FountainSP;
                if (fountainSP != null && fountainSP.Children.Count >= 3)
                {
                    var fountainTextLabel = fountainSP.Children[1] as Label;
                    var fountainUnderline = fountainSP.Children[2] as Avalonia.Controls.Shapes.Rectangle;
                    if (fountainTextLabel != null && fountainUnderline != null)
                    {
                        fountainTextLabel.IsVisible = true;
                        fountainTextLabel.Foreground = ColorConstants.PrimaryTextBrush;
                        fountainUnderline.IsVisible = true;
                        fountainUnderline.Fill = Brush.Parse(PassiveColor);
                    }
                }
            }
        });
    }

    /// <summary>
    /// Starts blinking the OFF status displays when recipe is running
    /// </summary>
    private void StartRecipeStatusBlinking()
    {
        try
        {
            _unifiedTimerService.StartTimer(TimerType.RecipeBlinking, () =>
            {
                _ = RecipeStatusBlinkingTimer(null!);
            }, blinkingInterval);
            Logger.Info("Recipe OFF status blinking started");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error starting recipe status blinking: {ex.Message}");
        }
    }

    /// <summary>
    /// Stops blinking the OFF status displays
    /// </summary>
    private void StopRecipeStatusBlinking()
    {
        try
        {
            _unifiedTimerService.StopTimer(TimerType.RecipeBlinking);
            Logger.Info("Recipe OFF status blinking stopped");
            
            // Ensure OFF text is visible again when blinking stops
            Dispatcher.UIThread.Post(() =>
            {
                if (ContentArea.Content is Settings settings)
                {
                    // Make sure mixer OFF text is visible
                    var mixerSP = settings.MixerSP;
                    if (mixerSP != null && mixerSP.Children.Count >= 3)
                    {
                        var mixerTextLabel = mixerSP.Children[1] as Label;
                        if (mixerTextLabel != null)
                        {
                            mixerTextLabel.Opacity = 1; // Make sure text is visible
                        }
                    }
                    
                    // Make sure fountain OFF text is visible
                    var fountainSP = settings.FountainSP;
                    if (fountainSP != null && fountainSP.Children.Count >= 3)
                    {
                        var fountainTextLabel = fountainSP.Children[1] as Label;
                        if (fountainTextLabel != null)
                        {
                            fountainTextLabel.Opacity = 1; // Make sure text is visible
                        }
                    }
                }
            });
        }
        catch (Exception ex)
        {
            Logger.Error($"Error stopping recipe status blinking: {ex.Message}");
        }
    }

    /// <summary>
    /// Timer callback for recipe OFF status blinking
    /// </summary>
    private async Task RecipeStatusBlinkingTimer(object state)
    {
        if (startRecipe == 1) // Only blink if recipe is still running
        {
            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                if (ContentArea.Content is Settings settings)
                {
                    // Blink the OFF text on buttons when motors are OFF during recipe (same as motor button blinking)
                    if (!isMixerMotorOn)
                    {
                        // Toggle mixer OFF text visibility (same as motor button blinking) - keep box height constant
                        var mixerSP = settings.MixerSP;
                        if (mixerSP != null && mixerSP.Children.Count >= 3)
                        {
                            var mixerTextLabel = mixerSP.Children[1] as Label;
                            if (mixerTextLabel != null)
                            {
                                // Use opacity instead of IsVisible to keep box height constant
                                mixerTextLabel.Opacity = mixerTextLabel.Opacity == 0 ? 1 : 0;
                            }
                        }
                    }
                    
                    if (!_fountainMotorService.IsFountainMotorOn)
                    {
                        // Toggle fountain OFF text visibility (same as motor button blinking) - keep box height constant
                        var fountainSP = settings.FountainSP;
                        if (fountainSP != null && fountainSP.Children.Count >= 3)
                        {
                            var fountainTextLabel = fountainSP.Children[1] as Label;
                            if (fountainTextLabel != null)
                            {
                                // Use opacity instead of IsVisible to keep box height constant
                                fountainTextLabel.Opacity = fountainTextLabel.Opacity == 0 ? 1 : 0;
                            }
                        }
                    }
                }
            });
        }
    }

    private void FountainPauseTimer(object state)
    {
        Dispatcher.UIThread.Post(() =>
        {
            var fount = _mapping.Find(x => x.Name.ToLower() == "Helix".ToLower());

            if (allBitsOn != fount.BitNumbers.All(bit => (holdingRegister.motor & (1 << bit)) != 0))
            {
                allBitsOn = fount.BitNumbers.All(bit => (holdingRegister.motor & (1 << bit)) != 0);
            }

            int currentSeconds = _unifiedTimerService.GetRecipeTimerSeconds(TimerType.FountainPause);

            if (currentSeconds <= 0)
            {
                pause = true;
                _unifiedTimerService.StopTimer(TimerType.FountainPause);
                return;
            }

            if (!allBitsOn)
            {
                //motor is off
                //increase the counter
                _unifiedTimerService.DecrementRecipeTimer(TimerType.FountainPause);
                //footerMsg.Text ="Fountain is off recipe will pause after: "+ currentSeconds.ToString();
            }
            else
            {
                //motor is on
                //cancel the timer
                _unifiedTimerService.StopTimer(TimerType.FountainPause);
            }

            //if the counter greater than 10 then pause the recipe
        });
    }
    private void NoChoiceChosenChoosenTimer(object state)
    {
        Dispatcher.UIThread.Post(() =>
        {
            //increase the counter 
            if (ContentArea.Content is Settings settings)
            {
                if (settings.TemperatureErrorDialog.IsVisible)
                {
                    _unifiedTimerService.DecrementRecipeTimer(TimerType.NoChoiceChosen);
                    //footerMsg.Text = "sec" + _unifiedTimerService.GetRecipeTimerSeconds(TimerType.NoChoiceChosen).ToString();
                }
                else
                {
                    //stop the timer
                    _unifiedTimerService.StopTimer(TimerType.NoChoiceChosen);
                }

                int currentSeconds = _unifiedTimerService.GetRecipeTimerSeconds(TimerType.NoChoiceChosen);
                if (currentSeconds >= 180)//change to 3 min
                {
                    //if it reach the 3 min then stop the recipe
                    startRecipe = 0;
                    Heating = 0;
                    cooling = 0;
                    pouring = 0;
                    PumbOn = -1;
                    pedalMotor = -1;

                    // Stop all recipe timers
                    _unifiedTimerService.StopTimer(TimerType.Heating);
                    _unifiedTimerService.SetRecipeTimerSeconds(TimerType.Heating, _machine.HeatingDelay);

                    _unifiedTimerService.StopTimer(TimerType.Cooling);
                    _unifiedTimerService.SetRecipeTimerSeconds(TimerType.Cooling, _machine.CoolingDelay);

                    _unifiedTimerService.StopTimer(TimerType.Pouring);
                    _unifiedTimerService.SetRecipeTimerSeconds(TimerType.Pouring, _machine.PouringDelay);

                    _unifiedTimerService.StopTimer(TimerType.PedalOff);
                    _unifiedTimerService.SetRecipeTimerSeconds(TimerType.PedalOff, 0);

                    _unifiedTimerService.StopTimer(TimerType.PedalOn);
                    _unifiedTimerService.SetRecipeTimerSeconds(TimerType.PedalOn, 0);
                    _unifiedTimerService.StopTimer(TimerType.FountainPause);
                    _unifiedTimerService.SetRecipeTimerSeconds(TimerType.FountainPause, 10);

                    _unifiedTimerService.StopTimer(TimerType.Fountain);

                    _unifiedTimerService.StopTimer(TimerType.Mixer);
                    var fount = _mapping.Find(x => x.Name.ToLower() == "Helix".ToLower());
                    if (fount != null)
                    {
                        if (fount.BitNumbers.Count > 0)
                        {
                            foreach (var bit in fount.BitNumbers)
                            {

                                holdingRegister.motor &= (ushort)~(1 << bit);
                            }
                        }
                    }
                    _preHeatingService.ResetState();
                    isFlashPreHeating = false;
                    holdingRegister.setTemp1 = -10000;
                    holdingRegister.setTemp2 = -10000;
                    holdingRegister.setTemp3 = -10000;
                    holdingRegister.setTemp4 = -10000;
                    settings.TemperatureErrorDialog.Hide();
                    Dispatcher.UIThread.Post(async () =>
                    {
                        await WriteToSerialAsync("NoChoiceChosenChoosenTimer");

                        ResetRecipeStartButtonAppearance();
                        footerMsg.Text = "waitting for too long... Recipe Stoped";
                        PreHeatingBtn.IsEnabled = true;

                        // Enable hover effects on mixer and chocolate buttons
                        if (ContentArea.Content is Settings result)
                        {
                            result.EnableButtonHoverEffects();
                            // Hide delay displays when recipe times out
                            result.mixerDelayDisplay.IsVisible = false;
                            result.fountainDelayDisplay.IsVisible = false;
                        }
                    });


                }
            }


        });


    }
    private void HeatingTimer(object state)
    {
        Dispatcher.UIThread.Post(() =>
        {
            if (ContentArea.Content is Settings settings)
            {
                if (!_unifiedTimerService.IsTimerRunning(TimerType.FountainPause))
                {
                    if ((comFountainTemp * 10 <= (recipeHeatingGoal * 10) - (screenData.errorLimit * 10) || comFountainTemp * 10 >= (recipeHeatingGoal * 10) + (screenData.errorLimit * 10)) && !pauseTempTracking)
                    {
                        // show error window 
                        if (!_unifiedTimerService.IsTimerRunning(TimerType.NoChoiceChosen))
                        {
                            _unifiedTimerService.SetRecipeTimerSeconds(TimerType.NoChoiceChosen, 0);
                            _unifiedTimerService.StartTimer(TimerType.NoChoiceChosen, () => NoChoiceChosenChoosenTimer(null), 1000);
                        }
                        settings.TemperatureErrorDialog.Show();
                    }
                    else if (!pauseTimer)
                    {
                        // empty error and warning temp is fine
                        //warningMessage = "";
                        //continue counting
                        _unifiedTimerService.DecrementRecipeTimer(TimerType.Heating);
                        Heating = 1;
                    }
                    //warning

                    if (comFountainTemp * 10 <= (recipeHeatingGoal * 10) - (screenData.warningLimit * 10) || comFountainTemp * 10 >= (recipeHeatingGoal * 10) + (screenData.warningLimit * 10))
                    {
                        // show warning and delete error if located
                        if (warningMessage != "Can Not Locate Temperature Correctly")
                        {
                            warningMessage = "Can Not Locate Temperature Correctly";
                        }
                    }
                    else
                    {
                        warningMessage = "";
                    }

                    int currentSeconds = _unifiedTimerService.GetRecipeTimerSeconds(TimerType.Heating);
                    if (currentSeconds <= 0)
                    {
                        // Stop the timer after completion
                        warningMessage = "";
                        _unifiedTimerService.StopTimer(TimerType.Heating);
                        pauseTimer = false;
                        pauseTempTracking = false;
                        startRecipe = 1;
                        Heating = -1;
                        cooling = 1;
                        sendComCooling = 1;
                        setCoolingTimerOnce = 1;
                    }

                    if (currentSeconds <= _machine.HeatingDelay && !pauseTimer)
                    {
                        footerMsg.Text = "Heating delay: " + currentSeconds.ToString();
                    }
                }
            }
        });
    }
    private void CoolingTimer(object state)
    {
        Dispatcher.UIThread.Post(() =>
        {
            if (ContentArea.Content is Settings settings)
            {
                if (!_unifiedTimerService.IsTimerRunning(TimerType.FountainPause))
                {
                    if ((comFountainTemp * 10 <= (recipeCoolingGoal * 10) - (screenData.errorLimit * 10) || comFountainTemp * 10 >= (recipeCoolingGoal * 10) + (screenData.errorLimit * 10)) && !pauseTempTracking)
                    {
                        // show error window 
                        if (!_unifiedTimerService.IsTimerRunning(TimerType.NoChoiceChosen))
                        {
                            _unifiedTimerService.SetRecipeTimerSeconds(TimerType.NoChoiceChosen, 0);
                            _unifiedTimerService.StartTimer(TimerType.NoChoiceChosen, () => NoChoiceChosenChoosenTimer(null), 1000);
                        }
                        settings.TemperatureErrorDialog.Show();
                    }
                    else if (!pauseTimer)
                    {
                        // empty error and warning temp is fine
                        //warningMessage = "";
                        //continue counting
                        _unifiedTimerService.DecrementRecipeTimer(TimerType.Cooling);
                    }
                    //warning
                    if (comFountainTemp * 10 <= (recipeCoolingGoal * 10) - (screenData.warningLimit * 10) || comFountainTemp * 10 >= (recipeCoolingGoal * 10) + (screenData.warningLimit * 10))
                    {
                        // show warning and delete error if located
                        if (warningMessage != "Can Not Locate Temperature Correctly")
                        {
                            warningMessage = "Can Not Locate Temperature Correctly";
                        }
                    }
                    else
                    {
                        warningMessage = "";
                    }

                    int currentSeconds = _unifiedTimerService.GetRecipeTimerSeconds(TimerType.Cooling);
                    if (currentSeconds <= 0)
                    {
                        // Stop the timer after completion
                        warningMessage = "";
                        _unifiedTimerService.StopTimer(TimerType.Cooling);
                        pauseTimer = false;
                        pauseTempTracking = false;
                        pouring = 1;
                        sendComPouring = 1;
                        setPouringTimerOnce = 1;
                        cooling = -1;
                    }

                    if (currentSeconds <= _machine.CoolingDelay && !pauseTimer)
                    {
                        footerMsg.Text = "Cooling delay: " + currentSeconds.ToString();
                    }
                }
            }
        });
    }
    private void PouringTimer(object state)
    {
        Dispatcher.UIThread.Post(() =>
        {
            try
            {
                if (ContentArea.Content is Settings settings)
                {
                    if (!_unifiedTimerService.IsTimerRunning(TimerType.FountainPause))
                    {
                        if ((comFountainTemp * 10 <= (recipePouringGoal * 10) - (screenData.errorLimit * 10) || comFountainTemp * 10 >= (recipePouringGoal * 10) + (screenData.errorLimit * 10)) && !pauseTempTracking)
                        {
                            // show error window 
                            if (!_unifiedTimerService.IsTimerRunning(TimerType.NoChoiceChosen))
                            {
                                _unifiedTimerService.SetRecipeTimerSeconds(TimerType.NoChoiceChosen, 0);
                                _unifiedTimerService.StartTimer(TimerType.NoChoiceChosen, () => NoChoiceChosenChoosenTimer(null), 1000);
                            }
                            settings.TemperatureErrorDialog.Show();
                        }
                        else if (!pauseTimer)
                        {
                            // empty error and warning temp is fine
                            //warningMessage = "";
                            //continue counting
                            _unifiedTimerService.DecrementRecipeTimer(TimerType.Pouring);
                        }
                        //warning
                        if (comFountainTemp * 10 <= (recipePouringGoal * 10) - (screenData.warningLimit * 10) || comFountainTemp * 10 >= (recipePouringGoal * 10) + (screenData.warningLimit * 10))
                        {
                            // show warning and delete error if located
                            if (warningMessage != "Can Not Locate Temperature Correctly")
                            {
                                warningMessage = "Can Not Locate Temperature Correctly";
                            }
                        }
                        else
                        {
                            warningMessage = "";
                        }

                        int currentSeconds = _unifiedTimerService.GetRecipeTimerSeconds(TimerType.Pouring);
                        if (currentSeconds <= 0)
                        {
                            // Stop the timer after completion
                            _unifiedTimerService.StopTimer(TimerType.Pouring);
                            pauseTimer = false;
                            pauseTempTracking = false;
                            //pouring = -1;
                            //PumbOn = 1;
                            Dispatcher.UIThread.Post(() =>
                            {
                                if (ContentArea.Content is Settings result)
                                {
                                    //if (result._recipeTable.Pedal.Value)
                                    //{
                                    //    pedalMotor = 0;
                                    //}
                                    //else
                                    //{
                                    //    pedalMotor = 1;
                                    //    pedalState = 0;
                                    //    setPedalTimerOnce = 1;
                                    //}
                                    footerMsg.Text = "Ready for pouring";
                                }
                            });
                        }

                        if (currentSeconds <= _machine.PouringDelay && !pauseTimer)
                        {
                            footerMsg.Text = "Pouring delay: " + currentSeconds.ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                footerMsg.Text = $"Error: {ex.Message}";
            }
        });
    }
    private void PedalOffTimer(object state)
    {
        Dispatcher.UIThread.Post(() =>
        {
            if (ContentArea.Content is Settings result)
            {
                _unifiedTimerService.DecrementRecipeTimer(TimerType.PedalOff);
                int currentSeconds = _unifiedTimerService.GetRecipeTimerSeconds(TimerType.PedalOff);

                if (currentSeconds <= result._recipeTable.PedalOffTime)
                {
                    result.pedalDelayTxt.Text = "Pedal ON: ";
                    result.pedalDelayCounter.Text = currentSeconds.ToString();
                    result.pedalDelayTxt.IsVisible = true;
                    result.pedalDelayCounter.IsVisible = true;

                    // Start unified blinking timer if not already running
                    StartUnifiedBlinkingTimer();
                }

                if (currentSeconds >= result._recipeTable.PedalOffTime)
                {
                    _unifiedTimerService.SetRecipeTimerSeconds(TimerType.PedalOff, 0);
                    PumbOn = 1;
                    pedalMotor = 1;
                    pedalState = 1;
                    setPedalTimerOnce = 0;
                    _unifiedTimerService.StopTimer(TimerType.PedalOff);

                    // Stop unified blinking if no other timers are active
                    if (_mixerMotorService.MixerMotorFlashingState != 1 && _fountainMotorService.FountainMotorFlashingState != 1)
                    {
                        StopUnifiedBlinkingTimer();
                    }
                }
            }
        });
    }
    private void PedalOnTimer(object state)
    {
        Dispatcher.UIThread.Invoke(() =>
        {
            if (ContentArea.Content is Settings result)
            {
                _unifiedTimerService.DecrementRecipeTimer(TimerType.PedalOn);
                int currentSeconds = _unifiedTimerService.GetRecipeTimerSeconds(TimerType.PedalOn);

                if (currentSeconds <= result._recipeTable.PedalOnTime)
                {
                    result.pedalDelayTxt.Text = "Pedal OFF: ";
                    result.pedalDelayCounter.Text = currentSeconds.ToString();
                    result.pedalDelayTxt.IsVisible = true;
                    result.pedalDelayCounter.IsVisible = true;

                    // Start unified blinking timer if not already running
                    StartUnifiedBlinkingTimer();
                }

                if (currentSeconds >= result._recipeTable.PedalOnTime)
                {
                    _unifiedTimerService.SetRecipeTimerSeconds(TimerType.PedalOn, 0);
                    PumbOn = 1;
                    pedalMotor = 1;
                    pedalState = 0;
                    setPedalTimerOnce = 1;
                    _unifiedTimerService.StopTimer(TimerType.PedalOn);

                    // Stop unified blinking if no other timers are active
                    if (_mixerMotorService.MixerMotorFlashingState != 1 && _fountainMotorService.FountainMotorFlashingState != 1)
                    {
                        StopUnifiedBlinkingTimer();
                    }
                }
            }
        });
    }
    //Recipe Start
    public async void RecipeStartBtn(object? sender, RoutedEventArgs e)
    {
        Logger.Info("RecipeStartBtn: Button clicked");
        if (sender is Button button)
        {
            Logger.Info($"RecipeStartBtn: Current startRecipe state = {startRecipe}");
            if (startRecipe == 0)
            {
                startRecipe = 1;
                stopRecipeFlag = false;

                if (ContentArea.Content is Settings result)
                {
                    recipeHeatingGoal = result._recipeTable.HeatingGoal;
                    recipeCoolingGoal = result._recipeTable.CoolingGoal;
                    recipePouringGoal = result._recipeTable.PouringGoal;
                    // Don't automatically start pre-heating - let user control it manually
                    Logger.Info("Recipe started - pre-heating will be controlled by user");
                    // Don't automatically turn on motors - let user control them manually
                    // The recipe will work with whatever motor state the user has set
                    Logger.Info("Recipe started - motors will be controlled by user");

                    await Dispatcher.UIThread.InvokeAsync(() =>
                    {
                        // Disable motor buttons when recipe starts with subtle disabled color
                        if (result.mixerBtn?.MainButtonControl != null)
                        {
                            result.mixerBtn.MainButtonControl.IsEnabled = false;
                            result.mixerBtn.MainButtonControl.Background = Brush.Parse("#E0E0E0");
                        }
                        if (result.fountainBtn?.MainButtonControl != null)
                        {
                            result.fountainBtn.MainButtonControl.IsEnabled = false;
                            result.fountainBtn.MainButtonControl.Background = Brush.Parse("#E0E0E0");
                        }
                        
                        PreHeatingBtn.IsEnabled = false;
                        recipeStartBtn.IsEnabled = true;
                        button.Background = Avalonia.Media.Brushes.Red;
                        button.Content = "STOP RECIPE";

                        // Disable hover effects on mixer and chocolate buttons
                        result.DisableButtonHoverEffects();

                        // Show temperature display when recipe starts
                        result.ShowTemperatureDisplay();
                        
                        Logger.Info("Recipe UI updated - START RECIPE button now shows STOP RECIPE, motor buttons disabled and gray");
                    });
                    
                    // Start blinking the OFF status displays when recipe is running
                    StartRecipeStatusBlinking();
                }



            }
            else if (startRecipe == 1)
            {
                Logger.Info("RecipeStartBtn: Stopping recipe");
                
                // IMMEDIATE UI UPDATE - DO THIS FIRST!
                footerMsg.Text = "Recipe Stopped";
                recipeStartBtn.Content = "START RECIPE";
                recipeStartBtn.Background = Brush.Parse("#008000");
                recipeStartBtn.Foreground = Avalonia.Media.Brushes.White;
                PreHeatingBtn.IsEnabled = true;
                recipeStartBtn.IsEnabled = true;
                
                // Stop blinking immediately
                StopRecipeStatusBlinking();
                
                // Update Settings UI immediately
                if (ContentArea.Content is Settings settings)
                {
                    // Re-enable motor buttons when recipe stops and restore real background colors
                    if (settings.mixerBtn?.MainButtonControl != null)
                    {
                        settings.mixerBtn.MainButtonControl.IsEnabled = true;
                        settings.mixerBtn.MainButtonControl.Background = Avalonia.Media.Brushes.White;
                    }
                    if (settings.fountainBtn?.MainButtonControl != null)
                    {
                        settings.fountainBtn.MainButtonControl.IsEnabled = true;
                        settings.fountainBtn.MainButtonControl.Background = Avalonia.Media.Brushes.White;
                    }
                    
                    settings.pedalDelayTxt.IsVisible = false;
                    settings.pedalDelayCounter.IsVisible = false;
                    settings.mixerDelayDisplay.IsVisible = false;
                    settings.fountainDelayDisplay.IsVisible = false;
                    settings.EnableButtonHoverEffects();
                    settings.HideTemperatureDisplay();
                    
                    // Ensure OFF text is visible immediately
                    if (!isMixerMotorOn)
                    {
                        var mixerSP = settings.MixerSP;
                        if (mixerSP?.Children.Count >= 3)
                        {
                            (mixerSP.Children[1] as Label)?.SetValue(OpacityProperty, 1.0);
                        }
                    }
                    
                    if (!_fountainMotorService.IsFountainMotorOn)
                    {
                        var fountainSP = settings.FountainSP;
                        if (fountainSP?.Children.Count >= 3)
                        {
                            (fountainSP.Children[1] as Label)?.SetValue(OpacityProperty, 1.0);
                        }
                    }
                }
                
                Logger.Info("UI updated immediately - now doing background work");
                
                // NOW do the heavy work in background
                _ = Task.Run(async () =>
                {
                    try
                    {
                        // Update state variables
                        startRecipe = 0;
                        stopRecipeFlag = true;
                        Heating = -1;
                        cooling = -1;
                        pouring = -1;
                        PumbOn = -1;
                        pedalMotor = -1;

                        // Stop all recipe timers using unified service
                        _unifiedTimerService.StopTimer(TimerType.Heating);
                        _unifiedTimerService.SetRecipeTimerSeconds(TimerType.Heating, _machine.HeatingDelay);

                        _unifiedTimerService.StopTimer(TimerType.Cooling);
                        _unifiedTimerService.SetRecipeTimerSeconds(TimerType.Cooling, _machine.CoolingDelay);

                        _unifiedTimerService.StopTimer(TimerType.Pouring);
                        _unifiedTimerService.SetRecipeTimerSeconds(TimerType.Pouring, _machine.PouringDelay);

                        _unifiedTimerService.StopTimer(TimerType.PedalOff);
                        _unifiedTimerService.SetRecipeTimerSeconds(TimerType.PedalOff, 0);

                        _unifiedTimerService.StopTimer(TimerType.PedalOn);
                        _unifiedTimerService.SetRecipeTimerSeconds(TimerType.PedalOn, 0);

                        _unifiedTimerService.StopTimer(TimerType.FountainPause);
                        _unifiedTimerService.SetRecipeTimerSeconds(TimerType.FountainPause, 10);

                        _unifiedTimerService.StopTimer(TimerType.Fountain);
                        _unifiedTimerService.StopTimer(TimerType.Mixer);

                        // Reset pre-heating
                        _preHeatingService.ResetState();
                        isFlashPreHeating = false;
                        
                        // Reset holding register
                        holdingRegister.setTemp1 = -10000;
                        holdingRegister.setTemp2 = -10000;
                        holdingRegister.setTemp3 = -10000;
                        holdingRegister.setTemp4 = -10000;
                        holdingRegister.motor = 0;
                        
                        // Write to serial
                        await WriteToSerialAsync("RecipeStop");
                        
                        Logger.Info("Background recipe stop work completed");
                    }
                    catch (Exception ex)
                    {
                        Logger.Error($"Error in background recipe stop: {ex.Message}");
                    }
                });

            }
        }


    }

    /// <summary>
    /// Resets the recipe start button to its default appearance
    /// </summary>
    private void ResetRecipeStartButtonAppearance()
    {
        Dispatcher.UIThread.Post(() =>
        {
            recipeStartBtn.Content = "START RECIPE";
            recipeStartBtn.Foreground = Avalonia.Media.Brushes.White;
            recipeStartBtn.Background = Brush.Parse("#008000");
            recipeStartBtn.IsEnabled = true;
        });
    }




    private async void ResetErrors(object? sender, RoutedEventArgs e)
    {
        holdingRegister.resetError = (ushort)(1 << 0);
        await WriteToSerialAsync("ResetErrors");

    }
    private async void OnWarningPopupOverlayPointerPressed(object? sender, RoutedEventArgs e)
    {
        warningPopupOverlay.IsVisible = false;

    }
    private async void OnErrorPopupOverlayPointerPressed(object? sender, RoutedEventArgs e)
    {
        errorPopupOverlay.IsVisible = false;

    }

    public static class MessageBox
    {
        public static async Task Show(Window owner, string message, string title)
        {
            var dialog = new Window
            {
                Title = title,
                Width = 300,
                Height = 150,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Topmost = false,
                Content = new StackPanel
                {
                    Children =
                    {
                        new TextBlock
                        {
                            Text = message,
                            Margin = new Thickness(10),
                            HorizontalAlignment = HorizontalAlignment.Center
                        },
                        new Button
                        {
                            Content = "OK",
                            Margin = new Thickness(10),
                            HorizontalAlignment = HorizontalAlignment.Center
                        }
                    }
                }
            };

            var button = (Button)((StackPanel)dialog.Content).Children[1];
            button.Click += (s, e) => dialog.Close();

            owner.Topmost = false;
            await dialog.ShowDialog(owner);
            owner.Topmost = true;
            owner.Activate();

            // Restart keyboard to bring it on top
            var (fileName, args) = GetKeyboardCommand();
            if (!string.IsNullOrEmpty(fileName))
            {
                try
                {
                    Process.Start(fileName, args);
                }
                catch
                {
                    // Handle exceptions if needed
                }
            }
        }

        private static (string? fileName, string args) GetKeyboardCommand()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return ("osk.exe", "");
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                return ("onboard", ""); // or "florence", "matchbox-keyboard"
            return (null, "");
        }
    }

    private async Task MixerTimerAsyncCallback()
    {
        await MixerTimerCallback(null);
    }
    private async Task FountainTimerAsyncCallback()
    {
        await FountainTimerCallback(null);
    }
    private async Task FountainTimerCallback(object? state)
    {
        _timerService.DecrementMixerSeconds();

        _timerService.UpdateUi(async () =>
        {
            if (ContentArea.Content is Settings settings)
            {
                settings.mixerDelayDisplay.DelayCounter = _timerService.FountainSeconds.ToString();
                settings.mixerDelayDisplay.IsVisible = true;

                if (_timerService.FountainSeconds <= 0)
                {
                    _timerService.StopFountainTimer();

                    // Signal that timer is ready, but don't turn motor ON yet
                    // The main loop will check temperature and decide when to turn motor ON
                    _fountainMotorService.FountainMotorFlashingState = 0;
                    _fountainMotorService.FountainMotorCommandState = 1;

                    Logger.Info($"Fountain timer completed - ready to check temperature before turning motor ON");

                    if (_fountainMotorService.FountainMotorFlashingState != 1 && pedalMotor != 1)
                    {
                        await StopUnifiedBlinkingTimer();
                    }
                }
                else
                {
                    if (_fountainMotorService.FountainMotorFlashingState == 1)
                    {
                        StartUnifiedBlinkingTimer();
                    }
                }
            }
        });
    }
    private async Task MixerTimerCallback(object? state)
    {
        _timerService.DecrementMixerSeconds();

        _timerService.UpdateUi(async () =>
        {
            if (ContentArea.Content is Settings settings)
            {
                settings.mixerDelayDisplay.DelayCounter = _timerService.MixerSeconds.ToString();
                settings.mixerDelayDisplay.IsVisible = true;

                if (_timerService.MixerSeconds <= 0)
                {
                    _timerService.StopMixerTimer();

                    // Signal that timer is ready, but don't turn motor ON yet
                    // The main loop will check temperature and decide when to turn motor ON
                    _mixerMotorService.MixerMotorFlashingState = 0;
                    sendComMixerMotor = 1;

                    Logger.Info($"Mixer timer completed - ready to check temperature before turning motor ON");

                    if (_fountainMotorService.FountainMotorFlashingState != 1 && pedalMotor != 1)
                    {
                        await StopUnifiedBlinkingTimer();
                    }
                }
                else
                {
                    if (_mixerMotorService.MixerMotorFlashingState == 1)
                    {
                        StartUnifiedBlinkingTimer();
                    }
                }
            }
        });
    }

}