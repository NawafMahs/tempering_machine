using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using AvaloniaApplication1.ViewModels;
using DaireApplication.DataBase;
using DynamicData;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Linq;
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
        public ScreeenTable _screeen = new ();
        public List<Mapping> _mapping = new List<Mapping>();
        object _lock = new();


        public static SerialPort _port { get; set; }
        private static Thread monitorThread;
        private static Thread screenThread;
        private static Thread touchThread;
        private static bool isRunning = true;
        public bool restBoard { get; set; } = false;
        public bool sendConfig { get; set; } = true;

        bool allBitsOn = true;
        public int pedalState { get; set; } = -1;
        public int pedalStateChanged { get; set; } = -1;
        public float recipeHeatingGoal { get; set; }
        public float recipeCoolingGoal { get; set; }
        public float recipePouringGoal { get; set; }

        private string ActiveColor { get; set; } = "#A4275D";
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

        public double comTankTemp { get; set; } = 0;
        public double comFountainTemp { get; set; } = 0;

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
        //Motor
        public int boardIsMotorOn { get; set; } = -1;
        public int boardMotorBitNumber { get; set; } = -1;

        //HVO
        public int boardIsHvoOn { get; set; } = -1;
        public int boardHvoBitNumber { get; set; } = -1;
        //LVO
        public int boardIsLvoOn { get; set; } = -1;
        public int boardLvoBitNumber { get; set; } = -1;
        //Reset Error
        public bool resetError { get; set; } = false;

        static DateTime lastActivity = DateTime.Now;

        ScreeenTable screenData = new();



        public MainWindow()
        {
            InitializeComponent();
            ContentArea.Content = new Home(this);


            _machine = _machine.ReadMachine();

            _configrations = _config.ReadConfigrations();
            _mapping = _map.ReadMappings();
            screenThread = new Thread(ScreenLoop) { IsBackground = true };
            screenThread.Start();
            touchThread = new Thread(TouchLoop) { IsBackground = true };
            touchThread.Start();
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
        //     }
        static void SetBrightness(int value)
        {
            File.WriteAllText("/sys/class/backlight/backlight/brightness", value.ToString());
        }
        private async void TouchLoop()
        {
            static void WatchInput(int bright)
            {

                string inputDevice = "/dev/input/event1"; // adjust based on your touch device
                using (FileStream fs = new FileStream(inputDevice, FileMode.Open, FileAccess.Read))
                {
                    byte[] buffer = new byte[24];

                    fs.Read(buffer, 0, buffer.Length);
                    lastActivity = DateTime.Now;
                    SetBrightness(bright); // Restore brightness if touch
                }
            }

            var screenData = _screeen.ReadScreens()?[0];

            while (true)
            {
                screenData = _screeen.ReadScreens()?[0];
                int brightnessValue = (int)((screenData.brightness) / 100.0 * 255);

                WatchInput(brightnessValue);
                Thread.Sleep(200);
            }
        }

        private async void ScreenLoop() 
        {
            var screenData = _screeen.ReadScreens()?[0];
            SetBrightness((int)(screenData.brightness/100*255));

            while (true)
            {
                 screenData = _screeen.ReadScreens()?[0];

                if ((DateTime.Now - lastActivity).TotalSeconds >= screenData?.dimSec)
                {
                    SetBrightness(51); // 20% of 255
                }
                if ((DateTime.Now - lastActivity).TotalSeconds >= screenData?.offSec)
                {
                    SetBrightness(0);
                }
                Thread.Sleep(1000);
            }
        }


        //Windows OP
        private async void MonitorPortsLoop()
        {
            string targetSerialNumber = "0001";  // Replace with the correct serial number

            byte[] requstReadingFrame;
            byte[] tankeResponse = new byte[256];
            var fountainResponse = new byte[256];

            int bytes;
            double tankTempValue = -1;
            double fountainTempValue = -1;
            var tankBottom = _mapping.Find(x => x.Name == "Tank Bottom Temp");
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

           

            List<int> values = new List<int>();

           
           



            while (isRunning)
            {
                Dispatcher.UIThread.Post(() =>
                {
                    footerDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
                    footerTime.Text = DateTime.Now.ToString("hh:mm tt");
                });
                var screenData = _screeen.ReadScreens()?[0];
            
                string targetPort = FindPortBySerialNumber(targetSerialNumber);

                if (targetPort == null)
                {
                    //NOT CONNECTED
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

                    



                    //else
                    //{



                    //}
                }
                else
                {
                    try
                    {
                        if (_port==null)
                        {
                            // Connect to the found device
                            ConnectToSerialPort(targetPort);
                        }
                       
                        if (!_port.IsOpen)
                        {
                            _port.Open();
                        }

                        if (sendConfig)
                        {

                            values.Clear();
                            _configrations= _config.ReadConfigrations();
                            foreach (var item in _configrations)
                            {
                                values.Add(item.Max);
                                values.Add(item.Min);
                                values.Add(ConvertToDecimal(item.H_out.ToList()));
                                values.Add(ConvertToDecimal(item.C_out.ToList()));
                                values.Add(item.kp);
                                values.Add(item.ki);
                                values.Add(item.kd);
                                values.Add(item.kl);

                            }
                            _port.DiscardInBuffer();
                            _port.DiscardOutBuffer();
                            byte[] requstConfig = await _modBusMaster.WriteMultipleRegisters(40104, values.ToArray());

                            _port.Write(requstConfig, 0, requstConfig.Length);
                            byte[] responseConfig = await ReadResponseAsync(8);
                            if (responseConfig.Length!=1 && responseConfig[0] != 0xFF)
                            {
                                //corectly sent
                            }
                            sendConfig = false;
                        }
                        if (restBoard)
                        {
                            byte[] resetReuest = await _modBusMaster.WriteMultipleRegisters(40002, [0, 0, 0, 0, 0, 0, 0]);

                            _port.Write(resetReuest, 0, resetReuest.Length);
                            var response = await ReadResponseAsync(8);

                            restBoard = false;
                        }

                        if (isReadingTemp)
                        {
                            if (!_port.IsOpen)
                            {
                                _port.Open();
                            }
                            _mapping = _map.ReadMappings();
                            //reading Tank Bottom
                            tankBottom = _mapping.Find(x => x.Name == "Tank Bottom Temp");

                            if (tankBottom != null) 
                            {
                                if (tankBottom.BitNumbers.Count>0)
                                {
                                    tankTempValue = 0;
                                    foreach (var item in tankBottom.BitNumbers)
                                    {

                                        requstReadingFrame = await _modBusMaster.ReadInputRegisters(ushort.Parse(item.ToString()), 1);

                                        _port.Write(requstReadingFrame, 0, requstReadingFrame.Length);


                                        // Buffer for the response (modbus slave response size can vary)
                                        tankeResponse = await ReadResponseAsync(7);

                                        if (tankeResponse.Length != 1 && tankeResponse[0]!=0xFF)
                                        {
                                            tankTempValue += ((tankeResponse[3] << 8) | tankeResponse[4]);

                                        }
                                    }
                                    tankTempValue /= tankBottom.BitNumbers.Count;
                                    tankTempValue = Math.Round(tankTempValue, 1);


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

                                        requstReadingFrame = await _modBusMaster.ReadInputRegisters(ushort.Parse(item.ToString()), 1);

                                        _port.Write(requstReadingFrame, 0, requstReadingFrame.Length);


                                        // Buffer for the response (modbus slave response size can vary)
                                        fountainResponse = await ReadResponseAsync(7);
                                        if (fountainResponse.Length != 1 && fountainResponse[0]!=0xFF)
                                        {
                                            fountainTempValue += ((fountainResponse[3] << 8) | fountainResponse[4]);

                                        }

                                    }
                                    fountainTempValue /= fountain.BitNumbers.Count;
                                    fountainTempValue = Math.Round(fountainTempValue, 1);


                                }

                            }


                       
                            //_port.DiscardInBuffer();
                            Dispatcher.UIThread.Post(() =>
                            {
                                if (tankTempValue==-1)
                                {
                                    if (ContentArea.Content is Settings )
                                    {
                                        footerMsg.Text = "No Tank Data To Read";
                                        tankTempValue = 0;
                                    }
                                     
                                }
                                else
                                {
                                    comTankTemp = tankTempValue;

                                }
                                if (fountainTempValue==-1)
                                {
                                    if (ContentArea.Content is Settings)
                                    {
                                        footerMsg.Text = "No Fountain Data To Read";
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
                                        result.TankTempValue.Content = comTankTemp;
                                        result.FountainTempValue.Content = comFountainTemp;

                                    }
                                }
                            }
                            );
                            // reading inputes

                            var requstReadingInputs = await _modBusMaster.ReadInputRegisters(30001, 16);

                            _port.Write(requstReadingInputs, 0, requstReadingInputs.Length);

                            var inputesResponse =await ReadResponseAsync(37);
                            if (inputesResponse.Length != 1 && inputesResponse[0]!=0xFF)
                            {
                                var result = inputesResponse.Skip(3).Take(inputesResponse.Count() - 5).ToArray();
                                List<int> inputValues = new List<int>();
                                for (int i = 0; i < result.Length; i = i + 2)
                                {
                                    inputValues.Add(((result[i] << 8) | result[i + 1]));
                                }
                                var brdFlags = ToBinary(inputValues[0]);
                                var inputes = ToBinary(inputValues[1]);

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
                                        diagnostics.i_nut.Text = inputValues[5].ToString();
                                        diagnostics.gridFreq.Text = inputValues[15].ToString();
                                        // Inputes
                                        foreach (var item in diagnostics.InputesElements.OfType<Grid>().ToList())
                                        {
                                            var text = item.Children[0] as TextBlock;
                                            var border = item.Children[1] as Border;
                                            if (inputes[int.Parse(item.Tag.ToString())])
                                            {
                                                
                                                text.Text = "ACTIVE";
                                                border.Background = Brush.Parse(diagnostics.PinkColor);
                                                diagnostics.InputesElements.OfType<Ellipse>().ToList().Find(x => x.Tag.ToString() == item.Tag.ToString()).Fill= Brush.Parse(diagnostics.GreenColor);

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
                                        diagnostics.t1.Text = inputValues[8].ToString();
                                        diagnostics.t2.Text = inputValues[9].ToString();
                                        diagnostics.t3.Text = inputValues[10].ToString();
                                        diagnostics.t4.Text = inputValues[11].ToString();
                                        //InternalTemp
                                        diagnostics.internalTemp.Text = inputValues[14].ToString();

                                    }
                                });
                            }

                            // reading holding registers

                            var requstHolding = await _modBusMaster.ReadHoldingRegister(40002, 3);

                            _port.Write(requstHolding, 0, requstHolding.Length);

                            var HoldingResponse = await ReadResponseAsync(11);
                            if (HoldingResponse.Length != 1 && HoldingResponse[0] != 0xFF)
                            {
                                var result = HoldingResponse.Skip(3).Take(HoldingResponse.Count() - 5).ToArray();
                                List<int> Values = new List<int>();
                                for (int i = 0; i < result.Length; i = i + 2)
                                {
                                    Values.Add(((result[i] << 8) | result[i + 1]));
                                }
                                var hvo = ToBinary(Values[0]);
                                var lvo = ToBinary(Values[1]);
                                var motor = ToBinary(Values[2]);

                                Dispatcher.UIThread.Post(async () =>
                                {
                                    if (ContentArea.Content is Diagnostics diagnostics)
                                    {
                                        // Motore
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
                            //read mot val

                           var requstHolding1=await _modBusMaster.ReadInputRegisters(30007, 2);
                            _port.Write(requstHolding1, 0, requstHolding1.Length);

                           var  HoldingResponse1 = await ReadResponseAsync(9);
                            if (HoldingResponse1.Length != 1 && HoldingResponse1[0] != 0xFF)
                            {
                                var result = HoldingResponse1.Skip(3).Take(HoldingResponse1.Count() - 5).ToArray();
                                List<int> Values = new List<int>();
                                for (int i = 0; i < result.Length; i = i + 2)
                                {
                                    Values.Add(((result[i] << 8) | result[i + 1]));
                                }

                                Dispatcher.UIThread.Post(async () =>
                                {
                                    if (ContentArea.Content is Diagnostics diagnostics)
                                    {
                                        diagnostics.curr1.Text = Values[0].ToString();
                                        diagnostics.curr2.Text = Values[1].ToString();
                                    }
                                });
                            }

                        }

                        //Board Control
                        //Motor
                        if (boardIsMotorOn==1) // turn motor on
                        {
                            var requstFrame = await _modBusMaster.ReadHoldingRegister(40004, 1);

                            _port.Write(requstFrame, 0, requstFrame.Length);

                            var Response = await ReadResponseAsync(7);
                            if (Response.Length != 1 && Response[0] != 0xFF)
                            {
                                var result = Response.Skip(3).Take(Response.Count() - 5).ToArray();
                                List<int> Values = new List<int>();
                                for (int i = 0; i < result.Length; i = i + 2)
                                {
                                    Values.Add(((result[i] << 8) | result[i + 1]));
                                }
                                ushort registerValue = (ushort)(Values[0] | (1 << boardMotorBitNumber));

                                requstFrame = await _modBusMaster.WriteSingleRegister(40004,
                                    registerValue);
                                _port.Write(requstFrame, 0, requstFrame.Length);
                                Response = await ReadResponseAsync(7);
                            }

                           
                            boardIsMotorOn = -1;
                        }
                        else if (boardIsMotorOn==0)//turn motor off
                        {
                            var requstFrame = await _modBusMaster.ReadHoldingRegister(40004, 1);

                            _port.Write(requstFrame, 0, requstFrame.Length);

                            var Response = await ReadResponseAsync(7);
                            if (Response.Length != 1 && Response[0] != 0xFF) 
                            {
                                var result = Response.Skip(3).Take(Response.Count() - 5).ToArray();
                                List<int> Values = new List<int>();
                                for (int i = 0; i < result.Length; i = i + 2)
                                {
                                    Values.Add(((result[i] << 8) | result[i + 1]));
                                }
                                ushort registerValue = (ushort)(Values[0] & ~(1 << boardMotorBitNumber));

                                requstFrame = await _modBusMaster.WriteSingleRegister(40004,
                                    registerValue);
                                _port.Write(requstFrame, 0, requstFrame.Length);
                                Response = await ReadResponseAsync(7);
                            }

                           
                             boardIsMotorOn = -1;

                        }
                        //Hvo
                        if (boardIsHvoOn == 1) // turn motor on
                        {
                            var requstFrame = await _modBusMaster.ReadHoldingRegister(40002, 1);

                            _port.Write(requstFrame, 0, requstFrame.Length);

                            var Response = await ReadResponseAsync(7);
                            if (Response.Length != 1 && Response[0] != 0xFF)
                            {
                                var result = Response.Skip(3).Take(Response.Count() - 5).ToArray();
                                List<int> Values = new List<int>();
                                for (int i = 0; i < result.Length; i = i + 2)
                                {
                                    Values.Add(((result[i] << 8) | result[i + 1]));
                                }
                                ushort registerValue = (ushort)(Values[0] | (1 << boardHvoBitNumber));

                                requstFrame = await _modBusMaster.WriteSingleRegister(40002,
                                    registerValue);
                                _port.Write(requstFrame, 0, requstFrame.Length);
                                Response = await ReadResponseAsync(7);
                            }


                            boardIsHvoOn = -1;
                        }
                        else if (boardIsHvoOn == 0)//turn motor off
                        {
                            var requstFrame = await _modBusMaster.ReadHoldingRegister(40002, 1);

                            _port.Write(requstFrame, 0, requstFrame.Length);

                            var Response = await ReadResponseAsync(7);
                            if (Response.Length != 1 && Response[0] != 0xFF)
                            {
                                var result = Response.Skip(3).Take(Response.Count() - 5).ToArray();
                                List<int> Values = new List<int>();
                                for (int i = 0; i < result.Length; i = i + 2)
                                {
                                    Values.Add(((result[i] << 8) | result[i + 1]));
                                }
                                ushort registerValue = (ushort)(Values[0] & ~(1 << boardHvoBitNumber));

                                requstFrame = await _modBusMaster.WriteSingleRegister(40002,
                                    registerValue);
                                _port.Write(requstFrame, 0, requstFrame.Length);
                                Response = await ReadResponseAsync(7);
                            }


                            boardIsHvoOn = -1;

                        }
                        //Lvo
                        if (boardIsLvoOn == 1) // turn motor on
                        {
                            var requstFrame = await _modBusMaster.ReadHoldingRegister(40003, 1);

                            _port.Write(requstFrame, 0, requstFrame.Length);

                            var Response = await ReadResponseAsync(7);
                            if (Response.Length != 1 && Response[0] != 0xFF)
                            {
                                var result = Response.Skip(3).Take(Response.Count() - 5).ToArray();
                                List<int> Values = new List<int>();
                                for (int i = 0; i < result.Length; i = i + 2)
                                {
                                    Values.Add(((result[i] << 8) | result[i + 1]));
                                }
                                ushort registerValue = (ushort)(Values[0] | (1 << boardLvoBitNumber));

                                requstFrame = await _modBusMaster.WriteSingleRegister(40003,
                                    registerValue);
                                _port.Write(requstFrame, 0, requstFrame.Length);
                                Response = await ReadResponseAsync(7);
                            }


                            boardIsLvoOn = -1;
                        }
                        else if (boardIsLvoOn == 0)//turn motor off
                        {
                            var requstFrame = await _modBusMaster.ReadHoldingRegister(40003, 1);

                            _port.Write(requstFrame, 0, requstFrame.Length);

                            var Response = await ReadResponseAsync(7);
                            if (Response.Length != 1 && Response[0] != 0xFF)
                            {
                                var result = Response.Skip(3).Take(Response.Count() - 5).ToArray();
                                List<int> Values = new List<int>();
                                for (int i = 0; i < result.Length; i = i + 2)
                                {
                                    Values.Add(((result[i] << 8) | result[i + 1]));
                                }
                                ushort registerValue = (ushort)(Values[0] & ~(1 << boardLvoBitNumber));

                                requstFrame = await _modBusMaster.WriteSingleRegister(40003,
                                    registerValue);
                                _port.Write(requstFrame, 0, requstFrame.Length);
                                Response = await ReadResponseAsync(7);
                            }


                            boardIsLvoOn = -1;

                        }
                        //Reset Error
                        if (resetError) // reset error on
                        {
                            var requstFrame = await _modBusMaster.ReadHoldingRegister(40001, 1);

                            _port.Write(requstFrame, 0, requstFrame.Length);

                            var Response = await ReadResponseAsync(7);
                            if (Response.Length != 1 && Response[0] != 0xFF)
                            {
                                var result = Response.Skip(3).Take(Response.Count() - 5).ToArray();
                                List<int> Values = new List<int>();
                                for (int i = 0; i < result.Length; i = i + 2)
                                {
                                    Values.Add(((result[i] << 8) | result[i + 1]));
                                }
                                //var error = ToBinary(Values[0]);
                                //if (error[0])
                                //{
                                //    ushort registerValue = (ushort)(Values[0] & ~(1 << 0));
                                //    requstFrame = await _modBusMaster.WriteSingleRegister(40001,
                                //    registerValue);
                                //    _port.Write(requstFrame, 0, requstFrame.Length);
                                //    Response = await ReadResponseAsync(7);
                                //}
                                //else
                                //{
                                //    ushort registerValue = (ushort)(Values[0] | (1 << 0));
                                //    requstFrame = await _modBusMaster.WriteSingleRegister(40001,
                                //    registerValue);
                                //    _port.Write(requstFrame, 0, requstFrame.Length);
                                //    Response = await ReadResponseAsync(7);
                                //}
                                ushort registerValue = (ushort)(Values[0] | (1 << 0));
                                requstFrame = await _modBusMaster.WriteSingleRegister(40001,
                                registerValue);
                                _port.Write(requstFrame, 0, requstFrame.Length);
                                Response = await ReadResponseAsync(7);


                            }


                            resetError = false;
                        }
                        //Pre Heating
                        if (startPreHeating == 1)
                        {
                            if (writingMaxTemp == 1)
                            {
                                tankBottom = _mapping.Find(x => x.Name == "Tank Bottom Temp");
                                if (tankBottom!=null)
                                {
                                    if (tankBottom.BitNumbers.Count>0)
                                    {
                                        foreach (var item in tankBottom.BitNumbers)
                                        {
                                            byte[] requstFrame = await _modBusMaster.WriteSingleRegister(_map.getSetTempAddress(item), (ushort)_machine.TankMaxHeat);
                                            _port.Write(requstFrame, 0, requstFrame.Length);
                                            var response = await ReadResponseAsync(8);
                                            if (response.Length == 1 && response[0]==0xff)
                                            {
                                                MessageBox.Show(this, "time out or wrong response", "warnning");
                                            }
                                        }

                                    }
                                    
                                 
                                }
                               
                                fountain = _mapping.Find(x => x.Name == "Fountain Temp");
                                if (fountain!=null)
                                {
                                    if (fountain.BitNumbers.Count>0)
                                    {
                                        foreach (var item in fountain.BitNumbers)
                                        {
                                            byte[] requstFrame = await _modBusMaster.WriteSingleRegister(_map.getSetTempAddress(item), (ushort)_machine.PumbMaxHeat);
                                            _port.Write(requstFrame, 0, requstFrame.Length);

                                            var response = await ReadResponseAsync(8);
                                            if (response.Length == 1 && response[0] == 0xff)
                                            {
                                                MessageBox.Show(this, "time out or wrong response", "warnning");
                                            }
                                        }
                                    }
                                   

                                }
                             
                                if (tankBottom?.BitNumbers.Count>0||fountain?.BitNumbers.Count>0)
                                {
                                    Dispatcher.UIThread.Post(() =>
                                    {
                                        if (ContentArea.Content is Settings result)
                                        {
                                            result.recipeSettings.IsEnabled = false;
                                            isFlashPreHeating = true;
                                            footerMsg.Text = "Pre-Heating Active";
                                        }
                                    });
                                }
                                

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
                                tankBottom = _mapping.Find(x => x.Name == "Tank Bottom Temp");
                                if (tankBottom != null)
                                {
                                    if (tankBottom.BitNumbers.Count > 0)
                                    {
                                        foreach (var item in tankBottom.BitNumbers)
                                        {
                                            byte[] requstFrame = await _modBusMaster.WriteSingleRegister(_map.getSetTempAddress(item),0);
                                            _port.Write(requstFrame, 0, requstFrame.Length);
                                            var response = await ReadResponseAsync(8);
                                            if (response.Length == 1 && response[0] == 0xff)
                                            {
                                                MessageBox.Show(this, "time out or wrong response", "warnning");
                                            }
                                        }

                                    }
                                 
                                }
                            
                                fountain = _mapping.Find(x => x.Name == "Fountain Temp");
                                if (fountain != null)
                                {
                                    if (fountain.BitNumbers.Count > 0)
                                    {
                                        foreach (var item in fountain.BitNumbers)
                                        {
                                            byte[] requstFrame = await _modBusMaster.WriteSingleRegister(_map.getSetTempAddress(item), 0);
                                            _port.Write(requstFrame, 0, requstFrame.Length);

                                            var response = await ReadResponseAsync(8);
                                            if (response.Length == 1 && response[0] == 0xff)
                                            {
                                                MessageBox.Show(this, "time out or wrong response", "warnning");
                                            }
                                        }
                                    }
                               

                                }
                             
                                if (tankBottom?.BitNumbers.Count > 0 || fountain?.BitNumbers.Count > 0)
                                {
                                    Dispatcher.UIThread.Post(() =>
                                    {
                                        if (ContentArea.Content is Settings result)
                                        {
                                            result.recipeSettings.IsEnabled = true;
                                            footerMsg.Text = "Pre-Heating Stopped";
                                        }
                                    });
                                }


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
                                var mixer =_mapping.Find(x => x.Name.ToLower() == "Mixer".ToLower());
                                if (mixer!=null)
                                {
                                    if (mixer.BitNumbers.Count>0)
                                    {
                                        //turn the motor off and make the button stable
                                        byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(ushort.Parse(mixer.Address), 1);
                                        _port.Write(requstFrame, 0, requstFrame.Length);
                                        var response = await ReadResponseAsync(7);
                                        if (response.Length == 1 && response[0] == 0xff)
                                        {
                                            MessageBox.Show(this, "time out or wrong response", "warnning");
                                            sendComMixerMotor = -1;
                                            startMixerMotorFlashing = -1;
                                            break;
                                        }
                                    

                                        ushort registerValue = (ushort)((response[3] << 8) | response[4]);

                                        foreach (var bit in mixer.BitNumbers)
                                        {

                                            registerValue &= (ushort)~(1 << bit);
                                        }

                                        requstFrame = await _modBusMaster.WriteSingleRegister(ushort.Parse(mixer
                                            .Address),
                                            registerValue);
                                        _port.Write(requstFrame, 0, requstFrame.Length);
                                         response = await ReadResponseAsync(8);
                                        if (response.Length == 1 && response[0] == 0xff)
                                        {
                                            MessageBox.Show(this, "time out or wrong response", "warnning");
                                            sendComMixerMotor = -1;
                                            startMixerMotorFlashing = -1;
                                            break;
                                        }
                                    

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
                                        byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(ushort.Parse(mixer.Address), 1);
                                        _port.Write(requstFrame, 0, requstFrame.Length);

                                        var response = await ReadResponseAsync(7);
                                        if (response.Length == 1 && response[0] == 0xff)
                                        {
                                            MessageBox.Show(this, "time out or wrong response", "warnning");
                                            sendComMixerMotor = -1;

                                            break;
                                        }

                                        ushort registerValue = (ushort)((response[3] << 8) | response[4]);

                                        foreach (var bit in mixer.BitNumbers)
                                        {

                                            registerValue &= (ushort)~(1 << bit);
                                        }

                                        requstFrame = await _modBusMaster.WriteSingleRegister(ushort.Parse(mixer
                                            .Address),
                                            registerValue);
                                        _port.Write(requstFrame, 0, requstFrame.Length);
                                         response = await ReadResponseAsync(8);
                                        if (response.Length == 1 && response[0] == 0xff)
                                        {
                                            MessageBox.Show(this, "time out or wrong response", "warnning");
                                            sendComMixerMotor = -1;

                                            break;
                                        }

                                        Dispatcher.UIThread.Post(() =>
                                        {
                                            footerMsg.Text = "waiting for target temperature";
                                        });
                                        sendComMixerMotor = -1;
                                    }
                                }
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
                            var mixer=_mapping.Find(x => x.Name.ToLower() == "Mixer".ToLower());
                            if (mixer!=null)
                            {
                                if (mixer.BitNumbers.Count>0)
                                {
                                    byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(ushort.Parse(mixer.Address), 1);
                                    _port.Write(requstFrame, 0, requstFrame.Length);

                                   var response = await ReadResponseAsync(7);
                                    if (response.Length == 1 && response[0] == 0xff)
                                    {
                                        MessageBox.Show(this, "time out or wrong response", "warnning");
                                        startMixerMotorFlashing = -1;
                                        sendComMixerMotor = -1;

                                        break;
                                    }

                                    ushort registerValue = (ushort)((response[3] << 8) | response[4]);
                                    foreach (var bit in mixer.BitNumbers)
                                    {

                                        registerValue |= (ushort)(1 << bit);
                                    }

                                    requstFrame = await _modBusMaster.WriteSingleRegister(ushort.Parse(mixer
                                        .Address),
                                        registerValue);
                                    _port.Write(requstFrame, 0, requstFrame.Length);
                                     response = await ReadResponseAsync(8);
                                    if (response.Length == 1 && response[0] == 0xff)
                                    {
                                        MessageBox.Show(this, "time out or wrong response", "warnning");
                                        startMixerMotorFlashing = -1;
                                        sendComMixerMotor = -1;

                                        break;
                                    }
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
                            }
                      
                 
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
                                var fount = _mapping.Find(x => x.Name.ToLower() == "Pump".ToLower());
                                if (fount!=null)
                                {
                                    if (fount.BitNumbers.Count>0)
                                    {
                                        //turn the motor off and make the button stable
                                        byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(ushort.Parse(fount.Address), 1);
                                        _port.Write(requstFrame, 0, requstFrame.Length);
                                        var response = await ReadResponseAsync(7);
                                        if (response.Length == 1 && response[0] == 0xff)
                                        {
                                            MessageBox.Show(this, "time out or wrong response", "warnning");

                                            sendComFountainMotor = -1;
                                            startFountainMotorFlashing = -1;
                                            break;
                                        }
                                        

                                        ushort registerValue = (ushort)((response[3] << 8) | response[4]);

                                        foreach (var bit in fount.BitNumbers)
                                        {

                                            registerValue &= (ushort)~(1 << bit);
                                        }

                                        requstFrame = await _modBusMaster.WriteSingleRegister(ushort.Parse(fount.Address),
                                            registerValue);
                                        _port.Write(requstFrame, 0, requstFrame.Length);
                                         response = await ReadResponseAsync(8);
                                        if (response.Length == 1 && response[0] == 0xff)
                                        {
                                            MessageBox.Show(this, "time out or wrong response", "warnning");

                                            sendComFountainMotor = -1;
                                            startFountainMotorFlashing = -1;
                                            break;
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
                                                footerMsg.Text = "Fountain is OFF";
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
                                if (fount!=null)
                                {
                                    if (fount.BitNumbers.Count>0)
                                    {
                                        byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(ushort.Parse(fount.Address), 1);
                                        _port.Write(requstFrame, 0, requstFrame.Length);

                                       var response = await ReadResponseAsync(7);
                                        if (response.Length == 1 && response[0] == 0xff)
                                        {
                                            MessageBox.Show(this, "time out or wrong response", "warnning");

                                            sendComFountainMotor = -1;

                                            break;
                                        }

                                        ushort registerValue = (ushort)((response[3] << 8) | response[4]);

                                        foreach (var bit in fount.BitNumbers)
                                        {

                                            registerValue &= (ushort)~(1 << bit);
                                        }

                                        requstFrame = await _modBusMaster.WriteSingleRegister(ushort.Parse(fount.Address),
                                            registerValue);
                                        _port.Write(requstFrame, 0, requstFrame.Length);
                                        response = await ReadResponseAsync(8);
                                        if (response.Length == 1 && response[0] == 0xff)
                                        {
                                            MessageBox.Show(this, "time out or wrong response", "warnning");

                                            sendComFountainMotor = -1;

                                            break;
                                        }
                                        Dispatcher.UIThread.Post(() =>
                                        {
                                            footerMsg.Text = "waiting for target temperature";
                                        });
                                        //checkTMT_PMT = true;
                                        sendComFountainMotor = -1;
                                    }
                                }
                               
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
                            var fount = _mapping.Find(x => x.Name.ToLower() == "Pump".ToLower());
                            if (fount!=null)
                            {
                                if (fount.BitNumbers.Count>0)
                                {
                                    byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(ushort.Parse(fount.Address), 1);
                                    _port.Write(requstFrame, 0, requstFrame.Length);

                                    var response = await ReadResponseAsync(7);
                                    if (response.Length == 1 && response[0] == 0xff)
                                    {
                                        MessageBox.Show(this, "time out or wrong response", "warnning");

                                        startFountainMotorFlashing = -1;
                                        sendComFountainMotor = -1;

                                        break;
                                    }

                                    ushort registerValue = (ushort)((response[3] << 8) | response[4]);
                                    foreach (var bit in fount.BitNumbers)
                                    {

                                        registerValue |= (ushort)(1 << bit);
                                    }

                                    requstFrame = await _modBusMaster.WriteSingleRegister(ushort.Parse(fount.Address),
                                        registerValue);
                                    _port.Write(requstFrame, 0, requstFrame.Length);
                                     response = await ReadResponseAsync(8);
                                    if (response.Length == 1 && response[0] == 0xff)
                                    {
                                        MessageBox.Show(this, "time out or wrong response", "warnning");

                                        startFountainMotorFlashing = -1;
                                        sendComFountainMotor = -1;

                                        break;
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
                            }
                       
                        }

                        if (moldHeaterMotor == 0) // off MOLD HEATER
                        {
                            var moldHeater = _mapping.Find(x => x.Name == "Mold Heater");
                            if (moldHeater != null) 
                            {
                                if (moldHeater.BitNumbers.Count>0)
                                {
                                    byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(ushort.Parse(moldHeater.Address), 1);
                                    _port.Write(requstFrame, 0, requstFrame.Length);

                                   var response = await ReadResponseAsync(7);
                                    if (response.Length == 1 && response[0] == 0xff)
                                    {
                                        MessageBox.Show(this, "time out or wrong response", "warnning");

                                        moldHeaterMotor = -1;


                                        break;
                                    }

                                    ushort registerValue = (ushort)((response[3] << 8) | response[4]);

                                    foreach (var bit in moldHeater.BitNumbers)
                                    {

                                        registerValue &= (ushort)~(1 << bit);
                                    }

                                    requstFrame = await _modBusMaster.WriteSingleRegister(ushort.Parse(moldHeater.Address),
                                        registerValue);
                                    _port.Write(requstFrame, 0, requstFrame.Length);
                                    response = await ReadResponseAsync(8);
                                    if (response.Length == 1 && response[0] == 0xff)
                                    {
                                        MessageBox.Show(this, "time out or wrong response", "warnning");

                                        moldHeaterMotor = -1;


                                        break;
                                    }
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
                            if (moldHeater!=null)
                            {
                                if (moldHeater.BitNumbers.Count>0)
                                {
                                    byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(ushort.Parse(moldHeater.Address), 1);
                                    _port.Write(requstFrame, 0, requstFrame.Length);

                                    var response = await ReadResponseAsync(7);
                                    if (response.Length == 1 && response[0] == 0xff)
                                    {
                                        MessageBox.Show(this, "time out or wrong response", "warnning");

                                        moldHeaterMotor = -1;


                                        break;
                                    }
                                    ushort registerValue = (ushort)((response[3] << 8) | response[4]);
                                    foreach (var bit in moldHeater.BitNumbers)
                                    {

                                        registerValue |= (ushort)(1 << bit);
                                    }

                                    requstFrame = await _modBusMaster.WriteSingleRegister(ushort.Parse(moldHeater.Address),
                                        registerValue);
                                    _port.Write(requstFrame, 0, requstFrame.Length);
                                     response = await ReadResponseAsync(8);
                                    if (response.Length == 1 && response[0] == 0xff)
                                    {
                                        MessageBox.Show(this, "time out or wrong response", "warnning");

                                        moldHeaterMotor = -1;
                                        break;
                                    }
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
                                if (vibrator.BitNumbers.Count>0)
                                {
                                    byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(ushort.Parse(vibrator.Address), 1);
                                    _port.Write(requstFrame, 0, requstFrame.Length);

                                   var response = await ReadResponseAsync(7);
                                    if (response.Length == 1 && response[0] == 0xff)
                                    {
                                        MessageBox.Show(this, "time out or wrong response", "warnning");

                                        vibrationMotor = -1;

                                        break;
                                    }

                                    ushort registerValue = (ushort)((response[3] << 8) | response[4]);

                                    foreach (var bit in vibrator.BitNumbers)
                                    {

                                        registerValue &= (ushort)~(1 << bit);
                                    }

                                    requstFrame = await _modBusMaster.WriteSingleRegister(ushort.Parse(vibrator.Address),
                                        registerValue);
                                    _port.Write(requstFrame, 0, requstFrame.Length);
                                     response = await ReadResponseAsync(8);
                                    if (response.Length == 1 && response[0] == 0xff)
                                    {
                                        MessageBox.Show(this, "time out or wrong response", "warnning");

                                        vibrationMotor = -1;

                                        break;
                                    }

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
                                if (vibrator.BitNumbers.Count>0)
                                {
                                    byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(ushort.Parse(vibrator.Address), 1);
                                    _port.Write(requstFrame, 0, requstFrame.Length);

                                    var response = await ReadResponseAsync(7);
                                    if (response.Length == 1 && response[0] == 0xff)
                                    {
                                        MessageBox.Show(this, "time out or wrong response", "warnning");

                                        vibrationMotor = -1;

                                        break;
                                    }
                                    ushort registerValue = (ushort)((response[3] << 8) | response[4]);
                                    foreach (var bit in vibrator.BitNumbers)
                                    {

                                        registerValue |= (ushort) (1 << bit);
                                    }

                                    requstFrame = await _modBusMaster.WriteSingleRegister(ushort.Parse(vibrator.Address),
                                        registerValue);
                                    _port.Write(requstFrame, 0, requstFrame.Length);
                                     response = await ReadResponseAsync(8);
                                    if (response.Length == 1 && response[0] == 0xff)
                                    {
                                        MessageBox.Show(this, "time out or wrong response", "warnning");

                                        vibrationMotor = -1;

                                        break;
                                    }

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
                            if (vibHeater!=null)
                            {
                                if (vibHeater.BitNumbers.Count>0)
                                {
                                    byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(ushort.Parse(vibHeater.Address), 1);
                                    _port.Write(requstFrame, 0, requstFrame.Length);

                                   var response = await ReadResponseAsync(7);
                                    if (response.Length == 1 && response[0] == 0xff)
                                    {
                                        MessageBox.Show(this, "time out or wrong response", "warnning");

                                        vibHeaterMotor = -1;


                                        break;
                                    }

                                    ushort registerValue = (ushort)((response[3] << 8) | response[4]);

                                    foreach (var bit in vibHeater.BitNumbers)
                                    {

                                        registerValue &= (ushort)~(1 << bit);
                                    }
                                    requstFrame = await _modBusMaster.WriteSingleRegister(ushort.Parse(vibHeater.Address),
                                        registerValue);
                                    _port.Write(requstFrame, 0, requstFrame.Length);
                                    response = await ReadResponseAsync(8);
                                    if (response.Length == 1 && response[0] == 0xff)
                                    {
                                        MessageBox.Show(this, "time out or wrong response", "warnning");

                                        vibHeaterMotor = -1;


                                        break;
                                    }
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
                            if (vibHeater!=null)
                            {
                                if (vibHeater.BitNumbers.Count>0)
                                {
                                    byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(ushort.Parse(vibHeater.Address), 1);
                                    _port.Write(requstFrame, 0, requstFrame.Length);

                                   var response = await ReadResponseAsync(7);
                                    if (response.Length == 1 && response[0] == 0xff)
                                    {
                                        MessageBox.Show(this, "time out or wrong response", "warnning");

                                        vibHeaterMotor = -1;



                                        break;
                                    }
                                    ushort registerValue = (ushort)((response[3] << 8) | response[4]);
                                    foreach (var bit in vibHeater.BitNumbers)
                                    {

                                        registerValue |= (ushort)(1 << bit);
                                    }

                                    requstFrame = await _modBusMaster.WriteSingleRegister(ushort.Parse(vibHeater.Address),
                                        registerValue);
                                    _port.Write(requstFrame, 0, requstFrame.Length);
                                    response = await ReadResponseAsync(8);
                                    if (response.Length == 1 && response[0] == 0xff)
                                    {
                                        MessageBox.Show(this, "time out or wrong response", "warnning");

                                        vibHeaterMotor = -1;



                                        break;
                                    }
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
                            if (pedalMotor == 0) // Manual Pedal
                            {
                                var pedal = _mapping.Find(x => x.Name.ToLower() == "pedal");
                                if (pedal != null)
                                {
                                    // READING THE INPUT REGISTER
                                    var requestFrame = await _modBusMaster.ReadInputRegisters(ushort.Parse(pedal.Address), 1);
                                    _port.Write(requestFrame, 0, requestFrame.Length);

                                   var response = await ReadResponseAsync(7);
                                    if (response.Length == 1 && response[0] == 0xff)
                                    {
                                        MessageBox.Show(this, "time out or wrong response", "warnning");

                                        pedalMotor = -1;




                                        break;
                                    }

                                    ushort registerValue = (ushort)((response[3] << 8) | response[4]);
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
                                    if (fount!=null)
                                    {
                                        if (fount.BitNumbers.Count>0)
                                        {
                                            requestFrame = await _modBusMaster.ReadHoldingRegister(ushort.Parse(fount.Address), 1);
                                            _port.Write(requestFrame, 0, requestFrame.Length);
                                            var MotorResponse = await ReadResponseAsync(7);
                                            if (response.Length == 1 && response[0] == 0xff)
                                            {
                                                MessageBox.Show(this, "time out or wrong response", "warnning");

                                                pedalMotor = -1;




                                                break;
                                            }

                                            ushort MotorRegister = (ushort)((MotorResponse[3] << 8) | MotorResponse[4]);



                                            if (pedalState == 1) // If all monitored bits are ON
                                            {
                                                foreach (var bit in fount.BitNumbers)
                                                {

                                                    MotorRegister |= (ushort)(1 << bit);
                                                }
                                            }
                                            else // If at least one monitored bit is OFF
                                            {
                                                foreach (var bit in fount.BitNumbers)
                                                {

                                                    MotorRegister &= (ushort)~(1 << bit);
                                                }

                                            }
                                            if (pedalStateChanged == 1)
                                            {
                                                // WRITE UPDATED VALUE TO HVO REGISTER
                                                requestFrame = await _modBusMaster.WriteSingleRegister(ushort.Parse(fount.Address), MotorRegister);
                                                _port.Write(requestFrame, 0, requestFrame.Length);
                                                 response = await ReadResponseAsync(8);
                                                if (response.Length == 1 && response[0] == 0xff)
                                                {
                                                    MessageBox.Show(this, "time out or wrong response", "warnning");

                                                    pedalMotor = -1;
                                                    break;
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
                                    var fount = _mapping.Find(x => x.Name.ToLower() == "Pump".ToLower());
                                    if (fount!=null)
                                    {
                                        if (fount.BitNumbers.Count>0)
                                        {
                                            byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(ushort.Parse(fount.Address), 1);
                                            _port.Write(requstFrame, 0, requstFrame.Length);

                                           var response = await ReadResponseAsync(7);
                                            if (response.Length == 1 && response[0] == 0xff)
                                            {
                                                MessageBox.Show(this, "time out or wrong response", "warnning");

                                                pedalMotor = -1;
                                                break;
                                            }

                                            ushort registerValue = (ushort)((response[3] << 8) | response[4]);
                                            foreach (var bit in fount.BitNumbers)
                                            {
                                                registerValue |= (ushort)(1 << bit);
                                            }

                                            requstFrame = await _modBusMaster.WriteSingleRegister(ushort.Parse(fount.Address),
                                                registerValue);
                                            _port.Write(requstFrame, 0, requstFrame.Length);
                                             response = await ReadResponseAsync(8);
                                            if (response.Length == 1 && response[0] == 0xff)
                                            {
                                                MessageBox.Show(this, "time out or wrong response", "warnning");

                                                pedalMotor = -1;
                                                break;
                                            }
                                        }

                                    }
              
                                }
                                else if (pedalState == 1) // off
                                {
                                    var fount = _mapping.Find(x => x.Name.ToLower() == "Pump".ToLower());

                                    if (fount!=null)
                                    {
                                        if (fount.BitNumbers.Count>0)
                                        {
                                            byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(ushort.Parse(fount.Address), 1);
                                            _port.Write(requstFrame, 0, requstFrame.Length);

                                            var response = await ReadResponseAsync(7);
                                            if (response.Length == 1 && response[0] == 0xff)
                                            {
                                                MessageBox.Show(this, "time out or wrong response", "warnning");

                                                pedalMotor = -1;
                                                break;
                                            }

                                            ushort registerValue = (ushort)((response[3] << 8) | response[4]);

                                            foreach (var bit in fount.BitNumbers)
                                            {

                                                registerValue &= (ushort)~(1 << bit);
                                            }

                                            requstFrame = await _modBusMaster.WriteSingleRegister(ushort.Parse(fount.Address),
                                                registerValue);
                                            _port.Write(requstFrame, 0, requstFrame.Length);
                                             response = await ReadResponseAsync(8);
                                            if (response.Length == 1 && response[0] == 0xff)
                                            {
                                                MessageBox.Show(this, "time out or wrong response", "warnning");

                                                pedalMotor = -1;
                                                break;
                                            }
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
                            var tankWall = _mapping.Find(x => x.Name.ToLower() == "Tank Wall Temp".ToLower());
                            var pumb = _mapping.Find(x => x.Name.ToLower() == "Pump Temp".ToLower());
                            var fount = _mapping.Find(x => x.Name.ToLower() == "Fountain Temp".ToLower());
                            if (tankBtm!=null &&tankWall!=null&&pumb!=null&&fount!=null)
                            {
                                if (tankBtm.BitNumbers.Count>0 && tankWall.BitNumbers.Count > 0&& pumb.BitNumbers.Count > 0&& fount.BitNumbers.Count > 0)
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

                                            foreach (var item in tankBtm.BitNumbers)
                                            {
                                                byte[] heatingFrame = await _modBusMaster.WriteSingleRegister(_map.getSetTempAddress(item), (ushort)_machine.TankMaxHeat);
                                                _port.Write(heatingFrame, 0, heatingFrame.Length);

                                                var response = await ReadResponseAsync(8);
                                                if (response.Length == 1 && response[0] == 0xff)
                                                {
                                                    MessageBox.Show(this, "time out or wrong response", "warnning");

                                                    sendComHeating = -1;
                                                    break;
                                                }
                                            }
                                            foreach (var item in tankWall.BitNumbers)
                                            {
                                                byte[] heatingFrame = await _modBusMaster.WriteSingleRegister(_map.getSetTempAddress(item), (ushort)_machine.TankMaxHeat);
                                                _port.Write(heatingFrame, 0, heatingFrame.Length);

                                                var response = await ReadResponseAsync(8);
                                                if (response.Length == 1 && response[0] == 0xff)
                                                {
                                                    MessageBox.Show(this, "time out or wrong response", "warnning");

                                                    sendComHeating = -1;
                                                    break;
                                                }
                                            }
                                            foreach (var item in pumb.BitNumbers)
                                            {
                                                byte[] heatingFrame = await _modBusMaster.WriteSingleRegister(_map.getSetTempAddress(item), (ushort)_machine.PumbMaxHeat);
                                                _port.Write(heatingFrame, 0, heatingFrame.Length);

                                                var response = await ReadResponseAsync(8);
                                                if (response.Length == 1 && response[0] == 0xff)
                                                {
                                                    MessageBox.Show(this, "time out or wrong response", "warnning");

                                                    sendComHeating = -1;
                                                    break;
                                                }
                                            }
                                            foreach (var item in fount.BitNumbers)
                                            {
                                                byte[] heatingFrame = await _modBusMaster.WriteSingleRegister(_map.getSetTempAddress(item), (ushort)recipePouringGoal);
                                                _port.Write(heatingFrame, 0, heatingFrame.Length);

                                                var response = await ReadResponseAsync(8);
                                                if (response.Length == 1 && response[0] == 0xff)
                                                {
                                                    MessageBox.Show(this, "time out or wrong response", "warnning");

                                                    sendComHeating = -1;
                                                    break;
                                                }
                                            }

                                            Dispatcher.UIThread.Post(async () =>
                                            {
                                                footerMsg.Text = "waiting Heating Temp";

                                            });
                                            sendComHeating = -1;

                                        }
                                        //reading the temp untill it reach the heating goal
                                        //byte[] requstFrame = await _modBusMaster.ReadInputRegisters(30012, 1);
                                        //_port.Write(requstFrame, 0, requstFrame.Length);

                                        //await Task.Delay(100);

                                        //byte[] Response = new byte[256];
                                        //int bytesRead = _port.Read(Response, 0, Response.Length);
                                        Dispatcher.UIThread.Post(async () =>
                                        {
                                            if (ContentArea.Content is Settings result)
                                            {
                                                if (comFountainTemp < result._recipeTable?.HeatingGoal + 0.5 &&
                                                comFountainTemp > result._recipeTable?.HeatingGoal - 0.5)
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
                                            foreach (var item in tankBtm.BitNumbers)
                                            {
                                                byte[] coolingFrame = await _modBusMaster.WriteSingleRegister(_map.getSetTempAddress(item), 0);
                                                _port.Write(coolingFrame, 0, coolingFrame.Length);

                                                var response = await ReadResponseAsync(8);
                                                if (response.Length == 1 && response[0] == 0xff)
                                                {
                                                    MessageBox.Show(this, "time out or wrong response", "warnning");

                                                    sendComCooling = -1;

                                                    break;
                                                }
                                            }
                                            foreach (var item in tankWall.BitNumbers)
                                            {
                                                byte[] coolingFrame = await _modBusMaster.WriteSingleRegister(_map.getSetTempAddress(item), 0);
                                                _port.Write(coolingFrame, 0, coolingFrame.Length);

                                                var response = await ReadResponseAsync(8);
                                                if (response.Length == 1 && response[0] == 0xff)
                                                {
                                                    MessageBox.Show(this, "time out or wrong response", "warnning");

                                                    sendComCooling = -1;

                                                    break;
                                                }
                                            }
                                            foreach (var item in pumb.BitNumbers)
                                            {
                                                byte[] coolingFrame = await _modBusMaster.WriteSingleRegister(_map.getSetTempAddress(item),(int) _machine.PumbMinHeat);
                                                _port.Write(coolingFrame, 0, coolingFrame.Length);

                                                var response = await ReadResponseAsync(8);
                                                if (response.Length == 1 && response[0] == 0xff)
                                                {
                                                    MessageBox.Show(this, "time out or wrong response", "warnning");

                                                    sendComCooling = -1;

                                                    break;
                                                }
                                            }
                                            foreach (var item in fount.BitNumbers)
                                            {
                                                byte[] coolingFrame = await _modBusMaster.WriteSingleRegister(_map.getSetTempAddress(item),(ushort) recipeCoolingGoal);
                                                _port.Write(coolingFrame, 0, coolingFrame.Length);

                                                var response = await ReadResponseAsync(8);
                                                if (response.Length == 1 && response[0] == 0xff)
                                                {
                                                    MessageBox.Show(this, "time out or wrong response", "warnning");

                                                    sendComCooling = -1;

                                                    break;
                                                }
                                            }

                                            sendComCooling = -1;
                                            Dispatcher.UIThread.Post(async () =>
                                            {
                                                footerMsg.Text = "waiting Cooling Temp";
                                            });

                                        }
                                       
                                        Dispatcher.UIThread.Post(async () =>
                                        {

                                            if (ContentArea.Content is Settings result)
                                            {
                                                if (comFountainTemp < result._recipeTable?.CoolingGoal + 0.5 &&
                                                comFountainTemp > result._recipeTable?.CoolingGoal - 0.5)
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

                                            foreach (var item in tankBtm.BitNumbers)
                                            {
                                                byte[] heatingFrame = await _modBusMaster.WriteSingleRegister(_map.getSetTempAddress(item), (ushort)_machine.TankMaxHeat);
                                                _port.Write(heatingFrame, 0, heatingFrame.Length);

                                                var response = await ReadResponseAsync(8);
                                                if (response.Length == 1 && response[0] == 0xff)
                                                {
                                                    MessageBox.Show(this, "time out or wrong response", "warnning");

                                                     sendComPouring = -1;

                                                    break;
                                                }
                                            }
                                            foreach (var item in tankWall.BitNumbers)
                                            {
                                                byte[] heatingFrame = await _modBusMaster.WriteSingleRegister(_map.getSetTempAddress(item), (ushort)_machine.TankMaxHeat);
                                                _port.Write(heatingFrame, 0, heatingFrame.Length);

                                                var response = await ReadResponseAsync(8);
                                                if (response.Length == 1 && response[0] == 0xff)
                                                {
                                                    MessageBox.Show(this, "time out or wrong response", "warnning");

                                                    sendComPouring = -1;

                                                    break;
                                                }
                                            }
                                            foreach (var item in pumb.BitNumbers)
                                            {
                                                byte[] heatingFrame = await _modBusMaster.WriteSingleRegister(_map.getSetTempAddress(item), (ushort)_machine.PumbMaxHeat);
                                                _port.Write(heatingFrame, 0, heatingFrame.Length);

                                                var response = await ReadResponseAsync(8);
                                                if (response.Length == 1 && response[0] == 0xff)
                                                {
                                                    MessageBox.Show(this, "time out or wrong response", "warnning");

                                                    sendComPouring = -1;

                                                    break;
                                                }
                                            }
                                            foreach (var item in fount.BitNumbers)
                                            {
                                                byte[] heatingFrame = await _modBusMaster.WriteSingleRegister(_map.getSetTempAddress(item), (ushort)recipePouringGoal);
                                                _port.Write(heatingFrame, 0, heatingFrame.Length);

                                                var response = await ReadResponseAsync(8);
                                                if (response.Length == 1 && response[0] == 0xff)
                                                {
                                                    MessageBox.Show(this, "time out or wrong response", "warnning");

                                                    sendComPouring = -1;

                                                    break;
                                                }
                                            }

                                            sendComPouring = -1;
                                            Dispatcher.UIThread.Post(async () =>
                                            {
                                                footerMsg.Text = "waiting Pouring Temp";

                                            });

                                        }
                                        Dispatcher.UIThread.Post(async () =>
                                        {
                                            if (ContentArea.Content is Settings result)
                                            {
                                                if (comFountainTemp < result._recipeTable?.PouringGoal + 0.5 &&
                                                comFountainTemp > result._recipeTable?.PouringGoal - 0.5)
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
                           

                        }

                    }
                    finally
                    {

                    }



                }
                // Find the port name corresponding to this serial number





                Thread.Sleep(200); // Check every 1 seconds
            }
        }


        private async Task<byte[]> ReadResponseAsync(int expectedLength, int timeoutMs = 500)
        {
            var buffer = new List<byte>();
            var startTime = DateTime.UtcNow;
            if (_port!=null &&_port.IsOpen)
            {
                while ((DateTime.UtcNow - startTime).TotalMilliseconds < timeoutMs)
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
                            return response;
                        }
                        else
                        {
                            return new byte[] { 0xFF }; // invalid response
                        }
                    }

                    await Task.Delay(10);
                }

            }


            return new byte[] { 0xFF }; // timeout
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
        //windows
        //public static string? FindPortBySerialNumber(string serialNumber)
        //{
        //    using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity WHERE Name LIKE '%(COM%'");

        //    foreach (ManagementObject obj in searcher.Get())
        //    {
        //        var name = obj["Name"]?.ToString();
        //        var deviceId = obj["DeviceID"]?.ToString();

        //        if (name is null || deviceId is null)
        //            continue;

        //        if (deviceId.Contains(serialNumber, StringComparison.OrdinalIgnoreCase))
        //        {
        //            var start = name.LastIndexOf("(COM", StringComparison.OrdinalIgnoreCase);
        //            var end = name.LastIndexOf(")", StringComparison.OrdinalIgnoreCase);
        //            if (start >= 0 && end > start)
        //            {
        //                return name.Substring(start + 1, end - start - 1);
        //            }
        //        }
        //    }

        //    return null;
        //}
        //Linux

        static string? FindPortBySerialNumber(string serialNumber)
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
                    return null;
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
            ContentArea.Content = new AdvanceSettings(this);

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
         private  void PouringTimer(object state)
        {
            Dispatcher.UIThread.Post(() =>
            {
                try
                {
                    if (comFountainTemp >= recipePouringGoal)
                    {
                        pouringSeconds++;
                    }
                    else
                    {
                        footerMsg.Text = $"stopped";

                        pouringTimer?.Change(Timeout.Infinite, Timeout.Infinite);

                    }
                    if (pouringSeconds <= _machine.PouringDelay)
                    {
                        footerMsg.Text += pouringSeconds.ToString();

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