using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using AvaloniaApplication1.ViewModels;
using DaireApplication.DataBase;
using DaireApplication.Loops;
using DaireApplication.ViewModels;
using DynamicData;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using static DaireApplication.ViewModels.Error;

namespace DaireApplication.Views
{
    public partial class MainWindow : Window
    {
        List<byte> buffer = new List<byte>();
        ModBusMaster _modBusMaster = new ModBusMaster();
       public MachineTable _machine = new MachineTable();
       public ConfigrationTable _config = new ConfigrationTable();
       public List<ConfigrationTable> _configrations = new List<ConfigrationTable>();
        public Mapping _map = new Mapping();
        public ScreeenTable _screeen = new ();
        public ErrorSettingsTable _error = new();
        public List<Mapping> _mapping = new List<Mapping>();
        public static bool isOff { get; set; }


        private readonly SemaphoreSlim _keepSendingLock = new(1, 1);

        public SerialPort _port { get; set; }
        private static Thread monitorThread;
        private static Thread screenThread;
        private static Thread touchThread;
        private static Thread internetThread;
        private static Thread InteractiveUIThread;
        public  bool isRunning = true;
        public bool restBoard { get; set; } = true;
        public bool sendConfig { get; set; } = true;

        bool allBitsOn = true;
        public int pedalState { get; set; } = -1;
        public int pedalStateChanged { get; set; } = -1;
        public float recipeHeatingGoal { get; set; }
        public float recipeCoolingGoal { get; set; }
        public float recipePouringGoal { get; set; }

        public string ActiveColor { get; set; } = "#A4275D";
        public string PassiveColor { get; set; } = "#666666";
        //Pre Heating
        public bool isFlashPreHeating { get; set; } = false;
        public bool isReadingTemp { get; set; } = true;
        public int startPreHeating { get; set; } = -1;
        public int writingMaxTemp { get; set; } = -1;

        //Mixer Motor
        private Timer mixerTimer;
        private Timer preMixerTimer;

        private static int mixerSeconds = 1;
        private static int preMixerSeconds = 1;
        public bool setMixerTimerOnce { get; set; } = false;
        public bool checkMixerTMT_PMT { get; set; } = false;
        public bool isMixerMotorOn { get; set; } = false;
        public int startMixerMotor { get; set; } = -1;
        public int startMixerMotorFlashing { get; set; } = -1;
        public int sendComMixerMotor { get; set; } = -1;

        //Fountain Motor
        private Timer fountainTimer;
        private Timer fountainPauseTimer;
        private Timer noChoiceChoosenTimer;

        private static int fountainSeconds = 1;
        private static int fountainPauseSeconds = 1;
        private static int noChoiceChoosenSeconds = 0;
        public bool setFountainTimerOnce { get; set; } = false;
        public bool checkFountainTMT_PMT { get; set; } = false;
        public bool isFountainMotorOn { get; set; } = false;
        public int startFountainMotor { get; set; } = -1;
        public int startFountainMotorFlashing { get; set; } = -1;
        public int sendComFountainMotor { get; set; } = -1;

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
        public Timer heatingTimer  ;
        public int heatingSeconds { get; set; } = 0;
        //phase 2 cooling
        public int cooling { get; set; } = -1;
        public int sendComCooling { get; set; } = -1;
        public int setCoolingTimerOnce { get; set; } = -1;
        public Timer coolingTimer;
        public int coolingSeconds { get; set; } = 0;

        //phase 3 pouring
        public int pouring { get; set; } = -1;
        public int sendComPouring { get; set; } = -1;
        public int setPouringTimerOnce { get; set; } = -1;
        public  Timer pouringTimer;
        public int pouringSeconds { get; set; } = 0;

        //start the pumb
        public int PumbOn { get; set; } = -1;
        public Timer pedalOnTimer;
        public Timer pedalOffTimer;
        public int pedalOnSeconds { get; set; } = 0;
        public int pedalOffSeconds { get; set; } = 0;
        // 1 turn off ,0 turn on
        public int setPedalTimerOnce { get; set; } =-1  ;

        //Board

        public bool resetPort { get; set; } = false;
        public bool keepSendingFlag { get; set; } = false;

        public DateTime lastActivity = DateTime.Now;

        ScreeenTable screenData = new(); 
       public static List<Error> errors = new();
        public bool isWriting { get; set; }
        public bool pause { get; set; }
        public bool unPause { get; set; }
        public bool pauseTimer { get; set; }
        public bool pauseTempTracking { get; set; }
        public string warningMessage { get; set; }

        public HoldingRegister holdingRegister = new HoldingRegister();

        public bool turnOnFountainMotor { get; set; }
        public bool stopRecipeFlag { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            //X11CursorHider.HideCursor();
            //Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.None);
            ContentArea.Content = new Home(this);
            this.Closing += OnClosingWindow;


            _machine = _machine.ReadMachine();

            _configrations = _config.ReadConfigrations();
            _mapping = _map.ReadMappings();
            internetThread = new Thread(() => CheckInterNetLoop.CheckInterNet(this))
            {
                IsBackground = true
            };
            internetThread.Start();

            screenThread = new Thread(() => ScreenLoop.Screen(this))
            {
                IsBackground = true
            };
            screenThread.Start();
            InteractiveUIThread = new Thread(() => InteractiveUILoop.Flashing(this))
            {
                IsBackground = true
            };
            InteractiveUIThread.Start();
            touchThread = new Thread(() => TouchLoop.Touch(this))
            {
                IsBackground = true
            };
            touchThread.Start();
            monitorThread = new Thread(() => MonitorPortsLoop())
            {
                IsBackground = true,
                Priority = ThreadPriority.Highest
            };
            monitorThread.Start();

        }

        //Connecting to Serial Port Functions
        //            Linux OP
        //private async void MonitorPortsLoop()
        //{

        //    string targetSerialNumber = "0001";  // Replace with the correct serial number

        //    static int ConvertToDecimal(IEnumerable<int> bitPositions)
        //    {
        //        int result = 0;
        //        foreach (var pos in bitPositions)
        //        {
        //            if (pos is >= 1 and <= 8)
        //                result |= 1 << (pos - 1);
        //        }
        //        return result;
        //    }
        //    List<int> values = new List<int>();
        //    Console.WriteLine(_configrations[0].Max);
        //    foreach (var item in _configrations)
        //    {
        //        values.Add(item.Max);
        //        values.Add(item.Min);
        //        values.Add(ConvertToDecimal(item.H_out));
        //        values.Add(ConvertToDecimal(item.C_out));
        //        values.Add(item.kp);
        //        values.Add(item.ki);
        //        values.Add(item.kd);
        //        values.Add(item.kl);

        //    }


        //    while (isRunning)
        //    {
        //        Dispatcher.UIThread.Post(() =>
        //        {
        //            footerDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        //            footerTime.Text = DateTime.Now.ToString("hh:mm tt");
        //        });

        //        string targetPort = FindPortBySerialNumber(targetSerialNumber);

        //        if (_port == null)
        //        {

        //            if (string.IsNullOrEmpty(targetPort))
        //            {
        //                Dispatcher.UIThread.Post(() =>
        //                {
        //                    footerMsg.Text = "Device Diconnected";
        //                });
        //            }

        //            else
        //            {

        //                // Connect to the found device
        //                ConnectToSerialPort(targetPort);


        //            }
        //        }
        //     }
        
       

