using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using AvaloniaApplication1.DataBase;
using DaireApplication.Views;
using System;

namespace DaireApplication;

public partial class Admin : UserControl
{
    private MainWindow? _mainWindow;
    private UserTable? _currentUser;
    public Admin()
    {
        InitializeComponent();
    } 
    public Admin(MainWindow mainWindow, UserTable currentUser)
    {
        _currentUser = currentUser;
        _mainWindow = mainWindow;
        InitializeComponent();
        setDefaultSettings();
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