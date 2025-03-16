using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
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
        MachineTable _machine = new MachineTable();
        public static SerialPort _port { get; set; }
        private static Thread monitorThread;
        private static bool isRunning = true;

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
        public int heatingSeconds { get; set; }
        //phase 2 cooling
        public int cooling { get; set; } = -1;
        public int sendComCooling { get; set; } = -1;
        public int setCoolingTimerOnce { get; set; } = -1;
        public Timer coolingTimer;
        public int coolingSeconds { get; set; }

        //phase 3 pouring
        public int pouring { get; set; } = -1;
        public int sendComPouring { get; set; } = -1;
        public int setPouringTimerOnce { get; set; } = -1;
        public Timer pouringTimer;
        public int pouringSeconds { get; set; }

        //start the pumb
        public int PumbOn { get; set; } = -1;
        public Timer pedalOnTimer;
        public Timer pedalOffTimer;
        public int pedalSeconds { get; set; } = 0;
        // 1 turn off ,0 turn on
        public int setPedalTimerOnce { get; set; } =-1  ;



        public MainWindow()
        {
            InitializeComponent();
            _machine=_machine.ReadMachine();

            monitorThread = new Thread(MonitorPortsLoop) { IsBackground = true };
            monitorThread.Start();

            ContentArea.Content = new Home(this);
        }
  
        //Connecting to Serial Port Functions
        //            Linux OP
        //private  void MonitorPortsLoop()
        // {

        //     string targetSerialNumber = "0001";  // Replace with the correct serial number

        //     while (isRunning)
        //     {
        //         string targetPort = FindPortBySerialNumber(targetSerialNumber);

        //         if (_port == null)
        //         {

        //             if (string.IsNullOrEmpty(targetPort))
        //             {
        //                 Dispatcher.UIThread.Post(() =>
        //                 {
        //                     greenLight.IsVisible = false;
        //                     redLight.IsVisible = true;
        //                 });
        //                 Console.WriteLine("Device with the specified serial number was not found.");
        //             }

        //             else
        //             {
        //                 Console.WriteLine($"Device found on port: {targetPort}");

        //                 // Connect to the found device
        //                 ConnectToSerialPort(targetPort);
        //                 Dispatcher.UIThread.Post(() =>
        //                 {
        //                     redLight.IsVisible = false;
        //                     greenLight.IsVisible = true;

        //                     ErrorMessage.Text = DateTime.Now.ToString();
        //                     ErrorMessage.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right;
        //                     var stackPanel = ErrorMessage.Parent as StackPanel;
        //                     stackPanel.Background = Avalonia.Media.Brushes.WhiteSmoke;
        //                     ErrorMessage.Foreground = Avalonia.Media.Brushes.Black;
        //                 });


        //             }
        //         }
        //         // Find the port name corresponding to this serial number



        //         Thread.Sleep(2000); // Check every 1 seconds
        //     }
        // }

        //Windows OP
        private async void MonitorPortsLoop()
        {
            int i = 0;
            string targetSerialNumber = "0001";  // Replace with the correct serial number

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

                        if (isReadingTemp)
                        {
                            _port.DiscardOutBuffer();
                            _port.DiscardInBuffer();
                            byte[] requstFrame = await _modBusMaster.ReadInputRegisters(30009, 1);
                            _port.Write(requstFrame, 0, requstFrame.Length);

                            await Task.Delay(300);

                            // Buffer for the response (modbus slave response size can vary)
                            byte[] tankeResponse = new byte[256];
                            int bytesRead =_port.Read(tankeResponse, 0, tankeResponse.Length);

                            requstFrame = await _modBusMaster.ReadInputRegisters(30011, 1);
                            _port.Write(requstFrame, 0, requstFrame.Length);

                            await Task.Delay(300);

                            // Buffer for the response (modbus slave response size can vary)
                            var  fountainResponse = new byte[256];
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

                                await Task.Delay(300);
                                byte[] response = new byte[256];
                                int bytesRead = _port.Read(response, 0, response.Length);
                                requstFrame = await _modBusMaster.WriteSingleRegister(40006, (ushort)_machine.PumbMaxHeat);
                                _port.Write(requstFrame, 0, requstFrame.Length);
                                await Task.Delay(300);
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

                                await Task.Delay(300);
                                byte[] response = new byte[256];
                                int bytesRead = _port.Read(response, 0, response.Length);

                                requstFrame = await _modBusMaster.WriteSingleRegister(40006, 0);
                                _port.Write(requstFrame, 0, requstFrame.Length);
                                await Task.Delay(300);
                                response = new byte[256];
                                 bytesRead = _port.Read(response, 0, response.Length);
                                //_port.DiscardInBuffer();
                                Dispatcher.UIThread.Post(() =>
                                {
                                    if (ContentArea.Content is Settings result)
                                    {
                                        result.recipeSettings.IsEnabled = true;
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
                                    sendComMixerMotor = 0;
                                    startMixerMotorFlashing = 1;
                                }
                            });
                        }
                        if (!checkMixerTMT_PMT)
                        {
                            if (sendComMixerMotor==0 && startMixerMotorFlashing==0)
                            {
                                startMixerMotor = 0;
                                //turn the motor off and make the button stable
                                byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40004, 1);
                                _port.Write(requstFrame, 0, requstFrame.Length);

                                await Task.Delay(300);
                                byte[] response = new byte[256];
                                int bytesRead = _port.Read(response, 0, response.Length);
                                var dataToSend = (response[4] & ~(1 << 0));
                                requstFrame = await _modBusMaster.WriteSingleRegister(40004,(ushort) dataToSend);
                                _port.Write(requstFrame, 0, requstFrame.Length);
                                await Task.Delay(300);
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
                                        motorLable.Foreground = Brush.Parse("#231F20");
                                        motorRectangel.Fill = Brush.Parse(PassiveColor);
                                        footerMsg.Text = "Mixer is OFF";
                                    }


                                });
                                sendComMixerMotor = -1;
                                startMixerMotorFlashing = -1;
                            }
                        }
                        if (startMixerMotorFlashing ==1)
                        {
                            if (sendComMixerMotor==0)
                            {
                                startMixerMotor = 0;

                                //turn the motor off 
                                byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40004, 1);
                                _port.Write(requstFrame, 0, requstFrame.Length);

                                await Task.Delay(300);
                                byte[] response = new byte[256];
                                int bytesRead = _port.Read(response, 0, response.Length);
                                var dataToSend = (response[4] & ~(1 << 0));
                                requstFrame = await _modBusMaster.WriteSingleRegister(40004, (ushort)dataToSend);
                                _port.Write(requstFrame, 0, requstFrame.Length);
                                await Task.Delay(300);
                                response = new byte[256];
                                bytesRead = _port.Read(response, 0, response.Length);
                                Dispatcher.UIThread.Post(() =>
                                {
                                    footerMsg.Text = "waiting for target temperature";
                                });
                                //checkTMT_PMT = true;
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
                        if (startMixerMotorFlashing ==0 && sendComMixerMotor==1)
                        {
                            startMixerMotor = 1;
                            //turn the motor on and make the button stable
                            byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40004, 1);
                            _port.Write(requstFrame, 0, requstFrame.Length);

                            await Task.Delay(300);
                            byte[] response = new byte[256];
                            int bytesRead = _port.Read(response, 0, response.Length);
                            var dataToSend = (response[4] | (1 << 0));
                            requstFrame = await _modBusMaster.WriteSingleRegister(40004, (ushort)dataToSend);
                            _port.Write(requstFrame, 0, requstFrame.Length);
                            await Task.Delay(300);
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
                                    sendComFountainMotor = 0;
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

                                await Task.Delay(300);
                                byte[] response = new byte[256];
                                int bytesRead = _port.Read(response, 0, response.Length);
                                var dataToSend = (response[4] & ~(1 << 1));
                                requstFrame = await _modBusMaster.WriteSingleRegister(40004, (ushort)dataToSend);
                                _port.Write(requstFrame, 0, requstFrame.Length);
                                await Task.Delay(300);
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
                                        fontainRectangel.Fill = Brush.Parse(PassiveColor);
                                        fontainRectangel.Fill = Brush.Parse("#231F20");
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

                                await Task.Delay(300);
                                byte[] response = new byte[256];
                                int bytesRead = _port.Read(response, 0, response.Length);
                                var dataToSend = (response[4] & ~(1 << 1));
                                requstFrame = await _modBusMaster.WriteSingleRegister(40004, (ushort)dataToSend);
                                _port.Write(requstFrame, 0, requstFrame.Length);
                                await Task.Delay(300);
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

                            await Task.Delay(300);
                            byte[] response = new byte[256];
                            int bytesRead = _port.Read(response, 0, response.Length);
                            var dataToSend = (response[4] | (1 << 1));
                            requstFrame = await _modBusMaster.WriteSingleRegister(40004, (ushort)dataToSend);
                            _port.Write(requstFrame, 0, requstFrame.Length);
                            await Task.Delay(300);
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

                        if (moldHeaterMotor==0) // off MOLD HEATER
                        {
                            byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40002, 1);
                            _port.Write(requstFrame, 0, requstFrame.Length);

                            await Task.Delay(300);
                            byte[] response = new byte[256];
                            int bytesRead = _port.Read(response, 0, response.Length);
                            var dataToSend = (response[4] & ~(1 << 2));
                            requstFrame = await _modBusMaster.WriteSingleRegister(40002, (ushort)dataToSend);
                            _port.Write(requstFrame, 0, requstFrame.Length);
                            await Task.Delay(300);
                            response = new byte[256];
                            bytesRead = _port.Read(response, 0, response.Length);
                            moldHeaterMotor = -1;
                        }
                        else if (moldHeaterMotor ==1) // on MOLD HEATER
                        {
                            byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40002, 1);
                            _port.Write(requstFrame, 0, requstFrame.Length);

                            await Task.Delay(300);
                            byte[] response = new byte[256];
                            int bytesRead = _port.Read(response, 0, response.Length);
                            var dataToSend = (response[4] | (1 << 2));
                            requstFrame = await _modBusMaster.WriteSingleRegister(40002, (ushort)dataToSend);
                            _port.Write(requstFrame, 0, requstFrame.Length);
                            await Task.Delay(300);
                            response = new byte[256];
                            bytesRead = _port.Read(response, 0, response.Length);
                            moldHeaterMotor = -1;
                        }
                        if (vibrationMotor == 0) // off VIBRATION
                        {
                            byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40002, 1);
                            _port.Write(requstFrame, 0, requstFrame.Length);

                            await Task.Delay(300);
                            byte[] response = new byte[256];
                            int bytesRead = _port.Read(response, 0, response.Length);
                            var dataToSend = (response[4] & ~(1 << 3));
                            requstFrame = await _modBusMaster.WriteSingleRegister(40002, (ushort)dataToSend);
                            _port.Write(requstFrame, 0, requstFrame.Length);
                            await Task.Delay(300);
                            response = new byte[256];
                            bytesRead = _port.Read(response, 0, response.Length);
                            vibrationMotor = -1;
                        }
                        else if (vibrationMotor == 1) // on VIBRATION
                        {
                            byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40002, 1);
                            _port.Write(requstFrame, 0, requstFrame.Length);

                            await Task.Delay(300);
                            byte[] response = new byte[256];
                            int bytesRead = _port.Read(response, 0, response.Length);
                            var dataToSend = (response[4] | (1 << 3))|(response[4] | (1 << 5));
                            requstFrame = await _modBusMaster.WriteSingleRegister(40002, (ushort)dataToSend);
                            _port.Write(requstFrame, 0, requstFrame.Length);
                            await Task.Delay(300);
                            response = new byte[256];
                            bytesRead = _port.Read(response, 0, response.Length);
                            vibrationMotor = -1;
                        }
                        if (vibHeaterMotor == 0) // off VIB. HEATER
                        {
                            byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40003, 1);
                            _port.Write(requstFrame, 0, requstFrame.Length);

                            await Task.Delay(300);
                            byte[] response = new byte[256];
                            int bytesRead = _port.Read(response, 0, response.Length);
                            var dataToSend = (response[4] & ~(1 << 0));
                            requstFrame = await _modBusMaster.WriteSingleRegister(40003, (ushort)dataToSend);
                            _port.Write(requstFrame, 0, requstFrame.Length);
                            await Task.Delay(300);
                            response = new byte[256];
                            bytesRead = _port.Read(response, 0, response.Length);
                            vibHeaterMotor = -1;
                        }
                        else if (vibHeaterMotor == 1) // on VIB. HEATER
                        {
                            byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40003, 1);
                            _port.Write(requstFrame, 0, requstFrame.Length);

                            await Task.Delay(300);
                            byte[] response = new byte[256];
                            int bytesRead = _port.Read(response, 0, response.Length);
                            var dataToSend = (response[4] | (1 << 0));
                            requstFrame = await _modBusMaster.WriteSingleRegister(40003, (ushort)dataToSend);
                            _port.Write(requstFrame, 0, requstFrame.Length);
                            await Task.Delay(300);
                            response = new byte[256];
                            bytesRead = _port.Read(response, 0, response.Length);
                            vibHeaterMotor = -1;
                        }

                        if (PumbOn==1)
                        {
                            if (pedalMotor == 0) // manual Pedal
                            {
                                //READING THE INPUTS REGISTER
                                var requstFrame = await _modBusMaster.ReadInputRegisters(30002, 1);
                                _port.Write(requstFrame, 0, requstFrame.Length);

                                await Task.Delay(300);
                                byte[] response = new byte[256];
                                int bytesRead = _port.Read(response, 0, response.Length);
                                if (pedalState!= (response[4] & (1 << 0)))
                                {
                                    pedalState = (response[4] & (1 << 0));
                                    pedalStateChanged = 1;

                                }
                                else
                                {
                                    pedalStateChanged = 0;
                                }
                                await Task.Delay(300);
                                // reading the HVO register
                                requstFrame = await _modBusMaster.ReadHoldingRegister(40002, 1);
                                _port.Write(requstFrame, 0, requstFrame.Length);

                                var HVOresponse = new byte[256];
                                bytesRead = _port.Read(HVOresponse, 0, HVOresponse.Length);

                                if (pedalState == 0) // on
                                {
                                    if (pedalStateChanged==1)
                                    {
                                        var dataToSend = (HVOresponse[4] | (1 << 4));
                                        requstFrame = await _modBusMaster.WriteSingleRegister(40002, (ushort)
                                           dataToSend);
                                        _port.Write(requstFrame, 0, requstFrame.Length);
                                        await Task.Delay(300);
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
                                        await Task.Delay(300);
                                        response = new byte[256];
                                        bytesRead = _port.Read(response, 0, response.Length);
                                    }
                              
                                }


                            }
                            else if (pedalMotor == 1) // auto Pedal
                            {
                               

                                if (pedalState==0) // on
                                {
                                    byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40002, 1);
                                    _port.Write(requstFrame, 0, requstFrame.Length);

                                    await Task.Delay(300);
                                    byte[] response = new byte[256];
                                    int bytesRead = _port.Read(response, 0, response.Length);
                                    var dataToSend = (response[4] | (1 << 4));
                                    requstFrame = await _modBusMaster.WriteSingleRegister(40002, (ushort)dataToSend);
                                    _port.Write(requstFrame, 0, requstFrame.Length);
                                    await Task.Delay(300);
                                    response = new byte[256];
                                    bytesRead = _port.Read(response, 0, response.Length);
                                }
                                else if (pedalState==1) // off
                                {
                                    byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(40002, 1);
                                    _port.Write(requstFrame, 0, requstFrame.Length);

                                    await Task.Delay(300);
                                    byte[] response = new byte[256];
                                    int bytesRead = _port.Read(response, 0, response.Length);
                                    var dataToSend = (response[4] & ~(1 << 4));
                                    requstFrame = await _modBusMaster.WriteSingleRegister(40002, (ushort)dataToSend);
                                    _port.Write(requstFrame, 0, requstFrame.Length);
                                    await Task.Delay(300);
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
                        if (startRecipe==1)
                        {
                            if (sendComTankTemp==1)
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
                                byte[] requstFrame = await _modBusMaster.WriteSingleRegister(40005, (ushort)
                                  _machine.TankMaxHeat);
                                _port.Write(requstFrame, 0, requstFrame.Length);

                                await Task.Delay(300);
                                byte[] response = new byte[256];
                                int bytesRead = _port.Read(response, 0, response.Length);
                                sendComTankTemp = -1;
                            }
                            if (Heating == 1)
                            {
                                if (sendComHeating == 1)
                                {
                                    byte[] requstHeatingFrame = await _modBusMaster.WriteSingleRegister(40007, (ushort)
                                           recipeHeatingGoal);
                                    _port.Write(requstHeatingFrame, 0, requstHeatingFrame.Length);

                                    await Task.Delay(300);
                                    byte[] response = new byte[256];
                                    int bytesHeatingRead = _port.Read(response, 0, response.Length);
                                    sendComHeating = -1;
                                    Dispatcher.UIThread.Post(async () =>
                                    {
                                        footerMsg.Text = "waiting Heating Temp";

                                    });

                                }
                                //reading the temp untill it reach the heating goal
                                byte[] requstFrame = await _modBusMaster.ReadInputRegisters(30011, 1);
                                _port.Write(requstFrame, 0, requstFrame.Length);

                                await Task.Delay(300);

                                byte[] Response = new byte[256];
                                int bytesRead = _port.Read(Response, 0, Response.Length);
                                Dispatcher.UIThread.Post(async () =>
                                {
                                    if (ContentArea.Content is Settings result)
                                    {
                                        if (Response[4] == result._recipeTable?.HeatingGoal)
                                        {
                                            if (setHeatingTimerOnce==1)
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
                                    byte[] requstCoolingFrame = await _modBusMaster.WriteSingleRegister(40007, (ushort)
                                           recipeCoolingGoal);
                                    _port.Write(requstCoolingFrame, 0, requstCoolingFrame.Length);

                                    await Task.Delay(300);
                                    byte[] response = new byte[256];
                                    int bytesCoolingRead = _port.Read(response, 0, response.Length);
                                    sendComCooling = -1;
                                    Dispatcher.UIThread.Post(async () =>
                                    {
                                        footerMsg.Text = "waiting Cooling Temp";
                                    });

                                }
                                //reading the temp untill it reach the heating goal
                                byte[] requstFrame = await _modBusMaster.ReadInputRegisters(30011, 1);
                                _port.Write(requstFrame, 0, requstFrame.Length);

                                await Task.Delay(300);

                                byte[] Response = new byte[256];
                                int bytesRead = _port.Read(Response, 0, Response.Length);
                                Dispatcher.UIThread.Post(async () =>
                                {

                                    if (ContentArea.Content is Settings result)
                                    {
                                        if (Response[4] == result._recipeTable?.CoolingGoal)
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
                                    byte[] requstPouringFrame = await _modBusMaster.WriteSingleRegister(40007, (ushort)
                                           recipePouringGoal);
                                    _port.Write(requstPouringFrame, 0, requstPouringFrame.Length);

                                    await Task.Delay(300);
                                    byte[] response = new byte[256];
                                    int bytesPouringRead = _port.Read(response, 0, response.Length);
                                    sendComPouring = -1;
                                    Dispatcher.UIThread.Post(async () =>
                                    {
                                        footerMsg.Text = "waiting Pouring Temp";

                                    });

                                }
                                //reading the temp untill it reach the heating goal
                                byte[] requstFrame = await _modBusMaster.ReadInputRegisters(30011, 1);
                                _port.Write(requstFrame, 0, requstFrame.Length);

                                await Task.Delay(300);

                                byte[] Response = new byte[256];
                                int bytesRead = _port.Read(Response, 0, Response.Length);
                                Dispatcher.UIThread.Post(async () =>
                                {

                                    if (ContentArea.Content is Settings result)
                                    {
                                        if (Response[4] == result._recipeTable?.PouringGoal)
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





                Thread.Sleep(500); // Check every 1 seconds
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
            resetAll();
            this.UserName.Content = "Select User";
            ContentArea.Content = new Home(this);

        }
        private void DiagnosticsBtn(object? sender, RoutedEventArgs e)
        {
            resetAll();

            ContentArea.Content = new Diagnostics(this);

        }
        private void RecipeSelTrackBtn(object? sender, RoutedEventArgs e)
        {
            resetAll();

            ContentArea.Content = new Recipe(this, Program.currentUser);

        }
        private void SettingTrackBtn(object? sender, RoutedEventArgs e)
        {
            resetAll();

            ContentArea.Content = new Admin(this, Program.currentUser);

        }
        private void SoftwareBtn(object? sender, RoutedEventArgs e)
        {
            resetAll();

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
            }    
        }
        private  void MixerTimer(object state)
        {
            if (comTankTemp >= _machine.TankMaxHeat && comFountainTemp >= _machine.PumbMaxHeat)
            {
                mixerSeconds++;
            }
            else
            {
               
                mixerTimer.Change(Timeout.Infinite, Timeout.Infinite);

            }
            Dispatcher.UIThread.Invoke(() => {
                footerMsg.Text = mixerSeconds.ToString();

            });


            if (mixerSeconds >= _machine.MixerDelay)
            {
                // Stop the timer after 15 seconds
                mixerTimer.Change(Timeout.Infinite, Timeout.Infinite);
                startMixerMotorFlashing = 0;
                sendComMixerMotor = 1;
            }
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
            }
        }
        private void FountainTimer(object state)
        {
            if (comTankTemp >= _machine.TankMaxHeat && comFountainTemp >= _machine.PumbMaxHeat)
            {
                fountainSeconds++;
            }
            else
            {

                fountainTimer.Change(Timeout.Infinite, Timeout.Infinite);

            }
            Dispatcher.UIThread.Invoke(() => {
                footerMsg.Text = fountainSeconds.ToString();

            });


            if (fountainSeconds >= _machine.PumbDelay)
            {
                // Stop the timer after 15 seconds
                fountainTimer.Change(Timeout.Infinite, Timeout.Infinite);
                startFountainMotorFlashing = 0;
                sendComFountainMotor = 1;
            }
        }
         private void HeatingTimer(object state)
        {
            if (comFountainTemp >= recipeHeatingGoal )
            {
                heatingSeconds++;
            }
            else
            {
                heatingSeconds = 0;
                //heatingTimer.Change(Timeout.Infinite, Timeout.Infinite);

            }
            Dispatcher.UIThread.Invoke(() => {
                footerMsg.Text = heatingSeconds.ToString();

            });


            if (heatingSeconds >= _machine.HeatingDelay)
            {
                // Stop the timer after 15 seconds
                heatingTimer.Change(Timeout.Infinite, Timeout.Infinite);
                cooling = 1;
                sendComCooling = 1;
                setCoolingTimerOnce = 1;
                Heating = -1;
            }
        }

        private void CoolingTimer(object state)
        {
            if (comFountainTemp >= recipeCoolingGoal)
            {
                coolingSeconds++;
            }
            else
            {

                coolingTimer.Change(Timeout.Infinite, Timeout.Infinite);

            }
            Dispatcher.UIThread.Invoke(() => {
                footerMsg.Text = coolingSeconds.ToString();

            });


            if (coolingSeconds >= _machine.CoolingDelay)
            {
                // Stop the timer after 15 seconds
                coolingTimer.Change(Timeout.Infinite, Timeout.Infinite);
                pouring = 1;
                sendComPouring = 1;
                setPouringTimerOnce = 1;
                cooling = -1;
            }
        }
         private void PouringTimer(object state)
        {
            if (comFountainTemp >= recipePouringGoal)
            {
                pouringSeconds++;
            }
            else
            {

                pouringTimer.Change(Timeout.Infinite, Timeout.Infinite);

            }
            Dispatcher.UIThread.Invoke(() => {
                footerMsg.Text = pouringSeconds.ToString();

            });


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
        }
         private void PedalOffTimer(object state)
        {
            pedalSeconds++;
            Dispatcher.UIThread.Invoke(() => {
                footerMsg.Text = pedalSeconds.ToString();

            });
            // Stop the timer after 15 seconds
            Dispatcher.UIThread.Post(() =>
            {
                if (ContentArea.Content is Settings result)
                {
                    if (pedalSeconds >= result._recipeTable.PedalOffTime)
                    {
                        pedalSeconds = 0;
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
            pedalSeconds++;
            Dispatcher.UIThread.Invoke(() => {
                footerMsg.Text = pedalSeconds.ToString();

            });
            // Stop the timer after 15 seconds
            Dispatcher.UIThread.Post(() =>
            {
                if (ContentArea.Content is Settings result)
                {
                    if (pedalSeconds >= result._recipeTable.PedalOnTime)
                    {
                        pedalSeconds = 0;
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
                startRecipe = 1;
                sendComTankTemp = 1;
                Heating = 1;
                sendComHeating=1;
                setHeatingTimerOnce = 1;
            }
            else if (startRecipe==1)
            {
                startRecipe = 0;
                PumbOn = -1;
                pedalMotor = -1;
            }
        }
        private void resetAll() 
        {
            isFlashPreHeating = false;
            startPreHeating = -1;
            writingMaxTemp = -1;
            isMixerMotorOn = false;
            startMixerMotor = -1;
            startMixerMotorFlashing = -1;
            sendComMixerMotor = -1;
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