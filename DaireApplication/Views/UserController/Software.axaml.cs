using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Threading;
using AvaloniaApplication1.DataBase;
using DaireApplication.DataBase;
using DaireApplication.ViewModels;
using DaireApplication.Views;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Reflection.Emit;
using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;

namespace DaireApplication;

public partial class Software : UserControl
{
    private MainWindow? _mainWindow;
    public UserTable _user = new();
    public ScreeenTable _screeen = new();
    private Process? _keyboardProcess;



    public Software(MainWindow mainWindow)
    {
        _mainWindow = mainWindow;
        InitializeComponent();
        setDefaultSettings();
        showDefaultValues();




    }
    public Software()
    {
        InitializeComponent();

    }
    private void test(object? sender, RoutedEventArgs e)
    {
       

    }
    private void hidePasswordPopUp(object sender, RoutedEventArgs e)
    {

        passwordInput.Text = "";
        passwordPopupOverlay.IsVisible = false;
    }
    private async void passwordSaveClick(object? sender, RoutedEventArgs e)
    {
        var user = _user.ReadUsers().FirstOrDefault(x=>x.UserName.ToLower()==titelMsg.Tag.ToString().ToLower());
        user.Password = passwordInput.Text;
        if (_user.UpdateUser(user))
        {
            await MainWindow.MessageBox.Show(_mainWindow, "Password Changed Sucseccfully", "Sucsecc");

        }
        else
        {
            await MainWindow.MessageBox.Show(_mainWindow, "Password Does Not Changed Try Again", "Error");

        }

    }
    private void showChangePasswordPopUp(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            var text = button.Content as TextBlock;
            titelMsg.Text = $"New {text.Text} Password:";
            titelMsg.Tag =  text.Text;
            passwordPopupOverlay.IsVisible = true;
        }


    }

    private void hideScreenPopUp(object sender, RoutedEventArgs e)
    {
        slider.Value = 0;
        secreenPopupOverlay.IsVisible = false;
    }
    private async void screenSaveClick(object? sender, RoutedEventArgs e)
    {
        var screenData = _screeen.ReadScreens()?[0];
        string brightnessPath = "/sys/class/backlight/backlight/brightness"; // Try backlight1 if this fails

        if (titelSecreenMsg.Tag.ToString()== "BRIGHTNESS")
        {

            try
            {
                if (!string.IsNullOrEmpty(sliderValue.Text))
                {
                    int brightnessValue = (int)(Int32.Parse(sliderValue.Text) / 100.0 * 255);
                    screenData.brightness = Int32.Parse(sliderValue.Text);
                    _screeen.UpdateScreen(screenData);
                    File.WriteAllText(brightnessPath, brightnessValue.ToString());

                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
       else if (titelSecreenMsg.Tag.ToString() == "AUTO DIM")
        {
            if (!string.IsNullOrEmpty(sliderValue.Text))
            {
                screenData.dimSec = float.Parse(sliderValue.Text) * 60;
                _screeen.UpdateScreen(screenData);
            }
           

        }
      else  if (titelSecreenMsg.Tag.ToString() == "AUTO OFF")
        {
            if (!string.IsNullOrEmpty(sliderValue.Text))
            {
                screenData.offSec = float.Parse(sliderValue.Text) * 60;
                _screeen.UpdateScreen(screenData);
            }
            

        }
        showDefaultValues();



    }
    private void InnerPopupPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        e.Handled = true;
    }
    private void showScreenPopUp(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            var screenData = _screeen.ReadScreens()?[0];

            if (button.Tag.ToString() == "BRIGHTNESS")
            {
                titelSecreenMsg.Text = $"Enter {button.Tag} percentage:";
                titelSecreenMsg.Tag = button.Tag;
                slider.Value = screenData.brightness;
                secreenPopupOverlay.IsVisible = true;
            }
            if (button.Tag.ToString() == "AUTO DIM")
            {
                titelSecreenMsg.Text = $"Enter {button.Tag} value in min:";
                titelSecreenMsg.Tag = button.Tag;
                slider.Value = screenData.dimSec / 60;

                secreenPopupOverlay.IsVisible = true;
            }
            if (button.Tag.ToString() == "AUTO OFF")
            {
                titelSecreenMsg.Text = $"Enter {button.Tag} value in min:";
                titelSecreenMsg.Tag = button.Tag;
                slider.Value = screenData.offSec / 60;

                secreenPopupOverlay.IsVisible = true;
            }

        }
        


    }
       private void OnSliderValueChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is Slider slider)
        {
            sliderValue.Text= slider.Value.ToString();

        }
        


    }



    private (string? fileName, string args) GetKeyboardCommand()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            return ("osk.exe", "");
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            return ("onboard", ""); // or "florence", "matchbox-keyboard"
        return (null, "");
    }
    private void OnTextBoxFocused(object? sender, GotFocusEventArgs e)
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
            },
            EnableRaisingEvents = true
        };

        _keyboardProcess.Exited += (_, _) =>
        {
            Dispatcher.UIThread.Post(() =>
            {
                if (sender is TextBox textBox)
                {
                    CancelButton.Focus();
                }
            });
        };

        try
        {
            _keyboardProcess.Start();
        }
        catch
        {
            // fail silently if keyboard not found
        }
    }

    private void setDefaultSettings()
    {


        //Set Track Up
        _mainWindow.HomeTrack.IsVisible = true;
        _mainWindow.HomePolygon.Stroke = Avalonia.Media.Brushes.Black;
        _mainWindow.RecipeSelTrack.IsVisible = false;
        _mainWindow.RunInterfaceTrack.IsVisible = false;
        _mainWindow.RecipePanelTrack.IsVisible = false;
        _mainWindow.RecipeEditTrack.IsVisible = false;
        _mainWindow.SettingTrack.IsVisible = true;
        _mainWindow.SettingPolygon.Stroke = Avalonia.Media.Brushes.Black;
        _mainWindow.DiagnosticsTrack.IsVisible = false;
        _mainWindow.AdvanceSettingsTrack.IsVisible = false;
        _mainWindow.SoftwareTrack.IsVisible = true;
        _mainWindow.SoftwarePolygon.Stroke = Brush.Parse("#A4275D");


        _mainWindow.TitleBtn.IsVisible = false;
        //Set Footer
        _mainWindow.footerMsg.IsVisible = false;
        _mainWindow.footer.Background = Brush.Parse("#f2f2f2");
        _mainWindow.footerDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        _mainWindow.footerTime.Text = DateTime.Now.ToString("hh:mm tt");
        _mainWindow.footerDateContainer.IsVisible = true;
        _mainWindow.footerStartBtn.IsVisible = false;
        _mainWindow.adminBtns.IsVisible = false;
    }

    private void showDefaultValues() 
    {
        var users = _user.ReadUsers();
        var allUIUsers = this.GetLogicalDescendants()
                   .OfType<TextBlock>()
                   .Where(cb => cb.Classes.Contains("user"))
                   .ToList();
        for (int i = 0; i < allUIUsers.Count; i++)
        {
            allUIUsers[i].Text = users[i].UserName;
        }
        var screenData = _screeen.ReadScreens()?[0];

        brightnessValue.Text = screenData?.brightness.ToString();
        dimValue.Text = (screenData?.dimSec/60.0).ToString();
        offValue.Text = (screenData?.offSec/60.0).ToString();
    }



  
}