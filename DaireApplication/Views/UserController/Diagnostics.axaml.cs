using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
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
using System.Diagnostics.Tracing;
using System.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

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
    TextBlock targetText = new TextBlock();
    Button targetButton = new Button();
    float oldValue = 0;
    bool isNegative = false;
    public MachineTable _machine { get; set; }


    public Diagnostics()
    {

        InitializeComponent();

    }
    public Diagnostics(MainWindow mainWindow)
    {
        _mainWindow = mainWindow;
        _machine = new MachineTable();

        InitializeComponent();
        setDefaultSettings();
        getUiElementes();

        _mainWindow.holdingRegister.setTemp1 = -10000;
        _mainWindow.holdingRegister.setTemp2 = -10000;
        _mainWindow.holdingRegister.setTemp3 = -10000;
        _mainWindow.holdingRegister.setTemp4 = -10000;
        mainWindow.isWriting = true;
        _mainWindow.logoBtn.Holding += AdvanceSettingsView;



    }
    public void AdvanceSettingsView(object? sender, RoutedEventArgs e)
    {
        if (_mainWindow.ContentArea.Content == this)
        {
            _mainWindow.ContentArea.Content = new AdvanceSettings(_mainWindow);

        }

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
                _mainWindow.holdingRegister.motor = (ushort)(_mainWindow.holdingRegister.motor & ~(1 << int.Parse(grid.Tag.ToString())));

            }
            else if (text.Text == "OFF")
            {
                _mainWindow.holdingRegister.motor = (ushort)(_mainWindow.holdingRegister.motor | (1 << int.Parse(grid.Tag.ToString())));
            }
            _mainWindow.isWriting = true;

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
                _mainWindow.holdingRegister.hvOut = (ushort)(_mainWindow.holdingRegister.hvOut & ~(1 << int.Parse(grid.Tag.ToString())));

            }
            else if (text.Text == "OFF")
            {
                _mainWindow.holdingRegister.hvOut = (ushort)(_mainWindow.holdingRegister.hvOut | (1 << int.Parse(grid.Tag.ToString())));

            }
            _mainWindow.isWriting = true;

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
                    _mainWindow.holdingRegister.lvOut = (ushort)(_mainWindow.holdingRegister.lvOut & ~(1 << int.Parse(grid.Tag.ToString())));

                }
                else if (text.Text == "OFF")
                {
                    _mainWindow.holdingRegister.lvOut = (ushort)(_mainWindow.holdingRegister.lvOut | (1 << int.Parse(grid.Tag.ToString())));
                }

            }
            else if(stack != null)
            {
                var text = stack.Children[1] as TextBlock;
                if (text.Text == "ON")
                {
                    _mainWindow.holdingRegister.lvOut = (ushort)(_mainWindow.holdingRegister.lvOut & ~(1 << int.Parse(stack.Tag.ToString())));

                }
                else if (text.Text == "OFF")
                {
                    _mainWindow.holdingRegister.lvOut = (ushort)(_mainWindow.holdingRegister.lvOut | (1 << int.Parse(stack.Tag.ToString())));
                }
            }
            _mainWindow.isWriting = true;


        }

    }

    private void resetErrorClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            _mainWindow.holdingRegister.resetError = (ushort)(_mainWindow.holdingRegister.resetError | (1 << 0));
            _mainWindow.isWriting = true;
        }

    }

    private void ChangeTempMode(object sender, RoutedEventArgs e)
    {
        float number =0;

        if (sender is Border border) 
        {
            if (border.Tag.ToString()=="t1")
            {
                number = float.Parse(t1Text.Text);
            }
            else if(border.Tag.ToString() == "t2")
            {
                number = float.Parse(t2Text.Text);
            }
            else if (border.Tag.ToString() == "t3")
            {
                number = float.Parse(t3Text.Text);
            }
            else if (border.Tag.ToString() == "t4")
            {
                number = float.Parse(t4Text.Text);
            }
            var parent = border.Parent as StackPanel;
            var brother = parent.Children[1] as Border;

            List<TextBlock> allTexts= new ();
            if (brother.Tag?.ToString() == "t1")
            {
                allTexts.Add(t1Container.Children[0] as TextBlock);
                allTexts.Add(t1Container.Children[1] as TextBlock);
                allTexts.Add(t1Container.Children[2] as TextBlock);

            }
            else if (brother.Tag?.ToString() == "t2")
            {
                allTexts.Add(t2Container.Children[0] as TextBlock);
                allTexts.Add(t2Container.Children[1] as TextBlock);
                allTexts.Add(t2Container.Children[2] as TextBlock);
            }
            else if (brother.Tag?.ToString() == "t3")
            {
                allTexts.Add(t3Container.Children[0] as TextBlock);
                allTexts.Add(t3Container.Children[1] as TextBlock);
                allTexts.Add(t3Container.Children[2] as TextBlock);
            }
            else if (brother.Tag?.ToString() == "t4")
            {
                allTexts.Add(t4Container.Children[0] as TextBlock);
                allTexts.Add(t4Container.Children[1] as TextBlock);
                allTexts.Add(t4Container.Children[2] as TextBlock);
            }
          
            var button=border.Child as Button;
            if (button.Content.ToString()=="M") 
            {
                allTexts[0].Foreground = Brush.Parse("#231f20");  // black
                allTexts[1].Foreground = Brush.Parse("#af196f");  // pink
                allTexts[2].Foreground = Brush.Parse("#231f20");  // black
                button.Foreground = Brush.Parse("#af196f");
                button.Content = "A";
                if (button.Tag.ToString() == "t1")
                {
                    _mainWindow.holdingRegister.setTemp1 = (int)(number * 10);

                }
                else if (button.Tag.ToString() == "t2")
                {
                    _mainWindow.holdingRegister.setTemp2 = (int)(number * 10);


                }
                else if (button.Tag.ToString() == "t3")
                {
                    _mainWindow.holdingRegister.setTemp3 = (int)(number * 10);


                }
                else if (button.Tag.ToString() == "t4")
                {
                    _mainWindow.holdingRegister.setTemp4 = (int)(number * 10);


                }
                _mainWindow.isWriting = true;

            }
            else
            {
                foreach (var item in allTexts)
                {
                    item.Foreground = Brush.Parse("#808080");  //gray
                }
                
                button.Foreground = Brush.Parse("#4d4d4d");
                button.Content = "M";
                if (button.Tag.ToString()=="t1")
                {
                    _mainWindow.holdingRegister.setTemp1 = -10000;

                }
                else if (button.Tag.ToString() == "t2")
                {
                    _mainWindow.holdingRegister.setTemp2 = -10000;

                }
                else if (button.Tag.ToString() == "t3")
                {
                    _mainWindow.holdingRegister.setTemp3 = -10000;

                }
                else if (button.Tag.ToString() == "t4")
                {
                    _mainWindow.holdingRegister.setTemp4 = -10000;

                }
                _mainWindow.isWriting = true;


            }
        }
        else if(sender is Button btn)
        {
            if (btn.Tag.ToString() == "t1")
            {
                number = float.Parse(t1Text.Text);
            }
            else if (btn.Tag.ToString() == "t2")
            {
                number = float.Parse(t2Text.Text);
            }
            else if (btn.Tag.ToString() == "t3")
            {
                number = float.Parse(t3Text.Text);
            }
            else if (btn.Tag.ToString() == "t4")
            {
                number = float.Parse(t4Text.Text);
            }
            var border1 = btn.Parent as Border;
            var parent = border1.Parent as StackPanel;

            var brother = parent.Children[1] as Border;

            List<TextBlock> allTexts = new();
            if (brother.Tag?.ToString() == "t1")
            {
                allTexts.Add(t1Container.Children[0] as TextBlock);
                allTexts.Add(t1Container.Children[1] as TextBlock);
                allTexts.Add(t1Container.Children[2] as TextBlock);

            }
            else if (brother.Tag?.ToString() == "t2")
            {
                allTexts.Add(t2Container.Children[0] as TextBlock);
                allTexts.Add(t2Container.Children[1] as TextBlock);
                allTexts.Add(t2Container.Children[2] as TextBlock);
            }
            else if (brother.Tag?.ToString() == "t3")
            {
                allTexts.Add(t3Container.Children[0] as TextBlock);
                allTexts.Add(t3Container.Children[1] as TextBlock);
                allTexts.Add(t3Container.Children[2] as TextBlock);
            }
            else if (brother.Tag?.ToString() == "t4")
            {
                allTexts.Add(t4Container.Children[0] as TextBlock);
                allTexts.Add(t4Container.Children[1] as TextBlock);
                allTexts.Add(t4Container.Children[2] as TextBlock);
            }

            var button = border1.Child as Button;
            if (button.Content.ToString() == "M")
            {
                allTexts[0].Foreground = Brush.Parse("#231f20");  // black
                allTexts[1].Foreground = Brush.Parse("#af196f");  // pink
                allTexts[2].Foreground = Brush.Parse("#231f20");  // black
                button.Foreground = Brush.Parse("#af196f");
                button.Content = "A";
                if (button.Tag.ToString() == "t1")
                {
                    _mainWindow.holdingRegister.setTemp1 = (int)(number * 10);

                }
                else if (button.Tag.ToString() == "t2")
                {
                    _mainWindow.holdingRegister.setTemp2 = (int)(number * 10);


                }
                else if (button.Tag.ToString() == "t3")
                {
                    _mainWindow.holdingRegister.setTemp3 = (int)(number * 10);


                }
                else if (button.Tag.ToString() == "t4")
                {
                    _mainWindow.holdingRegister.setTemp4 = (int)(number * 10);


                }
                _mainWindow.isWriting = true;


            }
            else
            {
                foreach (var item in allTexts)
                {
                    item.Foreground = Brush.Parse("#808080");  //gray
                }

                button.Foreground = Brush.Parse("#4d4d4d");
                button.Content = "M";
                if (button.Tag.ToString() == "t1")
                {
                    _mainWindow.holdingRegister.setTemp1 = -10000;

                }
                else if (button.Tag.ToString() == "t2")
                {
                    _mainWindow.holdingRegister.setTemp2 = -10000;

                }
                else if (button.Tag.ToString() == "t3")
                {
                    _mainWindow.holdingRegister.setTemp3 = -10000;

                }
                else if (button.Tag.ToString() == "t4")
                {
                    _mainWindow.holdingRegister.setTemp4 = -10000;

                }
                _mainWindow.isWriting = true;

            }
        }
    }

    private void OnPopupOverlayPointerPressed(object sender, PointerPressedEventArgs e)
    {
        if (isNegative)
        {
            targetText.Text = "-" + oldValue.ToString("0.0");

        }
        else
        {
            targetText.Text = "+" + oldValue.ToString("0.0");

        }
        keyBoardPopup.IsVisible = false;
    }
    private void InnerPopupPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        e.Handled = true;
    }
    private void OnKeyClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            if ((button.Content=="+"|| button.Content == "-")&& targetText.Text.Length>0)
            {

            }
            else if((targetText.Text.Length==0 && button.Content == ".")||(targetText.Text.Contains(".")&& button.Content == "."))
            {

            }
            else
            {
                targetText.Text += button.Content;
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
        if (sender is Button button)
        {
            bool canEdit = targetButton.Content == "A";
            if (!string.IsNullOrEmpty(targetText.Text))
            {
                float number = float.Parse(targetText.Text);

                if (char.IsDigit(targetText.Text[0]))
                {
                    targetText.Text = "+" + number.ToString("0.0");
                }
                else
                {
                    targetText.Text = number.ToString("0.0");
                }

                var machine = _machine.ReadMachine();
                if (button.Tag.ToString() == "t1")
                {
                    if (canEdit)
                    {
                        _mainWindow.holdingRegister.setTemp1 = (int)(number * 10);

                    }
                    machine.setTemp1 = number;

                }
                else if (button.Tag.ToString() == "t2")
                {
                    if (canEdit)
                    {
                        _mainWindow.holdingRegister.setTemp2 = (int)(number * 10);

                    }
                    machine.setTemp2 = number;


                }
                else if (button.Tag.ToString() == "t3")
                {
                    if (canEdit)
                    {
                        _mainWindow.holdingRegister.setTemp3 = (int)(number * 10);

                    }
                    machine.setTemp3 = number;


                }
                else if (button.Tag.ToString() == "t4")
                {
                    if (true)
                    {
                        _mainWindow.holdingRegister.setTemp4 = (int)(number * 10);

                    }
                    machine.setTemp4 = number;


                }
                _machine.UpdateMachine(machine);
                getUiElementes();
                if (canEdit)
                {
                    _mainWindow.isWriting = true;

                }

                keyBoardPopup.IsVisible = false;
            }
         
        }
        
    }
    private void ShowNumberKeyBoard(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Border border)
        {
            var parent = border.Parent as StackPanel;
            var brother = parent.Children[0] as Border;
            targetButton = brother.Child as Button;
            if (border.Tag?.ToString() == "t1")
            {
                targetText = t1Text;
            }
            else if (border.Tag?.ToString() == "t2")
            {
                targetText = t2Text;

            }
            else if (border.Tag?.ToString() == "t3")
            {
                targetText = t3Text;

            }
            else if (border.Tag?.ToString() == "t4")
            {
                targetText = t4Text;
            }
            enterBtn.Tag = border.Tag;

            isNegative = targetText.Text.StartsWith("-");

            oldValue = float.Parse(targetText.Text.Substring(1));
            targetText.Text = "";
            keyBoardPopup.IsVisible = true;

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
        var machine=_machine.ReadMachine();
        t1Text.Text = char.IsDigit(machine.setTemp1.ToString()[0])?"+"+ machine.setTemp1.ToString(): machine.setTemp1.ToString();
        t2Text.Text = char.IsDigit(machine.setTemp2.ToString()[0]) ? "+" + machine.setTemp2.ToString() : machine.setTemp2.ToString();
        t3Text.Text = char.IsDigit(machine.setTemp3.ToString()[0]) ? "+" + machine.setTemp3.ToString() : machine.setTemp3.ToString();
        t4Text.Text = char.IsDigit(machine.setTemp4.ToString()[0]) ? "+" + machine.setTemp4.ToString() : machine.setTemp4.ToString();


    }
    private void setDefaultSettings()
    {

        _mainWindow.minimizeBtn.IsVisible = false;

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