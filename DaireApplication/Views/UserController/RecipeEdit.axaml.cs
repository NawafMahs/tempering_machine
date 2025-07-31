using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using AvaloniaApplication1.DataBase;
using DaireApplication.Views;
using System;

namespace DaireApplication;

public partial class RecipeEdit : UserControl
{
    Button controllButton = new Button();
    private MainWindow? _mainWindow;
    private UserTable? _currentUser;
    private RecipeTable? _recipeTable;


    public RecipeEdit()
    {
        InitializeComponent();
    }
    public RecipeEdit(MainWindow mainWindow, UserTable currentUser,RecipeTable recipeTable)
    {
        _currentUser = currentUser;
        _mainWindow = mainWindow;
        _recipeTable=recipeTable;
        InitializeComponent();
        setDefaultSettings();
    }

    string oldNumber = "";
    private void OnKeyClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {

            var StackPanel = controllButton.Content as StackPanel;
            var Label = StackPanel.Children;
            if (Label[1] is TextBlock targetText)
            {
                //number += button.Content?.ToString();
                targetText.Text += button.Content ;
            }
            // Append the button's content to the input box
            //InputTextBox.Text += button.Content?.ToString();
        }

    }
    private void OnBackClick(object? sender, RoutedEventArgs e)
    {
        var StackPanel = controllButton.Content as StackPanel;
        var Label = StackPanel.Children;
        if (Label[1] is TextBlock targetText)
        {
            if (!string.IsNullOrEmpty(targetText.Text))
            {
                // Remove the last character from the text box
                targetText.Text = targetText.Text.Remove(targetText.Text.Length -1, 1);
                //number = number.Remove(number.Length - 1);
            }
        }

    }
    private void EnterClick(object? sender, RoutedEventArgs e)
    {
        RecipeTable recipe = new RecipeTable();
        recipe.Id = _recipeTable.Id;
        recipe.Mixer = null;
        recipe.Fountain = null;
        recipe.MoldHeater = null;
        recipe.Vibration = null;
        recipe.VibHeater = null;
        recipe.Pedal = null;
        //getting the btn value
        var heatingStackPanel = heatingBtn.Content as StackPanel;
        var heatingLabel = heatingStackPanel.Children; 
        var heatingText = heatingLabel[1] as TextBlock;

        var coolingStackPanel = coolingBtn.Content as StackPanel;
        var coolingLabel = coolingStackPanel.Children;
        var coolingText = coolingLabel[1] as TextBlock;


        var StackPanel = controllButton.Content as StackPanel;
        var Label = StackPanel.Children;
        var targetText = Label[1] as TextBlock;
        var activeTxt= Label[0] as TextBlock;
        switch (activeTxt.Text)
        {
            case "HEATING:":
                if (!string.IsNullOrEmpty(targetText.Text))
                {
                    int value = Int32.Parse(targetText.Text);
                    if (value>60)
                    {
                        tempErrorMsg.Text = "Heating Tempreature must be lower than 60 °C";
                        return;
                    }
                    else if (value<40)
                    {
                        tempErrorMsg.Text = "Heating Tempreature must be greater than 40 °C";
                        return;

                    }
                    else
                    {
                        recipe.CoolingGoal = 0;
                        recipe.PouringGoal = 0;
                        recipe.HeatingGoal = value;
                        _recipeTable.UpdateRecipe(recipe);
                        tempErrorMsg.Text = "";
                        heatingBtn.IsEnabled = true;
                        coolingBtn.IsEnabled = true;
                        pouringBtn.IsEnabled = true;
                        PopupOverlay.IsVisible = false;
                        setDefaultSettings();

                    }
                }
                break;
            case "POURING:":
                if (!string.IsNullOrEmpty(targetText.Text))
                {
                    int value = Int32.Parse(targetText.Text);
                    if (string.IsNullOrEmpty(heatingText.Text)||string.IsNullOrEmpty(coolingText.Text))
                    {
                        tempErrorMsg.Text = $"Enter heating and cooling tempreature first";
                        return;
                    }
                    if (value >  Int32.Parse(heatingText.Text))
                    {
                        tempErrorMsg.Text = $"Pouring Tempreature must be lower than Heating Tempreatur({heatingText.Text}°C)";
                        return;
                    }
                    else if (value < Int32.Parse(coolingText.Text))
                    {
                        tempErrorMsg.Text = $"Pouring Tempreature must be greater than Cooling Tempreatur({coolingText.Text}°C)";
                        return;


                    }
                    else
                    {
                        recipe.HeatingGoal = 0;
                        recipe.CoolingGoal = 0;
                        recipe.PouringGoal = value;
                        _recipeTable.UpdateRecipe(recipe);
                        tempErrorMsg.Text = "";
                        heatingBtn.IsEnabled = true;
                        coolingBtn.IsEnabled = true;
                        pouringBtn.IsEnabled = true;
                        PopupOverlay.IsVisible = false;
                        setDefaultSettings();

                    }
                }
                break;
            case "COOLING:":
                if (!string.IsNullOrEmpty(targetText.Text))
                {
                    int value = Int32.Parse(targetText.Text);
                    if (value > 40)
                    {
                        tempErrorMsg.Text = "Cooling Tempreature must be lower than 40 °C";
                        return;

                    }
                    else if (value < 20)
                    {
                        tempErrorMsg.Text = "Cooling Tempreature must be greater than 20 °C";
                        return;

                    }
                    else
                    {
                        recipe.HeatingGoal = 0;
                        recipe.PouringGoal = 0;
                        recipe.CoolingGoal = value;
                        _recipeTable.UpdateRecipe(recipe);
                        tempErrorMsg.Text = "";
                        heatingBtn.IsEnabled = true;
                        coolingBtn.IsEnabled = true;
                        pouringBtn.IsEnabled = true;
                        PopupOverlay.IsVisible = false;
                        setDefaultSettings();

                    }
                }
                break;
        }

     


        
    }
    private void showPopUp(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            heatingBtn.IsEnabled = false;
            coolingBtn.IsEnabled = false;
            pouringBtn.IsEnabled = false;
            button.IsEnabled = true;
            var StackPanel = button.Content as StackPanel;
            var Label = StackPanel.Children;
            if (Label[1] is TextBlock targetText)
            {
                oldNumber = targetText.Text;
            }
            controllButton = button;
            PopupOverlay.IsVisible = true;
        }

    }
    private void OnPopupOverlayPointerPressed(object sender, PointerPressedEventArgs e)
    {
        // Close the popup when clicking outside of it
        //controllButton.Foreground = Avalonia.Media.Brushes.Black;
        var StackPanel = controllButton.Content as StackPanel;
        var Label = StackPanel.Children;
        if (Label[1] is TextBlock targetText)
        {
            //number += button.Content?.ToString();
            targetText.Text = oldNumber;
        }
        tempErrorMsg.Text = "";
        heatingBtn.IsEnabled = true;
        coolingBtn.IsEnabled = true;
        pouringBtn.IsEnabled = true;

        PopupOverlay.IsVisible = false;
    }

    private void setDefaultSettings()
    {
        //set Values
        _recipeTable = _recipeTable.ReadRecipesById(_recipeTable.Id.ToString());
        heatingValue.Text = _recipeTable?.HeatingGoal == 0 ? "" : _recipeTable?.HeatingGoal.ToString(); 
        coolingValue.Text = _recipeTable?.CoolingGoal == 0 ? "" : _recipeTable?.CoolingGoal.ToString();
        pouringValue.Text = _recipeTable?.PouringGoal == 0 ? "" : _recipeTable?.PouringGoal.ToString();

        //Set Track Up
        _mainWindow.HomeTrack.IsVisible = true;
        //_mainWindow.HomePolygon.Stroke = Avalonia.Media.Brushes.Black;
        _mainWindow.RecipePanelTrack.IsVisible = true;
        _mainWindow.RecipePanelPolygon.Stroke = Avalonia.Media.Brushes.Black;
        _mainWindow.RecipeEditTrack.IsVisible = true;
        _mainWindow.RecipeEditPolygon.Stroke = Brush.Parse("#A4275D");
        _mainWindow.RunInterfaceTrack.IsVisible = false;
        _mainWindow.RecipeSelTrack.IsVisible = false;
        _mainWindow.SettingTrack.IsVisible = false;
        _mainWindow.DiagnosticsTrack.IsVisible = false;

        _mainWindow.TitleBtn.IsVisible = true;
        _mainWindow.Title.Text = _recipeTable.Name;

        //Set Footer
        _mainWindow.footerMsg.Text = "Select the tempereture to edit it";
        _mainWindow.footer.Background = Avalonia.Media.Brushes.WhiteSmoke;
        _mainWindow.footerMsg.Foreground = Brush.Parse("#A4275D");
        _mainWindow.footerDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        _mainWindow.footerTime.Text = DateTime.Now.ToString("hh:mm tt");
        _mainWindow.footerDateContainer.IsVisible = true;
        _mainWindow.footerStartBtn.IsVisible = false;
        _mainWindow.adminBtns.IsVisible = false;
    }
}