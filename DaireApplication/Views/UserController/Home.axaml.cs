using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using AvaloniaApplication1.DataBase;
using DaireApplication.DataBase;
using DaireApplication.Views;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DaireApplication;

public partial class Home : UserControl
{
    private Button? _previousButton;
    private Button? currentButton;
    private UserTable _userRepo = new UserTable();
    private MainWindow? _mainWindow;

    public Home()
    {



    }
    public Home(MainWindow mainWindow)
    {
        _mainWindow = mainWindow;
        InitializeComponent();



        setDefaultSettings();
        setDefaultUsers();
        setDefaultRecipe();
        setDefaultMachine();
        SetDefaultMapping();
        SetDefaultConfigration();
        SetDefaultScreen();
        SetDefaultErrorSettings();

        addDynamicButtons();
        //var port = MainWindow._port;



    }
    private async void OnUserButtonClick(object? sender, RoutedEventArgs e)
    {
        //Serial Port Sending...
        //List<byte> send = new List<byte>();
        //send.Clear();
        //if (_port != null)
        //{
        //    if (!_port.IsOpen)
        //    {
        //        _port.Open();
        //    }
        //    if (sender is Button button)
        //    {

        //        //Test Registers
        //        _port.DiscardOutBuffer();
        //        byte[] requstFrame1 = await _modBusMaster.WriteMultipleRegisters(10,[11111,9999,8888]);
        //        _port.Write(requstFrame1, 0, requstFrame1.Length);
        //        Thread.Sleep(500);
        //        _port.DiscardInBuffer();



        //        byte[] requstFrame = await _modBusMaster.ReadHoldingRegister(10, 3);
        //        _port.Write(requstFrame, 0, requstFrame.Length);

        //        Thread.Sleep(500);

        //        // Buffer for the response (modbus slave response size can vary)
        //        byte[] response = new byte[256];
        //        int bytesRead = _port.Read(response, 0, response.Length);

        //        //End Registers
        //        button.IsEnabled = false;
        //        //ErrorMessage.Text = "Connected";

        //        var textBlock = button.Content as TextBlock;
        //        ushort coilAddress = 0; // Modbus coil address

        //        switch (textBlock.Text)
        //        {
        //            case "1LED":
        //                coilAddress = 0;
        //                break;
        //            case "2LED":
        //                coilAddress = 1;
        //                break;
        //            case "3LED":
        //                coilAddress = 2;
        //                break;
        //            case "4LED":
        //                coilAddress = 3;
        //                break;
        //            default:
        //                coilAddress = 4;
        //                break;
        //        }

        //        _port.DiscardOutBuffer();
        //        bool[] coilValue = await _modBusMaster.ReadCoils(_port, coilAddress, 1);
        //        if (coilValue!=null)
        //        {
        //            Console.WriteLine($"Read Holding Registers request sent.{coilValue[0]}");

        //            byte[] requstWrite = await _modBusMaster.WriteSingleCoil(coilAddress, !coilValue[0]);
        //            _port.Write(requstWrite, 0, requstWrite.Length);
        //            Console.WriteLine("write sent");

        //            _port.DiscardInBuffer();
        //        }
        //        else
        //        {
        //            Console.WriteLine($"Read Holding Registers request sent.was Null");
        //            bool toggel = true;
        //            byte[] requstWrite = await _modBusMaster.WriteSingleCoil(coilAddress, !toggel);
        //            _port.Write(requstWrite, 0, requstWrite.Length);
        //            Console.WriteLine("write sent");

        //            _port.DiscardInBuffer();
        //        }
        //        button.IsEnabled = true;

        //    }

        //}
        //else
        //{
        //    ErrorMessage.Text = "Device NOT Connected!!";
        //    ErrorMessage.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center;
        //    var stackPanel = ErrorMessage.Parent as StackPanel;
        //    stackPanel.Background = Avalonia.Media.Brushes.Red;
        //    ErrorMessage.Foreground = Avalonia.Media.Brushes.White;
        //}
        //End serial Port...

        //UI Start
        //var x= MainWindow._port;
        // if (MainWindow._port !=null)
        // {
        //     if (!MainWindow._port.IsOpen)
        //     {
        //         MainWindow._port.Open();

        //     }
        //     ModBusMaster modBusMaster = new ModBusMaster();

        //     byte[] requstFrame = await modBusMaster.ReadInputRegisters(30003, 1);
        //     x.Write(requstFrame, 0, requstFrame.Length);

        //     Thread.Sleep(500);

        //     // Buffer for the response (modbus slave response size can vary)
        //     byte[] response = new byte[256];
        //     int bytesRead = x.Read(response, 0, response.Length);
        //     //var result = modBusMaster.ReadInputRegisters(30001, 1);

        // }
        // else
        // {
        //     _mainWindow.footerMsg.IsVisible = true;
        //     _mainWindow.footerMsg.Text = "Not connected";
        // }
        if (sender is Button button)  // Ensure the sender is the button that triggered the event
        {
            currentButton = button;
            if (_previousButton != null)
            {
                if (_previousButton == button)
                {
                    CalcGrid.IsVisible = !CalcGrid.IsVisible;
                    machinePic.IsVisible = !machinePic.IsVisible;
                    return;
                }


                ResetButtonColor(_previousButton);

            }
            var textBlock = button.Content as TextBlock;

            if (textBlock != null)
            {
                textBlock.Foreground = Avalonia.Media.Brushes.DeepPink;
            }
            button.BorderBrush = Avalonia.Media.Brushes.DeepPink;
            button.BorderThickness = new Thickness(3);
            _previousButton = button;
            CalcGrid.IsVisible = !CalcGrid.IsVisible;
            machinePic.IsVisible = !machinePic.IsVisible;


        }

        //End UI...

    }

