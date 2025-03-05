using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using AvaloniaApplication1.ViewModels;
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
        public static SerialPort _port { get; set; }
        private static Thread monitorThread;
        private static bool isRunning = true;
        public MainWindow()
        {
            InitializeComponent();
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
        private void MonitorPortsLoop()
        {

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
                // Find the port name corresponding to this serial number

                static void ConnectToSerialPort(string portName)
                {
                    int baudRate = 115200;  // Adjust the baud rate according to your device

                    try
                    {
                        using (_port = new SerialPort(portName, baudRate))
                        {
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
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error connecting to port {portName}: {ex.Message}");
                    }
                }


                Thread.Sleep(2000); // Check every 1 seconds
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
            this.UserName.Content = "Select User";
            ContentArea.Content = new Home(this);

        } 
        private void DiagnosticsBtn(object? sender, RoutedEventArgs e)
        {
            ContentArea.Content = new Diagnostics(this);

        }  
        private void RecipeSelTrackBtn(object? sender, RoutedEventArgs e)
        {
            ContentArea.Content = new Recipe(this,Program.currentUser);

        } 
        private void SettingTrackBtn(object? sender, RoutedEventArgs e)
        {
            ContentArea.Content = new Admin(this, Program.currentUser);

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