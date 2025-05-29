using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Threading;
using AvaloniaApplication1.DataBase;
using DaireApplication.DataBase;
using DaireApplication.Views;
using DynamicData;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static DaireApplication.Views.MainWindow;

namespace DaireApplication;

public partial class AdvanceSettings : UserControl
{
    public Mapping _mapping;
    public ConfigrationTable _configration;
    public List<Mapping> _mappingRecordes;
    MainWindow _mainWindow;
    private Process? _keyboardProcess;
    public ErrorSettingsTable _error = new();
    TextBlock targetText = new TextBlock();
    float oldValue = 0;

    public AdvanceSettings(MainWindow mainWindow)
    {
        InitializeComponent();
        _mainWindow = mainWindow;
        _mapping = new Mapping();
        _mappingRecordes = _mapping.ReadMappings();
        _configration = new();

        setDefaultValues();
        kp.AddHandler(TextInputEvent, OnTextInput, RoutingStrategies.Tunnel);
        ki.AddHandler(TextInputEvent, OnTextInput, RoutingStrategies.Tunnel);
        kd.AddHandler(TextInputEvent, OnTextInput, RoutingStrategies.Tunnel);
        kl.AddHandler(TextInputEvent, OnTextInput, RoutingStrategies.Tunnel);
        kpBorder.AddHandler(InputElement.PointerPressedEvent, OnTextBoxFocused, RoutingStrategies.Tunnel, handledEventsToo: true);
        kiBorder.AddHandler(InputElement.PointerPressedEvent, OnTextBoxFocused, RoutingStrategies.Tunnel, handledEventsToo: true);
        kdBorder.AddHandler(InputElement.PointerPressedEvent, OnTextBoxFocused, RoutingStrategies.Tunnel, handledEventsToo: true);
        klBorder.AddHandler(InputElement.PointerPressedEvent, OnTextBoxFocused, RoutingStrategies.Tunnel, handledEventsToo: true);
        setDefaultSettings();

    }
    public AdvanceSettings()
    {
        InitializeComponent();
    }
    private void HVOChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is ComboBox comboBox)
        {
            if (comboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                // Get the displayed content

                //HVO
               var result= _mappingRecordes.FindAll(x => x.Address == "1" && x.IsRead==false).Find(c=>c.Name==selectedItem.Content.ToString());
                if (result!=null)
                {
                    if (!result.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())))
                    {
                        var oldRecord = _mappingRecordes.Find(x => x.Address == "1" && x.IsRead == false && x.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())));
                        if (oldRecord!=null)
                        {
                            _mapping.DeleteBitNumber(oldRecord.Id, int.Parse(comboBox.Tag.ToString()));

                        }
                        result.BitNumbers.Add(int.Parse(comboBox.Tag.ToString()));
                        _mapping.UpdateMapping(result);
                        setDefaultValues();
                    }

                }
                else
                {
                    var oldRecord = _mappingRecordes.Find(x => x.Address == "1" && x.IsRead == false && x.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())));
                    if (oldRecord != null)
                    {
                        _mapping.DeleteBitNumber(oldRecord.Id, int.Parse(comboBox.Tag.ToString()));

                    }
                }


                _mappingRecordes = _mapping.ReadMappings();
                _mainWindow._mapping = _mappingRecordes;
                var configrations = _configration.ReadConfigrations();
                List<int> H_outs = new();
                List<int> C_outs = new();
                var compressor = _mappingRecordes.Find(x => x.Name == "Compressor");
                if (compressor != null)
                {
                    if (compressor.BitNumbers.Count > 0)
                    {
                        configrations[2].C_out = compressor.BitNumbers;
                        C_outs.Add(compressor.BitNumbers);
                        _configration.UpdateConfigration(configrations[2]);

                    }
                    else
                    {
                        configrations[2].C_out = [-1];
                        C_outs = [-1];
                        _configration.UpdateConfigration(configrations[2]);

                    }


                }
                foreach (var item in configrations)
                {
                    var namedMap = _mappingRecordes.Find(x => x.Name == item.name);
                    if (namedMap!=null)
                    {
                        if (namedMap.BitNumbers.Count>0)
                        {
                            item.H_out = namedMap.BitNumbers;
                            H_outs.Add(namedMap.BitNumbers);
                            if (namedMap.Name!= "Pump Heater")
                            {
                                item.C_out = [-1];

                            }
                            _configration.UpdateConfigration(item);
                        }
                        else
                        {
                            item.H_out =[-1];
                            H_outs= [-1];
                            if (namedMap.Name != "Pump Heater")
                            {
                                item.C_out = [-1];

                            }
                            _configration.UpdateConfigration(item);
                        }


                    }
                    else
                    {
                        item.H_out = H_outs;
                        item.C_out= C_outs;
                        _configration.UpdateConfigration(item);
                    }
                }

                _mainWindow.sendConfig = true;
            }

        }
    }

    private void TChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is ComboBox comboBox)
        {
            if (comboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                // Get the displayed content

                //HVO
                var result = _mappingRecordes.Find(c => c.Name.ToLower() == selectedItem.Tag.ToString().ToLower());
                if (result != null)
                {
                    if (!result.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())))
                    {
                        var oldRecord = _mappingRecordes.Find(x => x.Name.EndsWith("Temp") && x.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())));
                        if (oldRecord != null)
                        {
                            _mapping.DeleteBitNumber(oldRecord.Id, int.Parse(comboBox.Tag.ToString()));

                        }
                        result.BitNumbers.Add(int.Parse(comboBox.Tag.ToString()));
                        _mapping.UpdateMapping(result);
                        setDefaultValues();
                    }

                }
                else
                {
                    var oldRecord = _mappingRecordes.Find(x => x.Name.EndsWith("Temp") && x.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())));
                    if (oldRecord != null)
                    {
                        _mapping.DeleteBitNumber(oldRecord.Id, int.Parse(comboBox.Tag.ToString()));
                        setDefaultValues();


                    }
                }


                _mappingRecordes = _mapping.ReadMappings();
                _mainWindow._mapping = _mappingRecordes;

            }

        }
    }  
    private void LOVChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is ComboBox comboBox)
        {
            if (comboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                var result = _mappingRecordes.FindAll(x => x.Address == "2").Find(c => c.Name.ToLower() == selectedItem.Tag.ToString().ToLower());
                if (result != null)
                {
                    if (!result.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())))
                    {
                        var oldRecord = _mappingRecordes.Find(x => x.Address == "2" && x.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())));
                        if (oldRecord != null)
                        {
                            _mapping.DeleteBitNumber(oldRecord.Id, int.Parse(comboBox.Tag.ToString()));

                        }
                        result.BitNumbers.Add(int.Parse(comboBox.Tag.ToString()));
                        _mapping.UpdateMapping(result);
                        setDefaultValues();
                    }

                }
                else
                {
                    var oldRecord = _mappingRecordes.Find(x => x.Address == "2" && x.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())));
                    if (oldRecord != null)
                    {
                        _mapping.DeleteBitNumber(oldRecord.Id, int.Parse(comboBox.Tag.ToString()));
                        setDefaultValues();


                    }
                }
                _mappingRecordes = _mapping.ReadMappings();
                _mainWindow._mapping = _mappingRecordes;

            }

        }
    } 
    private void InChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is ComboBox comboBox)
        {
            if (comboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                // Get the displayed content

                //HVO
                var result = _mappingRecordes.FindAll(x => x.Address == "1" &&x.IsRead==true).Find(c => c.Name.ToLower() == selectedItem.Content.ToString().ToLower());
                if (result != null)
                {
                    if (!result.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())))
                    {
                        var oldRecord = _mappingRecordes.Find(x => x.Address == "1" && x.IsRead == true && x.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())));
                        if (oldRecord != null)
                        {
                            _mapping.DeleteBitNumber(oldRecord.Id, int.Parse(comboBox.Tag.ToString()));

                        }
                        result.BitNumbers.Add(int.Parse(comboBox.Tag.ToString()));
                        _mapping.UpdateMapping(result);
                        setDefaultValues();
                    }

                }
                else
                {
                    var oldRecord = _mappingRecordes.Find(x => x.Address == "1" && x.IsRead == true && x.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())));
                    if (oldRecord != null)
                    {
                        _mapping.DeleteBitNumber(oldRecord.Id, int.Parse(comboBox.Tag.ToString()));
                        setDefaultValues();


                    }
                }


                _mappingRecordes = _mapping.ReadMappings();
                _mainWindow._mapping = _mappingRecordes;

            }

        }
    }
    private void MotChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is ComboBox comboBox)
        {
            if (comboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                var result = _mappingRecordes.FindAll(x => x.Address == "3").Find(c => c.Name.ToLower() == selectedItem.Tag.ToString().ToLower());
                if (result != null)
                {
                    if (!result.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())))
                    {
                        var oldRecord = _mappingRecordes.Find(x => x.Address == "3" && x.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())));
                        if (oldRecord != null)
                        {
                            _mapping.DeleteBitNumber(oldRecord.Id, int.Parse(comboBox.Tag.ToString()));

                        }
                        result.BitNumbers.Add(int.Parse(comboBox.Tag.ToString()));
                        _mapping.UpdateMapping(result);
                        setDefaultValues();
                    }

                }
                else
                {
                    var oldRecord = _mappingRecordes.Find(x => x.Address == "3" && x.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())));
                    if (oldRecord != null)
                    {
                        _mapping.DeleteBitNumber(oldRecord.Id, int.Parse(comboBox.Tag.ToString()));
                        setDefaultValues();


                    }
                }


                _mappingRecordes = _mapping.ReadMappings();
                _mainWindow._mapping = _mappingRecordes;

            }

        }
    }

    private void test(object sender, PointerPressedEventArgs e)
    {
        Console.WriteLine("TextBox clicked!");
    }


    private (string? fileName, string args) GetKeyboardCommand()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            return ("osk.exe", "");
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            return ("onboard", ""); // or "florence", "matchbox-keyboard"
        return (null, "");
    }
    private async void OnTextBoxFocused(object? sender, PointerPressedEventArgs e)
    {
        if (_keyboardProcess is { HasExited: false })
            return;

        var (fileName, args) = GetKeyboardCommand();
        if (fileName is null)
            return;

        _keyboardProcess = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = args,
                UseShellExecute = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
                              || RuntimeInformation.IsOSPlatform(OSPlatform.Linux)
            },
            EnableRaisingEvents = true
        };

        _keyboardProcess.Exited += (_, _) =>
        {
            Dispatcher.UIThread.Post(() =>
            {
                if (sender is TextBox textBox)
                {
                    okBtn.Focus();
                }
            });
        };

        try
        {
            _keyboardProcess.Start();

            Dispatcher.UIThread.Post(() =>
            {
                if (sender is Border border)
                {
                    var textbox = border.Child as TextBox;
                    textbox.SelectionStart = 0;
                    textbox.SelectionEnd = textbox.Text?.Length ?? 0;
                }
            });

        }
        catch
        {
            // fail silently if keyboard not found
        }
    }


    private async void OnIgnoreInnerPidPopupOverlayPointerPressed(object? sender, RoutedEventArgs e)
    {
        innerPidPopupOverlay.IsVisible = false;



    } 
    private async void OnIgnorePidPopupOverlayPointerPressed(object? sender, RoutedEventArgs e)
    {
        pidPopupOverlay.IsVisible = false;



    }
    private async void YesBtnClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            var configration = _configration.ReadConfigrationById(header.Tag.ToString());
            if (configration!=null)
            {

                if (string.IsNullOrEmpty(kp.Text))
                {
                    configration.kp = 0;
                }
                else
                {
                    configration.kp = Int32.Parse(kp.Text);
                }
                if (string.IsNullOrEmpty(ki.Text))
                {
                    configration.ki = 0;
                }
                else
                {
                    configration.ki = Int32.Parse(ki.Text);

                }
                if (string.IsNullOrEmpty(kd.Text))
                {
                    configration.kd = 0;
                }
                else
                {
                    configration.kd = Int32.Parse(kd.Text);
                }
                if (string.IsNullOrEmpty(kl.Text))
                {
                    configration.kl = 0;
                }
                else
                {
                    configration.kl = Int32.Parse(kl.Text);

                }

                _configration.UpdateConfigration(configration);
                _mainWindow.sendConfig = true;
                if (_keyboardProcess != null)
                {
                    _keyboardProcess.Kill();
                }
                innerPidPopupOverlay.IsVisible = false;

            }
        }



    }

    private async void showPidPopUp(object? sender, RoutedEventArgs e)
    {
        pidPopupOverlay.IsVisible = true;

    } 
    private async void showInnerPid(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            var configratipn = _configration.ReadConfigrationById(button.Tag.ToString());
            pidPopupOverlay.IsVisible = false;
            header.Text = button.Content.ToString();
            header.Tag = button.Tag;
            kp.Text = configratipn.kp.ToString();
            ki.Text = configratipn.ki.ToString();
            kd.Text = configratipn.kd.ToString();
            kl.Text = configratipn.kl.ToString();
            innerPidPopupOverlay.IsVisible = true;

        }

    }

    private void OnTextInput(object? sender, TextInputEventArgs e)
    {
        if (sender is TextBox textBox)
        {
            string newText = textBox.Text + e.Text;
            if (!Regex.IsMatch(newText, @"^\d*\.?\d*$"))
            {
                e.Handled = true;
            }
        }
    }

    private async void gridButtonClick(object? sender, RoutedEventArgs e)
    {
        var error = _error.ReadErrorSettings()[0];
        if (gridValue.Text == "50Hz")
        {
            error.gridFreq = 60;
            _error.UpdateError(error);
            setDefaultValues();

        }
        else
        {
            error.gridFreq = 50;
            _error.UpdateError(error);
            setDefaultValues();
        }
       
    }
    private async void supplyButtonClick(object? sender, RoutedEventArgs e)
    {
        var error = _error.ReadErrorSettings()[0];
        if (phasesNumberValue.Text == "3-Phases")
        {
            error.phaseNumber = 1;
            _error.UpdateError(error);
            setDefaultValues();


        }
        else
        {
            error.phaseNumber = 3;
            _error.UpdateError(error);
            setDefaultValues();

        }
    } 
    private async void extPowerClick(object? sender, RoutedEventArgs e)
    {
        var error = _error.ReadErrorSettings()[0];
        if (extPowerValue.Text == "Yes")
        {
            error.extPower = false;
            _error.UpdateError(error);
            setDefaultValues();


        }
        else
        {
            error.extPower = true;
            _error.UpdateError(error);
            setDefaultValues();

        }
    }
    private void setDefaultValues() 
    {
        _mappingRecordes = _mapping.ReadMappings();
        var allHVOComboBox= this.GetLogicalDescendants()
                   .OfType<ComboBox>()
                   .Where(cb => cb.Classes.Contains("HVO"))
                   .ToList();
        //HVO
        for (int i = 0; i < allHVOComboBox.Count; i++)
        {
            var result = _mappingRecordes.FindAll(x => x.Address == "1" && x.IsRead==false ).Find(c => c.BitNumbers.Contains(int.Parse(allHVOComboBox[i].Tag.ToString())));
            if (result != null)
            {
                allHVOComboBox[i].SelectedIndex = result.Id - 11;
            }
            else
            {
                allHVOComboBox[i].SelectedIndex = 6;

            }
        }
        // IN
        var allINComboBox = this.GetLogicalDescendants()
                 .OfType<ComboBox>()
                 .Where(cb => cb.Classes.Contains("in"))
                 .ToList();
        for (int i = 0; i < allINComboBox.Count; i++)
        {
            var result = _mappingRecordes.FindAll(x => x.Address == "1"&&x.IsRead==true).Find(c => c.BitNumbers.Contains(int.Parse(allINComboBox[i].Tag.ToString())));
            if (result != null)
            {
                allINComboBox[i].SelectedIndex = result.Id - 1;
            }
            else
            {
                allINComboBox[i].SelectedIndex = 3;

            }
        }

        //LOV
        var allLOVComboBox = this.GetLogicalDescendants()
                 .OfType<ComboBox>()
                 .Where(cb => cb.Classes.Contains("lov"))
                 .ToList();
        for (int i = 0; i < allLOVComboBox.Count; i++)
        {
            var result = _mappingRecordes.FindAll(x => x.Address == "2" && x.IsRead == false).Find(c => c.BitNumbers.Contains(int.Parse(allLOVComboBox[i].Tag.ToString())));
            if (result != null)
            {
                allLOVComboBox[i].SelectedIndex = result.Id - 8;
            }
            else
            {
                allLOVComboBox[i].SelectedIndex = 3;

            }
        }
        //  T

        var allTComboBox = this.GetLogicalDescendants()
                  .OfType<ComboBox>()
                  .Where(cb => cb.Classes.Contains("T"))
                  .ToList();
        for (int i = 0; i < allTComboBox.Count; i++)
        {
            var result = _mappingRecordes.FindAll(x => x.Name.EndsWith("Temp")).Find(c => c.BitNumbers.Contains(int.Parse(allTComboBox[i].Tag.ToString())));

            if (result != null)
            {
                allTComboBox[i].SelectedIndex = result.Id - 4;
            }
            else
            {
                allTComboBox[i].SelectedIndex = 5;

            }
        }
        // MOT
        var allMotComboBox = this.GetLogicalDescendants()
               .OfType<ComboBox>()
               .Where(cb => cb.Classes.Contains("mot"))
               .ToList();
        for (int i = 0; i < allMotComboBox.Count; i++)
        {
            var result = _mappingRecordes.FindAll(x => x.Address == "3" && x.IsRead==false).Find(c => c.BitNumbers.Contains(int.Parse(allMotComboBox[i].Tag.ToString())));
            if (result != null)
            {
                allMotComboBox[i].SelectedIndex = result.Id - 17;
            }
            else
            {
                allMotComboBox[i].SelectedIndex = 2;

            }
        }
        var error = _error.ReadErrorSettings()[0];

        phasesNumberValue.Text = $"{error.phaseNumber}-Phases";
        gridValue.Text = $"{error.gridFreq}Hz";
        extPowerValue.Text = error.extPower ? "Yes" : "No";
        var config = _configration.ReadConfigrations()[0];
        i_neutValue.Text = config.i_neut.ToString("0.0");
        i_mot1Value.Text = config.i_mot1.ToString("0.0");
        i_mot2Value.Text = config.i_mot2.ToString("0.0");



    }
    private void OnPopupOverlayPointerPressed(object sender, PointerPressedEventArgs e)
    {
        targetText.Text = oldValue.ToString("0.0");
        keyBoardPopup.IsVisible = false;
    }
    private void OnKeyClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            if (button.Content == ".")
            {
                if (Char.IsDigit(targetText.Text[0]) && !targetText.Text.Contains(button.Content.ToString()))
                {
                    targetText.Text += button.Content;

                }
            }
            else 
            {
                targetText.Text += button.Content;
                if (float.Parse(targetText.Text) > 20.0)
                {
                    targetText.Text = "20.0";
                }
            }
           
        }

    }
    private void OnBackClick(object? sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(targetText.Text))
        {
            // Remove the last character from the text box
            targetText.Text = targetText.Text.Remove(targetText.Text.Length - 1, 1);
            //number = number.Remove(number.Length - 1);
        }

    }
    private void EnterClick(object? sender, RoutedEventArgs e)
    {
        var config = _configration.ReadConfigrations()[0];
        if (targetText.Name== "i_mot2Value")
        {
            config.i_mot2 = float.Parse(targetText.Text);
        }
        else if (targetText.Name == "i_mot1Value")
        {
            config.i_mot1 = float.Parse(targetText.Text);
        }
        else
        {
            config.i_neut = float.Parse(targetText.Text);
        }
        _configration.UpdateConfigration(config);
        setDefaultValues();
        _mainWindow.sendConfig = true;
        keyBoardPopup.IsVisible = false;


    }
    private void ShowNumberKeyBoard(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            if (button.Name=="i_mot2")
            {
                targetText = i_mot2Value;
            }
            else if (button.Name == "i_mot1")
            {
                targetText = i_mot1Value;

            }
            else if (button.Name== "i_neut")
            {
                targetText = i_neutValue;

            }
            oldValue = float.Parse(targetText.Text);
            targetText.Text = "";
            keyBoardPopup.IsVisible = true;

        }

    }

    private void OnKeyUp(object? sender, KeyEventArgs e)
    {
        if (sender is TextBox textBox)
        {
            if (textBox != null && int.TryParse(textBox.Text, out int value))
            {
                // Check if the value exceeds 100 and reset to 100 if necessary.
                if (value > 100)
                {
                    textBox.Text = "100";
                }
            }
        }
        
    }

    private void InnerPopupPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        e.Handled = true;
    }
    private void setDefaultSettings()
    {
        _mainWindow.minimizeBtn.IsVisible = false;


        //Set Track Up
        _mainWindow.HomeTrack.IsVisible = true;
        _mainWindow.HomePolygon.Stroke = Avalonia.Media.Brushes.Black;
        _mainWindow.RecipeSelTrack.IsVisible = false;
        _mainWindow.RunInterfaceTrack.IsVisible = false;
        _mainWindow.RecipePanelTrack.IsVisible = false;
        _mainWindow.RecipeEditTrack.IsVisible = false;
        _mainWindow.SoftwareTrack.IsVisible = false;
        _mainWindow.SettingTrack.IsVisible = true;
        _mainWindow.SettingPolygon.Stroke = Avalonia.Media.Brushes.Black;
        _mainWindow.DiagnosticsTrack.IsVisible = false;
        _mainWindow.AdvanceSettingsTrack.IsVisible = true;
        _mainWindow.AdvanceSettingsPolygon.Stroke = Brush.Parse("#A4275D");


        _mainWindow.TitleBtn.IsVisible = true;
        _mainWindow.Title.Text = "DR-62664A";
        //Set Footer
        _mainWindow.footerMsg.IsVisible = true;
        _mainWindow.footerMsg.Text = "Map Inputs And Outputs, And Set The Board Internal Values";
        _mainWindow.footerMsg.Foreground = Brush.Parse("#A4275D");
        _mainWindow.footer.Background = Brush.Parse("#f2f2f2");
        _mainWindow.footerDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        _mainWindow.footerTime.Text = DateTime.Now.ToString("hh:mm tt");
        _mainWindow.footerDateContainer.IsVisible = true;
        _mainWindow.footerStartBtn.IsVisible = false;
        _mainWindow.adminBtns.IsVisible = false;
    }
}