        //Windows OP
        private async void MonitorPortsLoop()
        {
            byte[] tankeResponse = new byte[256];
            var fountainResponse = new byte[256];

            double tankBottomTempValue = -1;
            double tankWallTempValue = -1;
            double pumpTempValue = -1;
            double fountainTempValue = -1;
            var tankBottom = _mapping.Find(x => x.Name == "Tank Bottom Temp");
            var tankWall = _mapping.Find(x => x.Name == "Tank Wall Temp");
            var pump = _mapping.Find(x => x.Name == "Pump Temp");
            var fountain = _mapping.Find(x => x.Name == "Fountain Temp");
         
            static int ConvertToDecimal(List<int> bitPositions)
            {
                int result = 0;
                if (bitPositions.Count()==1 && bitPositions[0]==-1)
                {
                    return result;
                }
                foreach (var pos in bitPositions)
                {
                    if (pos is >= 0 and < 16) // Ensure valid bit range
                        result |= 1 << pos; // Shift without subtracting 1
                }
                return result;
            }
            static List<bool> ToBinary(int number)
            {
                return Convert.ToString(number, 2)
                             .PadLeft(16, '0')
                             .Reverse()
                             .Select(c => c == '1')
                             .ToList();
            }
            async Task<byte[]> keepSending(byte[] request, int expectedLength)
            {
                using var cts = new CancellationTokenSource();
                var responses = new List<byte[]>();
                 screenData = _screeen.ReadScreens()?[0];
                if (screenData == null) return new byte[] { 0xFF };

                Debug.WriteLine("keepSending started");

                var interval = screenData.sendingTime; // 50ms interval
                var stopwatch = Stopwatch.StartNew();
                long nextTick = interval; // Set the first send time to 0ms

                var timeoutWatch = Stopwatch.StartNew(); // ⏱️ for full loop timeout
                bool receivedValidResponse = false;

                // Task for sending data continuously
                var sendTask = Task.Run(async () =>
                {
                    while (!cts.Token.IsCancellationRequested)
                    {
                        var now = stopwatch.ElapsedMilliseconds;

                        // Send data when the current time has passed the next scheduled send time
                        if (now >= nextTick)
                        {
                            // Send the data packet
                            _port.Write(request, 0, request.Length);
                            Debug.WriteLine($"Sent at {now}ms with next {nextTick}");

                            // Update nextTick by adding the interval to the current time
                            nextTick = now + interval;
                        }

                        // Add a small delay to prevent a tight loop (allows CPU resources for other tasks)
                        //await Task.Delay(1, cts.Token);
                    }
                }, cts.Token);

                // Task for receiving responses continuously
                var receiveTask = Task.Run(async () =>
                {
                    while (!cts.Token.IsCancellationRequested && !receivedValidResponse)
                    {
                        // Try reading the response (if available)
                        if (_port.BytesToRead>0)
                        {
                            nextTick +=  interval;

                            var response = await TryReadOnce(expectedLength, cts.Token);
                            responses.Add(response);
                           
                            if (response.Length != 1 && response[0] != 0xFF)
                            {
                                Debug.WriteLine($"Received valid response at {DateTime.Now:HH:mm:ss.fff}");
                                receivedValidResponse = true; // Stop reading and sending once valid response is received
                            }
                        }     
                       

                        // ⏱️ hard stop if taking too long
                        if (timeoutWatch.ElapsedMilliseconds > 3000)
                        {
                            if (!errors.Any(x => x.Condition == Error.GridCondition.NoBoardCom))
                            {
                                errors.Add(new Error
                                {
                                    errorDate = DateTime.Now,
                                    Condition = Error.GridCondition.NoBoardCom
                                });
                            }
                            Debug.WriteLine($"keepSending timeout hit");
                            timeoutWatch = Stopwatch.StartNew();
                            break;
                        }

                        // Add a small delay to allow other tasks to run
                        await Task.Delay(1, cts.Token);
                    }
                }, cts.Token);

                // Wait for either receiving a valid response or timeout
                await Task.WhenAny(receiveTask, sendTask);

                // Cancel the send task once we have a valid response or timeout
                cts.Cancel();

                Debug.WriteLine("keepSending end");

                var valid = responses.FirstOrDefault(x => x.Length != 1 && x[0] != 0xFF);
                return valid ?? new byte[] { 0xFF };
            }

            async Task<byte[]> TryReadOnce(int expectedLength, CancellationToken token)
            {
                var buffer = new List<byte>();
                var startTime = DateTime.UtcNow;
                var timeout = 3000;

                while ((DateTime.UtcNow - startTime).TotalMilliseconds < timeout)
                {
                    token.ThrowIfCancellationRequested();

                    if (_port != null && _port.IsOpen)
                    {
                        int available = _port.BytesToRead;
                        if (available > 0)
                        {
                            byte[] temp = new byte[available];
                            _port.Read(temp, 0, available);
                            buffer.AddRange(temp);
                        }

                        if (buffer.Count >= expectedLength)
                        {
                            var response = buffer.ToArray();
                            if (IsValidCrc(response))
                            {
                                var err = errors.FirstOrDefault(x => x.Condition == Error.GridCondition.NoBoardCom);
                                if (err != null) err.isDeleted = true;
                                return response;
                            }
                            else
                            {
                                return new byte[] { 0xFF };
                            }
                        }
                    }

                    await Task.Delay(10, token);
                }

               

                return new byte[] { 0xFF };
            }

            List<int> values = new List<int>();


            while (true)
            {
                if (isRunning)
                {
                    Dispatcher.UIThread.Post(() =>
                    {   
                        footerDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
                        footerTime.Text = DateTime.Now.ToString("hh:mm tt");
                    });
                     screenData = _screeen.ReadScreens()?[0];

                    try
                    {
                        if (!SerialPort.GetPortNames().Contains(screenData.port))
                        {
                            if (_port != null && _port.IsOpen)
                            {
                                _port.Close();
                            }
                            _port = null;
                            Dispatcher.UIThread.Post(() =>
                            {
                                errors.Clear();
                                footerMsg.Text = "Not Connected:Port Name Not Found";
                                //Debug.WriteLine("port name not found");
                                footerMsg.Foreground = Avalonia.Media.Brushes.DarkRed;
                                footerMsg.IsVisible = true;
                            });
                        }
                        else
                        {
                            if (resetPort)
                            {
                                resetAll();
                                if (_port != null && _port.IsOpen)
                                {
                                    _port.Close();
                                }
                                _port = null;
                                if (ConnectToSerialPort())
                                {
                                    Dispatcher.UIThread.Post(() =>
                                    {
                                        //Conntected

                                        footerMsg.Text = "Connected";
                                        footerMsg.IsVisible = true;
                                        sendConfig = true;

                                    });

                                }
                                else
                                {
                                    Dispatcher.UIThread.Post(() =>
                                    {
                                        errors.Clear();
                                        footerMsg.Text = "Not Connected";
                                        footerMsg.IsVisible = true;
                                    });
                                }
                                resetPort = false;
                            }
                            if (_port == null)
                            {
                                // Connect to the found device
                                if (!ConnectToSerialPort())
                                {

                                    Dispatcher.UIThread.Post(() =>
                                    {
                                        errors.Clear();
                                        footerMsg.Text = "Not Connected";

                                    });
                                }
                                else
                                {
                                    sendConfig = true;
                                    Dispatcher.UIThread.Post(() =>
                                    {
                                        footerMsg.Text = "Connected";
                                    });
                                }
                            }
                            else
                            {
                                try
                                {
                                    if (!_port.IsOpen)
                                    {
                                        _port.Open();
                                    }

                                    if (sendConfig)
                                    {
                                        values.Clear();
                                        _configrations = _config.ReadConfigrations();
                                        values.Add((int)(_configrations[0].i_neut*10));
                                        values.Add((int)(_configrations[0].i_mot1*10));
                                        values.Add((int)(_configrations[0].i_mot2*10));
                                        foreach (var item in _configrations)
                                        {
                                            values.Add(item.Max*10);
                                            values.Add(item.Min*10);
                                            values.Add(ConvertToDecimal(item.H_out.ToList()));
                                            values.Add(ConvertToDecimal(item.C_out.ToList()));
                                            values.Add(item.kp);
                                            values.Add(item.ki);
                                            values.Add(item.kd);
                                            values.Add(item.kl);
                                        }
                                        _port.DiscardInBuffer();
                                        _port.DiscardOutBuffer();
                                        byte[] requstConfig = await _modBusMaster.WriteMultipleRegisters(8, values.ToArray());
                                        await _keepSendingLock.WaitAsync();
                                        try
                                        {
                                            var response = await keepSending(requstConfig, 7);
                                            if (response.Length != 1 && response[0] != 0xFF)
                                            {
                                                //sent correctly
                                            }
                                            // handle response
                                        }
                                        finally
                                        {
                                            _keepSendingLock.Release();
                                        }
                                       
                                        
                                        sendConfig = false;
                                    }
                                    if (restBoard)
                                    {
                                        holdingRegister.hvOut = 0;
                                        holdingRegister.lvOut = 0;
                                        holdingRegister.motor = 0;
                                        holdingRegister.setTemp1 = -10000;
                                        holdingRegister.setTemp2 = -10000;
                                        holdingRegister.setTemp3 = -10000;
                                        holdingRegister.setTemp4 = -10000;
                                        isWriting = true;
                                        restBoard = false;
                                    }
                                    List<int> inputValues = new List<int>();

                                    if (isReadingTemp)
                                    {
                                        if (!_port.IsOpen)
                                        {
                                            _port.Open();
                                        }
                                        // reading inputes

                                        var requstReadingInputs = await _modBusMaster.ReadInputRegisters(0, 18);
                                        byte[] inputesResponse = new byte[] { 0xFF };
                                        await _keepSendingLock.WaitAsync();
                                        try
                                        {
                                            inputesResponse = await keepSending(requstReadingInputs, 41);
                                            // handle response
                                        }
                                        finally
                                        {
                                            _keepSendingLock.Release();
                                        }

                                        if (inputesResponse.Length != 1 && inputesResponse[0] != 0xFF)
                                        {
                                            var result = inputesResponse.Skip(3).Take(inputesResponse.Count() - 5).ToArray();
                                            for (int i = 0; i < result.Length; i = i + 2)
                                            {
                                                inputValues.Add(((result[i] << 8) | result[i + 1]));
                                            }
                                            var brdFlags = ToBinary(inputValues[0]);
                                            var inputes = ToBinary(inputValues[1]);

                                            //                   Errors
                                            try
                                            {
                                                // Grid Vac
                                                if (inputValues[2] > 220 * 1.1 || inputValues[3] > 220 * 1.1 || inputValues[4] > 220 * 1.1)
                                                {
                                                    if (errors.FirstOrDefault(x => x.Condition == Error.GridCondition.GridVACHigh) == null)
                                                    {
                                                        errors.Add(new Error
                                                        {
                                                            errorDate = DateTime.Now,
                                                            Condition = Error.GridCondition.GridVACHigh
                                                        });
                                                    }
                                                }
                                                else
                                                {
                                                    if (errors.FirstOrDefault(x => x.Condition == Error.GridCondition.GridVACHigh) != null)
                                                    {
                                                        errors.First(x => x.Condition == Error.GridCondition.GridVACHigh).isDeleted = true;
                                                    }

                                                }
                                                if (inputValues[2] < 220 * 0.9 || inputValues[3] < 220 * 0.9 || inputValues[4] < 220 * 0.9)
                                                {
                                                    if (errors.FirstOrDefault(x => x.Condition == Error.GridCondition.GridVACLow) == null)
                                                    {
                                                        errors.Add(new Error
                                                        {
                                                            errorDate = DateTime.Now,
                                                            Condition = Error.GridCondition.GridVACLow
                                                        });
                                                    }

                                                }
                                                else
                                                {
                                                    if (errors.FirstOrDefault(x => x.Condition == Error.GridCondition.GridVACLow) != null)
                                                    {
                                                        errors.First(x => x.Condition == Error.GridCondition.GridVACLow).isDeleted = true;
                                                    }
                                                }
                                                //// Grid Freq
                                                _error = _error.ReadErrorSettings()[0];
                                                if (inputValues[17] > (_error.gridFreq * 10) * 1.1)
                                                {
                                                    if (errors.FirstOrDefault(x => x.Condition == Error.GridCondition.GridFrequencyHigh) == null)
                                                    {
                                                        errors.Add(new Error
                                                        {
                                                            errorDate = DateTime.Now,
                                                            Condition = Error.GridCondition.GridFrequencyHigh
                                                        });
                                                    }

                                                }
                                                else
                                                {

                                                    if (errors.FirstOrDefault(x => x.Condition == Error.GridCondition.GridFrequencyHigh) != null)
                                                    {
                                                        errors.First(x => x.Condition == Error.GridCondition.GridFrequencyHigh).isDeleted = true;
                                                    }
                                                }
                                                if (inputValues[17] < (_error.gridFreq * 10) * 0.9)
                                                {
                                                    if (errors.FirstOrDefault(x => x.Condition == Error.GridCondition.GridFrequencyLow) == null)
                                                    {
                                                        errors.Add(new Error
                                                        {
                                                            errorDate = DateTime.Now,
                                                            Condition = Error.GridCondition.GridFrequencyLow
                                                        });
                                                    }
                                                }
                                                else
                                                {
                                                    if (errors.FirstOrDefault(x => x.Condition == Error.GridCondition.GridFrequencyLow) != null)
                                                    {
                                                        errors.First(x => x.Condition == Error.GridCondition.GridFrequencyLow).isDeleted = true;
                                                    }
                                                }
                                                //// Ext Power
                                                if (brdFlags[3])
                                                {
                                                    if (errors.FirstOrDefault(x => x.Condition == Error.GridCondition.NoExternalPower) == null)
                                                    {
                                                        errors.Add(new Error
                                                        {
                                                            errorDate = DateTime.Now,
                                                            Condition = Error.GridCondition.NoExternalPower
                                                        });
                                                    }
                                                }
                                                else
                                                {
                                                    if (errors.FirstOrDefault(x => x.Condition == Error.GridCondition.NoExternalPower) != null)
                                                    {
                                                        errors.First(x => x.Condition == Error.GridCondition.NoExternalPower).isDeleted = true;
                                                    }
                                                }
                                                //// missing Phase
                                                if (brdFlags[5] && _error.ReadErrorSettings()[0].phaseNumber == 3)
                                                {
                                                    if (errors.FirstOrDefault(x => x.Condition == Error.GridCondition.MissingPhase) == null)
                                                    {
                                                        errors.Add(new Error
                                                        {
                                                            errorDate = DateTime.Now,
                                                            Condition = Error.GridCondition.MissingPhase
                                                        });
                                                    }
                                                }
                                                else
                                                {
                                                    if (errors.FirstOrDefault(x => x.Condition == Error.GridCondition.MissingPhase) != null)
                                                    {
                                                        errors.First(x => x.Condition == Error.GridCondition.MissingPhase).isDeleted = true;
                                                    }
                                                }
                                                ////  Phase sequence
                                                if (brdFlags[4] && _error.ReadErrorSettings()[0].phaseNumber == 3)
                                                {
                                                    if (errors.FirstOrDefault(x => x.Condition == Error.GridCondition.PhaseSequence) == null)
                                                    {
                                                        errors.Add(new Error
                                                        {
                                                            errorDate = DateTime.Now,
                                                            Condition = Error.GridCondition.PhaseSequence
                                                        });
                                                    }
                                                }
                                                else
                                                {
                                                    if (errors.FirstOrDefault(x => x.Condition == Error.GridCondition.PhaseSequence) != null)
                                                    {
                                                        errors.First(x => x.Condition == Error.GridCondition.PhaseSequence).isDeleted = true;
                                                    }
                                                }
                                            }
                                            catch (Exception)
                                            {

                                            }


                                            Dispatcher.UIThread.Post(async () =>
                                            {
                                                if (ContentArea.Content is Diagnostics diagnostics)
                                                {
                                                    //Board Falgs
                                                    foreach (var item in diagnostics.flagRectangles)
                                                    {
                                                        if (brdFlags[int.Parse(item.Tag.ToString())])
                                                        {
                                                            item.Fill = Brush.Parse(diagnostics.RedColor);
                                                        }
                                                        else
                                                        {
                                                            item.Fill = Brush.Parse(diagnostics.GrayColor);

                                                        }
                                                    }
                                                    //power Inputes
                                                    diagnostics.ph1.Text = inputValues[2].ToString();
                                                    diagnostics.ph2.Text = inputValues[3].ToString();
                                                    diagnostics.ph3.Text = inputValues[4].ToString();

                                                    diagnostics.i_nut.Text = (inputValues[5]/10.0).ToString("0.0");
                                                    diagnostics.gridFreq.Text = (inputValues[17]/10.0).ToString("0.0");
                                                    // Inputes
                                                    foreach (var item in diagnostics.InputesElements.OfType<Grid>().ToList())
                                                    {
                                                        var text = item.Children[0] as TextBlock;
                                                        var border = item.Children[1] as Border;
                                                        if (inputes[int.Parse(item.Tag.ToString())])
                                                        {

                                                            text.Text = "ACTIVE";
                                                            border.Background = Brush.Parse(diagnostics.PinkColor);
                                                            diagnostics.InputesElements.OfType<Ellipse>().ToList().Find(x => x.Tag.ToString() == item.Tag.ToString()).Fill = Brush.Parse(diagnostics.GreenColor);

                                                        }
                                                        else
                                                        {
                                                            text.Text = "PASSIVE";
                                                            border.Background = Brush.Parse(diagnostics.GrayColor);
                                                            diagnostics.InputesElements.OfType<Ellipse>().ToList().Find(x => x.Tag.ToString() == item.Tag.ToString()).Fill = Brush.Parse(diagnostics.GrayColor);


                                                        }
                                                    }
                                                    //Analog
                                                    diagnostics.an1.Text = inputValues[12].ToString();
                                                    diagnostics.an2.Text = inputValues[13].ToString();
                                                    //Temp
                                                    diagnostics.t1.Text = ((short)inputValues[8]/10f).ToString("0.0");
                                                    diagnostics.t2.Text = ((short)inputValues[9]/10f).ToString("0.0");
                                                    diagnostics.t3.Text = ((short)inputValues[10]/10f).ToString("0.0");
                                                    diagnostics.t4.Text = ((short)inputValues[11]/10f).ToString("0.0");
                                                    //InternalTemp
                                                    diagnostics.internalTemp.Text = (inputValues[15]/10.0).ToString("0.0");
                                                    diagnostics.hsTemp.Text = (inputValues[14]/10.0).ToString("0.0");
                                                    if (inputValues[16]>40)
                                                    {
                                                        diagnostics.extPowerLed.Fill= Brush.Parse(diagnostics.RedColor);
                                                    }
                                                    else
                                                    {
                                                        diagnostics.extPowerLed.Fill = Brush.Parse(diagnostics.GrayColor);
                                                    }
                                                    diagnostics.ExtPwr.Text = (inputValues[16]/10.0).ToString("0.0");

                                                }
                                                if (ContentArea.Content is Settings settings)
                                                {
                                                    if (settings.pedalStateTxt.Text!= "AUTO")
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
                                                    if (startFountainMotorFlashing!=1)
                                                    {
                                                        //fountain

                                                        var fount = _mapping.Find(x => x.Name.ToLower() == "Pump".ToLower());


                                                        if (allBitsOn != fount.BitNumbers.All(bit => (holdingRegister.motor & (1 << bit)) != 0))
                                                        {
                                                            allBitsOn = fount.BitNumbers.All(bit => (holdingRegister.motor & (1 << bit)) != 0);
                                                        }
                                                        var fountainLable = settings.FountainSP.Children[1] as Avalonia.Controls.Label;
                                                        var fontainRectangel = settings.FountainSP.Children[2] as
                                                        Avalonia.Controls.Shapes.Rectangle;
                                                        if (!allBitsOn)
                                                        {
                                                            fountainLable.Content = "OFF";
                                                            fountainLable.Foreground = Brush.Parse("#ff231f20");
                                                            fontainRectangel.Fill = Brush.Parse(PassiveColor);
                                                            //isFountainMotorOn = false;
                                                        }
                                                        else
                                                        {
                                                            fountainLable.Content = "ON";
                                                            fountainLable.Foreground = Brush.Parse("#ff231f20");
                                                            fontainRectangel.Fill = Brush.Parse(ActiveColor);
                                                            //isFountainMotorOn = true;
                                                        }
                                                    }

                                                    if (startMixerMotorFlashing!=1)
                                                    {
                                                        //mixer
                                                        var mixer = _mapping.Find(x => x.Name.ToLower() == "Mixer".ToLower());


                                                        if (allBitsOn != mixer.BitNumbers.All(bit => (holdingRegister.motor & (1 << bit)) != 0))
                                                        {
                                                            allBitsOn = mixer.BitNumbers.All(bit => (holdingRegister.motor & (1 << bit)) != 0);
                                                        }
                                                        var mixerLable = settings.MixerSP.Children[1] as Avalonia.Controls.Label;
                                                        var mixerRectangel = settings.MixerSP.Children[2] as
                                                        Avalonia.Controls.Shapes.Rectangle;
                                                        if (!allBitsOn)
                                                        {
                                                            mixerLable.Content = "OFF";
                                                            mixerLable.Foreground = Brush.Parse("#ff231f20");
                                                            mixerRectangel.Fill = Brush.Parse(PassiveColor);
                                                            //isMixerMotorOn = false;
                                                        }
                                                        else
                                                        {
                                                            mixerLable.Content = "ON";
                                                            mixerLable.Foreground = Brush.Parse("#ff231f20");
                                                            mixerRectangel.Fill = Brush.Parse(ActiveColor);
                                                            //isMixerMotorOn = true;
                                                        }
                                                    }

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
                                                        tankBottomTempValue += ((short) inputValues[item]/10f); 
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
                                                if (tankBottomTempValue == -1 &&tankWallTempValue==-1)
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
                                                    comTankTemp = tankBottomTempValue<tankWallTempValue?tankBottomTempValue:tankWallTempValue;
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
                                                        footerMsg.Text = "No Fountain Data To Read";
                                                        fountainTempValue = 0;
                                                    }

                                                }
                                                else
                                                {
                                                    comFountainTemp =fountainTempValue;
                                                }
                                                if (ContentArea.Content is Settings result)
                                                {
                                                    if (result.TankTempValue.Content?.ToString() != comTankTemp.ToString() || result.FountainTempValue.Content?.ToString() != comFountainTemp.ToString())
                                                    {
                                                        result.TankTempValue.Content = (comTankTemp).ToString("0.0");
                                                        result.FountainTempValue.Content = (comFountainTemp).ToString("0.0");

                                                    }
                                                }
                                                //if (comTankTemp >= _machine.TankMaxHeat && comFountainTemp >= _machine.PumbMaxHeat)
                                                //{
                                                //    if (preMixerTimer==null)
                                                //    {
                                                //        preMixerTimer = new Timer(PreMixerTimer, null, 0, 1000);
                                                //    }
                                                //    mixerSeconds++;
                                                //}
                                                //else
                                                //{
                                                //    if (preMixerTimer != null) 
                                                //    {
                                                //        preMixerTimer.Change(Timeout.Infinite, Timeout.Infinite);
                                                //        preMixerTimer = null;
                                                //    }
                                            

                                                //}
                                            }
                                    );
                                        }

                                        //read mot val

                                        if (inputValues.Count!=0)
                                        {

                                            Dispatcher.UIThread.Post(async () =>
                                            {
                                                if (ContentArea.Content is Diagnostics diagnostics)
                                                {
                                                    diagnostics.curr1.Text = (inputValues[6]/10.0).ToString("0.0");
                                                    diagnostics.curr2.Text = (inputValues[7]/10.0).ToString("0.0");
                                                }
                                            });
                                        }

                                    }

                                    if (isWriting)
                                    {
                                        List<int> writingValues = new List<int>();
                                        writingValues.Add(holdingRegister.resetError);
                                        writingValues.Add(holdingRegister.hvOut);
                                        writingValues.Add(holdingRegister.lvOut);
                                        writingValues.Add(holdingRegister.motor);
                                        writingValues.Add(holdingRegister.setTemp1);
                                        writingValues.Add(holdingRegister.setTemp2);
                                        writingValues.Add(holdingRegister.setTemp3);
                                        writingValues.Add(holdingRegister.setTemp4);
                                        byte[] requstConfig = await _modBusMaster.WriteMultipleRegisters(0, writingValues.ToArray());
                                        var response = await keepSending(requstConfig, 7);
                                        if (response.Length != 1 && response[0] != 0xFF)
                                        {
                                            isWriting = false;
                                            //sent correctly
                                        }
                                    }
                                  
                                    //Pre Heating
                                    if (startPreHeating == 1)
                                    {
                                        List<int> setTempValues = new List<int>();
                                        setTempValues.AddRange([holdingRegister.setTemp1, holdingRegister.setTemp2, holdingRegister.setTemp3, holdingRegister.setTemp4]);
                                        
                                        if (writingMaxTemp == 1)
                                        {
                                            if (startRecipe==1)
                                            {
                                                tankBottom = _mapping.Find(x => x.Name == "Tank Bottom Temp");
                                                if (tankBottom != null)
                                                {
                                                    if (tankBottom.BitNumbers.Count > 0)
                                                    {
                                                        foreach (var item in tankBottom.BitNumbers)
                                                        {
                                                            setTempValues[item - 8] = (int)_machine.TankMaxHeat * 10;
                                                        }

                                                    }


                                                }
                                                tankWall = _mapping.Find(x => x.Name == "Tank Wall Temp");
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

                                                pump = _mapping.Find(x => x.Name == "Pump Temp");
                                                if (pump != null)
                                                {
                                                    if (pump.BitNumbers.Count > 0)
                                                    {
                                                        foreach (var item in pump.BitNumbers)
                                                        {
                                                            setTempValues[item - 8] = (int)_machine.PumbMaxHeat * 10;

                                                        }
                                                    }


                                                }
                                            }
                                            else
                                            {
                                                tankBottom = _mapping.Find(x => x.Name == "Tank Bottom Temp");
                                                if (tankBottom != null)
                                                {
                                                    if (tankBottom.BitNumbers.Count > 0)
                                                    {
                                                        foreach (var item in tankBottom.BitNumbers)
                                                        {
                                                            setTempValues[item - 8] = (int)_machine.PreHeatingTemp * 10;
                                                        }

                                                    }


                                                }
                                                tankWall = _mapping.Find(x => x.Name == "Tank Wall Temp");
                                                if (tankWall != null)
                                                {
                                                    if (tankWall.BitNumbers.Count > 0)
                                                    {
                                                        foreach (var item in tankWall.BitNumbers)
                                                        {
                                                            setTempValues[item - 8] = (int)_machine.PreHeatingTemp * 10;
                                                        }

                                                    }


                                                }

                                                pump = _mapping.Find(x => x.Name == "Pump Temp");
                                                if (pump != null)
                                                {
                                                    if (pump.BitNumbers.Count > 0)
                                                    {
                                                        foreach (var item in pump.BitNumbers)
                                                        {
                                                            setTempValues[item - 8] = (int)_machine.PreHeatingTemp * 10;

                                                        }
                                                    }


                                                }
                                            }
                                           

                                            holdingRegister.setTemp1 = setTempValues[0] ;
                                            holdingRegister.setTemp2 = setTempValues[1] ;
                                            holdingRegister.setTemp3 = setTempValues[2] ;
                                            holdingRegister.setTemp4 = setTempValues[3] ;
                                            isWriting = true;
                                            Dispatcher.UIThread.Post(() =>
                                            {
                                                if (ContentArea.Content is Settings result)
                                                {

                                                    result.recipeSettings.IsEnabled = false;
                                                    isFlashPreHeating = true;
                                                    footerMsg.Text = "Pre-Heating Active";
                                                }
                                            });
                                            writingMaxTemp = -1;
                                        }

                                    }
                                    if (startPreHeating == 0)
                                    {
                                        List<int> setTempValues = new List<int>();
                                        setTempValues.AddRange([holdingRegister.setTemp1, holdingRegister.setTemp2, holdingRegister.setTemp3, holdingRegister.setTemp4]);
                                        if (writingMaxTemp == 0)
                                        {
                                            tankBottom = _mapping.Find(x => x.Name == "Tank Bottom Temp");
                                            if (tankBottom != null)
                                            {
                                                if (tankBottom.BitNumbers.Count > 0)
                                                {
                                                    foreach (var item in tankBottom.BitNumbers)
                                                    {
                                                        setTempValues[item - 8] = -10000;

                                                    }

                                                }

                                            }

                                            tankWall = _mapping.Find(x => x.Name == "Tank Wall Temp");
                                            if (tankWall != null)
                                            {
                                                if (tankWall.BitNumbers.Count > 0)
                                                {
                                                    foreach (var item in tankWall.BitNumbers)
                                                    {
                                                        setTempValues[item - 8] = -10000;
                                                    }

                                                }


                                            }

                                            pump = _mapping.Find(x => x.Name == "Pump Temp");
                                            if (pump != null)
                                            {
                                                if (pump.BitNumbers.Count > 0)
                                                {
                                                    foreach (var item in pump.BitNumbers)
                                                    {
                                                        setTempValues[item - 8] = -10000;

                                                    }
                                                }


                                            }

                                            holdingRegister.setTemp1 = setTempValues[0] ;
                                            holdingRegister.setTemp2 = setTempValues[1] ;
                                            holdingRegister.setTemp3 = setTempValues[2] ;
                                            holdingRegister.setTemp4 = setTempValues[3] ;
                                            isWriting = true;
                                            Dispatcher.UIThread.Post(() =>
                                            {
                                                if (ContentArea.Content is Settings result)
                                                {
                                                    result.recipeSettings.IsEnabled = true;
                                                    if ( !stopRecipeFlag)
                                                    {
                                                        footerMsg.Text = "Pre-Heating Stopped";

                                                    }
                                                }
                                            });
                                            writingMaxTemp = -1;
                                        }
                                       
                                    }
                                    //Mixer Motor
                                    //Mixer Motorf
                                    if (checkMixerTMT_PMT)
                                    {
                                        Dispatcher.UIThread.Post(() =>
                                        {
                                            if (ContentArea.Content is Settings result)
                                            {
                                                recipeHeatingGoal = result._recipeTable.HeatingGoal;
                                                recipeCoolingGoal = result._recipeTable.CoolingGoal;
                                                recipePouringGoal = result._recipeTable.PouringGoal;
                                            }

                                            if (comTankTemp >= _machine.TankMaxHeat && startRecipe==1)
                                            {
                                                if (startMixerMotor!=1)
                                                {
                                                    if (mixerTimer==null)
                                                    {
                                                        if (mixerSeconds==1)
                                                        {
                                                            mixerSeconds = _machine.MixerDelay;
                                                        }
                                                        mixerTimer = new Timer(MixerTimer, null, 0, 1000);
                                                        //setMixerTimerOnce = false;
                                                    }
                                                }
                                            }
                                            else if (comTankTemp >= _machine.PreHeatingTemp && startRecipe != 1)
                                            {
                                                if (startMixerMotor != 1)
                                                {
                                                    if (mixerTimer == null)
                                                    {
                                                        if (mixerSeconds == 1)
                                                        {
                                                            mixerSeconds = _machine.MixerDelay;
                                                        }
                                                        mixerTimer = new Timer(MixerTimer, null, 0, 1000);
                                                        //setMixerTimerOnce = false;
                                                    }
                                                }
                                            }
                                            else if (comTankTemp <= recipeCoolingGoal - 3)
                                            {
                                                if (startMixerMotor != 0)
                                                {
                                                    sendComMixerMotor = 0;

                                                }
                                                startMixerMotorFlashing = 1;
                                            }
                                            //else
                                            //{
                                            //    if (startMixerMotor != 0)
                                            //    {
                                            //        sendComMixerMotor = 0;

                                            //    }
                                            //    startMixerMotorFlashing = 1;
                                            //}
                                        });
                                    }
                                    if (!checkMixerTMT_PMT)
                                    {
                                        if (sendComMixerMotor == 0 && startMixerMotorFlashing == 0)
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
                                                    isWriting = true;
                                                    Dispatcher.UIThread.Post(() =>
                                                    {
                                                        if (ContentArea.Content is Settings result)
                                                        {
                                                            var motorLable = result.MixerSP.Children[1] as Avalonia.Controls.Label;
                                                            var motorRectangel = result.MixerSP.Children[2] as
                                                            Avalonia.Controls.Shapes.Rectangle;
                                                            motorLable.Content = "OFF";
                                                            motorLable.Foreground = Brush.Parse("#ff231f20");
                                                            motorRectangel.Fill = Brush.Parse(PassiveColor);
                                                            if (startRecipe != 1 && !stopRecipeFlag)
                                                            {
                                                                footerMsg.Text = "Mixer is OFF";

                                                            }
                                                        }
                                                    });

                                                    sendComMixerMotor = -1;
                                                    startMixerMotorFlashing = -1;
                                                }
                                            }

                                        }
                                    }
                                    if (startMixerMotorFlashing == 1)
                                    {
                                        if (sendComMixerMotor == 0)
                                        {
                                            //turn the motor off 
                                            startMixerMotor = 0;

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
                                                    isWriting = true;
                                                    Dispatcher.UIThread.Post(() =>
                                                    {
                                                        if (startRecipe!=1 )
                                                        {
                                                            footerMsg.Text = "waiting for tank target temperature";

                                                        }
                                                    });
                                                    sendComMixerMotor = -1;
                                                }
                                            }
                                        }
                                    }
                                    if (startMixerMotorFlashing == 0 && sendComMixerMotor == 1)
                                    {
                                        startMixerMotor = 1;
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
                                                isWriting = true;

                                                Dispatcher.UIThread.Post(() =>
                                                {
                                                    if (ContentArea.Content is Settings result)
                                                    {
                                                        var motorLable = result.MixerSP.Children[1] as Avalonia.Controls.Label;
                                                        var motorRectangel = result.MixerSP.Children[2] as
                                                        Avalonia.Controls.Shapes.Rectangle;
                                                        motorLable.Content = "ON";
                                                        motorLable.Foreground = Brush.Parse("#ff231f20");
                                                        motorRectangel.Fill = Brush.Parse(ActiveColor);
                                                        if (startRecipe != 1)
                                                        {
                                                            footerMsg.Text = "Temperature is OK,Mixer is on";
                                                        }
                                                        //if (comTankTemp < result._recipeTable.PouringGoal ||
                                                        //        comFountainTemp < result._recipeTable.PouringGoal)
                                                        //{
                                                        //    mixerSeconds = 1;
                                                        //    //checkTMT_PMT = true;
                                                        //    setMixerTimerOnce = true;
                                                        //}
                                                        //else
                                                        //{
                                                        //    //checkTMT_PMT = true;
                                                        //    setMixerTimerOnce = true;
                                                        //}

                                                    }

                                                });


                                                startMixerMotorFlashing = -1;
                                                sendComMixerMotor = -1;

                                            }
                                        }


                                    }

