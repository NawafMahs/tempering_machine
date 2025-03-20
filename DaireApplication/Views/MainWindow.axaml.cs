using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Metadata;
using Avalonia.Threading;
using AvaloniaApplication1.DataBase;
using AvaloniaApplication1.ViewModels;
using DaireApplication.DataBase;
using DynamicData;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;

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
        public List<Mapping> _mapping = new List<Mapping>();

        HVOTable _HVOTable = new HVOTable();
        List<HVOTable> _hVORecordes = new List<HVOTable>();
        public static SerialPort _port { get; set; }
        private static Thread monitorThread;
        private static bool isRunning = true;
        public bool restBoard { get; set; } = false;
        public bool sendConfig { get; set; } = true;

        public int pedalState { get; set; } = -1;
        public int pedalStateChanged { get; set; } = -1;
        public float recipeHeatingGoal { get; set; }
        public float recipeCoolingGoal { get; set; }
        public float recipePouringGoal { get; set; }

        private string ActiveColor { get; set; } = "#B01262";
        private string PassiveColor { get; set; } = "#666666";
        //Pre Heating
        public bool isFlashPreHeating { get; set; } = false;
        public bool isReadingTemp { get; set; } = true;
        public int startPreHeating { get; set; } = -1;
        public int writingMaxTemp { get; set; } = -1;

        //Mixer Motor
        private Timer mixerTimer;

        private static int mixerSeconds = 0;
        public bool setMixerTimerOnce { get; set; } = false;
        public bool checkMixerTMT_PMT { get; set; } = false;
        public bool isMixerMotorOn { get; set; } = false;
        public int startMixerMotor { get; set; } = -1;
        public int startMixerMotorFlashing { get; set; } = -1;
        public int sendComMixerMotor { get; set; } = -1;

        //Fountain Motor
        private Timer fountainTimer;

        private static int fountainSeconds = 0;
        public bool setFountainTimerOnce { get; set; } = false;
        public bool checkFountainTMT_PMT { get; set; } = false;
        public bool isFountainMotorOn { get; set; } = false;
        public int startFountainMotor { get; set; } = -1;
        public int startFountainMotorFlashing { get; set; } = -1;
        public int sendComFountainMotor { get; set; } = -1;

        public byte comTankTemp { get; set; }
        public byte comFountainTemp { get; set; }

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
        public Timer pouringTimer;
        public int pouringSeconds { get; set; } = 0;

        //start the pumb
        public int PumbOn { get; set; } = -1;
        public Timer pedalOnTimer;
        public Timer pedalOffTimer;
        public int pedalOnSeconds { get; set; } = 0;
        public int pedalOffSeconds { get; set; } = 0;
        // 1 turn off ,0 turn on
        public int setPedalTimerOnce { get; set; } =-1  ;



        public MainWindow()
        {
            InitializeComponent();

            ContentArea.Content = new Home(this);


            _machine = _machine.ReadMachine();

            _hVORecordes = _HVOTable.ReadHVORecords();
            _configrations = _config.ReadConfigrations();
            _mapping=_map.ReadMappings();
            monitorThread = new Thread(MonitorPortsLoop) { IsBackground = true };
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
        //        else
        //        {
        //            try
        //            {
        //                if (!_port.IsOpen)
        //                {
        //                    _port.Open();
        //                }
        //                if (sendConfig)
        //                {
        //                    byte[] requstConfig = await _modBusMaster.WriteMultipleRegisters(40104, values.ToArray());
        //                    _port.Write(requstConfig, 0, requstConfig.Length);

        //                    await Task.Delay(100);
        //                    byte[] responseConfig = new byte[256];
        //                    int bytesReadConfig = _port.Read(responseConfig, 0, responseConfig.Length);
        //                    Dispatcher.UIThread.Post(() => 
        //                    {
        //                        footerMsg.Text = "connected";
        //                    });
        //                    sendConfig = false;
        //                }
        //                if (restBoard)
        //                {
        //                    byte[] resetReuest = await _modBusMaster.WriteMultipleRegisters(40002, [0, 0, 0, 0, 0, 0, 0]);

        //                    _port.Write(resetReuest, 0, resetReuest.Length);

        //                    await Task.Delay(100);
        //                    byte[] response = new byte[256];
        //                    int bytesRead = _port.Read(response, 0, response.Length);

        //                    restBoard = false;
        //                }

        //                if (isReadingTemp)
        //                {
        //                    _port.DiscardOutBuffer();
        //                    _port.DiscardInBuffer();
        //                    byte[] ignoreResponse = new byte[256];
        //                    if (_port.BytesToRead > 0)
        //                    {
        //                        var ignore = _port.Read(ignoreResponse, 0, ignoreResponse.Length);


        //                    }
        //                    byte[] requstFrame = await _modBusMaster.ReadInputRegisters(30009, 1);
        //                    _port.Write(requstFrame, 0, requstFrame.Length);

        //                    await Task.Delay(100);

        //                    // Buffer for the response (modbus slave response size can vary)
        //                    byte[] tankeResponse = new byte[256];
        //                    int bytesRead = _port.Read(tankeResponse, 0, tankeResponse.Length);

        //                    requstFrame = await _modBusMaster.ReadInputRegisters(30012, 1);
        //                    _port.Write(requstFrame, 0, requstFrame.Length);

        //                    await Task.Delay(100);

        //                    // Buffer for the response (modbus slave response size can vary)
        //                    var fountainResponse = new byte[256];
        //                    bytesRead = _port.Read(fountainResponse, 0, fountainResponse.Length);
        //                    _port.DiscardInBuffer();
        //                    Dispatcher.UIThread.Post(() =>
        //                    {
        //                        comTankTemp = tankeResponse[4];
        //                        comFountainTemp = fountainResponse[4];
        //                        if (ContentArea.Content is Settings result)
        //                        {
        //                            if (result.TankTempValue.Content?.ToString() != comTankTemp.ToString() || result.FountainTempValue.Content?.ToString() != comFountainTemp.ToString())
        //                            {
        //                                result.TankTempValue.Content = comTankTemp;
        //                                result.FountainTempValue.Content = comFountainTemp;

        //                            }
        //                        }
        //                    }
        //                    );

        //                }
        //                //Pre Heating
        //                if (startPreHeating == 1)
        //                {
        //                    if (writingMaxTemp == 1)
        //                    {
        //                        //_port.DiscardOutBuffer();
        //                        byte[] requstFrame = await _modBusMaster.WriteSingleRegister(40005, (ushort)_machine.TankMaxHeat);
        //                        _port.Write(requstFrame, 0, requstFrame.Length);

        //                        await Task.Delay(100);
        //                        byte[] response = new byte[256];
        //                        int bytesRead = _port.Read(response, 0, response.Length);
        //                        requstFrame = await _modBusMaster.WriteSingleRegister(40006, (ushort)_machine.PumbMaxHeat);
        //                        _port.Write(requstFrame, 0, requstFrame.Length);
        //                        await Task.Delay(100);
        //                        response = new byte[256];
        //                        bytesRead = _port.Read(response, 0, response.Length);
        //                        //_port.DiscardInBuffer();
        //                        Dispatcher.UIThread.Post(() =>
        //                        {
        //                            if (ContentArea.Content is Settings result)
        //                            {
        //                                result.recipeSettings.IsEnabled = false;
        //                                footerMsg.Text = "Pre-Heating Active";
        //                            }
        //                        });

        //                        writingMaxTemp = -1;
        //                    }
        //                    if (isFlashPreHeating)
        //                    {
        //                        Dispatcher.UIThread.Post(() =>
        //                        {
        //                            if (PreHeatingBtn.Foreground == Brushes.White)
        //                            {
        //                                PreHeatingBtn.Foreground = Brush.Parse("#d45500");
        //                            }
        //                            else
        //                            {
        //                                PreHeatingBtn.Foreground = Brushes.White;
        //                            }

        //                        });
        //                    }


        //                }
        //                if (startPreHeating == 0)
        //                {
        //                    if (writingMaxTemp == 0)
        //                    {
        //                        //_port.DiscardOutBuffer();
        //                        byte[] requstFrame = await _modBusMaster.WriteSingleRegister(40005, 0);
        //                        _port.Write(requstFrame, 0, requstFrame.Length);

        //                        await Task.Delay(100);
        //                        byte[] response = new byte[256];
        //                        int bytesRead = _port.Read(response, 0, response.Length);

        //                        requstFrame = await _modBusMaster.WriteSingleRegister(40006, 0);
        //                        _port.Write(requstFrame, 0, requstFrame.Length);
        //                        await Task.Delay(100);
        //                        response = new byte[256];
        //                        bytesRead = _port.Read(response, 0, response.Length);
        //                        //_port.DiscardInBuffer();
        //                        Dispatcher.UIThread.Post(() =>
        //                        {
        //                            if (ContentArea.Content is Settings result)
        //                            {
        //                                result.recipeSettings.IsEnabled = true;
        //                                PreHeatingBtn.Foreground = Brushes.White;

        //                            }
        //                            footerMsg.Text = "Pre-Heating Stopped";
        //                        });
        //                        writingMaxTemp = -1;

        //                    }
        //                    if (!isFlashPreHeating)
        //                    {
        //                        Dispatcher.UIThread.Post(() =>
        //                        {
        //                            PreHeatingBtn.Foreground = Brushes.White;
        //                        });
        //                    }
        //                }
        //                //Mixer Motor
        //                if (checkMixerTMT_PMT)
        //                {
        //                    Dispatcher.UIThread.Post(() =>
        //                    {
        //                        if (comTankTemp >= _machine.TankMaxHeat && comFountainTemp >= _machine.PumbMaxHeat)
        //                        {
        //                            if (startMixerMotor != 1)
        //                            {
        //                                if (setMixerTimerOnce)
        //                                {
        //                                    mixerTimer = new Timer(MixerTimer, null, 0, 1000);
        //                                    setMixerTimerOnce = false;
        //                                }
        //                            }


        //                        }
        //                        else
        //                        {
        //                            if (startMixerMotor != 0)
        //                            {
        //                                sendComMixerMotor = 0;

        //                            }
        //                            startMixerMotorFlashing = 1;
        //                        }
        //                    });
        //                }
        //                if (!checkMixerTMT_PMT)
        //                {
        //                    if (sendComMixerMotor == 0 && startMixerMotorFlashing == 0)
        //                    {
        //                        startMixerMotor = -1;
        //                        //turn the motor off and make the button stable
        //                        byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40004, 1);
        //                        _port.Write(requstFrame, 0, requstFrame.Length);

        //                        await Task.Delay(100);
        //                        byte[] response = new byte[256];
        //                        int bytesRead = _port.Read(response, 0, response.Length);
        //                        var dataToSend = (response[4] & ~(1 << 0));
        //                        requstFrame = await _modBusMaster.WriteSingleRegister(40004, (ushort)dataToSend);
        //                        _port.Write(requstFrame, 0, requstFrame.Length);
        //                        await Task.Delay(100);
        //                        response = new byte[256];
        //                        bytesRead = _port.Read(response, 0, response.Length);
        //                        Dispatcher.UIThread.Post(() =>
        //                        {
        //                            if (ContentArea.Content is Settings result)
        //                            {
        //                                var motorLable = result.MixerSP.Children[1] as Avalonia.Controls.Label;
        //                                var motorRectangel = result.MixerSP.Children[2] as
        //                                Avalonia.Controls.Shapes.Rectangle;
        //                                motorLable.Content = "OFF";
        //                                motorLable.Foreground = Brush.Parse("#ff231f20");
        //                                motorRectangel.Fill = Brush.Parse(PassiveColor);
        //                                footerMsg.Text = "Mixer is OFF";
        //                            }


        //                        });
        //                        sendComMixerMotor = -1;
        //                        startMixerMotorFlashing = -1;
        //                    }
        //                }
        //                if (startMixerMotorFlashing == 1)
        //                {
        //                    if (sendComMixerMotor == 0)
        //                    {
        //                        startMixerMotor = 0;

        //                        //turn the motor off 
        //                        byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40004, 1);
        //                        _port.Write(requstFrame, 0, requstFrame.Length);

        //                        await Task.Delay(100);
        //                        byte[] response = new byte[256];
        //                        int bytesRead = _port.Read(response, 0, response.Length);
        //                        var dataToSend = (response[4] & ~(1 << 0));
        //                        requstFrame = await _modBusMaster.WriteSingleRegister(40004, (ushort)dataToSend);
        //                        _port.Write(requstFrame, 0, requstFrame.Length);
        //                        await Task.Delay(100);
        //                        response = new byte[256];
        //                        bytesRead = _port.Read(response, 0, response.Length);
        //                        Dispatcher.UIThread.Post(() =>
        //                        {
        //                            footerMsg.Text = "waiting for target temperature";
        //                        });
        //                        sendComMixerMotor = -1;
        //                    }
        //                    Dispatcher.UIThread.Post(() =>
        //                    {
        //                        if (ContentArea.Content is Settings result)
        //                        {
        //                            var motorLable = result.MixerSP.Children[1] as Avalonia.Controls.Label;
        //                            var motorRectangel = result.MixerSP.Children[2] as Avalonia.Controls.Shapes.Rectangle;
        //                            if (motorLable.Foreground.ToString() == "#ff231f20")
        //                            {
        //                                motorLable.Foreground = Brush.Parse("#F9F9F9");
        //                                motorRectangel.Fill = Brush.Parse("#F9F9F9");
        //                            }
        //                            else
        //                            {
        //                                motorLable.Foreground = Brush.Parse("#ff231f20");
        //                                motorRectangel.Fill = Brush.Parse(PassiveColor);


        //                            }
        //                        }


        //                    });
        //                }
        //                if (startMixerMotorFlashing == 0 && sendComMixerMotor == 1)
        //                {
        //                    startMixerMotor = 1;
        //                    //turn the motor on and make the button stable
        //                    byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40004, 1);
        //                    _port.Write(requstFrame, 0, requstFrame.Length);

        //                    await Task.Delay(100);
        //                    byte[] response = new byte[256];
        //                    int bytesRead = _port.Read(response, 0, response.Length);
        //                    var dataToSend = (response[4] | (1 << 0));
        //                    requstFrame = await _modBusMaster.WriteSingleRegister(40004, (ushort)dataToSend);
        //                    _port.Write(requstFrame, 0, requstFrame.Length);
        //                    await Task.Delay(100);
        //                    response = new byte[256];
        //                    bytesRead = _port.Read(response, 0, response.Length);
        //                    Dispatcher.UIThread.Post(() =>
        //                    {
        //                        if (ContentArea.Content is Settings result)
        //                        {
        //                            var motorLable = result.MixerSP.Children[1] as Avalonia.Controls.Label;
        //                            var motorRectangel = result.MixerSP.Children[2] as
        //                            Avalonia.Controls.Shapes.Rectangle;
        //                            motorLable.Content = "ON";
        //                            motorLable.Foreground = Brush.Parse("#ff231f20");
        //                            motorRectangel.Fill = Brush.Parse(ActiveColor);
        //                            footerMsg.Text = "Temperature is OK,Mixer is on";
        //                            if (comTankTemp < result._recipeTable.PouringGoal ||
        //                                    comFountainTemp < result._recipeTable.PouringGoal)
        //                            {
        //                                mixerSeconds = 0;
        //                                //checkTMT_PMT = true;
        //                                setMixerTimerOnce = true;

        //                            }
        //                            else
        //                            {
        //                                //checkTMT_PMT = true;
        //                                setMixerTimerOnce = true;

        //                            }

        //                        }

        //                    });
        //                    startMixerMotorFlashing = -1;
        //                    sendComMixerMotor = -1;
        //                }

        //                //Fountain Motor
        //                if (checkFountainTMT_PMT)
        //                {
        //                    Dispatcher.UIThread.Post(() =>
        //                    {
        //                        if (comTankTemp >= _machine.TankMaxHeat && comFountainTemp >= _machine.PumbMaxHeat)
        //                        {
        //                            if (startFountainMotor != 1)
        //                            {
        //                                if (setFountainTimerOnce)
        //                                {
        //                                    fountainTimer = new Timer(FountainTimer, null, 0, 1000);
        //                                    setFountainTimerOnce = false;
        //                                }
        //                            }


        //                        }
        //                        else
        //                        {
        //                            if (startFountainMotor != 0)
        //                            {
        //                                sendComFountainMotor = 0;

        //                            }
        //                            startFountainMotorFlashing = 1;
        //                        }
        //                    });
        //                }
        //                if (!checkFountainTMT_PMT)
        //                {
        //                    if (sendComFountainMotor == 0 && startFountainMotorFlashing == 0)
        //                    {
        //                        startFountainMotor = 0;
        //                        //turn the motor off and make the button stable
        //                        byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40004, 1);
        //                        _port.Write(requstFrame, 0, requstFrame.Length);

        //                        await Task.Delay(100);
        //                        byte[] response = new byte[256];
        //                        int bytesRead = _port.Read(response, 0, response.Length);
        //                        var dataToSend = (response[4] & ~(1 << 1));
        //                        requstFrame = await _modBusMaster.WriteSingleRegister(40004, (ushort)dataToSend);
        //                        _port.Write(requstFrame, 0, requstFrame.Length);
        //                        await Task.Delay(100);
        //                        response = new byte[256];
        //                        bytesRead = _port.Read(response, 0, response.Length);
        //                        Dispatcher.UIThread.Post(() =>
        //                        {
        //                            if (ContentArea.Content is Settings result)
        //                            {
        //                                var fountainLable = result.FountainSP.Children[1] as Avalonia.Controls.Label;
        //                                var fontainRectangel = result.FountainSP.Children[2] as
        //                                Avalonia.Controls.Shapes.Rectangle;
        //                                fountainLable.Content = "OFF";
        //                                fountainLable.Foreground = Brush.Parse("#ff231f20");
        //                                fontainRectangel.Fill = Brush.Parse(PassiveColor);
        //                                footerMsg.Text = "Fountain is OFF";
        //                            }


        //                        });
        //                        sendComFountainMotor = -1;
        //                        startFountainMotorFlashing = -1;
        //                    }
        //                }
        //                if (startFountainMotorFlashing == 1)
        //                {
        //                    if (sendComFountainMotor == 0)
        //                    {
        //                        startFountainMotor = 0;

        //                        //turn the motor off 
        //                        byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40004, 1);
        //                        _port.Write(requstFrame, 0, requstFrame.Length);

        //                        await Task.Delay(100);
        //                        byte[] response = new byte[256];
        //                        int bytesRead = _port.Read(response, 0, response.Length);
        //                        var dataToSend = (response[4] & ~(1 << 1));
        //                        requstFrame = await _modBusMaster.WriteSingleRegister(40004, (ushort)dataToSend);
        //                        _port.Write(requstFrame, 0, requstFrame.Length);
        //                        await Task.Delay(100);
        //                        response = new byte[256];
        //                        bytesRead = _port.Read(response, 0, response.Length);
        //                        Dispatcher.UIThread.Post(() =>
        //                        {
        //                            footerMsg.Text = "waiting for target temperature";
        //                        });
        //                        //checkTMT_PMT = true;
        //                        sendComFountainMotor = -1;
        //                    }
        //                    Dispatcher.UIThread.Post(() =>
        //                    {
        //                        if (ContentArea.Content is Settings result)
        //                        {
        //                            var fountainLable = result.FountainSP.Children[1] as Avalonia.Controls.Label;
        //                            var fountainRectangel = result.FountainSP.Children[2] as Avalonia.Controls.Shapes.Rectangle;
        //                            if (fountainLable.Foreground.ToString() == "#ff231f20")
        //                            {
        //                                fountainLable.Foreground = Brush.Parse("#F9F9F9");
        //                                fountainRectangel.Fill = Brush.Parse("#F9F9F9");
        //                            }
        //                            else
        //                            {
        //                                fountainLable.Foreground = Brush.Parse("#ff231f20");
        //                                fountainRectangel.Fill = Brush.Parse(PassiveColor);


        //                            }
        //                        }


        //                    });
        //                }
        //                if (startFountainMotorFlashing == 0 && sendComFountainMotor == 1)
        //                {
        //                    startFountainMotor = 1;
        //                    //turn the motor on and make the button stable
        //                    byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40004, 1);
        //                    _port.Write(requstFrame, 0, requstFrame.Length);

        //                    await Task.Delay(100);
        //                    byte[] response = new byte[256];
        //                    int bytesRead = _port.Read(response, 0, response.Length);
        //                    var dataToSend = (response[4] | (1 << 1));
        //                    requstFrame = await _modBusMaster.WriteSingleRegister(40004, (ushort)dataToSend);
        //                    _port.Write(requstFrame, 0, requstFrame.Length);
        //                    await Task.Delay(100);
        //                    response = new byte[256];
        //                    bytesRead = _port.Read(response, 0, response.Length);
        //                    Dispatcher.UIThread.Post(() =>
        //                    {
        //                        if (ContentArea.Content is Settings result)
        //                        {
        //                            var fountainLable = result.FountainSP.Children[1] as Avalonia.Controls.Label;
        //                            var fountainRectangel = result.FountainSP.Children[2] as
        //                            Avalonia.Controls.Shapes.Rectangle;
        //                            fountainLable.Content = "ON";
        //                            fountainLable.Foreground = Brush.Parse("#ff231f20");
        //                            fountainRectangel.Fill = Brush.Parse(ActiveColor);
        //                            footerMsg.Text = "Temperature is OK,Fountain is on";
        //                            if (comTankTemp < result._recipeTable.PouringGoal ||
        //                                    comFountainTemp < result._recipeTable.PouringGoal)
        //                            {
        //                                fountainSeconds = 0;
        //                                setFountainTimerOnce = true;

        //                            }
        //                            else
        //                            {
        //                                setFountainTimerOnce = true;

        //                            }

        //                        }

        //                    });
        //                    startFountainMotorFlashing = -1;
        //                    sendComFountainMotor = -1;
        //                }

        //                if (moldHeaterMotor == 0) // off MOLD HEATER
        //                {
        //                    byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40002, 1);
        //                    _port.Write(requstFrame, 0, requstFrame.Length);

        //                    await Task.Delay(100);
        //                    byte[] response = new byte[256];
        //                    int bytesRead = _port.Read(response, 0, response.Length);
        //                    var dataToSend = (response[4] & ~(1 << 2));
        //                    requstFrame = await _modBusMaster.WriteSingleRegister(40002, (ushort)dataToSend);
        //                    _port.Write(requstFrame, 0, requstFrame.Length);
        //                    await Task.Delay(100);
        //                    response = new byte[256];
        //                    bytesRead = _port.Read(response, 0, response.Length);
        //                    Dispatcher.UIThread.Post(() =>
        //                    {
        //                        if (ContentArea.Content is Settings result)
        //                        {
        //                            var StackPanel = result.moldHeaterBtn.Content as StackPanel;
        //                            var Label = StackPanel.Children;
        //                            var underLine = Label[2] as Avalonia.Controls.Shapes.Rectangle;
        //                            var targetLable = Label[1] as Label;
        //                            targetLable.Content = "OFF";
        //                            underLine.Fill = Brush.Parse("#666666");
        //                        }
        //                    });
        //                    moldHeaterMotor = -1;
        //                }
        //                else if (moldHeaterMotor == 1) // on MOLD HEATER
        //                {
        //                    byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40002, 1);
        //                    _port.Write(requstFrame, 0, requstFrame.Length);

        //                    await Task.Delay(100);
        //                    byte[] response = new byte[256];
        //                    int bytesRead = _port.Read(response, 0, response.Length);
        //                    var dataToSend = (response[4] | (1 << 2));
        //                    requstFrame = await _modBusMaster.WriteSingleRegister(40002, (ushort)dataToSend);
        //                    _port.Write(requstFrame, 0, requstFrame.Length);
        //                    await Task.Delay(100);
        //                    response = new byte[256];
        //                    bytesRead = _port.Read(response, 0, response.Length);

        //                    Dispatcher.UIThread.Post(() =>
        //                    {
        //                        if (ContentArea.Content is Settings result)
        //                        {
        //                            var StackPanel = result.moldHeaterBtn.Content as StackPanel;
        //                            var Label = StackPanel.Children;
        //                            var underLine = Label[2] as Avalonia.Controls.Shapes.Rectangle;
        //                            var targetLable = Label[1] as Label;
        //                            targetLable.Content = "ON";
        //                            underLine.Fill = Brush.Parse("#B01262");
        //                        }
        //                    });

        //                    moldHeaterMotor = -1;
        //                }
        //                if (vibrationMotor == 0) // off VIBRATION
        //                {
        //                    var vibrator = _mapping.Find(x => x.Name == "Vibrator");

        //                    if (vibrator != null)
        //                    {
        //                        byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(ushort.Parse(vibrator.Address), 1);
        //                        _port.Write(requstFrame, 0, requstFrame.Length);

        //                        await Task.Delay(100);
        //                        byte[] response = new byte[256];
        //                        int bytesRead = _port.Read(response, 0, response.Length);
        //                        var dataToSend = (response[4] & ~(1 << vibrator.BitNumbers[0]));

        //                        requstFrame = await _modBusMaster.WriteSingleRegister(ushort.Parse(vibrator.Address),
        //                            (ushort)dataToSend);
        //                        _port.Write(requstFrame, 0, requstFrame.Length);
        //                        await Task.Delay(100);
        //                        response = new byte[256];
        //                        bytesRead = _port.Read(response, 0, response.Length);
        //                        Dispatcher.UIThread.Post(() =>
        //                        {
        //                            if (ContentArea.Content is Settings result)
        //                            {
        //                                var StackPanel = result.vibrationBtn.Content as StackPanel;
        //                                var Label = StackPanel.Children;
        //                                var underLine = Label[2] as Avalonia.Controls.Shapes.Rectangle;
        //                                var targetLable = Label[1] as Label;
        //                                targetLable.Content = "OFF";
        //                                underLine.Fill = Brush.Parse("#666666");
        //                            }
        //                        });

        //                    }

        //                    vibrationMotor = -1;
        //                }
        //                else if (vibrationMotor == 1) // on VIBRATION
        //                {
        //                    var vibrator = _mapping.Find(x => x.Name == "Vibrator");

        //                    if (vibrator != null)
        //                    {
        //                        byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(ushort.Parse(vibrator.Address), 1);
        //                        _port.Write(requstFrame, 0, requstFrame.Length);

        //                        await Task.Delay(100);
        //                        byte[] response = new byte[256];
        //                        int bytesRead = _port.Read(response, 0, response.Length);
        //                        var dataToSend = (response[4] | (1 << vibrator.BitNumbers[0]));

        //                        requstFrame = await _modBusMaster.WriteSingleRegister(ushort.Parse(vibrator.Address),
        //                            (ushort)dataToSend);
        //                        _port.Write(requstFrame, 0, requstFrame.Length);
        //                        await Task.Delay(100);
        //                        response = new byte[256];
        //                        bytesRead = _port.Read(response, 0, response.Length);

        //                        Dispatcher.UIThread.Post(() =>
        //                        {
        //                            if (ContentArea.Content is Settings result)
        //                            {
        //                                var StackPanel = result.vibrationBtn.Content as StackPanel;
        //                                var Label = StackPanel.Children;
        //                                var underLine = Label[2] as Avalonia.Controls.Shapes.Rectangle;
        //                                var targetLable = Label[1] as Label;
        //                                targetLable.Content = "ON";
        //                                underLine.Fill = Brush.Parse("#B01262");
        //                            }
        //                        });


        //                    }

        //                    vibrationMotor = -1;
        //                }
        //                if (vibHeaterMotor == 0) // off VIB. HEATER
        //                {
        //                    byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40003, 1);
        //                    _port.Write(requstFrame, 0, requstFrame.Length);

        //                    await Task.Delay(100);
        //                    byte[] response = new byte[256];
        //                    int bytesRead = _port.Read(response, 0, response.Length);
        //                    var dataToSend = (response[4] & ~(1 << 0));
        //                    requstFrame = await _modBusMaster.WriteSingleRegister(40003, (ushort)dataToSend);
        //                    _port.Write(requstFrame, 0, requstFrame.Length);
        //                    await Task.Delay(100);
        //                    response = new byte[256];
        //                    bytesRead = _port.Read(response, 0, response.Length);
        //                    Dispatcher.UIThread.Post(() =>
        //                    {
        //                        if (ContentArea.Content is Settings result)
        //                        {
        //                            var StackPanel = result.vibHeaterBtn.Content as StackPanel;
        //                            var Label = StackPanel.Children;
        //                            var underLine = Label[2] as Avalonia.Controls.Shapes.Rectangle;
        //                            var targetLable = Label[1] as Label;
        //                            targetLable.Content = "OFF";
        //                            underLine.Fill = Brush.Parse("#666666");
        //                        }
        //                    });
        //                    vibHeaterMotor = -1;
        //                }
        //                else if (vibHeaterMotor == 1) // on VIB. HEATER
        //                {
        //                    byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40003, 1);
        //                    _port.Write(requstFrame, 0, requstFrame.Length);

        //                    await Task.Delay(100);
        //                    byte[] response = new byte[256];
        //                    int bytesRead = _port.Read(response, 0, response.Length);
        //                    var dataToSend = (response[4] | (1 << 0));
        //                    requstFrame = await _modBusMaster.WriteSingleRegister(40003, (ushort)dataToSend);
        //                    _port.Write(requstFrame, 0, requstFrame.Length);
        //                    await Task.Delay(100);
        //                    response = new byte[256];
        //                    bytesRead = _port.Read(response, 0, response.Length);

        //                    Dispatcher.UIThread.Post(() =>
        //                    {
        //                        if (ContentArea.Content is Settings result)
        //                        {
        //                            var StackPanel = result.vibHeaterBtn.Content as StackPanel;
        //                            var Label = StackPanel.Children;
        //                            var underLine = Label[2] as Avalonia.Controls.Shapes.Rectangle;
        //                            var targetLable = Label[1] as Label;
        //                            targetLable.Content = "ON";
        //                            underLine.Fill = Brush.Parse("#B01262");
        //                        }
        //                    });

        //                    vibHeaterMotor = -1;
        //                }

        //                if (PumbOn == 1)
        //                {
        //                    if (pedalMotor == 0) // manual Pedal
        //                    {
        //                        //READING THE INPUTS REGISTER
        //                        var requstFrame = await _modBusMaster.ReadInputRegisters(30002, 1);
        //                        _port.Write(requstFrame, 0, requstFrame.Length);

        //                        await Task.Delay(100);
        //                        byte[] response = new byte[256];
        //                        int bytesRead = _port.Read(response, 0, response.Length);
        //                        if (pedalState != (response[4] & (1 << 0)))
        //                        {
        //                            pedalState = (response[4] & (1 << 0));
        //                            pedalStateChanged = 1;

        //                        }
        //                        else
        //                        {
        //                            pedalStateChanged = 0;
        //                        }

        //                        // reading the HVO register
        //                        requstFrame = await _modBusMaster.ReadHoldingRegister(40002, 1);
        //                        _port.Write(requstFrame, 0, requstFrame.Length);
        //                        await Task.Delay(100);
        //                        var HVOresponse = new byte[256];
        //                        bytesRead = _port.Read(HVOresponse, 0, HVOresponse.Length);

        //                        if (pedalState == 0) // on
        //                        {
        //                            if (pedalStateChanged == 1)
        //                            {

        //                                var dataToSend = (HVOresponse[4] | (1 << 4));
        //                                requstFrame = await _modBusMaster.WriteSingleRegister(40002, (ushort)
        //                                   dataToSend);
        //                                _port.Write(requstFrame, 0, requstFrame.Length);
        //                                await Task.Delay(100);
        //                                response = new byte[256];
        //                                bytesRead = _port.Read(response, 0, response.Length);
        //                            }


        //                        }
        //                        else if (pedalState == 1) // off
        //                        {
        //                            if (pedalStateChanged == 1)
        //                            {
        //                                var dataToSend = (HVOresponse[4] & ~(1 << 4));
        //                                requstFrame = await _modBusMaster.WriteSingleRegister(40002, (ushort)
        //                                    dataToSend);
        //                                _port.Write(requstFrame, 0, requstFrame.Length);
        //                                await Task.Delay(100);
        //                                response = new byte[256];
        //                                bytesRead = _port.Read(response, 0, response.Length);
        //                            }

        //                        }


        //                    }
        //                    else if (pedalMotor == 1) // auto Pedal
        //                    {


        //                        if (pedalState == 0) // on
        //                        {
        //                            byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40002, 1);
        //                            _port.Write(requstFrame, 0, requstFrame.Length);

        //                            await Task.Delay(100);
        //                            byte[] response = new byte[256];
        //                            int bytesRead = _port.Read(response, 0, response.Length);
        //                            var dataToSend = (response[4] | (1 << 4));
        //                            requstFrame = await _modBusMaster.WriteSingleRegister(40002, (ushort)dataToSend);
        //                            _port.Write(requstFrame, 0, requstFrame.Length);
        //                            await Task.Delay(100);
        //                            response = new byte[256];
        //                            bytesRead = _port.Read(response, 0, response.Length);
        //                        }
        //                        else if (pedalState == 1) // off
        //                        {
        //                            byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40002, 1);
        //                            _port.Write(requstFrame, 0, requstFrame.Length);

        //                            await Task.Delay(100);
        //                            byte[] response = new byte[256];
        //                            int bytesRead = _port.Read(response, 0, response.Length);
        //                            var dataToSend = (response[4] & ~(1 << 4));
        //                            requstFrame = await _modBusMaster.WriteSingleRegister(40002, (ushort)dataToSend);
        //                            _port.Write(requstFrame, 0, requstFrame.Length);
        //                            await Task.Delay(100);
        //                            response = new byte[256];
        //                            bytesRead = _port.Read(response, 0, response.Length);
        //                        }

        //                        pedalState = -1;
        //                        if (setPedalTimerOnce == 1)
        //                        {
        //                            pedalOffTimer = new Timer(PedalOffTimer, null, 0, 1000);
        //                            setPedalTimerOnce = -1;
        //                        }
        //                        else if (setPedalTimerOnce == 0)
        //                        {
        //                            pedalOnTimer = new Timer(PedalOnTimer, null, 0, 1000);
        //                            setPedalTimerOnce = -1;
        //                        }
        //                    }

        //                }

        //                //Start Recipe
        //                if (startRecipe == 1)
        //                {
        //                    if (sendComTankTemp == 1)
        //                    {

        //                        sendComTankTemp = -1;
        //                    }
        //                    if (Heating == 1)
        //                    {
        //                        if (sendComHeating == 1)
        //                        {
        //                            Dispatcher.UIThread.Post(() =>
        //                            {
        //                                if (ContentArea.Content is Settings result)
        //                                {
        //                                    recipeHeatingGoal = result._recipeTable.HeatingGoal;
        //                                    recipeCoolingGoal = result._recipeTable.CoolingGoal;
        //                                    recipePouringGoal = result._recipeTable.PouringGoal;
        //                                }
        //                            });
        //                            //send TMT to tank Bottom and Tank Wall and pmt to pumb and goal to fountain

        //                            byte[] requstFrameTMT = await _modBusMaster.WriteMultipleRegisters(40005, [(ushort)_machine.TankMaxHeat, (ushort)_machine.TankMaxHeat, (ushort)_machine.PumbMaxHeat, (ushort)recipeHeatingGoal]
        //                              );
        //                            _port.Write(requstFrameTMT, 0, requstFrameTMT.Length);

        //                            await Task.Delay(100);
        //                            byte[] response = new byte[256];
        //                            int bytesReadTMT = _port.Read(response, 0, response.Length);


        //                            Dispatcher.UIThread.Post(async () =>
        //                            {
        //                                footerMsg.Text = "waiting Heating Temp";

        //                            });
        //                            sendComHeating = -1;

        //                        }
        //                        //reading the temp untill it reach the heating goal
        //                        byte[] requstFrame = await _modBusMaster.ReadInputRegisters(30012, 1);
        //                        _port.Write(requstFrame, 0, requstFrame.Length);

        //                        await Task.Delay(100);

        //                        byte[] Response = new byte[256];
        //                        int bytesRead = _port.Read(Response, 0, Response.Length);
        //                        Dispatcher.UIThread.Post(async () =>
        //                        {
        //                            if (ContentArea.Content is Settings result)
        //                            {
        //                                if (Response[4] < result._recipeTable?.HeatingGoal + 0.5 &&
        //                                Response[4] > result._recipeTable?.HeatingGoal - 0.5)
        //                                {
        //                                    if (setHeatingTimerOnce == 1)
        //                                    {
        //                                        heatingTimer = new Timer(HeatingTimer, null, 0, 1000);
        //                                        setHeatingTimerOnce = -1;
        //                                    }
        //                                }
        //                            }
        //                        });

        //                    }
        //                    if (cooling == 1)
        //                    {
        //                        if (sendComCooling == 1)
        //                        {
        //                            //send TMT to tank Bottom and Tank Wall and pmt to pumb and goal to fountain

        //                            byte[] requstFrameTMT = await _modBusMaster.WriteMultipleRegisters(40005, [0, 0, (int)Program.pouringMinTemp, (int)recipeCoolingGoal]
        //                              );

        //                            //byte[] requstFrameTMT = await _modBusMaster.WriteMultipleRegisters(40005, [(int)Program.pouringMinTemp,]
        //                            //  );
        //                            _port.Write(requstFrameTMT, 0, requstFrameTMT.Length);

        //                            await Task.Delay(100);
        //                            byte[] response = new byte[256];
        //                            int bytesReadTMT = _port.Read(response, 0, response.Length);

        //                            sendComCooling = -1;
        //                            Dispatcher.UIThread.Post(async () =>
        //                            {
        //                                footerMsg.Text = "waiting Cooling Temp";
        //                            });

        //                        }
        //                        //reading the temp untill it reach the heating goal
        //                        byte[] requstFrame = await _modBusMaster.ReadInputRegisters(30012, 1);
        //                        _port.Write(requstFrame, 0, requstFrame.Length);

        //                        await Task.Delay(100);

        //                        byte[] Response = new byte[256];
        //                        int bytesRead = _port.Read(Response, 0, Response.Length);
        //                        Dispatcher.UIThread.Post(async () =>
        //                        {

        //                            if (ContentArea.Content is Settings result)
        //                            {
        //                                if (Response[4] < result._recipeTable?.CoolingGoal + 0.5 &&
        //                                Response[4] > result._recipeTable?.CoolingGoal - 0.5)
        //                                {
        //                                    if (setCoolingTimerOnce == 1)
        //                                    {
        //                                        coolingTimer = new Timer(CoolingTimer, null, 0, 1000);
        //                                        setCoolingTimerOnce = -1;
        //                                    }
        //                                }
        //                            }
        //                        });

        //                    }
        //                    if (pouring == 1)
        //                    {
        //                        if (sendComPouring == 1)
        //                        {
        //                            //send TMT to tank Bottom and Tank Wall and pmt to pumb and goal to fountain

        //                            byte[] requstFrameTMT = await _modBusMaster.WriteMultipleRegisters(40005, [(ushort)_machine.TankMaxHeat, (ushort)_machine.TankMaxHeat, (ushort)_machine.PumbMaxHeat, (ushort)recipePouringGoal]
        //                              );
        //                            _port.Write(requstFrameTMT, 0, requstFrameTMT.Length);

        //                            await Task.Delay(100);
        //                            byte[] response = new byte[256];
        //                            int bytesReadTMT = _port.Read(response, 0, response.Length);

        //                            sendComPouring = -1;
        //                            Dispatcher.UIThread.Post(async () =>
        //                            {
        //                                footerMsg.Text = "waiting Pouring Temp";

        //                            });

        //                        }
        //                        //reading the temp untill it reach the heating goal
        //                        byte[] requstFrame = await _modBusMaster.ReadInputRegisters(30012, 1);
        //                        _port.Write(requstFrame, 0, requstFrame.Length);

        //                        await Task.Delay(100);

        //                        byte[] Response = new byte[256];
        //                        int bytesRead = _port.Read(Response, 0, Response.Length);
        //                        Dispatcher.UIThread.Post(async () =>
        //                        {

        //                            if (ContentArea.Content is Settings result)
        //                            {
        //                                if (Response[4] < result._recipeTable?.PouringGoal + 0.5 &&
        //                                Response[4] > result._recipeTable?.PouringGoal - 0.5)
        //                                {
        //                                    if (setPouringTimerOnce == 1)
        //                                    {
        //                                        pouringTimer = new Timer(PouringTimer, null, 0, 1000);
        //                                        setPouringTimerOnce = -1;
        //                                    }
        //                                }
        //                            }
        //                        });

        //                    }

        //                }

        //            }
        //            catch(Exception ex)
        //            {
        //                Console.WriteLine(ex.ToString());
        //            }



        //        }
        //        // Find the port name corresponding to this serial number



        //        /*Thread.Sleep(2000);*/ // Check every 1 seconds
        //    }
        //}

        //Windows OP
        private async void MonitorPortsLoop()
        {
            string targetSerialNumber = "0001";  // Replace with the correct serial number

            //sending Configration
            if (_port == null)
            {
                ConnectToSerialPort("COM4");
            }
            static int ConvertToDecimal(IEnumerable<int> bitPositions)
            {
                int result = 0;
                foreach (var pos in bitPositions)
                {
                    if (pos is >= 1 and <= 8)
                        result |= 1 << (pos - 1);
                }
                return result;
            }
            List<int> values = new List<int>();
            foreach (var item in _configrations)
            {
                values.Add(item.Max);
                values.Add(item.Min);
                values.Add(ConvertToDecimal(item.H_out));
                values.Add(ConvertToDecimal(item.C_out));
                values.Add(item.kp);
                values.Add(item.ki);
                values.Add(item.kd);
                values.Add(item.kl);

            }
           


            while (isRunning)
            {
                Dispatcher.UIThread.Post(() =>
                {
                    footerDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
                    footerTime.Text = DateTime.Now.ToString("hh:mm tt");
                });
                //string targetPort = FindPortBySerialNumber(targetSerialNumber);

                if (_port == null)
                {

                    //if (string.IsNullOrEmpty(targetPort))
                    //{
                    //    Dispatcher.UIThread.Post(() =>
                    //    {
                    //        greenLight.IsVisible = false;
                    //        redLight.IsVisible = true;
                    //    });
                    //    Console.WriteLine("Device with the specified serial number was not found.");
                    //}

                    //Console.WriteLine($"Device found on port: {targetPort}");

                    // Connect to the found device
                    ConnectToSerialPort("COM4");



                    //else
                    //{



                    //}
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
                            byte[] requstConfig = await _modBusMaster.WriteMultipleRegisters(40104, values.ToArray());
                            _port.Write(requstConfig, 0, requstConfig.Length);

                            await Task.Delay(100);
                            byte[] responseConfig = new byte[256];
                            int bytesReadConfig = _port.Read(responseConfig, 0, responseConfig.Length);
                            sendConfig = false;
                        }
                        if (restBoard)
                        {
                            byte[] resetReuest = await _modBusMaster.WriteMultipleRegisters(40002, [0, 0, 0, 0, 0, 0, 0]);

                            _port.Write(resetReuest, 0, resetReuest.Length);

                            await Task.Delay(100);
                            byte[] response = new byte[256];
                            int bytesRead = _port.Read(response, 0, response.Length);

                            restBoard = false;
                        }

                        if (isReadingTemp)
                        {
                            _port.DiscardOutBuffer();
                            _port.DiscardInBuffer();
                            byte[] ignoreResponse = new byte[256];
                            if (_port.BytesToRead > 0)
                            {
                                var ignore = _port.Read(ignoreResponse, 0, ignoreResponse.Length);


                            }
                            byte[] requstFrame = await _modBusMaster.ReadInputRegisters(30009, 1);
                            _port.Write(requstFrame, 0, requstFrame.Length);

                            await Task.Delay(100);

                            // Buffer for the response (modbus slave response size can vary)
                            byte[] tankeResponse = new byte[256];
                            int bytesRead = _port.Read(tankeResponse, 0, tankeResponse.Length);

                            requstFrame = await _modBusMaster.ReadInputRegisters(30012, 1);
                            _port.Write(requstFrame, 0, requstFrame.Length);

                            await Task.Delay(100);

                            // Buffer for the response (modbus slave response size can vary)
                            var fountainResponse = new byte[256];
                            bytesRead = _port.Read(fountainResponse, 0, fountainResponse.Length);
                            _port.DiscardInBuffer();
                            Dispatcher.UIThread.Post(() =>
                            {
                                comTankTemp = tankeResponse[4];
                                comFountainTemp = fountainResponse[4];
                                if (ContentArea.Content is Settings result)
                                {
                                    if (result.TankTempValue.Content?.ToString() != comTankTemp.ToString() || result.FountainTempValue.Content?.ToString() != comFountainTemp.ToString())
                                    {
                                        result.TankTempValue.Content = comTankTemp;
                                        result.FountainTempValue.Content = comFountainTemp;

                                    }
                                }
                            }
                            );

                        }
                        //Pre Heating
                        if (startPreHeating == 1)
                        {
                            if (writingMaxTemp == 1)
                            {
                                //_port.DiscardOutBuffer();
                                byte[] requstFrame = await _modBusMaster.WriteSingleRegister(40005, (ushort)_machine.TankMaxHeat);
                                _port.Write(requstFrame, 0, requstFrame.Length);

                                await Task.Delay(100);
                                byte[] response = new byte[256];
                                int bytesRead = _port.Read(response, 0, response.Length);
                                requstFrame = await _modBusMaster.WriteSingleRegister(40006, (ushort)_machine.PumbMaxHeat);
                                _port.Write(requstFrame, 0, requstFrame.Length);
                                await Task.Delay(100);
                                response = new byte[256];
                                bytesRead = _port.Read(response, 0, response.Length);
                                //_port.DiscardInBuffer();
                                Dispatcher.UIThread.Post(() =>
                                {
                                    if (ContentArea.Content is Settings result)
                                    {
                                        result.recipeSettings.IsEnabled = false;
                                        footerMsg.Text = "Pre-Heating Active";
                                    }
                                });

                                writingMaxTemp = -1;
                            }
                            if (isFlashPreHeating)
                            {
                                Dispatcher.UIThread.Post(() =>
                                {
                                    if (PreHeatingBtn.Foreground == Brushes.White)
                                    {
                                        PreHeatingBtn.Foreground = Brush.Parse("#d45500");
                                    }
                                    else
                                    {
                                        PreHeatingBtn.Foreground = Brushes.White;
                                    }

                                });
                            }


                        }
                        if (startPreHeating == 0)
                        {
                            if (writingMaxTemp == 0)
                            {
                                //_port.DiscardOutBuffer();
                                byte[] requstFrame = await _modBusMaster.WriteSingleRegister(40005, 0);
                                _port.Write(requstFrame, 0, requstFrame.Length);

                                await Task.Delay(100);
                                byte[] response = new byte[256];
                                int bytesRead = _port.Read(response, 0, response.Length);

                                requstFrame = await _modBusMaster.WriteSingleRegister(40006, 0);
                                _port.Write(requstFrame, 0, requstFrame.Length);
                                await Task.Delay(100);
                                response = new byte[256];
                                bytesRead = _port.Read(response, 0, response.Length);
                                //_port.DiscardInBuffer();
                                Dispatcher.UIThread.Post(() =>
                                {
                                    if (ContentArea.Content is Settings result)
                                    {
                                        result.recipeSettings.IsEnabled = true;
                                        PreHeatingBtn.Foreground = Brushes.White;

                                    }
                                    footerMsg.Text = "Pre-Heating Stopped";
                                });
                                writingMaxTemp = -1;

                            }
                            if (!isFlashPreHeating)
                            {
                                Dispatcher.UIThread.Post(() =>
                                {
                                    PreHeatingBtn.Foreground = Brushes.White;
                                });
                            }
                        }
                        //Mixer Motor
                        if (checkMixerTMT_PMT)
                        {
                            Dispatcher.UIThread.Post(() =>
                            {
                                if (comTankTemp >= _machine.TankMaxHeat && comFountainTemp >= _machine.PumbMaxHeat)
                                {
                                    if (startMixerMotor != 1)
                                    {
                                        if (setMixerTimerOnce)
                                        {
                                            mixerTimer = new Timer(MixerTimer, null, 0, 1000);
                                            setMixerTimerOnce = false;
                                        }
                                    }


                                }
                                else
                                {
                                    if (startMixerMotor != 0)
                                    {
                                        sendComMixerMotor = 0;

                                    }
                                    startMixerMotorFlashing = 1;
                                }
                            });
                        }
                        if (!checkMixerTMT_PMT)
                        {
                            if (sendComMixerMotor == 0 && startMixerMotorFlashing == 0)
                            {
                                startMixerMotor = -1;
                                //turn the motor off and make the button stable
                                byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40004, 1);
                                _port.Write(requstFrame, 0, requstFrame.Length);

                                await Task.Delay(100);
                                byte[] response = new byte[256];
                                int bytesRead = _port.Read(response, 0, response.Length);
                                var dataToSend = (response[4] & ~(1 << 0));
                                requstFrame = await _modBusMaster.WriteSingleRegister(40004, (ushort)dataToSend);
                                _port.Write(requstFrame, 0, requstFrame.Length);
                                await Task.Delay(100);
                                response = new byte[256];
                                bytesRead = _port.Read(response, 0, response.Length);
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
                                        footerMsg.Text = "Mixer is OFF";
                                    }


                                });
                                sendComMixerMotor = -1;
                                startMixerMotorFlashing = -1;
                            }
                        }
                        if (startMixerMotorFlashing == 1)
                        {
                            if (sendComMixerMotor == 0)
                            {
                                startMixerMotor = 0;

                                //turn the motor off 
                                byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40004, 1);
                                _port.Write(requstFrame, 0, requstFrame.Length);

                                await Task.Delay(100);
                                byte[] response = new byte[256];
                                int bytesRead = _port.Read(response, 0, response.Length);
                                var dataToSend = (response[4] & ~(1 << 0));
                                requstFrame = await _modBusMaster.WriteSingleRegister(40004, (ushort)dataToSend);
                                _port.Write(requstFrame, 0, requstFrame.Length);
                                await Task.Delay(100);
                                response = new byte[256];
                                bytesRead = _port.Read(response, 0, response.Length);
                                Dispatcher.UIThread.Post(() =>
                                {
                                    footerMsg.Text = "waiting for target temperature";
                                });
                                sendComMixerMotor = -1;
                            }
                            Dispatcher.UIThread.Post(() =>
                            {
                                if (ContentArea.Content is Settings result)
                                {
                                    var motorLable = result.MixerSP.Children[1] as Avalonia.Controls.Label;
                                    var motorRectangel = result.MixerSP.Children[2] as Avalonia.Controls.Shapes.Rectangle;
                                    if (motorLable.Foreground.ToString() == "#ff231f20")
                                    {
                                        motorLable.Foreground = Brush.Parse("#F9F9F9");
                                        motorRectangel.Fill = Brush.Parse("#F9F9F9");
                                    }
                                    else
                                    {
                                        motorLable.Foreground = Brush.Parse("#ff231f20");
                                        motorRectangel.Fill = Brush.Parse(PassiveColor);


                                    }
                                }


                            });
                        }
                        if (startMixerMotorFlashing == 0 && sendComMixerMotor == 1)
                        {
                            startMixerMotor = 1;
                            //turn the motor on and make the button stable
                            byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40004, 1);
                            _port.Write(requstFrame, 0, requstFrame.Length);

                            await Task.Delay(100);
                            byte[] response = new byte[256];
                            int bytesRead = _port.Read(response, 0, response.Length);
                            var dataToSend = (response[4] | (1 << 0));
                            requstFrame = await _modBusMaster.WriteSingleRegister(40004, (ushort)dataToSend);
                            _port.Write(requstFrame, 0, requstFrame.Length);
                            await Task.Delay(100);
                            response = new byte[256];
                            bytesRead = _port.Read(response, 0, response.Length);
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
                                    footerMsg.Text = "Temperature is OK,Mixer is on";
                                    if (comTankTemp < result._recipeTable.PouringGoal ||
                                            comFountainTemp < result._recipeTable.PouringGoal)
                                    {
                                        mixerSeconds = 0;
                                        //checkTMT_PMT = true;
                                        setMixerTimerOnce = true;

                                    }
                                    else
                                    {
                                        //checkTMT_PMT = true;
                                        setMixerTimerOnce = true;

                                    }

                                }

                            });
                            startMixerMotorFlashing = -1;
                            sendComMixerMotor = -1;
                        }

                        //Fountain Motor
                        if (checkFountainTMT_PMT)
                        {
                            Dispatcher.UIThread.Post(() =>
                            {
                                if (comTankTemp >= _machine.TankMaxHeat && comFountainTemp >= _machine.PumbMaxHeat)
                                {
                                    if (startFountainMotor != 1)
                                    {
                                        if (setFountainTimerOnce)
                                        {
                                            fountainTimer = new Timer(FountainTimer, null, 0, 1000);
                                            setFountainTimerOnce = false;
                                        }
                                    }


                                }
                                else
                                {
                                    if (startFountainMotor != 0)
                                    {
                                        sendComFountainMotor = 0;

                                    }
                                    startFountainMotorFlashing = 1;
                                }
                            });
                        }
                        if (!checkFountainTMT_PMT)
                        {
                            if (sendComFountainMotor == 0 && startFountainMotorFlashing == 0)
                            {
                                startFountainMotor = 0;
                                //turn the motor off and make the button stable
                                byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40004, 1);
                                _port.Write(requstFrame, 0, requstFrame.Length);

                                await Task.Delay(100);
                                byte[] response = new byte[256];
                                int bytesRead = _port.Read(response, 0, response.Length);
                                var dataToSend = (response[4] & ~(1 << 1));
                                requstFrame = await _modBusMaster.WriteSingleRegister(40004, (ushort)dataToSend);
                                _port.Write(requstFrame, 0, requstFrame.Length);
                                await Task.Delay(100);
                                response = new byte[256];
                                bytesRead = _port.Read(response, 0, response.Length);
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
                                        footerMsg.Text = "Fountain is OFF";
                                    }


                                });
                                sendComFountainMotor = -1;
                                startFountainMotorFlashing = -1;
                            }
                        }
                        if (startFountainMotorFlashing == 1)
                        {
                            if (sendComFountainMotor == 0)
                            {
                                startFountainMotor = 0;

                                //turn the motor off 
                                byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40004, 1);
                                _port.Write(requstFrame, 0, requstFrame.Length);

                                await Task.Delay(100);
                                byte[] response = new byte[256];
                                int bytesRead = _port.Read(response, 0, response.Length);
                                var dataToSend = (response[4] & ~(1 << 1));
                                requstFrame = await _modBusMaster.WriteSingleRegister(40004, (ushort)dataToSend);
                                _port.Write(requstFrame, 0, requstFrame.Length);
                                await Task.Delay(100);
                                response = new byte[256];
                                bytesRead = _port.Read(response, 0, response.Length);
                                Dispatcher.UIThread.Post(() =>
                                {
                                    footerMsg.Text = "waiting for target temperature";
                                });
                                //checkTMT_PMT = true;
                                sendComFountainMotor = -1;
                            }
                            Dispatcher.UIThread.Post(() =>
                            {
                                if (ContentArea.Content is Settings result)
                                {
                                    var fountainLable = result.FountainSP.Children[1] as Avalonia.Controls.Label;
                                    var fountainRectangel = result.FountainSP.Children[2] as Avalonia.Controls.Shapes.Rectangle;
                                    if (fountainLable.Foreground.ToString() == "#ff231f20")
                                    {
                                        fountainLable.Foreground = Brush.Parse("#F9F9F9");
                                        fountainRectangel.Fill = Brush.Parse("#F9F9F9");
                                    }
                                    else
                                    {
                                        fountainLable.Foreground = Brush.Parse("#ff231f20");
                                        fountainRectangel.Fill = Brush.Parse(PassiveColor);


                                    }
                                }


                            });
                        }
                        if (startFountainMotorFlashing == 0 && sendComFountainMotor == 1)
                        {
                            startFountainMotor = 1;
                            //turn the motor on and make the button stable
                            byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40004, 1);
                            _port.Write(requstFrame, 0, requstFrame.Length);

                            await Task.Delay(100);
                            byte[] response = new byte[256];
                            int bytesRead = _port.Read(response, 0, response.Length);
                            var dataToSend = (response[4] | (1 << 1));
                            requstFrame = await _modBusMaster.WriteSingleRegister(40004, (ushort)dataToSend);
                            _port.Write(requstFrame, 0, requstFrame.Length);
                            await Task.Delay(100);
                            response = new byte[256];
                            bytesRead = _port.Read(response, 0, response.Length);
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
                                    footerMsg.Text = "Temperature is OK,Fountain is on";
                                    if (comTankTemp < result._recipeTable.PouringGoal ||
                                            comFountainTemp < result._recipeTable.PouringGoal)
                                    {
                                        fountainSeconds = 0;
                                        setFountainTimerOnce = true;

                                    }
                                    else
                                    {
                                        setFountainTimerOnce = true;

                                    }

                                }

                            });
                            startFountainMotorFlashing = -1;
                            sendComFountainMotor = -1;
                        }

                        if (moldHeaterMotor == 0) // off MOLD HEATER
                        {
                            byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40002, 1);
                            _port.Write(requstFrame, 0, requstFrame.Length);

                            await Task.Delay(100);
                            byte[] response = new byte[256];
                            int bytesRead = _port.Read(response, 0, response.Length);
                            var dataToSend = (response[4] & ~(1 << 2));
                            requstFrame = await _modBusMaster.WriteSingleRegister(40002, (ushort)dataToSend);
                            _port.Write(requstFrame, 0, requstFrame.Length);
                            await Task.Delay(100);
                            response = new byte[256];
                            bytesRead = _port.Read(response, 0, response.Length);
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
                            moldHeaterMotor = -1;
                        }
                        else if (moldHeaterMotor == 1) // on MOLD HEATER
                        {
                            byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40002, 1);
                            _port.Write(requstFrame, 0, requstFrame.Length);

                            await Task.Delay(100);
                            byte[] response = new byte[256];
                            int bytesRead = _port.Read(response, 0, response.Length);
                            var dataToSend = (response[4] | (1 << 2));
                            requstFrame = await _modBusMaster.WriteSingleRegister(40002, (ushort)dataToSend);
                            _port.Write(requstFrame, 0, requstFrame.Length);
                            await Task.Delay(100);
                            response = new byte[256];
                            bytesRead = _port.Read(response, 0, response.Length);

                            Dispatcher.UIThread.Post(() =>
                            {
                                if (ContentArea.Content is Settings result)
                                {
                                    var StackPanel = result.moldHeaterBtn.Content as StackPanel;
                                    var Label = StackPanel.Children;
                                    var underLine = Label[2] as Avalonia.Controls.Shapes.Rectangle;
                                    var targetLable = Label[1] as Label;
                                    targetLable.Content = "ON";
                                    underLine.Fill = Brush.Parse("#B01262");
                                }
                            });

                            moldHeaterMotor = -1;
                        }
                        if (vibrationMotor == 0) // off VIBRATION
                        {
                            var vibrator = _mapping.Find(x => x.Name == "Vibrator");

                            if (vibrator != null)
                            {
                                byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(ushort.Parse(vibrator.Address), 1);
                                _port.Write(requstFrame, 0, requstFrame.Length);

                                await Task.Delay(100);
                                byte[] response = new byte[256];
                                int bytesRead = _port.Read(response, 0, response.Length);
                                var dataToSend = (response[4] & ~(1 << vibrator.BitNumbers[0]));

                                requstFrame = await _modBusMaster.WriteSingleRegister(ushort.Parse(vibrator.Address),
                                    (ushort)dataToSend);
                                _port.Write(requstFrame, 0, requstFrame.Length);
                                await Task.Delay(100);
                                response = new byte[256];
                                bytesRead = _port.Read(response, 0, response.Length);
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

                            vibrationMotor = -1;
                        }
                        else if (vibrationMotor == 1) // on VIBRATION
                        {
                            var vibrator = _mapping.Find(x => x.Name == "Vibrator");

                            if (vibrator != null)
                            {
                                byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(ushort.Parse(vibrator.Address), 1);
                                _port.Write(requstFrame, 0, requstFrame.Length);

                                await Task.Delay(100);
                                byte[] response = new byte[256];
                                int bytesRead = _port.Read(response, 0, response.Length);
                                var dataToSend = (response[4] | (1 << vibrator.BitNumbers[0]));

                                requstFrame = await _modBusMaster.WriteSingleRegister(ushort.Parse(vibrator.Address),
                                    (ushort)dataToSend);
                                _port.Write(requstFrame, 0, requstFrame.Length);
                                await Task.Delay(100);
                                response = new byte[256];
                                bytesRead = _port.Read(response, 0, response.Length);

                                Dispatcher.UIThread.Post(() =>
                                {
                                    if (ContentArea.Content is Settings result)
                                    {
                                        var StackPanel = result.vibrationBtn.Content as StackPanel;
                                        var Label = StackPanel.Children;
                                        var underLine = Label[2] as Avalonia.Controls.Shapes.Rectangle;
                                        var targetLable = Label[1] as Label;
                                        targetLable.Content = "ON";
                                        underLine.Fill = Brush.Parse("#B01262");
                                    }
                                });


                            }

                            vibrationMotor = -1;
                        }
                        if (vibHeaterMotor == 0) // off VIB. HEATER
                        {
                            byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40003, 1);
                            _port.Write(requstFrame, 0, requstFrame.Length);

                            await Task.Delay(100);
                            byte[] response = new byte[256];
                            int bytesRead = _port.Read(response, 0, response.Length);
                            var dataToSend = (response[4] & ~(1 << 0));
                            requstFrame = await _modBusMaster.WriteSingleRegister(40003, (ushort)dataToSend);
                            _port.Write(requstFrame, 0, requstFrame.Length);
                            await Task.Delay(100);
                            response = new byte[256];
                            bytesRead = _port.Read(response, 0, response.Length);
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
                            vibHeaterMotor = -1;
                        }
                        else if (vibHeaterMotor == 1) // on VIB. HEATER
                        {
                            byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40003, 1);
                            _port.Write(requstFrame, 0, requstFrame.Length);

                            await Task.Delay(100);
                            byte[] response = new byte[256];
                            int bytesRead = _port.Read(response, 0, response.Length);
                            var dataToSend = (response[4] | (1 << 0));
                            requstFrame = await _modBusMaster.WriteSingleRegister(40003, (ushort)dataToSend);
                            _port.Write(requstFrame, 0, requstFrame.Length);
                            await Task.Delay(100);
                            response = new byte[256];
                            bytesRead = _port.Read(response, 0, response.Length);

                            Dispatcher.UIThread.Post(() =>
                            {
                                if (ContentArea.Content is Settings result)
                                {
                                    var StackPanel = result.vibHeaterBtn.Content as StackPanel;
                                    var Label = StackPanel.Children;
                                    var underLine = Label[2] as Avalonia.Controls.Shapes.Rectangle;
                                    var targetLable = Label[1] as Label;
                                    targetLable.Content = "ON";
                                    underLine.Fill = Brush.Parse("#B01262");
                                }
                            });

                            vibHeaterMotor = -1;
                        }

                        if (PumbOn == 1)
                        {
                            if (pedalMotor == 0) // manual Pedal
                            {
                                //READING THE INPUTS REGISTER
                                var requstFrame = await _modBusMaster.ReadInputRegisters(30002, 1);
                                _port.Write(requstFrame, 0, requstFrame.Length);

                                await Task.Delay(100);
                                byte[] response = new byte[256];
                                int bytesRead = _port.Read(response, 0, response.Length);
                                if (pedalState != (response[4] & (1 << 0)))
                                {
                                    pedalState = (response[4] & (1 << 0));
                                    pedalStateChanged = 1;

                                }
                                else
                                {
                                    pedalStateChanged = 0;
                                }

                                // reading the HVO register
                                requstFrame = await _modBusMaster.ReadHoldingRegister(40002, 1);
                                _port.Write(requstFrame, 0, requstFrame.Length);
                                await Task.Delay(100);
                                var HVOresponse = new byte[256];
                                bytesRead = _port.Read(HVOresponse, 0, HVOresponse.Length);

                                if (pedalState == 0) // on
                                {
                                    if (pedalStateChanged == 1)
                                    {

                                        var dataToSend = (HVOresponse[4] | (1 << 4));
                                        requstFrame = await _modBusMaster.WriteSingleRegister(40002, (ushort)
                                           dataToSend);
                                        _port.Write(requstFrame, 0, requstFrame.Length);
                                        await Task.Delay(100);
                                        response = new byte[256];
                                        bytesRead = _port.Read(response, 0, response.Length);
                                    }


                                }
                                else if (pedalState == 1) // off
                                {
                                    if (pedalStateChanged == 1)
                                    {
                                        var dataToSend = (HVOresponse[4] & ~(1 << 4));
                                        requstFrame = await _modBusMaster.WriteSingleRegister(40002, (ushort)
                                            dataToSend);
                                        _port.Write(requstFrame, 0, requstFrame.Length);
                                        await Task.Delay(100);
                                        response = new byte[256];
                                        bytesRead = _port.Read(response, 0, response.Length);
                                    }

                                }


                            }
                            else if (pedalMotor == 1) // auto Pedal
                            {


                                if (pedalState == 0) // on
                                {
                                    byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40002, 1);
                                    _port.Write(requstFrame, 0, requstFrame.Length);

                                    await Task.Delay(100);
                                    byte[] response = new byte[256];
                                    int bytesRead = _port.Read(response, 0, response.Length);
                                    var dataToSend = (response[4] | (1 << 4));
                                    requstFrame = await _modBusMaster.WriteSingleRegister(40002, (ushort)dataToSend);
                                    _port.Write(requstFrame, 0, requstFrame.Length);
                                    await Task.Delay(100);
                                    response = new byte[256];
                                    bytesRead = _port.Read(response, 0, response.Length);
                                }
                                else if (pedalState == 1) // off
                                {
                                    byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40002, 1);
                                    _port.Write(requstFrame, 0, requstFrame.Length);

                                    await Task.Delay(100);
                                    byte[] response = new byte[256];
                                    int bytesRead = _port.Read(response, 0, response.Length);
                                    var dataToSend = (response[4] & ~(1 << 4));
                                    requstFrame = await _modBusMaster.WriteSingleRegister(40002, (ushort)dataToSend);
                                    _port.Write(requstFrame, 0, requstFrame.Length);
                                    await Task.Delay(100);
                                    response = new byte[256];
                                    bytesRead = _port.Read(response, 0, response.Length);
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
                            if (sendComTankTemp == 1)
                            {

                                sendComTankTemp = -1;
                            }
                            if (Heating == 1)
                            {
                                if (sendComHeating == 1)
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
                                    //send TMT to tank Bottom and Tank Wall and pmt to pumb and goal to fountain

                                    byte[] requstFrameTMT = await _modBusMaster.WriteMultipleRegisters(40005, [(ushort)_machine.TankMaxHeat, (ushort)_machine.TankMaxHeat, (ushort)_machine.PumbMaxHeat, (ushort)recipeHeatingGoal]
                                      );
                                    _port.Write(requstFrameTMT, 0, requstFrameTMT.Length);

                                    await Task.Delay(100);
                                    byte[] response = new byte[256];
                                    int bytesReadTMT = _port.Read(response, 0, response.Length);


                                    Dispatcher.UIThread.Post(async () =>
                                    {
                                        footerMsg.Text = "waiting Heating Temp";

                                    });
                                    sendComHeating = -1;

                                }
                                //reading the temp untill it reach the heating goal
                                byte[] requstFrame = await _modBusMaster.ReadInputRegisters(30012, 1);
                                _port.Write(requstFrame, 0, requstFrame.Length);

                                await Task.Delay(100);

                                byte[] Response = new byte[256];
                                int bytesRead = _port.Read(Response, 0, Response.Length);
                                Dispatcher.UIThread.Post(async () =>
                                {
                                    if (ContentArea.Content is Settings result)
                                    {
                                        if (Response[4] < result._recipeTable?.HeatingGoal + 0.5 &&
                                        Response[4] > result._recipeTable?.HeatingGoal - 0.5)
                                        {
                                            if (setHeatingTimerOnce == 1)
                                            {
                                                heatingTimer = new Timer(HeatingTimer, null, 0, 1000);
                                                setHeatingTimerOnce = -1;
                                            }
                                        }
                                    }
                                });

                            }
                            if (cooling == 1)
                            {
                                if (sendComCooling == 1)
                                {
                                    //send TMT to tank Bottom and Tank Wall and pmt to pumb and goal to fountain

                                    byte[] requstFrameTMT = await _modBusMaster.WriteMultipleRegisters(40005, [0, 0, (int)Program.pouringMinTemp, (int)recipeCoolingGoal]
                                      );

                                    //byte[] requstFrameTMT = await _modBusMaster.WriteMultipleRegisters(40005, [(int)Program.pouringMinTemp,]
                                    //  );
                                    _port.Write(requstFrameTMT, 0, requstFrameTMT.Length);

                                    await Task.Delay(100);
                                    byte[] response = new byte[256];
                                    int bytesReadTMT = _port.Read(response, 0, response.Length);

                                    sendComCooling = -1;
                                    Dispatcher.UIThread.Post(async () =>
                                    {
                                        footerMsg.Text = "waiting Cooling Temp";
                                    });

                                }
                                //reading the temp untill it reach the heating goal
                                byte[] requstFrame = await _modBusMaster.ReadInputRegisters(30012, 1);
                                _port.Write(requstFrame, 0, requstFrame.Length);

                                await Task.Delay(100);

                                byte[] Response = new byte[256];
                                int bytesRead = _port.Read(Response, 0, Response.Length);
                                Dispatcher.UIThread.Post(async () =>
                                {

                                    if (ContentArea.Content is Settings result)
                                    {
                                        if (Response[4] < result._recipeTable?.CoolingGoal + 0.5 &&
                                        Response[4] > result._recipeTable?.CoolingGoal - 0.5)
                                        {
                                            if (setCoolingTimerOnce == 1)
                                            {
                                                coolingTimer = new Timer(CoolingTimer, null, 0, 1000);
                                                setCoolingTimerOnce = -1;
                                            }
                                        }
                                    }
                                });

                            }
                            if (pouring == 1)
                            {
                                if (sendComPouring == 1)
                                {
                                    //send TMT to tank Bottom and Tank Wall and pmt to pumb and goal to fountain

                                    byte[] requstFrameTMT = await _modBusMaster.WriteMultipleRegisters(40005, [(ushort)_machine.TankMaxHeat, (ushort)_machine.TankMaxHeat, (ushort)_machine.PumbMaxHeat, (ushort)recipePouringGoal]
                                      );
                                    _port.Write(requstFrameTMT, 0, requstFrameTMT.Length);

                                    await Task.Delay(100);
                                    byte[] response = new byte[256];
                                    int bytesReadTMT = _port.Read(response, 0, response.Length);

                                    sendComPouring = -1;
                                    Dispatcher.UIThread.Post(async () =>
                                    {
                                        footerMsg.Text = "waiting Pouring Temp";

                                    });

                                }
                                //reading the temp untill it reach the heating goal
                                byte[] requstFrame = await _modBusMaster.ReadInputRegisters(30012, 1);
                                _port.Write(requstFrame, 0, requstFrame.Length);

                                await Task.Delay(100);

                                byte[] Response = new byte[256];
                                int bytesRead = _port.Read(Response, 0, Response.Length);
                                Dispatcher.UIThread.Post(async () =>
                                {

                                    if (ContentArea.Content is Settings result)
                                    {
                                        if (Response[4] < result._recipeTable?.PouringGoal + 0.5 &&
                                        Response[4] > result._recipeTable?.PouringGoal - 0.5)
                                        {
                                            if (setPouringTimerOnce == 1)
                                            {
                                                pouringTimer = new Timer(PouringTimer, null, 0, 1000);
                                                setPouringTimerOnce = -1;
                                            }
                                        }
                                    }
                                });

                            }

                        }

                    }
                    finally
                    {

                    }



                }
                // Find the port name corresponding to this serial number





                //Thread.Sleep(500); // Check every 1 seconds
            }
        }

        static void ConnectToSerialPort(string portName)
        {
            int baudRate = 115200;  // Adjust the baud rate according to your device

            try
            {
                _port = new SerialPort(portName, baudRate);
                _port.Parity = Parity.None;
                _port.StopBits = StopBits.One;
                _port.DataBits = 8;
                _port.Handshake = Handshake.None;

                // Open the serial port
                if (_port != null && _port.IsOpen)
                {
                    _port.Close();
                    Console.WriteLine("Closing an already open port.");
                }
                _port.Open();


                    Console.WriteLine($"Connected to {portName} at {baudRate} baud.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error connecting to port {portName}: {ex.Message}");
            }
        }

        static string FindPortBySerialNumber(string serialNumber)
        {
            // Get all available serial ports
            string[] ports = SerialPort.GetPortNames();

            foreach (string port in ports)
            {
                try
                {
                    // Run 'udevadm' to get details about the port
                    string udevOutput = RunShellCommand($"udevadm info -q all -n {port}");

                    // Check if the serial number matches
                    if (udevOutput.Contains($"ID_SERIAL_SHORT={serialNumber}"))
                    {
                        // Match found, return the port name
                        return port;
                    }
                }
                catch (Exception ex)
                {
                    _port = null;

                    Console.WriteLine($"Error checking port {port}: {ex.Message}");
                }
            }
            _port = null;

            return null;  // No match found
        }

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



        //Main Window Functions
        private void HomeTraclBtn(object? sender, RoutedEventArgs e)
        {
            if (ContentArea.Content is Settings result)
            {
                result.DeletePopupOverlay.IsVisible = true;
                result.DeletePopupOverlay.Tag = "home";

            }
            else
            {
                resetAll();
                this.UserName.Content = "Select User";
                footerMsg.Text = "";
                ContentArea.Content = new Home(this);
            }
          

        }
        private void DiagnosticsBtn(object? sender, RoutedEventArgs e)
        {
            resetAll();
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
                resetAll();
                footerMsg.Text = "";
                ContentArea.Content = new Recipe(this, Program.currentUser);
            }
        

        }
        private void SettingTrackBtn(object? sender, RoutedEventArgs e)
        {
            resetAll();
            footerMsg.Text = "";
            ContentArea.Content = new Admin(this, Program.currentUser);

        }
        private void SoftwareBtn(object? sender, RoutedEventArgs e)
        {
            resetAll();
            footerMsg.Text = "";
            ContentArea.Content = new AdvanceSettings();

        }

        private async void PreHeatingClick(object? sender, RoutedEventArgs e)
        {
            if (ContentArea.Content is Settings result)
            {
                if (result.recipeSettings.IsEnabled)
                {
                    startPreHeating = 1;
                    writingMaxTemp = 1;
                    isFlashPreHeating = true;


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
                if (mixerTimer!=null)
                {
                    mixerTimer.Change(Timeout.Infinite, Timeout.Infinite);
                }

            }
        }
        private  void MixerTimer(object state)
        {
            Dispatcher.UIThread.Post(() => 
            {
                if (comTankTemp >= _machine.TankMaxHeat && comFountainTemp >= _machine.PumbMaxHeat)
                {
                    mixerSeconds++;
                }
                else
                {

                    mixerTimer.Change(Timeout.Infinite, Timeout.Infinite);

                }
                if (mixerSeconds<=_machine.MixerDelay)
                {
                    footerMsg.Text = mixerSeconds.ToString();

                }
                if (mixerSeconds >= _machine.MixerDelay)
                {
                    // Stop the timer after 15 seconds
                    mixerTimer.Change(Timeout.Infinite, Timeout.Infinite);
                    startMixerMotorFlashing = 0;
                    sendComMixerMotor = 1;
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
                if (fountainTimer!=null)
                {
                    fountainTimer.Change(Timeout.Infinite, Timeout.Infinite);
                }

            }
        }
        private void FountainTimer(object state)
        {
            Dispatcher.UIThread.Post(() => 
            {
                if (comTankTemp >= _machine.TankMaxHeat && comFountainTemp >= _machine.PumbMaxHeat)
                {
                    fountainSeconds++;
                }
                else
                {
                    fountainTimer.Change(Timeout.Infinite, Timeout.Infinite);
                }
                if (fountainSeconds<=_machine.PumbDelay)
                {
                    footerMsg.Text = fountainSeconds.ToString();
                }
                if (fountainSeconds >= _machine.PumbDelay)
                {
                    // Stop the timer after 15 seconds
                    fountainTimer.Change(Timeout.Infinite, Timeout.Infinite);
                    startFountainMotorFlashing = 0;
                    sendComFountainMotor = 1;
                }

            });


        }
         private void HeatingTimer(object state)
        {
            Dispatcher.UIThread.Post(()=>
            {
                if (comFountainTemp >= recipeHeatingGoal)
                {
                    heatingSeconds++;
                }
                else
                {
                    heatingSeconds = 0;
                    //heatingTimer.Change(Timeout.Infinite, Timeout.Infinite);

                }
                if (heatingSeconds <= _machine.HeatingDelay)
                {
                    footerMsg.Text = heatingSeconds.ToString();

                }



                if (heatingSeconds >= _machine.HeatingDelay)
                {
                    // Stop the timer after 15 seconds
                    heatingTimer.Change(Timeout.Infinite, Timeout.Infinite);
                    startRecipe = 1;
                    cooling = 1;
                    sendComCooling = 1;
                    setCoolingTimerOnce = 1;
                    Heating = -1;
                }
            });
          
        }

        private void CoolingTimer(object state)
        {
            Dispatcher.UIThread.Post(() => 
            {
                if (comFountainTemp >= recipeCoolingGoal)
                {
                    coolingSeconds++;
                }
                else
                {

                    coolingTimer.Change(Timeout.Infinite, Timeout.Infinite);

                }
                if (coolingSeconds<=_machine.CoolingDelay)
                {
                    footerMsg.Text = coolingSeconds.ToString();

                }
                if (coolingSeconds >= _machine.CoolingDelay)
                {
                    // Stop the timer after 15 seconds
                    coolingTimer.Change(Timeout.Infinite, Timeout.Infinite);
                    pouring = 1;
                    sendComPouring = 1;
                    setPouringTimerOnce = 1;
                    cooling = -1;
                }

            });
           


        }
         private void PouringTimer(object state)
        {
            object _lock = new();
            lock (_lock) 
            {
                Dispatcher.UIThread.Post(() =>
                {
                    if (comFountainTemp >= recipePouringGoal)
                    {
                        pouringSeconds++;
                    }
                    else
                    {

                        pouringTimer.Change(Timeout.Infinite, Timeout.Infinite);

                    }
                    if (pouringSeconds <= _machine.PouringDelay)
                    {
                        footerMsg.Text = pouringSeconds.ToString();

                    }
                    if (pouringSeconds >= _machine.PouringDelay)
                    {
                        // Stop the timer after 15 seconds
                        pouringTimer.Change(Timeout.Infinite, Timeout.Infinite);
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
                                footerMsg.Text = "start Pumbing";
                            }

                        });


                    }

                });

            }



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
                        footerMsg.Text = "pedal off:"+pedalOffSeconds.ToString();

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
                        footerMsg.Text ="pedal 0n:"+ pedalOnSeconds.ToString();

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
        
            if (startRecipe==0)
            {
                if (ContentArea.Content is Settings result)
                {
                    recipeHeatingGoal = result._recipeTable.HeatingGoal;
                    recipeCoolingGoal = result._recipeTable.CoolingGoal;
                    recipePouringGoal = result._recipeTable.PouringGoal;
                }
                if (comFountainTemp>recipeHeatingGoal)
                {
                    heatingTimer = new Timer(HeatingTimer, null, 0, 1000);
                    startRecipe = 1;

                }
                else
                {
                    startRecipe = 1;
                    sendComTankTemp = 1;
                    Heating = 1;
                    sendComHeating = 1;
                    setHeatingTimerOnce = 1;
                }
        
            }
            else if (startRecipe==1)
            {
                startRecipe = 0;
                PumbOn = -1;
                pedalMotor = -1;
                if (heatingTimer!=null)
                {
                    heatingTimer.Change(Timeout.Infinite, Timeout.Infinite);
                    heatingSeconds = 0;
                }
               
            }
        }
        public void resetAll() 
        {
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
            mixerSeconds = 0;
            setMixerTimerOnce = false;
            checkMixerTMT_PMT = false;
            isMixerMotorOn = false;
            startMixerMotor = -1;
            startMixerMotorFlashing = -1;
            sendComMixerMotor = -1;
            //Fountain Motor
            fountainSeconds = 0;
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
                    Content = new StackPanel
                    {
                        Children =
                {
                    new TextBlock { Text = message, Margin = new Thickness(10), HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center },
                    new Button { Content = "OK", Margin = new Thickness(10), HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center }
                }
                    }
                };

                var button = (Button)((StackPanel)dialog.Content).Children[1];
                button.Click += (s, e) => dialog.Close();

                await dialog.ShowDialog(owner);
            }
        }


    }
}