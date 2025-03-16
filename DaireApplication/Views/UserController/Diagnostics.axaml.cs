using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using AvaloniaApplication1.DataBase;
using DaireApplication.Views;
using System;

namespace DaireApplication;

public partial class Diagnostics : UserControl
{
    private MainWindow? _mainWindow;

    public Diagnostics()
    {

        InitializeComponent();
    }
    public Diagnostics(MainWindow mainWindow)
    {
        _mainWindow = mainWindow;

        InitializeComponent();
        setDefaultSettings();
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
        _mainWindow.SettingTrack.IsVisible = true;
        _mainWindow.SettingPolygon.Stroke = Avalonia.Media.Brushes.Black; 
        _mainWindow.DiagnosticsTrack.IsVisible = true;
        _mainWindow.DiagnosticsPolygon.Stroke = Brush.Parse("#B01262");

        _mainWindow.TitleBtn.IsVisible = false;

        _mainWindow.TitleBtn.IsVisible = true;
        _mainWindow.Title.Text = "DR-62664A";
        //Set Footer
        _mainWindow.footerMsg.IsVisible = true;
        _mainWindow.footerMsg.Text= "Read Values, And Control Outputs Manually";
        _mainWindow.footerMsg.Foreground= Brush.Parse("#B01262");
        _mainWindow.footer.Background = Avalonia.Media.Brushes.WhiteSmoke;
        _mainWindow.footerDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        _mainWindow.footerTime.Text = DateTime.Now.ToString("hh:mm tt");
        _mainWindow.footerDateContainer.IsVisible = true;
        _mainWindow.footerStartBtn.IsVisible = false;
        _mainWindow.adminBtns.IsVisible = false;
    }
}