    private void LogIn(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {

            var users = _userRepo.ReadUsers();
            string inputText = InputTextBox.Text;
            foreach (var item in users)
            {
                if (currentButton.Content is Grid grid)
                {
                    if (grid.Children[0] is TextBlock textBlock)
                    {
                        if (textBlock.Text == item.UserName && inputText == item.Password )
                        {
                            if (! item.IsActive)
                            {
                                _mainWindow.TextCenter.HorizontalAlignment = HorizontalAlignment.Center;
                                _mainWindow.footerMsg.Text = "User Not Active";
                                _mainWindow.footerMsg.IsVisible = true;
                                _mainWindow.footer.Background = Avalonia.Media.Brushes.Red;
                                _mainWindow.footerMsg.Foreground = Avalonia.Media.Brushes.White;
                                _mainWindow.footerMsg.HorizontalAlignment = HorizontalAlignment.Center;
                                _mainWindow.footerDateContainer.IsVisible = false;
                                _mainWindow.footerStartBtn.IsVisible = false;
                                return;
                            }
                            var userName = _mainWindow.FindControl<Button>("UserName");
                            userName.Content = item.UserName;
                            Program.currentUser = item;
                            if (item.IsAdmin == true)
                            {
                                _mainWindow.FindControl<ContentControl>("ContentArea").Content = new Admin(_mainWindow, item);

                                return;

                            }
                            else
                            {
                                _mainWindow.FindControl<ContentControl>("ContentArea").Content = new Recipe(_mainWindow, item);


                                InputTextBox.Text = string.Empty;
                                return;
                            }

                        }
                        else
                        {
                            _mainWindow.TextCenter.HorizontalAlignment = HorizontalAlignment.Center;
                            _mainWindow.footerMsg.Text = "Wrong Password!!";
                            _mainWindow.footerMsg.IsVisible = true;
                            _mainWindow.footer.Background = Avalonia.Media.Brushes.Red;
                            _mainWindow.footerMsg.Foreground = Avalonia.Media.Brushes.White;
                            _mainWindow.footerMsg.HorizontalAlignment = HorizontalAlignment.Center;
                            _mainWindow.footerDateContainer.IsVisible = false;
                            _mainWindow.footerStartBtn.IsVisible = false;
                        }
                    }
                }




            }

        }


        // Display or use the input text

        // Clear the text after showing the message
        InputTextBox.Text = string.Empty;
    }

