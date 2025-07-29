using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using AvaloniaApplication1.DataBase;
using DaireApplication.DataBase;
using DaireApplication.Views;
using DaireApplication.Components;
using System;

namespace DaireApplication;

/// <summary>
/// Admin Control Panel - Machine Temperature & Timing Configuration Interface
/// 
/// This class provides the administrative interface for configuring critical machine parameters
/// including temperature settings, timing delays, and safety limits. It uses the custom
/// NumericUpDown component for consistent UI and validation across all numeric inputs.
/// 
/// Key Features:
/// - Temperature control for helix, pump, and tank systems
/// - Safety limit configuration (absolute max/min temperatures)
/// - Process timing configuration (delays and pauses)
/// - Real-time validation and data persistence
/// - Integration with machine database and configuration systems
/// </summary>
public partial class Admin : UserControl
{
    // Core dependencies for machine control and data management
    private MainWindow? _mainWindow;
    private UserTable? _currentUser;
    private MachineTable _machine;
    private ConfigrationTable _configration;
    
    /// <summary>
    /// Default constructor - initializes basic machine data
    /// </summary>
    public Admin()
    {
        InitializeComponent();
        _machine = new MachineTable();
        _machine = _machine.ReadMachine();
    }
  
    /// <summary>
    /// Main constructor with full initialization and event binding
    /// </summary>
    /// <param name="mainWindow">Reference to the main application window</param>
    /// <param name="currentUser">Current user session information</param>
    public Admin(MainWindow mainWindow, UserTable currentUser)
    {
        _currentUser = currentUser;
        _mainWindow = mainWindow;
        _machine = new MachineTable();
        _machine = _machine.ReadMachine();
        _configration = new();

        InitializeComponent();
        setDefaultSettings();
        setDafaultValues();
        AttachHandlers(_mainWindow.logoBtn, AdvanceSettingsView);
        AttachHandlers(_mainWindow.UserName, CloseApplication);
        _mainWindow.minimizeBtn.Click += MinimizeButton_Click;
    }
    
    /// <summary>
    /// Attaches custom event handlers to buttons for long-press functionality
    /// This enables both mouse and touch interactions for better UX
    /// </summary>
    /// <param name="button">The button to attach handlers to</param>
    /// <param name="func">The function to execute on long press</param>
    public void AttachHandlers(Button button,System.EventHandler<Avalonia.Input.HoldingRoutedEventArgs> func)
    {
        if (button != null)
        {
            button.Holding += func;

            button.PointerPressed += (sender, e) =>
            {
                // Simulate a long press on any pointer (mouse or touch)
                var point = e.GetPosition(button);
                func(sender, new HoldingRoutedEventArgs(HoldingState.Started, point, e.Pointer.Type));
            };

            button.PointerReleased += (sender, e) =>
            {
                // End simulated long press
                var point = e.GetPosition(button);
                func(sender, new HoldingRoutedEventArgs(HoldingState.Completed, point, e.Pointer.Type));
            };
        }
    }
    
    /// <summary>
    /// Minimizes the main application window
    /// </summary>
    private void MinimizeButton_Click(object? sender, RoutedEventArgs e)
    {
        _mainWindow.WindowState = Avalonia.Controls.WindowState.Minimized;
    }
    
    /// <summary>
    /// Safely shuts down the application
    /// </summary>
    public static void CloseApplication(object? sender, RoutedEventArgs e)
    {
        var lifetime = Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        lifetime?.Shutdown(); // This should correctly shut down the application
    }
    
    /// <summary>
    /// Navigates to the Advanced Settings view
    /// </summary>
    public  void AdvanceSettingsView(object? sender, RoutedEventArgs e)
    {
        if (_mainWindow.ContentArea.Content== this )
        {
            _mainWindow.ContentArea.Content = new AdvanceSettings(_mainWindow);
        }
    }

    /// <summary>
    /// Initializes all NumericUpDown components with current machine values
    /// This method loads the saved configuration from the database and displays
    /// it in the UI controls
    /// </summary>
    private void setDafaultValues()
    {
        // Temperature Controls (Left Section)
        fountainMaxTemp.Value = _machine.PumbMaxHeat;      // Helix working heating temperature
        fountainMinTemp.Value = _machine.PumbMinHeat;      // Pump working cooling temperature
        absMaxTemp.Value = _machine.AbsMaxHeat;            // Absolute maximum heating temperature
        absMinTemp.Value = _machine.AbsMinHeat;            // Absolute minimum cooling temperature
        
        // Tank and Timing Controls (Right Section)
        tankMaxTemp.Value = _machine.TankMaxHeat;          // Tank working heating temperature
        preHeatingTemp.Value = _machine.PreHeatingTemp;    // Pre-heating temperature for stabilization
        pumbDelay.Value = _machine.PumbDelay;              // Helix activation delay after pre-heating
        mixerDelay.Value = _machine.MixerDelay;            // Mixer activation delay after pre-heating
        
        // Process Timing Controls (Bottom Section)
        heatingPause.Value = _machine.HeatingDelay;        // Post-heating pause duration
        coolingPause.Value = _machine.CoolingDelay;        // Post-cooling pause duration
        pouringPause.Value = _machine.PouringDelay;        // Pre-pouring pause duration
    }
    
