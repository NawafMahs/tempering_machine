using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using AvaloniaApplication1.DataBase;
using DaireApplication.DataBase;
using DaireApplication.Views;
using System;

namespace DaireApplication;

public partial class Admin : UserControl
{
    private MainWindow? _mainWindow;
    private UserTable? _currentUser;
    private MachineTable _machine;
    public Admin()
    {
        InitializeComponent();
    }
    private void changeValue(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            if (button.Content=="-")
            {

            }
        }

    }
    public Admin(MainWindow mainWindow, UserTable currentUser)
    {
        _currentUser = currentUser;
        _mainWindow = mainWindow;
        _machine=new MachineTable();
        _machine=_machine.ReadMachine();
        InitializeComponent();
        setDefaultSettings();
        setDafaultValues();
    }

    private void setDafaultValues()
    {
        fountainMaxTemp.Text = _machine.PumbMaxHeat.ToString();
        tankMaxTemp.Text = _machine.TankMaxHeat.ToString();
        pumbDelay.Text = _machine.PumbDelay.ToString();
        mixerDelay.Text = _machine.MixerDelay.ToString();
        heatingPause.Text = _machine.HeatingDelay.ToString();
        coolingPause.Text = _machine.CoolingDelay.ToString();
        pouringPause.Text = _machine.PouringDelay.ToString();
    }
    private void setDefaultSettings()
    {
        
        //Set Track Up
        _mainWindow.HomeTrack.IsVisible = true;
        //_mainWindow.HomePolygon.Stroke = Avalonia.Media.Brushes.Black;
        _mainWindow.RecipeSelTrack.IsVisible = false;
        _mainWindow.RunInterfaceTrack.IsVisible = false;
        _mainWindow.RecipePanelTrack.IsVisible = false;
        _mainWindow.RecipeEditTrack.IsVisible = false;
        _mainWindow.DiagnosticsTrack.IsVisible = false;
        _mainWindow.SettingTrack.IsVisible = true;
        _mainWindow.SettingPolygon.Stroke = Brush.Parse("#B01262"); ;
        _mainWindow.TitleBtn.IsVisible = false;
        //_mainWindow.Title.Text = _recipeTable.Name;

        //Set Footer
        _mainWindow.footerMsg.IsVisible = false;
        _mainWindow.footer.Background = Avalonia.Media.Brushes.WhiteSmoke;
        _mainWindow.footerDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        _mainWindow.footerTime.Text = DateTime.Now.ToString("hh:mm tt");
        _mainWindow.footerDateContainer.IsVisible = true;
        _mainWindow.footerStartBtn.IsVisible = false;
        _mainWindow.adminBtns.IsVisible = true;
    }
}