    private void OnKeyClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            // Append the button's content to the input box
            InputTextBox.Text += button.Content?.ToString();
        }

    }
    private void OnBackClick(object? sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(InputTextBox.Text))
        {
            // Remove the last character from the text box
            InputTextBox.Text = InputTextBox.Text.Remove(InputTextBox.Text.Length - 1);
        }
    }
    private void ResetButtonColor(Button button)
    {
        button.BorderBrush = Avalonia.Media.Brushes.White;

        var textBlock = button.Content as TextBlock;

        if (textBlock != null)
        {
            textBlock.Foreground = Avalonia.Media.Brushes.Black;
        }
        // Reset the color of the TextBlock inside the button
    }


    private void addDynamicButtons()
    {
        var users = _userRepo.ReadUsers();
        var grid = this.FindControl<Grid>("DynamicGrid");
        int userIdex = 0;
        if (users.Count < 2)
        {
            for (int i = 0; i < (int)Math.Ceiling((double)users.Count / 2); i++)  // Example: 20 rows
            {
                grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                // Add content for each column
                for (int col = 0; col < 2; col++)
                {
                    // StackPanel for the LED indicator dots
                    var indicatorPanel = new StackPanel
                    {
                        Orientation = Orientation.Horizontal,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        Margin = new Thickness(10),
                        Spacing = 10
                    };

                    // Adding the indicator dots dynamically
                    if (users[userIdex + col].IsAdmin)
                    {
                        var colors = new[] { Brush.Parse("#A4275D"), Brush.Parse("#A4275D"), Brush.Parse("#A4275D") };
                        foreach (var color in colors)
                        {
                            indicatorPanel.Children.Add(new Rectangle
                            {
                                Width = 30,
                                Height = 10,
                                Fill = color,
                                RadiusX = 3,
                                RadiusY = 3,
                                Margin = new Thickness(3),
                                VerticalAlignment = VerticalAlignment.Bottom,
                            });
                        }
                    }
                    else if (users[userIdex + col].CanEdit)
                    {
                        var colors = new[] { Brush.Parse("#A4275D"), Brush.Parse("#A4275D") };
                        foreach (var color in colors)
                        {
                            indicatorPanel.Children.Add(new Rectangle
                            {
                                Width = 30,
                                Height = 10,
                                Fill = color,
                                RadiusX = 3,
                                RadiusY = 3,
                                Margin = new Thickness(3),
                                VerticalAlignment = VerticalAlignment.Bottom,
                            });
                        }
                    }
                    else
                    {
                        var colors = new[] { Brush.Parse("#A4275D") };
                        foreach (var color in colors)
                        {
                            indicatorPanel.Children.Add(new Rectangle
                            {
                                Width = 30,
                                Height = 10,
                                Fill = color,
                                RadiusX = 3,
                                RadiusY = 3,
                                Margin = new Thickness(3),
                                VerticalAlignment = VerticalAlignment.Bottom,
                            });
                        }
                    }

                    // Create a Grid for button content with two rows:
                    // Row 0 (star) holds the text (centered) and Row 1 (auto) holds the indicator dots at the bottom.
                    var buttonContent = new Grid();
                    buttonContent.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
                    buttonContent.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                    // TextBlock centered in first row
                    var textBlock = new TextBlock
                    {
                        Padding = new Thickness(10),
                        Text = users[userIdex + col].UserName,
                        FontSize = 40,
                        FontWeight = FontWeight.Normal,
                        Foreground = Avalonia.Media.Brushes.Black,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                    };

                    // Place the text in the first row
                    Grid.SetRow(textBlock, 0);
                    // Place the indicator panel in the second row
                    Grid.SetRow(indicatorPanel, 1);

                    // Add both elements to the grid
                    buttonContent.Children.Add(textBlock);
                    buttonContent.Children.Add(indicatorPanel);

                    // Create the button with the new content layout
                    var button = new Button
                    {
                        Width = 290,
                        Height = 190,
                        Margin = new Thickness(10),
                        Content = buttonContent,
                        CornerRadius = new CornerRadius(10),
                        Background = Avalonia.Media.Brushes.White,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Bottom,
                    };

                    button.Click += OnUserButtonClick;
                    grid.Children.Add(button);
                    Grid.SetRow(button, i);
                    Grid.SetColumn(button, col);
                }
                userIdex += 2;
            }

        }
        else
        {
            for (int i = 0; i < (int)Math.Ceiling((double)users.Count / 2); i++)  // Example: 20 rows
            {
                grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                // Add content for each column
                for (int col = 0; col < 2; col++)
                {
                    // StackPanel for the LED indicator dots
                    var indicatorPanel = new StackPanel
                    {
                        Orientation = Orientation.Horizontal,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        Margin = new Thickness(10),
                        Spacing = 10
                    };

                    // Adding the indicator dots dynamically
                    if (users[userIdex + col].IsAdmin)
                    {
                        var colors = new[] { Brush.Parse("#A4275D"), Brush.Parse("#A4275D"), Brush.Parse("#A4275D") };
                        foreach (var color in colors)
                        {
                            indicatorPanel.Children.Add(new Rectangle
                            {
                                Width = 30,
                                Height = 10,
                                Fill = color,
                                RadiusX = 3,
                                RadiusY = 3,
                                Margin = new Thickness(3),
                                VerticalAlignment = VerticalAlignment.Bottom,
                            });
                        }
                    }
                    else if (users[userIdex + col].CanEdit)
                    {
                        var colors = new[] { Brush.Parse("#A4275D"), Brush.Parse("#A4275D") };
                        foreach (var color in colors)
                        {
                            indicatorPanel.Children.Add(new Rectangle
                            {
                                Width = 30,
                                Height = 10,
                                Fill = color,
                                RadiusX = 3,
                                RadiusY = 3,
                                Margin = new Thickness(3),
                                VerticalAlignment = VerticalAlignment.Bottom,
                            });
                        }
                    }
                    else
                    {
                        var colors = new[] { Brush.Parse("#A4275D") };
                        foreach (var color in colors)
                        {
                            indicatorPanel.Children.Add(new Rectangle
                            {
                                Width = 30,
                                Height = 10,
                                Fill = color,
                                RadiusX = 3,
                                RadiusY = 3,
                                Margin = new Thickness(3),
                                VerticalAlignment = VerticalAlignment.Bottom,
                            });
                        }
                    }

                    // Create a Grid for button content with two rows:
                    // Row 0 (star) holds the text (centered) and Row 1 (auto) holds the indicator dots at the bottom.
                    var buttonContent = new Grid();
                    buttonContent.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
                    buttonContent.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                    // TextBlock centered in first row
                    var textBlock = new TextBlock
                    {
                        Padding = new Thickness(10),
                        Text = users[userIdex + col].UserName,
                        FontSize = 40,
                        FontWeight = FontWeight.Normal,
                        Foreground = Avalonia.Media.Brushes.Black,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                    };

                    // Place the text in the first row
                    Grid.SetRow(textBlock, 0);
                    // Place the indicator panel in the second row
                    Grid.SetRow(indicatorPanel, 1);

                    // Add both elements to the grid
                    buttonContent.Children.Add(textBlock);
                    buttonContent.Children.Add(indicatorPanel);

                    // Create the button with the new content layout
                    var button = new Button
                    {
                        Width = 290,
                        Height = 190,
                        Margin = new Thickness(10),
                        Content = buttonContent,
                        CornerRadius = new CornerRadius(10),
                        Background = Avalonia.Media.Brushes.White,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Bottom,
                    };

                    button.Click += OnUserButtonClick;
                    grid.Children.Add(button);
                    Grid.SetRow(button, i);
                    Grid.SetColumn(button, col);
                }
                userIdex += 2;
            }

        }
    }


    private void setDefaultUsers()
    {
        string filePath = "Users.csv";
        List<UserTable> users = new List<UserTable>();

        if (!File.Exists(filePath))
        {
            string csvHeader = "ID,UserName,Password,CanEdit,IsAdmin";

            users.Add(new UserTable
            {
                Id = 1,
                UserName = "ADMIN",
                Password = "1111",
                CanEdit = true,
                IsAdmin = true,
                IsActive=true
            }
           );
            users.Add(new UserTable
            {
                Id = 2,
                UserName = "CHEF",
                Password = "2222",
                CanEdit = true,
                IsAdmin = false,
                IsActive = true

            }
          );
            users.Add(new UserTable
            {
                Id = 3,
                UserName = "OPERATOR1",
                Password = "3333",
                CanEdit = false,
                IsAdmin = false,
                IsActive = true


            }
          );
            users.Add(new UserTable
            {
                Id = 4,
                UserName = "OPERATOR2",
                Password = "4444",
                CanEdit = false,
                IsAdmin = false,
                IsActive = true


            }
          );
            List<string> lines = new List<string>();
            foreach (var item in users)
            {
                lines.Add(string.Join(",", [item.Id, item.UserName, item.Password, item.CanEdit ? "1" : "0", item.IsAdmin ? "1" : "0",item.IsActive?"1":"0"]));
            }
            File.WriteAllLines(filePath, new string[] { csvHeader });
            File.AppendAllLines(filePath, lines);
        }

    }

    private void setDefaultRecipe()
    {
        string filePath = "Recipe.csv";
        List<RecipeTable> recipes = new List<RecipeTable>();

        if (!File.Exists(filePath))
        {
            string csvHeader = "ID,Name,TankTemp,FountainTemp,Mixer,Fountain,MoldHeater,Vibration,VibHeater,Pedal,PedalOnTime,PedalOffTime,HeatingGoal,CoolingGoal,PouringGoal";

            recipes.Add(new RecipeTable
            {
                Id = 1,
                Name = "MILK",
                Mixer = false,
                Fountain = false,
                MoldHeater = false,
                Vibration = false,
                VibHeater = false,
                Pedal = false

            }
           );
            List<string> lines = new List<string>();
            foreach (var item in recipes)
            {
                if (item != null)
                {
                    lines.Add(string.Join(",", [1, item.Name, item.TankTemp, item.FountainTemp, item.Mixer.Value ? "1" : "0", item.Fountain.Value ? "1" : "0", item.MoldHeater.Value ? "1" : "0", item.Vibration.Value ? "1" : "0", item.VibHeater.Value ? "1" : "0", item.Pedal.Value ? "1" : "0", item.PedalOnTime, item.PedalOffTime, item.HeatingGoal, item.CoolingGoal, item.PouringGoal]));
                }

            }

            File.WriteAllLines(filePath, new string[] { csvHeader });
            File.AppendAllLines(filePath, lines);
        }
    }

    private void setDefaultMachine()
    {
        string filePath = "Machine.csv";
        MachineTable machine = new MachineTable();

        if (!File.Exists(filePath))
        {
            string csvHeader = "ID,TankMaxHeat,PumbMaxHeat,PumbDelay,MixerDelay,HeatingDelay,CoolingDelay,PouringDelay,PumbMinHeat,AbsMaxTemp,AbsMinTemp";

            string line = "";

            line = (string.Join(",", ["1", machine.TankMaxHeat, machine.PumbMaxHeat, machine.PumbDelay, machine.MixerDelay, machine.HeatingDelay, machine.CoolingDelay, machine.PouringDelay, machine.PumbMinHeat, machine.AbsMaxHeat, machine.AbsMinHeat]));



            File.WriteAllLines(filePath, new string[] { csvHeader });
            File.AppendAllText(filePath, line);
        }
    }


    private void SetDefaultMapping()
    {
        string filePath = "Mapping.csv";

        if (!File.Exists(filePath))
        {
            string csvHeader = "Id,Name,Address,IsRead,BitNumbers";

            string[] defaultMappings =
            {
            string.Join(",", "1", "Pedal", "1", "1", "0"),
            string.Join(",", "2", "Cover Sensor", "1", "1", "1"),
            string.Join(",", "3", "E-Stop", "1", "1", "2"),
            string.Join(",", "4", "Tank Bottom Temp", "8", "1", "8"),
            string.Join(",", "5", "Tank Wall Temp", "9", "1", "9"),
            string.Join(",", "6", "Pump Temp", "10", "1", "10"),
            string.Join(",", "7", "Fountain Temp", "11", "1", "11"),
            string.Join(",", "8", "Vibrator Heater", "2", "0", "0"),
            string.Join(",", "9", "Mold Heater", "2", "0", "1"),
            string.Join(",", "10", "Alarm", "2", "0", "2"),
            string.Join(",", "11", "Vibrator", "1", "0", "0"),
            string.Join(",", "12", "Compressor Water", "1", "0", "1"),
            string.Join(",", "13", "Compressor", "1", "0", "2"),
            string.Join(",", "14", "Pump Heater", "1", "0", "3"),
            string.Join(",", "15", "Tank Heater Bottom", "1", "0", "4"),
            string.Join(",", "16", "Tank Heater Wall", "1", "0", "5"),
            string.Join(",", "17", "Mixer", "3", "0", "0"),
            string.Join(",", "18", "Pump", "3", "0", "1")
        };

            File.WriteAllLines(filePath, new[] { csvHeader }.Concat(defaultMappings));
        }
    }

    private void SetDefaultConfigration()
    {
        string filePath = "Configration.csv";

        if (!File.Exists(filePath))
        {
            string csvHeader = "Id,Max,Min,H_out,C_out,kp,ki,kd,kl,Name,I_Nuet,I_Mot1,I_Mot2";

            string[] defaultConfigrations =
            {
            string.Join(",", "1", $"0", "0", "16", "-1", "0", "0", "0", "0","Tank Heater Bottom","0","0","0"),
            string.Join(",", "2", $"0", "0", "32", "-1", "0", "0", "0", "0","Tank Heater Wall","0","0","0"),
            string.Join(",", "3", $"0", $"0", "8", "-1", "0", "0", "0", "0","Pump Heater","0","0","0"),
            string.Join(",", "4", $"0", "0", "-1", "-1", "0", "0", "0", "0","","0","0","0")
        };

            File.WriteAllLines(filePath, new[] { csvHeader }.Concat(defaultConfigrations));
        }
    }

    private void setDefaultSettings()
    {
        //Set Track Up
        _mainWindow.HomeTrack.IsVisible = true;
        //_mainWindow.HomePolygon.Stroke = Brush.Parse("#A4275D");
        _mainWindow.RecipeSelTrack.IsVisible = false;
        _mainWindow.RecipeEditTrack.IsVisible = false;
        _mainWindow.RecipePanelTrack.IsVisible = false;
        _mainWindow.RunInterfaceTrack.IsVisible = false;
        _mainWindow.SettingTrack.IsVisible = false;
        _mainWindow.TitleBtn.IsVisible = false;
        _mainWindow.DiagnosticsTrack.IsVisible = false;
        _mainWindow.AdvanceSettingsTrack.IsVisible = false;
        _mainWindow.SoftwareTrack.IsVisible = false;



        //Set Footer
        _mainWindow.footerMsg.Text = "";
        _mainWindow.footerMsg.MaxWidth = 1000;
        _mainWindow.footer.Background = Avalonia.Media.Brushes.WhiteSmoke;
        _mainWindow.footerMsg.Foreground = Avalonia.Media.Brushes.Black;
        _mainWindow.footerDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        _mainWindow.footerTime.Text = DateTime.Now.ToString("hh:mm tt");
        _mainWindow.footerDateContainer.IsVisible = true;
        _mainWindow.footerStartBtn.IsVisible = false;
        _mainWindow.adminBtns.IsVisible = false;
    }

    private void SetDefaultErrorSettings()
    {
        string FilePath = "ErrorSettings.csv";
        if (!File.Exists(FilePath))
        {
            ErrorSettingsTable error = new ErrorSettingsTable
            {
                Id = 1,
                gridFreq = 50,
                phaseNumber = 3,
                extPower = true
            };

            string csvHeader = "Id,gridFreq,phaseNumber,extPower";
            string line = string.Join(",", new[] { error.Id.ToString(), error.gridFreq.ToString(), error.phaseNumber.ToString(),error.extPower ? "1" : "0" });

            File.WriteAllLines(FilePath, new[] { csvHeader, line });
        }

    } 
    private void SetDefaultScreen()
    {
        string FilePath = "Screen.csv";
        if (!File.Exists(FilePath))
        {
            ScreeenTable screen = new ScreeenTable
            {
                Id = 1,
                brightness = 100,
                dimSec = 30,
                offSec = 60,
                port="",
                boundRate=9600,
                parity=0,
                stopBits=0,
                sendingTime=50
            };

            string csvHeader = "Id,Brightness,DimSec,OffSec";
            string line = string.Join(",", new[] { screen.Id.ToString(), screen.brightness.ToString(), screen.dimSec.ToString(), screen.offSec.ToString(), screen.port, screen.boundRate.ToString(), screen.parity.ToString(), screen.stopBits.ToString(), screen.sendingTime.ToString() });

            File.WriteAllLines(FilePath, new[] { csvHeader, line });
        }

    }
}