using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using DaireApplication.ViewModels;
using DaireApplication.Views;
using System;
using System.Reflection.Emit;

namespace DaireApplication;

public partial class Software : UserControl
{
    private MainWindow? _mainWindow;

    public Software(MainWindow mainWindow)
    {
        _mainWindow = mainWindow;
        InitializeComponent();
        setDefaultSettings();

    }
    public Software()
    {
        InitializeComponent();

    }
    private void test(object? sender, RoutedEventArgs e)
    {
        // turn off screen
        //BrightnessManager.TurnOffScreen();

        //brightness
        //BrightnessManager.SetBrightness((byte) 30);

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
        _mainWindow.SoftwarePolygon.Stroke = Brush.Parse("#B01262");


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
}