using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using AvaloniaApplication1.DataBase;
using DaireApplication.Views;
using System;
using System.Drawing;

namespace DaireApplication;

public partial class Settings : UserControl
{
    Button controllButton = new Button();
    private MainWindow? _mainWindow;
    private UserTable? _currentUser;
    private RecipeTable? _recipeTable;

    public Settings()
    {
        InitializeComponent();

    }
    public Settings(MainWindow mainWindow, UserTable currentUser,RecipeTable recipeTable)
    {
        _currentUser = currentUser;
        _mainWindow = mainWindow;
        _recipeTable = recipeTable;
        //_mainWindow.FindControl<TextBlock>("Title").Text=
        InitializeComponent();

        setDefaultSettings();
    }


  
    private void toggelOnOffClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            var StackPanel = button.Content as StackPanel;
            var Label = StackPanel.Children;
            var underLine = Label[2] as Avalonia.Controls.Shapes.Rectangle;
            if (Label[1] is Label targetLable)
            {
                if (targetLable.Content == "ON")
                {
                    targetLable.Content = "OFF";
                    underLine.Fill = Brush.Parse("#666666");

                }
                else
                {
                    targetLable.Content = "ON";
                    underLine.Fill = Brush.Parse("#B01262");


                }
            }
        }

    } 
    private void PedalBtn(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            var StackPanel = button.Content as StackPanel;
            var Label = StackPanel.Children;
            var underLine = Label[1] as Avalonia.Controls.Shapes.Rectangle;
            if (Label[0] is TextBlock targetLable)
            {
                if (targetLable.Text == "AUTO")
                {
                    targetLable.Text = "MANUAL";
                    underLine.Fill = Brush.Parse("#666666");
                    PedalAutoContainer.IsEnabled = false;

                }
                else
                {
                    targetLable.Text = "AUTO";
                    underLine.Fill = Brush.Parse("#B01262");
                    PedalAutoContainer.IsEnabled = true;



                }
            }
        }

    }
   
    
    

   
    private void setDefaultSettings()
    {
        //Set Track Up
        _mainWindow.HomeTrack.IsVisible = true;
        _mainWindow.HomePolygon.Stroke = Avalonia.Media.Brushes.Black;
        _mainWindow.RecipeSelTrack.IsVisible = true;
        _mainWindow.RecipeSelPolygon.Stroke = Avalonia.Media.Brushes.Black;
        _mainWindow.RunInterfaceTrack.IsVisible = true;
        _mainWindow.RunInterfacePolygon.Stroke = Brush.Parse("#B01262");
        _mainWindow.RecipePanelTrack.IsVisible = false;
        _mainWindow.RecipeEditTrack.IsVisible = false;
        _mainWindow.SettingTrack.IsVisible = false;
        _mainWindow.DiagnosticsTrack.IsVisible = false;
        _mainWindow.TitleBtn.IsVisible = true;
        _mainWindow.Title.Text = _recipeTable.Name;

        //Set Footer
        _mainWindow.footerMsg.Text = "Ready";
        _mainWindow.footer.Background = Avalonia.Media.Brushes.WhiteSmoke;
        _mainWindow.footerMsg.Foreground = Avalonia.Media.Brushes.Green;
        _mainWindow.footerDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        _mainWindow.footerTime.Text = DateTime.Now.ToString("hh:mm tt");
        _mainWindow.footerDateContainer.IsVisible = true;
        _mainWindow.footerStartBtn.IsVisible = true;
        _mainWindow.adminBtns.IsVisible = false;
    }
}