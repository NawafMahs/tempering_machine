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
    private ConfigrationTable _configration;
    public Admin()
    {
        InitializeComponent();
        _machine=new MachineTable();
        _machine=_machine.ReadMachine();
    }
  
    public Admin(MainWindow mainWindow, UserTable currentUser)
    {
        _currentUser = currentUser;
        _mainWindow = mainWindow;
        _machine=new MachineTable();
        _machine=_machine.ReadMachine();
        _configration = new();

        InitializeComponent();
        setDefaultSettings();
        setDafaultValues();
        _mainWindow.logoBtn.DoubleTapped += AdvanceSettingsView;
    }
    private void AdvanceSettingsView(object? sender, RoutedEventArgs e)
    {
        if (_mainWindow.ContentArea.Content== this )
        {
            _mainWindow.ContentArea.Content = new AdvanceSettings(_mainWindow);

        }

    }
    private void changeValue(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {

            MachineTable data = new MachineTable();
            data.Id = _machine.Id;
            var gridParent = button.Parent as Grid;
            var stack = gridParent.Children[1] as StackPanel;
            var targetText = stack.Children[0] as TextBlock;

            if (button.Content == "–")
            {
                if (int.Parse(targetText.Text) > 0)
                {
                    targetText.Text = (int.Parse(targetText.Text) - 1).ToString();

                }
                else if (gridParent.Tag.ToString() == "pMint" || gridParent.Tag.ToString() == "aMint")
                {
                    targetText.Text = (int.Parse(targetText.Text) - 1).ToString();

                }
            }
            else if (button.Content == "+")
            {
                targetText.Text = (int.Parse(targetText.Text) + 1).ToString();

            }
            if (gridParent.Tag.ToString() == "pMaxt")
            {
                data.PumbMaxHeat = int.Parse(targetText.Text);
                _machine.UpdateMachine(data);
            }
            if (gridParent.Tag.ToString() == "pMint")
            {
                data.PumbMinHeat = int.Parse(targetText.Text);
                _machine.UpdateMachine(data);
            }
            if (gridParent.Tag.ToString() == "tmt")
            {
                data.TankMaxHeat = int.Parse(targetText.Text);
                _machine.UpdateMachine(data);
            }
            if (gridParent.Tag.ToString() == "pd")
            {
                data.PumbDelay = int.Parse(targetText.Text);
                _machine.UpdateMachine(data);
            }
            if (gridParent.Tag.ToString() == "md")
            {
                data.MixerDelay = int.Parse(targetText.Text);
                _machine.UpdateMachine(data);
            }
            if (gridParent.Tag.ToString() == "pouring")
            {
                data.PouringDelay = int.Parse(targetText.Text);
                _machine.UpdateMachine(data);
            }
            if (gridParent.Tag.ToString() == "cooling")
            {
                data.CoolingDelay = int.Parse(targetText.Text);
                _machine.UpdateMachine(data);
            }
            if (gridParent.Tag.ToString() == "heating")
            {
                data.HeatingDelay = int.Parse(targetText.Text);
                _machine.UpdateMachine(data);
            }
            if (gridParent.Tag.ToString() == "aMaxt")
            {
                data.AbsMaxHeat = int.Parse(targetText.Text);
                _machine.UpdateMachine(data);
                _machine = _machine.ReadMachine();
                var allConfigrations = _configration.ReadConfigrations();
                foreach (var item in allConfigrations)
                {
                    item.Max =(int)_machine.AbsMaxHeat;
                    _configration.UpdateConfigration(item);

                }
                _mainWindow.sendConfig = true;

            }
            if (gridParent.Tag.ToString() == "aMint")
            {
                data.AbsMinHeat = int.Parse(targetText.Text);
                _machine.UpdateMachine(data);
                _machine = _machine.ReadMachine();
                var coolingConfig = _configration.ReadConfigrationById("3");
                var pumbConfig = _configration.ReadConfigrationById("4");
                coolingConfig.Min =(int)_machine.AbsMinHeat;
                _configration.UpdateConfigration(coolingConfig);
                pumbConfig.Min = (int)_machine.AbsMinHeat;
                _configration.UpdateConfigration(pumbConfig);
                _mainWindow.sendConfig = true;

            }
            _mainWindow._machine = _machine.ReadMachine();
        }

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
        fountainMinTemp.Text=_machine.PumbMinHeat.ToString();
        absMaxTemp.Text= _machine.AbsMaxHeat.ToString();
        absMinTemp.Text= _machine.AbsMinHeat.ToString();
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
        _mainWindow.AdvanceSettingsTrack.IsVisible = false;
        _mainWindow.SoftwareTrack.IsVisible = false;
        _mainWindow.SettingTrack.IsVisible = true;
        _mainWindow.SettingPolygon.Stroke = Brush.Parse("#A4275D"); ;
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