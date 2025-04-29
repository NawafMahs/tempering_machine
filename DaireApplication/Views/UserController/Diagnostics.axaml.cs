using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using AvaloniaApplication1.DataBase;
using DaireApplication.DataBase;
using DaireApplication.ViewModels;
using DaireApplication.Views;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DaireApplication;

public partial class Diagnostics : UserControl
{
    private MainWindow? _mainWindow;
    private ErrorSettingsTable _error=new();
    public string GrayColor="#666666";
    public string RedColor= "#FF0000";
    public string GreenColor= "#71C837";
    public string PinkColor= "#AF196F";
    public string OrangeColor= "#FF6600";
    public List<Rectangle> flagRectangles { get; set; }
    public List<Control> InputesElements { get; set; }
    public List<Control> MotoreState { get; set; }
    public List<Control> hvoOutPuts { get; set; }
    public List<Control> lvoOutPuts { get; set; }

    public Diagnostics()
    {

        InitializeComponent();
    }
    public Diagnostics(MainWindow mainWindow)
    {
        _mainWindow = mainWindow;

        InitializeComponent();
        setDefaultSettings();
        getUiElementes();


    }

    private void motorClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            var grid= button.Content as Grid;
            var stackPanel = grid.Children[0] as StackPanel;
            var text = stackPanel.Children[1] as TextBlock;
            if (text.Text=="ON")
            {
                _mainWindow.boardIsMotorOn = 0;
                _mainWindow.boardMotorBitNumber = int.Parse(grid.Tag.ToString());

            }
            else if (text.Text == "OFF")
            {
                _mainWindow.boardIsMotorOn = 1;
                _mainWindow.boardMotorBitNumber = int.Parse(grid.Tag.ToString());

            }
        }

    } 
    private void hvoClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            var grid= button.Content as Grid;
            var text = grid.Children[1] as TextBlock;
            if (text.Text=="ON")
            {
                _mainWindow.boardIsHvoOn = 0;
                _mainWindow.boardHvoBitNumber = int.Parse(grid.Tag.ToString());

            }
            else if (text.Text == "OFF")
            {
                _mainWindow.boardIsHvoOn = 1;
                _mainWindow.boardHvoBitNumber = int.Parse(grid.Tag.ToString());

            }
        }

    } 
    private void lvoClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            var grid= button.Content as Grid;
            var stack= button.Content as StackPanel;
            if (grid!=null)
            {
                var text = grid.Children[1] as TextBlock;
                if (text.Text == "ON")
                {
                    _mainWindow.boardIsLvoOn = 0;
                    _mainWindow.boardLvoBitNumber = int.Parse(grid.Tag.ToString());

                }
                else if (text.Text == "OFF")
                {
                    _mainWindow.boardIsLvoOn = 1;
                    _mainWindow.boardLvoBitNumber = int.Parse(grid.Tag.ToString());

                }
            }
            else if(stack != null)
            {
                var text = stack.Children[1] as TextBlock;
                if (text.Text == "ON")
                {
                    _mainWindow.boardIsLvoOn = 0;
                    _mainWindow.boardLvoBitNumber = int.Parse(stack.Tag.ToString());

                }
                else if (text.Text == "OFF")
                {
                    _mainWindow.boardIsLvoOn = 1;
                    _mainWindow.boardLvoBitNumber = int.Parse(stack.Tag.ToString());

                }
            }
           
        }

    }

    private void resetErrorClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
           _mainWindow.resetError = true; 
        }

    }
    private void getUiElementes() 
    {
        var error = _error.ReadErrorSettings()[0];

        if (error.phaseNumber == 1)
        {
            phaseContainer.Background = Avalonia.Media.Brushes.Gray;
            phaseContainer.IsEnabled = false;
        }
        else
        {
            phaseContainer.Background = Brush.Parse("#E6E6E6");
            phaseContainer.IsEnabled = true;
        }

        flagRectangles = this.GetLogicalDescendants()
               .OfType<Rectangle>()
               .Where(cb => cb.Classes.Contains("flag"))
               .ToList();

         InputesElements = this.GetLogicalDescendants()
                 .OfType<Control>()
                 .Where(c => c.Classes.Contains("in") && (c is Grid || c is Ellipse))
                 .ToList();
        MotoreState = this.GetLogicalDescendants()
                 .OfType<Control>()
                 .Where(c => c.Classes.Contains("motorState") && (c is Grid || c is Ellipse))
                 .ToList();
        hvoOutPuts = this.GetLogicalDescendants()
                 .OfType<Control>()
                 .Where(c => c.Classes.Contains("hvo") && (c is Grid || c is Ellipse))
                 .ToList();
        lvoOutPuts = this.GetLogicalDescendants()
                .OfType<Control>()
                .Where(c => c.Classes.Contains("lvo") && (c is Grid||c is StackPanel || c is Ellipse))
                .ToList();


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
        _mainWindow.DiagnosticsPolygon.Stroke = Brush.Parse("#A4275D");

        _mainWindow.TitleBtn.IsVisible = false;

        _mainWindow.TitleBtn.IsVisible = true;
        _mainWindow.Title.Text = "DR-62664A";
        //Set Footer
        _mainWindow.footerMsg.IsVisible = true;
        _mainWindow.footerMsg.Text= "Read Values, And Control Outputs Manually";
        _mainWindow.footerMsg.Foreground= Brush.Parse("#A4275D");
        _mainWindow.footer.Background = Avalonia.Media.Brushes.WhiteSmoke;
        _mainWindow.footerDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        _mainWindow.footerTime.Text = DateTime.Now.ToString("hh:mm tt");
        _mainWindow.footerDateContainer.IsVisible = true;
        _mainWindow.footerStartBtn.IsVisible = false;
        _mainWindow.adminBtns.IsVisible = false;
    }
}