    /// <summary>
    /// Centralized event handler for all NumericUpDown value changes
    /// This method updates the machine database and configuration tables
    /// when any temperature or timing value is modified by the user
    /// </summary>
    /// <param name="sender">The NumericUpDown component that triggered the event</param>
    /// <param name="e">Event arguments containing the new value and tag identifier</param>
    private void OnNumericValueChanged(object sender, ValueChangedEventArgs e)
    {
        // Update the machine data based on the tag identifier
        MachineTable data = _machine.ReadMachine();
        data.Id = _machine.Id;

        switch (e.TagIdentifier)
        {
            case "pMaxt":  // Helix working heating temperature
                data.PumbMaxHeat = e.Value;
                break;
            case "pMint":  // Pump working cooling temperature
                data.PumbMinHeat = e.Value;
                break;
            case "tmt":    // Tank working heating temperature
                data.TankMaxHeat = e.Value;
                break;
            case "pd":     // Helix activation delay (seconds)
                data.PumbDelay = (int)e.Value;
                break;
            case "pht":    // Pre-heating temperature
                data.PreHeatingTemp = e.Value;
                break;
            case "md":     // Mixer activation delay (seconds)
                data.MixerDelay = (int)e.Value;
                break;
            case "pouring": // Pre-pouring pause (seconds)
                data.PouringDelay = (int)e.Value;
                break;
            case "cooling": // Post-cooling pause (seconds)
                data.CoolingDelay = (int)e.Value;
                break;
            case "heating": // Post-heating pause (seconds)
                data.HeatingDelay = (int)e.Value;
                break;
            case "aMaxt":  // Absolute maximum heating temperature
                data.AbsMaxHeat = e.Value;
                // Update all configuration records with new maximum
                var allConfigrations = _configration.ReadConfigrations();
                foreach (var item in allConfigrations)
                {
                    item.Max = (int)e.Value;
                    _configration.UpdateConfigration(item);
                }
                _mainWindow.sendConfig = true;
                break;
            case "aMint":  // Absolute minimum cooling temperature
                data.AbsMinHeat = e.Value;
                // Update cooling configuration specifically
                var coolingConfig = _configration.ReadConfigrationById("3");
                coolingConfig.Min = (int)e.Value;
                _configration.UpdateConfigration(coolingConfig);
                _mainWindow.sendConfig = true;
                break;
        }

        // Persist changes to database and update main window reference
        _machine.UpdateMachine(data);
        _mainWindow._machine = _machine.ReadMachine();
    }

    /// <summary>
    /// Configures the main window UI elements for admin mode
    /// This includes setting up navigation tracks, footer controls, and
    /// visibility states for various UI components
    /// </summary>
    private void setDefaultSettings()
    {
        // Window control setup
        _mainWindow.minimizeBtn.IsVisible = true;
        
        // Navigation track configuration
        _mainWindow.HomeTrack.IsVisible = true;
        _mainWindow.RecipeSelTrack.IsVisible = false;
        _mainWindow.RunInterfaceTrack.IsVisible = false;
        _mainWindow.RecipePanelTrack.IsVisible = false;
        _mainWindow.RecipeEditTrack.IsVisible = false;
        _mainWindow.DiagnosticsTrack.IsVisible = false;
        _mainWindow.AdvanceSettingsTrack.IsVisible = false;
        _mainWindow.SoftwareTrack.IsVisible = false;
        _mainWindow.SettingTrack.IsVisible = true;
        _mainWindow.SettingPolygon.Stroke = Brush.Parse("#A4275D");
        _mainWindow.TitleBtn.IsVisible = false;

        // Footer configuration
        _mainWindow.footerMsg.IsVisible = false;
        _mainWindow.footer.Background = Avalonia.Media.Brushes.WhiteSmoke;
        _mainWindow.footerDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        _mainWindow.footerTime.Text = DateTime.Now.ToString("hh:mm tt");
        _mainWindow.footerDateContainer.IsVisible = true;
        _mainWindow.footerStartBtn.IsVisible = false;
        _mainWindow.adminBtns.IsVisible = true;
        _mainWindow.version.IsVisible = true;
    }
}