                                    //Fountain Motor
                                    if (checkFountainTMT_PMT)
                                    {
                                        Dispatcher.UIThread.Post(() =>
                                        {
                                            if (ContentArea.Content is Settings result)
                                            {
                                                recipeHeatingGoal = result._recipeTable.HeatingGoal;
                                                recipeCoolingGoal = result._recipeTable.CoolingGoal;
                                                recipePouringGoal = result._recipeTable.PouringGoal;
                                            }
                                            if ( comPumpTemp >= _machine.PumbMaxHeat&& startRecipe==1) // check the temp and make it stop only if it below cooling temp - 3 degrees
                                            {
                                                if (startFountainMotor != 1)
                                                {
                                                    if (fountainTimer==null)
                                                    {
                                                        if (fountainSeconds==1)
                                                        {
                                                            fountainSeconds = _machine.PumbDelay;
                                                        }
                                                        fountainTimer = new Timer(FountainTimer, null, 0, 1000);
                                                        //setFountainTimerOnce = false;
                                                    }
                                                }
                                            }
                                            else if (comPumpTemp >= _machine.PreHeatingTemp && startRecipe != 1)
                                            {
                                                if (startFountainMotor != 1)
                                                {
                                                    if (fountainTimer == null)
                                                    {
                                                        if (fountainSeconds == 1)
                                                        {
                                                            fountainSeconds = _machine.PumbDelay;
                                                        }
                                                        fountainTimer = new Timer(FountainTimer, null, 0, 1000);
                                                        //setFountainTimerOnce = false;
                                                    }
                                                }
                                            }
                                            else if(comPumpTemp<=recipeCoolingGoal - 3)
                                            {
                                                if (startFountainMotor != 0)
                                                {
                                                    sendComFountainMotor = 0;
                                                }
                                                startFountainMotorFlashing = 1;
                                            }
                                            else
                                            {
                                                startFountainMotorFlashing = 1;
                                            }
                                        });
                                    }
                                    if (!checkFountainTMT_PMT)
                                    {
                                        if (sendComFountainMotor == 0 && startFountainMotorFlashing == 0)
                                        {
                                            startFountainMotor = 0;
                                            var fount = _mapping.Find(x => x.Name.ToLower() == "Pump".ToLower());
                                            if (fount != null)
                                            {
                                                if (fount.BitNumbers.Count > 0)
                                                {
                                                    //turn the motor off and make the button stable
                                                    foreach (var bit in fount.BitNumbers)
                                                    {
                                                        holdingRegister.motor &= (ushort)~(1 << bit);
                                                    }
                                                    isWriting = true;
                                                    //waitting for 10 sec before pause
                                                    if (fountainPauseTimer==null && startRecipe==1 && (Heating == 1 ||heatingTimer!=null || cooling == 1||coolingTimer!=null || pouring == 1||pouringTimer!=null
                                                        )) 
                                                    {
                                                        fountainPauseSeconds = 10;
                                                        fountainPauseTimer = new Timer(FountainPauseTimer, null, 0, 1000);
                                                    }
                                                    Dispatcher.UIThread.Post(() =>
                                                    {
                                                        if (ContentArea.Content is Settings result)
                                                        {
                                                            var fountainLable = result.FountainSP.Children[1] as Avalonia.Controls.Label;
                                                            var fontainRectangel = result.FountainSP.Children[2] as
                                                            Avalonia.Controls.Shapes.Rectangle;
                                                            fountainLable.Content = "OFF";
                                                            fountainLable.Foreground = Brush.Parse("#ff231f20");
                                                            fontainRectangel.Fill = Brush.Parse(PassiveColor);
                                                            if (startRecipe!=1 &&!stopRecipeFlag)
                                                            {
                                                                footerMsg.Text = "Fountain is OFF";
                                                            }
                                                            stopRecipeFlag = false;
                                                        }
                                                    });


                                                    sendComFountainMotor = -1;
                                                    startFountainMotorFlashing = -1;
                                                }
                                            }

                                        }
                                    }
                                    if (startFountainMotorFlashing == 1)
                                    {
                                        if (sendComFountainMotor == 0)
                                        {
                                            startFountainMotor = 0;

                                            //turn the motor off 
                                            var fount = _mapping.Find(x => x.Name.ToLower() == "Pump".ToLower());
                                            if (fount != null)
                                            {
                                                if (fount.BitNumbers.Count > 0)
                                                {
                                                    foreach (var bit in fount.BitNumbers)
                                                    {

                                                        holdingRegister.motor &= (ushort)~(1 << bit);
                                                    }

                                                    //pause the recipe if it started
                                                    //waitting for 10 sec before pause
                                                    if (fountainPauseTimer == null && startRecipe == 1 && (Heating == 1 || heatingTimer != null || cooling == 1 || coolingTimer != null || pouring == 1 || pouringTimer != null
                                                        ))
                                                    {
                                                        fountainPauseSeconds = 10;
                                                        fountainPauseTimer = new Timer(FountainPauseTimer, null, 0, 1000);
                                                    }

                                                    Dispatcher.UIThread.Post(() =>
                                                    {
                                                        if (startRecipe==1 && (Heating == 1 || cooling == 1 || pouring == 1))
                                                        {
                                                            footerMsg.Text = "Recipe Paused... waiting for target temperature";
                                                        }
                                                        else if(startRecipe!=1)
                                                        {
                                                            footerMsg.Text = "waiting for pump target temperature";

                                                        }
                                                    });
                                                    //checkTMT_PMT = true;
                                                    sendComFountainMotor = -1;
                                                }
                                            }

                                        }
                                    }
                                    if (startFountainMotorFlashing == 0 && sendComFountainMotor == 1)
                                    {
                                        startFountainMotor = 1;
                                        //turn the motor on and make the button stable
                                        var fount = _mapping.Find(x => x.Name.ToLower() == "Pump".ToLower());
                                        if (fount != null)
                                        {
                                            if (fount.BitNumbers.Count > 0)
                                            {
                                                foreach (var bit in fount.BitNumbers)
                                                {
                                                    holdingRegister.motor |= (ushort)(1 << bit);
                                                }
                                                isWriting = true;
                                                if (startRecipe == 1&&(Heating==10||cooling==10||pouring==10))
                                                {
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
                                                }
                                                if (fountainPauseTimer != null)
                                                {
                                                    fountainPauseTimer = null;
                                                    fountainPauseSeconds = 10;
                                                }
                                                Dispatcher.UIThread.Post(() =>
                                                {
                                                    if (ContentArea.Content is Settings result)
                                                    {
                                                        var fountainLable = result.FountainSP.Children[1] as Avalonia.Controls.Label;
                                                        var fountainRectangel = result.FountainSP.Children[2] as
                                                        Avalonia.Controls.Shapes.Rectangle;
                                                        fountainLable.Content = "ON";
                                                        fountainLable.Foreground = Brush.Parse("#ff231f20");
                                                        fountainRectangel.Fill = Brush.Parse(ActiveColor);
                                                        if (startRecipe==1 && (Heating == 1 || cooling == 1 || pouring == 1))
                                                        {
                                                            footerMsg.Text = "Temperature is OK,Fountain is on,Recipe Continued";

                                                        }
                                                        else if(startRecipe!=1)
                                                        {
                                                            footerMsg.Text = "Temperature is OK,Fountain is on";
                                                        }
                                                        //if (comTankTemp < result._recipeTable.PouringGoal ||
                                                        //        comFountainTemp < result._recipeTable.PouringGoal)
                                                        //{
                                                        //    fountainSeconds = 1;
                                                        //    setFountainTimerOnce = true;
                                                        //}
                                                        //else
                                                        //{
                                                        //    setFountainTimerOnce = true;
                                                        //}
                                                    }
                                                });

                                                startFountainMotorFlashing = -1;
                                                sendComFountainMotor = -1;
                                            }
                                        }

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
                                                isWriting = true;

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
                                                isWriting = true;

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
                                                isWriting = true;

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
                                                isWriting = true;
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
                                                isWriting = true;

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
                                                isWriting = true;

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

                                    if (PumbOn == 1)
                                    {
                                        Dispatcher.UIThread.Post(() => 
                                        {
                                            recipeStartBtn.IsEnabled = true;

                                        });
                                        if (pedalMotor == 0) // Manual Pedal
                                        {
                                            var pedal = _mapping.Find(x => x.Name.ToLower() == "pedal");
                                            if (pedal != null)
                                            {
                                                // READING THE INPUT REGISTER

                                                ushort registerValue = (ushort)inputValues[1];
                                                if (allBitsOn != pedal.BitNumbers.All(bit => (registerValue & (1 << bit)) != 0))
                                                {
                                                    allBitsOn = pedal.BitNumbers.All(bit => (registerValue & (1 << bit)) != 0);
                                                    pedalStateChanged = 1;
                                                }
                                                else
                                                {
                                                    pedalStateChanged = 0;
                                                }


                                                if (!allBitsOn)
                                                {
                                                    pedalState = 1;// All bits ON
                                                }
                                                else
                                                {
                                                    pedalState = 0; // At least one bit is OFF
                                                }

                                                // READING THE motor REGISTER
                                                var fount = _mapping.Find(x => x.Name.ToLower() == "Pump".ToLower());
                                                if (fount != null)
                                                {
                                                    if (fount.BitNumbers.Count > 0)
                                                    {


                                                        if (pedalState == 1) // If all monitored bits are ON
                                                        {
                                                            Dispatcher.UIThread.Post(() => 
                                                            {
                                                                if (ContentArea.Content is Settings result)
                                                                {
                                                                    result.pedalUnderLine.Fill = Brush.Parse(result.PassiveColor);
                                                                }
                                                            });
                                                            foreach (var bit in fount.BitNumbers)
                                                            {
                                                                holdingRegister.motor |= (ushort)(1 << bit);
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
                                                            foreach (var bit in fount.BitNumbers)
                                                            {

                                                                holdingRegister.motor &= (ushort)~(1 << bit);
                                                            }

                                                        }
                                                        isWriting = true;

                                                        if (pedalStateChanged == 1)
                                                        {
                                                            // WRITE UPDATED VALUE TO HVO REGISTER
                                                            //isWriting = true;
                                                        }

                                                    }

                                                }

                                            }
                                        }

                                        else if (pedalMotor == 1) // auto Pedal
                                        {


                                            if (pedalState == 0) // on
                                            {
                                                var fount = _mapping.Find(x => x.Name.ToLower() == "Pump".ToLower());
                                                if (fount != null)
                                                {
                                                    if (fount.BitNumbers.Count > 0)
                                                    {
                                                        foreach (var bit in fount.BitNumbers)
                                                        {
                                                            holdingRegister.motor |= (ushort)(1 << bit);
                                                        }
                                                        isWriting = true;
                                                    }

                                                }

                                            }
                                            else if (pedalState == 1) // off
                                            {
                                                var fount = _mapping.Find(x => x.Name.ToLower() == "Pump".ToLower());

                                                if (fount != null)
                                                {
                                                    if (fount.BitNumbers.Count > 0)
                                                    {


                                                        foreach (var bit in fount.BitNumbers)
                                                        {
                                                            holdingRegister.motor &= (ushort)~(1 << bit);
                                                        }
                                                        isWriting = true;
                                                    }
                                                }

                                            }

                                            pedalState = -1;
                                            if (setPedalTimerOnce == 1)
                                            {
                                                pedalOffTimer = new Timer(PedalOffTimer, null, 0, 1000);
                                                setPedalTimerOnce = -1;
                                            }
                                            else if (setPedalTimerOnce == 0)
                                            {
                                                pedalOnTimer = new Timer(PedalOnTimer, null, 0, 1000);
                                                setPedalTimerOnce = -1;
                                            }
                                        }

                                    }

                                    //Start Recipe
                                    if (startRecipe == 1)
                                    {
                                        var tankBtm = _mapping.Find(x => x.Name.ToLower() == "Tank Bottom Temp".ToLower());
                                         tankWall = _mapping.Find(x => x.Name.ToLower() == "Tank Wall Temp".ToLower());
                                        var pumb = _mapping.Find(x => x.Name.ToLower() == "Pump Temp".ToLower());
                                        var fount = _mapping.Find(x => x.Name.ToLower() == "Fountain Temp".ToLower());
                                        var fountainMotor = _mapping.Find(x => x.Name.ToLower() == "Pump".ToLower());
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
                                                    if ((comFountainTemp * 10 >= (recipeHeatingGoal * 10))&&(cooling!=1&&pouring!=1))
                                                    {
                                                        if (heatingTimer==null)
                                                        {
                                                            heatingTimer = new Timer(HeatingTimer, null, 0, 1000);
                                                            heatingSeconds = _machine.HeatingDelay;
                                                        }
                                                    }
                                                    else if (Heating!=1&&cooling!=1&&pouring!=1&&PumbOn!=1)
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
                                                //         fount = _mapping.Find(x => x.Name.ToLower() == "Pump".ToLower());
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
                                                    holdingRegister.setTemp1 = -10000;
                                                    holdingRegister.setTemp2 = -10000;
                                                    holdingRegister.setTemp3 = -10000;
                                                    holdingRegister.setTemp4 = -10000;
                                                 
                                                    isWriting = true;
                                                    if (heatingTimer != null)
                                                    {
                                                        heatingTimer.Change(Timeout.Infinite, Timeout.Infinite);
                                                        heatingSeconds = _machine.HeatingDelay;
                                                        heatingTimer = null;
                                                    }
                                                    if (coolingTimer != null)
                                                    {
                                                        coolingTimer.Change(Timeout.Infinite, Timeout.Infinite);
                                                        coolingSeconds = _machine.CoolingDelay;
                                                        coolingTimer = null;

                                                    }
                                                    if (pouringTimer != null)
                                                    {
                                                        pouringTimer.Change(Timeout.Infinite, Timeout.Infinite);
                                                        pouringSeconds = _machine.PouringDelay;
                                                        pouringTimer = null;

                                                    }
                                                    if (pedalOffTimer != null)
                                                    {
                                                        pedalOffTimer.Change(Timeout.Infinite, Timeout.Infinite);
                                                        pedalOffSeconds = 0;
                                                    }
                                                    if (pedalOnTimer != null)
                                                    {
                                                        pedalOnTimer.Change(Timeout.Infinite, Timeout.Infinite);
                                                        pedalOnSeconds = 0;
                                                    }
                                                    if (fountainPauseTimer != null)
                                                    {
                                                        fountainPauseTimer.Change(Timeout.Infinite, Timeout.Infinite);
                                                        fountainPauseSeconds = 10;
                                                        fountainPauseTimer = null;
                                                    }
                                                    if (fountainTimer != null)
                                                    {
                                                        fountainTimer.Change(Timeout.Infinite, Timeout.Infinite);
                                                        fountainTimer = null;
                                                    }
                                                    if (mixerTimer != null)
                                                    {
                                                        mixerTimer.Change(Timeout.Infinite, Timeout.Infinite);
                                                        mixerTimer = null;
                                                    }
                                                    Dispatcher.UIThread.Post(async () =>
                                                    {
                                                        footerMsg.Text = "Recipe Paused";
                                                    });
                                                    pause = false;
                                                }
                                               else if (unPause)
                                                {
                                                    if (Heating == 10)
                                                    {
                                                        Heating = 1;
                                                    }
                                                    else if (cooling == 10)
                                                    {
                                                        cooling = 1;
                                                    }
                                                    else if (pouring == 10)
                                                    {
                                                        pouring = 1;
                                                    }
                                                    Dispatcher.UIThread.Post(async () =>
                                                    {
                                                        footerMsg.Text = "Recipe Continued";
                                                    });
                                                    unPause = false;
                                                }
                                                else if (Heating == 1)
                                                {
                                                    Dispatcher.UIThread.Post(async () =>
                                                    {
                                                        if (ContentArea.Content is Settings result)
                                                        {
                                                            if (comFountainTemp * 10 <= (result._recipeTable?.HeatingGoal*10) + 5 &&
                                                            comFountainTemp * 10 >= (result._recipeTable?.HeatingGoal*10) - 5)
                                                            {
                                                                if (setHeatingTimerOnce == 1)
                                                                {
                                                                    heatingTimer = new Timer(HeatingTimer, null, 0, 1000);
                                                                    heatingSeconds = _machine.HeatingDelay;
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
                                                                        isFountainMotorOn = true;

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
                                                                isWriting = true;
                                                                Dispatcher.UIThread.Post(async () =>
                                                                {
                                                                    footerMsg.Text = "Heating phase";

                                                                });

                                                                sendComHeating = -1;

                                                            }
                                                        }
                                                    });

                                                }
                                                else if (cooling == 1)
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
                                                                isFountainMotorOn = true;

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
                                                        isWriting = true;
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
                                                            if (comFountainTemp*10 <= (result._recipeTable?.CoolingGoal*10) + 5 &&
                                                            comFountainTemp * 10 > (result._recipeTable?.CoolingGoal*10) - 5)
                                                            {
                                                                if (setCoolingTimerOnce == 1)
                                                                {
                                                                    coolingTimer = new Timer(CoolingTimer, null, 0, 1000);
                                                                    coolingSeconds = _machine.CoolingDelay;
                                                                    setCoolingTimerOnce = -1;
                                                                }
                                                            }
                                                        }
                                                    });

                                                }
                                                else if (pouring == 1)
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
                                                                isFountainMotorOn = true;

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
                                                        isWriting = true;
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
                                                            if (comFountainTemp * 10 < (result._recipeTable?.PouringGoal*10) + 5 &&
                                                            comFountainTemp * 10 > (result._recipeTable?.PouringGoal*10) - 5)
                                                            {
                                                                if (setPouringTimerOnce == 1)
                                                                {

                                                                    pouringTimer = new Timer(PouringTimer, null, 0, 1000);
                                                                    pouringSeconds = _machine.PouringDelay;
                                                                    setPouringTimerOnce = -1;
                                                                }
                                                            }
                                                        }
                                                    });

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
                                                    border.Background = Brush.Parse(diagnostics.PinkColor);
                                                    diagnostics.MotoreState.OfType<Ellipse>().ToList().Find(x => x.Tag.ToString() == item.Tag.ToString()).Fill = Brush.Parse(diagnostics.OrangeColor);

                                                }
                                                else
                                                {
                                                    text.Text = "OFF";
                                                    border.Background = Brush.Parse(diagnostics.GrayColor);
                                                    diagnostics.MotoreState.OfType<Ellipse>().ToList().Find(x => x.Tag.ToString() == item.Tag.ToString()).Fill = Brush.Parse(diagnostics.GrayColor);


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
                                                    border.Background = Brush.Parse(diagnostics.PinkColor);
                                                    diagnostics.hvoOutPuts.OfType<Ellipse>().ToList().Find(x => x.Tag.ToString() == item.Tag.ToString()).Fill = Brush.Parse(diagnostics.OrangeColor);

                                                }
                                                else
                                                {
                                                    text.Text = "OFF";
                                                    border.Background = Brush.Parse(diagnostics.GrayColor);
                                                    diagnostics.hvoOutPuts.OfType<Ellipse>().ToList().Find(x => x.Tag.ToString() == item.Tag.ToString()).Fill = Brush.Parse(diagnostics.GrayColor);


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
                                                    border.Background = Brush.Parse(diagnostics.PinkColor);
                                                    diagnostics.lvoOutPuts.OfType<Ellipse>().ToList().Find(x => x.Tag.ToString() == item.Tag.ToString()).Fill = Brush.Parse(diagnostics.GreenColor);

                                                }
                                                else
                                                {
                                                    text.Text = "OFF";
                                                    border.Background = Brush.Parse(diagnostics.GrayColor);
                                                    diagnostics.lvoOutPuts.OfType<Ellipse>().ToList().Find(x => x.Tag.ToString() == item.Tag.ToString()).Fill = Brush.Parse(diagnostics.GrayColor);


                                                }
                                            }
                                            foreach (var item in diagnostics.lvoOutPuts.OfType<StackPanel>().ToList())
                                            {
                                                var text = item.Children[1] as TextBlock;
                                                var border = item.Children[2] as Border;
                                                if (lvo[int.Parse(item.Tag.ToString())])
                                                {

                                                    text.Text = "ON";
                                                    border.Background = Brush.Parse(diagnostics.PinkColor);
                                                    diagnostics.lvoOutPuts.OfType<Ellipse>().ToList().Find(x => x.Tag.ToString() == item.Tag.ToString()).Fill = Brush.Parse(diagnostics.GreenColor);

                                                }
                                                else
                                                {
                                                    text.Text = "OFF";
                                                    border.Background = Brush.Parse(diagnostics.GrayColor);
                                                    diagnostics.lvoOutPuts.OfType<Ellipse>().ToList().Find(x => x.Tag.ToString() == item.Tag.ToString()).Fill = Brush.Parse(diagnostics.GrayColor);


                                                }
                                            }
                                        }
                                    });
                                }
                                catch (Exception e)
                                {

                                }

                            }
                        }
                    }
                    finally
                    {

                    }

                }

                // Find the port name corresponding to this serial number

                Thread.Sleep(50); // Check every 1 seconds
            }
        }


        private async Task<byte[]> ReadResponseAsync(int expectedLength, int timeoutMs = 3000, CancellationToken? token = null)
        {
            var buffer = new List<byte>();
            var startTime = DateTime.UtcNow;

            while ((DateTime.UtcNow - startTime).TotalMilliseconds < timeoutMs)
            {
                if (token?.IsCancellationRequested ?? false)
                    return new byte[] { 0xFF }; // cancelled early

                if (_port != null && _port.IsOpen)
                {
                    int available = _port.BytesToRead;
                    if (available > 0)
                    {
                        byte[] temp = new byte[available];
                        _port.Read(temp, 0, available);
                        buffer.AddRange(temp);
                    }

                    if (buffer.Count >= expectedLength)
                    {
                        var response = buffer.ToArray();
                        if (IsValidCrc(response))
                        {
                            var error = errors.FirstOrDefault(x => x.Condition == Error.GridCondition.NoBoardCom);
                            if (error != null) error.isDeleted = true;
                            return response;
                        }
                        else
                        {
                            return new byte[] { 0xFF };
                        }
                    }

                    await Task.Delay(10, token ?? CancellationToken.None);
                }
            }

            if (errors.FirstOrDefault(x => x.Condition == Error.GridCondition.NoBoardCom) == null)
            {
                errors.Add(new Error
                {
                    errorDate = DateTime.Now,
                    Condition = Error.GridCondition.NoBoardCom
                });
            }

            return new byte[] { 0xFF };
        }

        private bool IsValidCrc(byte[] data)
        {
            if (data.Length < 3) return false;

            ushort calculated = ComputeCRC(data.AsSpan(0, data.Length - 2));
            ushort received = (ushort)(data[^2] | (data[^1] << 8));
            return calculated == received;
        }
        private ushort ComputeCRC(ReadOnlySpan<byte> data)
        {
            ushort crc = 0xFFFF;

            foreach (var b in data)
            {
                crc ^= b;
                for (int i = 0; i < 8; i++)
                {
                    if ((crc & 0x0001) != 0)
                    {
                        crc >>= 1;
                        crc ^= 0xA001;
                    }
                    else
                    {
                        crc >>= 1;
                    }
                }
            }

            return crc;
        }


      public  bool ConnectToSerialPort()
        {
             screenData = _screeen.ReadScreens()?[0];
            try
            {
                if (_port != null && _port.IsOpen)
                {
                    _port.Close();
                }
                _port = null;
                _port = new SerialPort(screenData.port, screenData.boundRate );
                switch (screenData.parity)
                {
                    case 0:
                        _port.Parity = Parity.None;
                        break;
                    case 1:
                        _port.Parity = Parity.Odd;
                        break;
                    case 2:
                        _port.Parity = Parity.Even;
                        break;
                    case 3:
                        _port.Parity = Parity.Mark;
                        break;
                    case 4:
                        _port.Parity = Parity.Space;
                        break;
                    default:
                        _port.Parity = Parity.None;
                        break;
                }
                switch (screenData.stopBits)
                {
                    case 2:
                        _port.StopBits = StopBits.Two;
                        break;
                    default:
                        _port.StopBits = StopBits.One;
                        break;
                }
                _port.DataBits = 8;
                _port.Handshake = Handshake.None;
                _port.DtrEnable = true;

                // Open the serial port

                _port.Open();
                return true;

            }
            catch (Exception ex)
            {

                Console.WriteLine($"Error connecting to port {screenData.port}: {ex.Message}");
                _port = null;
                return false;
            }
        }
        //windows
        public static string? FindPortBySerialNumber(string serialNumber)
        {
            using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity WHERE Name LIKE '%(COM%'");

            foreach (ManagementObject obj in searcher.Get())
            {
                var name = obj["Name"]?.ToString();
                var deviceId = obj["DeviceID"]?.ToString();

                if (name is null || deviceId is null)
                    continue;

                if (deviceId.Contains(serialNumber, StringComparison.OrdinalIgnoreCase))
                {
                    var start = name.LastIndexOf("(COM", StringComparison.OrdinalIgnoreCase);
                    var end = name.LastIndexOf(")", StringComparison.OrdinalIgnoreCase);
                    if (start >= 0 && end > start)
                    {
                        return name.Substring(start + 1, end - start - 1);
                    }
                }
            }

            return null;
        }
        //Linux

        //static string? FindPortBySerialNumber(string serialNumber)
        //{
        //    // Get all available serial ports
        //    string[] ports = SerialPort.GetPortNames();

        //    foreach (string port in ports)
        //    {
        //        try
        //        {
        //            // Run 'udevadm' to get details about the port
        //            string udevOutput = RunShellCommand($"udevadm info -q all -n {port}");

        //            // Check if the serial number matches
        //            if (udevOutput.Contains($"ID_SERIAL_SHORT={serialNumber}"))
        //            {
        //                // Match found, return the port name
        //                return port;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            _port = null;

        //            Console.WriteLine($"Error checking port {port}: {ex.Message}");
        //            return null;
        //        }
        //    }
        //    _port = null;

        //    return null;  // No match found
        //}

        static string RunShellCommand(string command)
        {
            var processStartInfo = new ProcessStartInfo
            {
                FileName = "bash",
                Arguments = $"-c \"{command}\"",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (var process = new Process { StartInfo = processStartInfo })
            {
                process.Start();
                string result = process.StandardOutput.ReadToEnd();
                process.WaitForExit();
                return result;
            }
        }


    
        public void closeConnection()
        {
            isRunning = false;
            monitorThread.Abort();
        }
        private async void OnClosing1(object? sender, CancelEventArgs e)
        {
            closeConnection();

        }  
        private void OnClosingWindow(object? sender, WindowClosingEventArgs e)
        {
            if (_port != null && _port.IsOpen)
            {
                _port.Close();
                //_port = null;
            }
            // Example: Cancel the close if needed
            // e.Cancel = true;
        }





        //Main Window Functions
        private void errorLogoClick(object? sender, RoutedEventArgs e)
        {
            errorPopupOverlay.IsVisible = true;
            //errorTitel.Text = errorLogo.Tag.ToString();
            errorMsg.Text= errorMsg.Text.Trim();
        } 
        private void warningLogoClick(object? sender, RoutedEventArgs e)
        {
            warningPopupOverlay.IsVisible = true;
            warningTitel.Text = warningLogo.Tag.ToString();
            warningMsg.Text= warningMsg.Text.Trim();
        }
        private void HomeTraclBtn(object? sender, RoutedEventArgs e)
        {
            if (ContentArea.Content is Settings result)
            {
                result.DeletePopupOverlay.IsVisible = true;
                result.DeletePopupOverlay.Tag = "home";

            }
            else if (ContentArea.Content is Diagnostics diagnostics)
            {
                restBoard = true;
                this.UserName.Content = "Select User";
                footerMsg.Text = "";
                ContentArea.Content = new Home(this);
            }
            else
            {
                //resetAll();
                this.UserName.Content = "Select User";
                footerMsg.Text = "";
                ContentArea.Content = new Home(this);
            }
        }
        private void DiagnosticsBtn(object? sender, RoutedEventArgs e)
        {
            //resetAll();
            footerMsg.Text = "";
            ContentArea.Content = new Diagnostics(this);
        }
        private void RecipeSelTrackBtn(object? sender, RoutedEventArgs e)
        {
            if (ContentArea.Content is Settings result)
            {
                result.DeletePopupOverlay.IsVisible = true;
                result.DeletePopupOverlay.Tag = "recipeSel";
            }
            else
            {
                //resetAll();
                footerMsg.Text = "";
                ContentArea.Content = new Recipe(this, Program.currentUser);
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
            //resetAll();
            footerMsg.Text = "";
            ContentArea.Content = new Software(this);

        }

        private async void PreHeatingClick(object? sender, RoutedEventArgs e)
        {
            if (ContentArea.Content is Settings result)
            {
                if (result.recipeSettings.IsEnabled)
                {
                    startPreHeating = 1;
                    writingMaxTemp = 1;
                }
                else
                {
                    startPreHeating = 0;
                    writingMaxTemp = 0;
                    isFlashPreHeating = false;
                }
            }

        }
        //Mixer
        public async void MotorClick(object? sender, RoutedEventArgs e)
        {
            if (!isMixerMotorOn)
            {
                isMixerMotorOn = true;
                checkMixerTMT_PMT = true;
                setMixerTimerOnce = true;
            }
            else
            {
                isMixerMotorOn = false;
                checkMixerTMT_PMT = false;
                startMixerMotorFlashing = 0;
                sendComMixerMotor = 0;
                Dispatcher.UIThread.Post(() =>
                {
                    if (ContentArea.Content is Settings settings)
                    {
                        settings.mixerDelayTxt.IsVisible = false;
                        settings.mixerDelayCounter.IsVisible = false;
                    }
                });
                if (mixerTimer!=null)
                {
                    mixerTimer.Change(Timeout.Infinite, Timeout.Infinite);
                    mixerTimer = null;
                }

            }
        }
        private  void MixerTimer(object state)
        {
            Dispatcher.UIThread.Post(() => 
            {
                if (ContentArea.Content is Settings settings)
                {
                    if (comTankTemp >= recipeCoolingGoal - 3)
                    {
                        mixerSeconds--;
                    }
                    else
                    {
                        //mixerTimer.Change(Timeout.Infinite, Timeout.Infinite);
                    }

                    if (mixerSeconds <= 0)
                    {
                        // Stop the timer after 15 seconds
                        settings.mixerDelayTxt.IsVisible = false;
                        settings.mixerDelayCounter.IsVisible = false;

                        mixerTimer.Change(Timeout.Infinite, Timeout.Infinite);
                        startMixerMotorFlashing = 0;
                        sendComMixerMotor = 1;
                        mixerTimer = null;
                        return;
                    }
                    if (mixerSeconds <= _machine.MixerDelay)
                    {
                        settings.mixerDelayTxt.IsVisible = true;
                        settings.mixerDelayCounter.Text =mixerSeconds.ToString();
                        settings.mixerDelayCounter.IsVisible = true;

                    }
                }
   
            });
          


        }
        //Fountain
        public async void FountainClick(object? sender, RoutedEventArgs e)
        {
            if (!isFountainMotorOn)
            {   
                isFountainMotorOn = true;
                checkFountainTMT_PMT = true;
                setFountainTimerOnce = true;
            }
            else
            {
                isFountainMotorOn = false;

                checkFountainTMT_PMT = false;
                startFountainMotorFlashing = 0;
                sendComFountainMotor = 0;
                Dispatcher.UIThread.Post(() => 
                {
                    if (ContentArea.Content is Settings settings) 
                    {
                        settings.fountainDelayTxt.IsVisible = false;
                        settings.fountainDelayCounter.IsVisible = false;
                    }
                });
                if (fountainTimer!=null)
                {
                    fountainTimer.Change(Timeout.Infinite, Timeout.Infinite);
                    fountainTimer = null;

                }

            }
        }
        private void FountainTimer(object state)
        {
            Dispatcher.UIThread.Post(() => 
            {
                if (ContentArea.Content is Settings settings)
                {
                    if (comPumpTemp>=recipeCoolingGoal -3)
                    {
                        fountainSeconds--;
                    }
                    else
                    {
                        //fountainTimer.Change(Timeout.Infinite, Timeout.Infinite);
                    }
                    if (fountainSeconds <= 0)
                    {
                        // Stop the timer after 15 seconds
                        settings.fountainDelayTxt.IsVisible = false;
                        settings.fountainDelayCounter.IsVisible = false;

                        fountainTimer.Change(Timeout.Infinite, Timeout.Infinite);
                        startFountainMotorFlashing = 0;
                        sendComFountainMotor = 1;
                        fountainTimer = null;
                        return;
                    }
                    if (fountainSeconds <= _machine.PumbDelay)
                    {
                        settings.fountainDelayTxt.IsVisible = true;
                        settings.fountainDelayCounter.Text = fountainSeconds.ToString();
                        settings.fountainDelayCounter.IsVisible = true;

                    }
                }
     
            

            });


        }
        private void FountainPauseTimer(object state)
        {
            Dispatcher.UIThread.Post(() =>
            {
                var fount = _mapping.Find(x => x.Name.ToLower() == "Pump".ToLower());

                if (allBitsOn != fount.BitNumbers.All(bit => (holdingRegister.motor & (1 << bit)) != 0))
                {
                    allBitsOn = fount.BitNumbers.All(bit => (holdingRegister.motor & (1 << bit)) != 0);
                }
                if (fountainPauseSeconds == 0)
                {
                    pause = true;
                    if (fountainPauseTimer!=null)
                    {
                        fountainPauseTimer.Change(Timeout.Infinite, Timeout.Infinite);
                        fountainPauseTimer = null;
                    }
                  
                    return;
                }
                if (!allBitsOn)
                {
                    //motor is off
                    //increase the counter
                    fountainPauseSeconds--;
                    footerMsg.Text ="Fountain is off recipe will pause after: "+ fountainPauseSeconds.ToString();
                }
                else
                {
                    //motor is on
                    //cancel the timer
                    if (fountainPauseTimer != null)
                    {
                        fountainPauseTimer.Change(Timeout.Infinite, Timeout.Infinite);
                        fountainPauseTimer = null;
                    }
                }
                
                //if the counter greater than 10 then pause the recipe
            });


        }
        private void NoChoiceChoosenTimer(object state)
        {
            Dispatcher.UIThread.Post(() =>
            {
                //increase the coiunter 
                if (ContentArea.Content is Settings settings)
                {
                    if (settings.tempErrorPopupOverlay.IsVisible)
                    {
                        noChoiceChoosenSeconds++;
                        //footerMsg.Text = "sec" + noChoiceChoosenSeconds.ToString();
                    }
                    else
                    {
                        //stop the timer
                        if (noChoiceChoosenTimer!=null)
                        {
                            noChoiceChoosenTimer.Change(Timeout.Infinite, Timeout.Infinite);
                            noChoiceChoosenTimer = null;
                        }
                    }
                    if (noChoiceChoosenSeconds>=180 )//change to 3 min
                    {
                        //if it reach the 3 min then stop the recipe
                        startRecipe = 0;
                        Heating = 0;
                        cooling = 0;
                        pouring = 0;
                        PumbOn = -1;
                        pedalMotor = -1;
                        if (heatingTimer != null)
                        {
                            heatingTimer.Change(Timeout.Infinite, Timeout.Infinite);
                            heatingSeconds = _machine.HeatingDelay;
                            heatingTimer = null;
                        }
                        if (coolingTimer != null)
                        {
                            coolingTimer.Change(Timeout.Infinite, Timeout.Infinite);
                            coolingSeconds = _machine.CoolingDelay;
                            coolingTimer = null;

                        }
                        if (pouringTimer != null)
                        {
                            pouringTimer.Change(Timeout.Infinite, Timeout.Infinite);
                            pouringSeconds = _machine.PouringDelay;
                            pouringTimer = null;

                        }
                        if (pedalOffTimer != null)
                        {
                            pedalOffTimer.Change(Timeout.Infinite, Timeout.Infinite);
                            pedalOffSeconds = 0;
                        }
                        if (pedalOnTimer != null)
                        {
                            pedalOnTimer.Change(Timeout.Infinite, Timeout.Infinite);
                            pedalOnSeconds = 0;
                        }
                        if (fountainPauseTimer != null)
                        {
                            fountainPauseTimer.Change(Timeout.Infinite, Timeout.Infinite);
                            fountainPauseSeconds = 10;
                            fountainPauseTimer = null;
                        }
                        if (fountainTimer != null)
                        {
                            fountainTimer.Change(Timeout.Infinite, Timeout.Infinite);
                            fountainTimer = null;
                        }
                        if (mixerTimer != null)
                        {
                            mixerTimer.Change(Timeout.Infinite, Timeout.Infinite);
                            mixerTimer = null;
                        }
                        var fount = _mapping.Find(x => x.Name.ToLower() == "Pump".ToLower());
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
                        startPreHeating = 0;
                        writingMaxTemp = 0;
                        isFlashPreHeating = false;
                        //holdingRegister.setTemp1 = -10000;
                        //holdingRegister.setTemp2 = -10000;
                        //holdingRegister.setTemp3 = -10000;
                        //holdingRegister.setTemp4 = -10000;
                        //isWriting = true;
                        settings.tempErrorPopupOverlay.IsVisible = false;
                        Dispatcher.UIThread.Post(() =>
                        {
                            recipeStartBtn.Foreground = Avalonia.Media.Brushes.White;
                            recipeStartBtn.Background = Brush.Parse("#008000");
                            footerMsg.Text = "waitting for too long... Recipe Stoped";
                            recipeStartBtn.Content = "START RECIPE";
                            PreHeatingBtn.IsEnabled = true;
                            recipeStartBtn.IsEnabled = true;
                        });
                       

                    }
                }
                

            });


        }
        private void HeatingTimer(object state)
        {
            Dispatcher.UIThread.Post(()=>
            {
                if (ContentArea.Content is Settings settings)
                {
                    if (fountainPauseTimer==null)
                    {
                        if ((comFountainTemp * 10 <= (recipeHeatingGoal * 10) - (screenData.errorLimit * 10) || comFountainTemp * 10 >= (recipeHeatingGoal * 10) + (screenData.errorLimit * 10)) && !pauseTempTracking)
                        {
                            // show error window 
                            if (noChoiceChoosenTimer == null)
                            {
                                noChoiceChoosenSeconds = 0;
                                noChoiceChoosenTimer = new Timer(NoChoiceChoosenTimer, null, 0, 1000);
                            }
                            settings.tempErrorPopupOverlay.IsVisible = true;
                        }
                        else if (!pauseTimer)
                        {
                            // emty error and warning temp is fine
                            //warningMessage = "";
                            //continue counting
                            heatingSeconds--;

                        }
                        //warning

                        if (comFountainTemp * 10 <= (recipeHeatingGoal * 10) - (screenData.warningLimit * 10) || comFountainTemp * 10 >= (recipeHeatingGoal * 10) + (screenData.warningLimit * 10))
                        {
                            // show waring and delet error if located
                            if (warningMessage != "Can Not Locate Temperature Correctly")
                            {
                                warningMessage = "Can Not Locate Temperature Correctly";
                            }
                        }
                        else
                        {
                            warningMessage = "";
                        }


                        if (heatingSeconds <= 0)
                        {
                            // Stop the timer after 15 seconds
                            warningMessage = "";
                            heatingTimer.Change(Timeout.Infinite, Timeout.Infinite);
                            pauseTimer = false;
                            pauseTempTracking = false;
                            startRecipe = 1;
                            Heating = -1;
                            cooling = 1;
                            sendComCooling = 1;
                            setCoolingTimerOnce = 1;
                            heatingTimer = null;
                        }
                        if (heatingSeconds <= _machine.HeatingDelay && !pauseTimer)
                        {
                            footerMsg.Text = "Heating delay: " + heatingSeconds.ToString();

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
                    if (fountainPauseTimer == null) 
                    {
                        if ((comFountainTemp * 10 <= (recipeCoolingGoal * 10) - (screenData.errorLimit * 10) || comFountainTemp * 10 >= (recipeCoolingGoal * 10) + (screenData.errorLimit * 10)) && !pauseTempTracking)
                        {
                            // show error window 
                            if (noChoiceChoosenTimer == null)
                            {
                                noChoiceChoosenSeconds = 0;
                                noChoiceChoosenTimer = new Timer(NoChoiceChoosenTimer, null, 0, 1000);
                            }
                            settings.tempErrorPopupOverlay.IsVisible = true;
                        }
                        else if (!pauseTimer)
                        {
                            // emty error and warning temp is fine
                            //warningMessage = "";
                            //continue counting
                            coolingSeconds--;
                        }
                        //warning
                        if (comFountainTemp * 10 <= (recipeCoolingGoal * 10) - (screenData.warningLimit * 10) || comFountainTemp * 10 >= (recipeCoolingGoal * 10) + (screenData.warningLimit * 10))
                        {
                            // show waring and delet error if located
                            if (warningMessage != "Can Not Locate Temperature Correctly")
                            {
                                warningMessage = "Can Not Locate Temperature Correctly";
                            }
                        }
                        else
                        {
                            warningMessage = "";
                        }
                        if (coolingSeconds <= 0)
                        {
                            // Stop the timer after 15 seconds
                            warningMessage = "";
                            coolingTimer.Change(Timeout.Infinite, Timeout.Infinite);
                            pauseTimer = false;
                            pauseTempTracking = false;
                            pouring = 1;
                            sendComPouring = 1;
                            setPouringTimerOnce = 1;
                            cooling = -1;
                            coolingTimer = null;
                        }
                        if (coolingSeconds <= _machine.CoolingDelay && !pauseTimer)
                        {
                            footerMsg.Text = "Cooling delay: " + coolingSeconds.ToString();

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
                        if (fountainPauseTimer == null)
                        {
                            if ((comFountainTemp * 10 <= (recipePouringGoal * 10) - (screenData.errorLimit * 10) || comFountainTemp * 10 >= (recipePouringGoal * 10) + (screenData.errorLimit * 10)) && !pauseTempTracking)
                            {
                                // show error window 
                                if (noChoiceChoosenTimer == null)
                                {
                                    noChoiceChoosenSeconds = 0;
                                    noChoiceChoosenTimer = new Timer(NoChoiceChoosenTimer, null, 0, 1000);
                                }
                                settings.tempErrorPopupOverlay.IsVisible = true;
                            }
                            else if (!pauseTimer)
                            {
                                // emty error and warning temp is fine
                                //warningMessage = "";
                                //continue counting
                                pouringSeconds--;
                            }
                            //warning
                            if (comFountainTemp * 10 <= (recipePouringGoal * 10) - (screenData.warningLimit * 10) || comFountainTemp * 10 >= (recipePouringGoal * 10) + (screenData.warningLimit * 10))
                            {
                                // show waring and delet error if located
                                if (warningMessage != "Can Not Locate Temperature Correctly")
                                {
                                    warningMessage = "Can Not Locate Temperature Correctly";
                                }
                            }
                            else
                            {
                                warningMessage = "";
                            }
                            if (pouringSeconds <= 0)
                            {
                                // Stop the timer after 15 seconds
                                pouringTimer.Change(Timeout.Infinite, Timeout.Infinite);
                                pauseTimer = false;
                                pauseTempTracking = false;
                                pouring = -1;
                                PumbOn = 1;
                                Dispatcher.UIThread.Post(() =>
                                {
                                    if (ContentArea.Content is Settings result)
                                    {
                                        if (result._recipeTable.Pedal.Value)
                                        {
                                            pedalMotor = 0;
                                        }
                                        else
                                        {
                                            pedalMotor = 1;
                                            pedalState = 0;
                                            setPedalTimerOnce = 1;
                                        }
                                        footerMsg.Text = "Ready for pouring";
                                    }

                                });
                                pouringTimer = null;

                            }
                            if (pouringSeconds <= _machine.PouringDelay && !pauseTimer)
                            {
                                footerMsg.Text = "Pouring delay: " + pouringSeconds.ToString();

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
              
                // Stop the timer after 15 seconds
                if (ContentArea.Content is Settings result)
                {
                    pedalOffSeconds++;

                    if (pedalOffSeconds <= result._recipeTable.PedalOffTime)
                    {
                        footerMsg.Text = "pedal on:"+pedalOffSeconds.ToString();

                    }
                    if (pedalOffSeconds >= result._recipeTable.PedalOffTime)
                    {
                        pedalOffSeconds = 0;
                        PumbOn = 1;
                        pedalMotor = 1;
                        pedalState = 1;
                        setPedalTimerOnce = 0;
                        pedalOffTimer.Change(Timeout.Infinite, Timeout.Infinite);


                    }
                }
            });
           



        }
        private void PedalOnTimer(object state)
        {
            Dispatcher.UIThread.Invoke(() => {
                if (ContentArea.Content is Settings result)
                {
                    pedalOnSeconds++;

                    if (pedalOnSeconds<= result._recipeTable.PedalOnTime)
                    {
                        footerMsg.Text ="pedal off:"+ pedalOnSeconds.ToString();

                    }
                    if (pedalOnSeconds >= result._recipeTable.PedalOnTime)
                    {
                        pedalOnSeconds = 0;
                        PumbOn = 1;
                        pedalMotor = 1;
                        pedalState = 0;
                        setPedalTimerOnce = 1;
                        pedalOnTimer.Change(Timeout.Infinite, Timeout.Infinite);

                    }
                }
               

            });



        }
        //Recipe Start
        public async void RecipeStartBtn(object? sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                if (startRecipe == 0)
                {
                    startRecipe = 1;
                    stopRecipeFlag = false;

                    if (ContentArea.Content is Settings result)
                    {
                        recipeHeatingGoal = result._recipeTable.HeatingGoal ;
                        recipeCoolingGoal = result._recipeTable.CoolingGoal ;
                        recipePouringGoal = result._recipeTable.PouringGoal ;
                        if (comPumpTemp * 10 < _machine.PumbMaxHeat * 10 || comTankTemp * 10 < _machine.TankMaxHeat * 10)
                        {
                            startPreHeating = 1;
                            writingMaxTemp = 1;
                            // Assuming you have a Button named myButton
                        }
                        if (!isMixerMotorOn)
                        {
                            result.mixerBtn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

                        }
                        if (!isFountainMotorOn)
                        {
                            result.fountainBtn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

                        }
                        Dispatcher.UIThread.Post(() =>
                        {
                            PreHeatingBtn.IsEnabled = false;
                            recipeStartBtn.IsEnabled = true;
                            button.Background= Avalonia.Media.Brushes.Red;
                            button.Content = "STOP RECIPE";
                        });
                    }
             
                   

                }
                else if (startRecipe == 1)
                {
                    startRecipe = 0;
                    stopRecipeFlag = true;
                    Heating = -1;
                    cooling = -1;
                    pouring = -1;
                    PumbOn = -1;
                    pedalMotor = -1;
                    if (heatingTimer != null)
                    {
                        heatingTimer.Change(Timeout.Infinite, Timeout.Infinite);
                        heatingSeconds = _machine.HeatingDelay;
                        heatingTimer = null;
                    }
                    if (coolingTimer != null)
                    {
                        coolingTimer.Change(Timeout.Infinite, Timeout.Infinite);
                        coolingSeconds = _machine.CoolingDelay;
                        coolingTimer = null;

                    }
                    if (pouringTimer != null)
                    {
                        pouringTimer.Change(Timeout.Infinite, Timeout.Infinite);
                        pouringSeconds = _machine.PouringDelay;
                        pouringTimer = null;

                    }
                    if (pedalOffTimer != null)
                    {
                        pedalOffTimer.Change(Timeout.Infinite, Timeout.Infinite);
                        pedalOffSeconds = 0;
                    }
                    if (pedalOnTimer != null)
                    {
                        pedalOnTimer.Change(Timeout.Infinite, Timeout.Infinite);
                        pedalOnSeconds = 0;
                    }
                    if (fountainPauseTimer != null)
                    {
                        fountainPauseTimer.Change(Timeout.Infinite, Timeout.Infinite);
                        fountainPauseSeconds = 10;
                        fountainPauseTimer = null;
                    }
                    if (fountainTimer != null)
                    {
                        fountainTimer.Change(Timeout.Infinite, Timeout.Infinite);
                        fountainTimer = null;
                    }
                    if (mixerTimer != null)
                    {
                        mixerTimer.Change(Timeout.Infinite, Timeout.Infinite);
                        mixerTimer = null;
                    }
                    if (ContentArea.Content is Settings settings)
                    {
                        if (isMixerMotorOn )
                        {
                            settings.mixerBtn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        }
                        if (isFountainMotorOn )
                        {
                            settings.fountainBtn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        }
                        settings.mixerDelayTxt.IsVisible = false;
                        settings.mixerDelayCounter.IsVisible = false;
                        settings.fountainDelayTxt.IsVisible = false;
                        settings.fountainDelayCounter.IsVisible = false;
                    }

                    //var fount = _mapping.Find(x => x.Name.ToLower() == "Pump".ToLower());
                    //if (fount != null)
                    //{
                    //    if (fount.BitNumbers.Count > 0)
                    //    {
                    //        foreach (var bit in fount.BitNumbers)
                    //        {

                    //            holdingRegister.motor &= (ushort)~(1 << bit);
                    //        }
                    //    }
                    //}
                    startPreHeating = 0;
                    writingMaxTemp = 0;
                    isFlashPreHeating = false;
                    holdingRegister.setTemp1 = -10000;
                    holdingRegister.setTemp2 = -10000;
                    holdingRegister.setTemp3 = -10000;
                    holdingRegister.setTemp4 = -10000;
                    isWriting = true;
                    footerMsg.Text = "Recipe Stoped";
                    button.Content = "START RECIPE";
                    PreHeatingBtn.IsEnabled = true;
                    recipeStartBtn.IsEnabled = true;
                    Dispatcher.UIThread.Post(() =>
                    {
                        recipeStartBtn.Foreground = Avalonia.Media.Brushes.White;
                        recipeStartBtn.Background = Brush.Parse("#008000");
                    });

                }
            }
        
         
        }
        public void resetAll() 
        {
            if (heatingTimer != null)
            {
                heatingTimer.Change(Timeout.Infinite, Timeout.Infinite);
                heatingSeconds = _machine.HeatingDelay;
                heatingTimer = null;
            }
            if (coolingTimer != null)
            {
                coolingTimer.Change(Timeout.Infinite, Timeout.Infinite);
                coolingSeconds = _machine.CoolingDelay;
                coolingTimer = null;

            }
            if (pouringTimer != null)
            {
                pouringTimer.Change(Timeout.Infinite, Timeout.Infinite);
                pouringSeconds = _machine.PouringDelay;
                pouringTimer = null;

            }
            if (pedalOffTimer != null)
            {
                pedalOffTimer.Change(Timeout.Infinite, Timeout.Infinite);
                pedalOffSeconds = 0;
            }
            if (pedalOnTimer != null)
            {
                pedalOnTimer.Change(Timeout.Infinite, Timeout.Infinite);
                pedalOnSeconds = 0;
            }
            if (fountainPauseTimer != null)
            {
                fountainPauseTimer.Change(Timeout.Infinite, Timeout.Infinite);
                fountainPauseSeconds = 10;
                fountainPauseTimer = null;
            }
            if (fountainTimer != null)
            {
                fountainTimer.Change(Timeout.Infinite, Timeout.Infinite);
                fountainTimer = null;
            }
            if (mixerTimer != null)
            {
                mixerTimer.Change(Timeout.Infinite, Timeout.Infinite);
                mixerTimer = null;
            }

            // rest the board
            restBoard = true;

            pedalState = -1;
            pedalStateChanged = -1;
            recipeHeatingGoal = 0;
            recipeCoolingGoal = 0;
            recipePouringGoal = 0;
            //pre Heating
            isFlashPreHeating = false;
            startPreHeating = -1;
            writingMaxTemp = -1;
            // mixer
            mixerSeconds = 1;
            setMixerTimerOnce = false;
            checkMixerTMT_PMT = false;
            isMixerMotorOn = false;
            startMixerMotor = -1;
            startMixerMotorFlashing = -1;
            sendComMixerMotor = -1;
            //Fountain Motor
            fountainSeconds = 1;
            setFountainTimerOnce = false;
            checkFountainTMT_PMT = false;
            isFountainMotorOn = false;
            startFountainMotor = -1;
            startFountainMotorFlashing = -1;
            sendComFountainMotor = -1;
            //MOLD HEATER(off:0,on:1) , VIBRATION(off:0,on:1) , VIB. HEATER(off:0,on:1)
            moldHeaterMotor = -1;
            vibrationMotor = -1;
            vibHeaterMotor = -1;
            //Pedal(manual=0,auto=1)
            pedalMotor = -1;
            //Recipe Start
            startRecipe = 0;
            sendComTankTemp = -1;
            //phase 1 heating
            Heating = -1;
            sendComHeating = -1;
            setHeatingTimerOnce = -1;
            heatingSeconds = 0;
            //phase 2 cooling
            cooling = -1;
            sendComCooling = -1;
            setCoolingTimerOnce = -1;
            coolingSeconds = 0;
            //phase 3 pouring
            pouring = -1;
            sendComPouring = -1;
            setPouringTimerOnce = -1;
            pouringSeconds = 0;
            //start the pumb
            PumbOn = -1;
            pedalOffSeconds = 0;
            pedalOnSeconds = 0;
            setPedalTimerOnce = -1;
            Dispatcher.UIThread.Post(() => 
            {
                recipeStartBtn.Foreground = Avalonia.Media.Brushes.White;
                recipeStartBtn.Background = Brush.Parse("#008000");
                recipeStartBtn.Content = "START RECIPE";
                PreHeatingBtn.IsEnabled = true;
                recipeStartBtn.IsEnabled = true;
            });
            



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




}
}