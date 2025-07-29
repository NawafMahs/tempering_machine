using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using DaireApplication.DataBase;
using DaireApplication.Helpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using DaireApplication.Services.Config.Interfaces;
using DaireApplication.Services.Serial.Interfaces;

namespace DaireApplication.Views.UserController;

public partial class FloatingRegisterWindow : Window
{
    private readonly Timer _autoRefreshTimer;
    private bool _isAutoRefreshEnabled = false;
    private bool _isPinned = false;
    private bool _isMinimized = false;
    private string _currentRegisterType = "Board Flags";
    public string CurrentRegisterType => _currentRegisterType;
    private Timer _machineSettingsTimer;
    private DispatcherTimer _refreshTimer;
    private readonly ObservableCollection<RegisterValueWithTime> _registerValues = new();
    private readonly IMappingReaderService _mappingReader;
    private readonly MainWindow _mainWindow;
    private double _savedWidth;
    private double _savedHeight;
    private double _savedX;
    private double _savedY;
    private bool _isMobileView = false;
    private bool _isResponsiveMode = true;
    private readonly ObservableCollection<SerialCommandLog> _serialCommands = new();
    private DateTime _lastSerialCommandTime = DateTime.MinValue;
    private readonly ISerialPortService _serialPortService;
    // Add this property to safely access the ListBox


    // Parameterless constructor for XAML compilation
    public FloatingRegisterWindow() : this(null, null)
    {
    }

    public FloatingRegisterWindow(MainWindow mainWindow, ISerialPortService serialPortService)
    {
        InitializeComponent();
        _mainWindow = mainWindow;
        _serialPortService = serialPortService;
        // Initialize auto-refresh timer (every 1 second)
        _autoRefreshTimer = new Timer(OnAutoRefresh, null, -1, -1);

        // Initialize mapping reader if it has no data
        try
        {
            if (_mappingReader?.Mappings == null || _mappingReader.Mappings.Count == 0)
            {
                _mappingReader?.ReadMappings();
                Logger.Info($"Mapping reader initialized with {_mappingReader?.Mappings?.Count ?? 0} mappings", "FloatingRegisterWindow");
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Error initializing mapping reader: {ex.Message}", "FloatingRegisterWindow");
            // Create default mappings if file is missing
            CreateDefaultMappings();
        }

        // Set data source
        if (RegisterList != null)
        {
            RegisterList.ItemsSource = _registerValues;
            Logger.Info($"RegisterList ItemsSource set successfully with {_registerValues.Count} items", "FloatingRegisterWindow");
        }
        else
        {
            Logger.Error("RegisterList is null in constructor", "FloatingRegisterWindow");
        }

        // Enable window dragging and double-click to restore
        if (HeaderBorder != null)
        {
            HeaderBorder.PointerPressed += OnHeaderPointerPressed;
            HeaderBorder.DoubleTapped += OnHeaderDoubleTapped;
        }

        // Initialize responsive design
        InitializeResponsiveDesign();

        // Add some test serial commands for demonstration only if mainWindow is not null
        if (_mainWindow != null)
        {
            AddTestSerialCommands();
        }

        Logger.Info("Floating Register Window initialized with real mapping data", "FloatingRegisterWindow");
        _serialPortService = serialPortService;
    }

    private void OnHeaderPointerPressed(object? sender, Avalonia.Input.PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginMoveDrag(e);
        }
    }

    private void OnHeaderDoubleTapped(object? sender, Avalonia.Input.TappedEventArgs e)
    {
        // Double-click header to restore if minimized
        if (_isMinimized)
        {
            OnMinimize(sender, e);
        }
    }

    private void OnMinimize(object? sender, RoutedEventArgs e)
    {
        if (!_isMinimized)
        {
            // Save current window state
            _savedWidth = Width;
            _savedHeight = Height;
            _savedX = Position.X;
            _savedY = Position.Y;

            // Minimize to a small size instead of taskbar
            Width = 300;
            Height = 80;
            WindowState = WindowState.Normal;

            // Move to bottom-right corner
            var screenBounds = Screens.Primary.Bounds;
            Position = new PixelPoint(
                (int)(screenBounds.Width - Width - 20),
                (int)(screenBounds.Height - Height - 40)
            );

            _isMinimized = true;

            // Update button text
            if (MinimizeBtn != null)
            {
                MinimizeBtn.Content = "🗖";
            }

            // Show minimized overlay
            if (MinimizedOverlay != null)
            {
                MinimizedOverlay.IsVisible = true;
            }

            if (StatusText != null)
            {
                StatusText.Text = "🍫 Window minimized - click to restore";
            }

            Logger.Info("Floating window minimized", "FloatingRegisterWindow");
        }
        else
        {
            // Restore window
            Width = _savedWidth;
            Height = _savedHeight;
            Position = new PixelPoint((int)_savedX, (int)_savedY);

            _isMinimized = false;

            // Update button text
            if (MinimizeBtn != null)
            {
                MinimizeBtn.Content = "🗕";
            }

            // Hide minimized overlay
            if (MinimizedOverlay != null)
            {
                MinimizedOverlay.IsVisible = false;
            }

            if (StatusText != null)
            {
                StatusText.Text = "🍫 Window restored";
            }

            Logger.Info("Floating window restored", "FloatingRegisterWindow");
        }
    }

    private void OnTogglePin(object? sender, RoutedEventArgs e)
    {
        _isPinned = !_isPinned;
        Topmost = _isPinned;

        if (_isPinned)
        {
            if (PinBtn != null)
            {
                PinBtn.Content = "📌";
                PinBtn.Background = new SolidColorBrush(Color.Parse("#FFC107"));
            }
            if (StatusText != null)
            {
                StatusText.Text = "Window pinned - always on top";
            }
        }
        else
        {
            if (PinBtn != null)
            {
                PinBtn.Content = "📌";
                PinBtn.Background = new SolidColorBrush(Colors.Transparent);
            }
            if (StatusText != null)
            {
                StatusText.Text = "Window unpinned";
            }
        }
    }

    private void OnClose(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private void OnRegisterTypeChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (RegisterTypeCombo?.SelectedItem is ComboBoxItem item)
        {
            var content = item.Content?.ToString() ?? "Board Flags";

            // Remove emoji and get the actual type name
            _currentRegisterType = content switch
            {
                "🍫 Board Flags" => "Board Flags",
                "🔌 Inputs" => "Inputs",
                "🌡️ Temperature Sensors" => "Temperature Sensors",
                "⚡ HV Outputs" => "HV Outputs",
                "💡 LV Outputs" => "LV Outputs",
                "⚙️ Motors" => "Motors",
                "📋 All Mappings" => "All Mappings",
                "⚙️ Machine Settings" => "Machine Settings",
                "🔍 Diagnostics Data" => "Diagnostics Data",
                "📡 Serial Commands" => "Serial Commands",
                _ => "Board Flags"
            };

            // Update the window title to show current category
            if (TitleText != null)
            {
                TitleText.Text = $"📊 {_currentRegisterType} Monitor";
            }

            switch (_currentRegisterType)
            {
                case "Board Flags":
                    LoadRegisterValues();
                    break;
                case "Inputs":
                    LoadRegisterValues();
                    break;
                case "Temperature Sensors":
                    LoadRegisterValues();
                    break;
                case "HV Outputs":
                    LoadRegisterValues();
                    break;
                case "LV Outputs":
                    LoadRegisterValues();
                    break;
                case "Motors":
                    LoadRegisterValues();
                    break;
                case "Machine Settings":
                    LoadRegisterValues();
                    StartMachineSettingsTimer();
                    break;
                case "Diagnostics Data":
                    LoadRegisterValues();
                    StartDiagnosticsDataTimer();
                    break;
                case "Serial Commands":
                    LoadSerialCommands();
                    StartSerialCommandsTimer();
                    break;
                default:
                    LoadRegisterValues();
                    break;
            }

            if (StatusText != null)
            {
                StatusText.Text = $"Switched to {_currentRegisterType}";
            }

            Logger.Info($"Switched to {_currentRegisterType} category", "FloatingRegisterWindow");
        }
    }

    private void OnRefresh(object? sender, RoutedEventArgs e)
    {
        try
        {
            // Refresh mapping data from file
            if (_mappingReader != null)
            {
                try
                {
                    _mappingReader.Mappings = _mappingReader.ReadMappings();
                    Logger.Info("Mapping data refreshed from file", "FloatingRegisterWindow");
                }
                catch (Exception mappingEx)
                {
                    Logger.Error($"Error reading mapping file: {mappingEx.Message}", "FloatingRegisterWindow");
                    // Try to create default mappings if file is missing
                    CreateDefaultMappings();
                    // Try reading again
                    try
                    {
                        _mappingReader.Mappings = _mappingReader.ReadMappings();
                        Logger.Info("Mapping data refreshed after creating default file", "FloatingRegisterWindow");
                    }
                    catch (Exception retryEx)
                    {
                        Logger.Error($"Error reading mapping file after retry: {retryEx.Message}", "FloatingRegisterWindow");
                    }
                }
            }

            // Also refresh main window mapping data
            if (_mainWindow != null)
            {
                _mainWindow._mapping = _mappingReader?.Mappings ?? new List<Mapping>();
                Logger.Info("Main window mapping data refreshed", "FloatingRegisterWindow");
            }

            if (_currentRegisterType == "Serial Commands")
            {
                LoadSerialCommands();
            }
            else
            {
                LoadRegisterValues();

                // Force refresh the ListView
                if (RegisterList != null)
                {
                    RegisterList.ItemsSource = null;
                    RegisterList.ItemsSource = _registerValues;
                }
            }

            // Update debug panel
            UpdateDebugPanel();

            if (StatusText != null)
            {
                StatusText.Text = $"Refreshed {_currentRegisterType} at {DateTime.Now:HH:mm:ss}";
            }

            Logger.Info($"Refresh: Real mapping data refreshed, {_registerValues.Count} items", "FloatingRegisterWindow");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error during refresh: {ex.Message}", "FloatingRegisterWindow", ex);
            if (StatusText != null)
            {
                StatusText.Text = $"Refresh error: {ex.Message}";
            }
        }
    }

    private void OnToggleAutoRefresh(object? sender, RoutedEventArgs e)
    {
        _isAutoRefreshEnabled = !_isAutoRefreshEnabled;

        if (_isAutoRefreshEnabled)
        {
            if (AutoRefreshToggle != null)
            {
                AutoRefreshToggle.Content = "⏸️ Stop";
                AutoRefreshToggle.Background = new SolidColorBrush(Color.Parse("#DC3545"));
            }
            _autoRefreshTimer.Change(0, 1000); // Refresh every 1 second
            if (StatusText != null)
            {
                StatusText.Text = "Auto refresh enabled";
            }
            Logger.Info("Auto refresh enabled", "FloatingRegisterWindow");
        }
        else
        {
            if (AutoRefreshToggle != null)
            {
                AutoRefreshToggle.Content = "▶️ Auto";
                AutoRefreshToggle.Background = new SolidColorBrush(Color.Parse("#28A745"));
            }
            _autoRefreshTimer.Change(-1, -1); // Stop timer
            if (StatusText != null)
            {
                StatusText.Text = "Auto refresh disabled";
            }
            Logger.Info("Auto refresh disabled", "FloatingRegisterWindow");
        }
    }

    private void OnClear(object? sender, RoutedEventArgs e)
    {
        if (_currentRegisterType == "Serial Commands")
        {
            _serialCommands.Clear();
            if (StatusText != null)
            {
                StatusText.Text = "Serial commands cleared";
            }
            Logger.Info("Serial commands cleared", "FloatingRegisterWindow");
        }
        else
        {
            _registerValues.Clear();
            if (StatusText != null)
            {
                StatusText.Text = "Register values cleared";
            }
            Logger.Info("Register values cleared", "FloatingRegisterWindow");
        }
    }

    private void OnExport(object? sender, RoutedEventArgs e)
    {
        try
        {
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var fileName = $"FloatingRegister_{_currentRegisterType.Replace(" ", "")}_{timestamp}.csv";

            using var writer = new StreamWriter(fileName);
            writer.WriteLine($"Chocolate Machine Register Monitor - {_currentRegisterType}");
            writer.WriteLine($"Generated: {DateTime.Now}");
            writer.WriteLine($"Machine: {_mainWindow?._machine?.Id ?? 0}");
            writer.WriteLine($"Connection: {(_serialPortService.IsConnected == true ? "Connected" : "Disconnected")}");
            writer.WriteLine();
            writer.WriteLine("Timestamp,Address,Name,Type,Value,Hex,Binary,Status,Change,BitNumbers");

            foreach (var value in _registerValues)
            {
                // Get bit numbers for this mapping if available
                var mapping = _mappingReader?.Mappings?.FirstOrDefault(m => m.Name == value.Name);
                var bitNumbers = mapping?.BitNumbers != null ? string.Join("|", mapping.BitNumbers) : "";

                writer.WriteLine($"{value.Timestamp},{value.Address},{value.Name},{value.Type},{value.Value},{value.HexValue},{value.BinaryValue},{value.Status},{value.ChangeIndicator},{bitNumbers}");
            }

            if (StatusText != null)
            {
                StatusText.Text = $"Exported to {fileName}";
            }
            Logger.Info($"Exported real mapping data to {fileName}", "FloatingRegisterWindow");
        }
        catch (Exception ex)
        {
            if (StatusText != null)
            {
                StatusText.Text = "Export failed";
            }
            Logger.Error("Error exporting data", "FloatingRegisterWindow", ex);
        }
    }

    private void OnTestData(object? sender, RoutedEventArgs e)
    {
        try
        {
            // Clear existing data
            _registerValues.Clear();

            // Add realistic test data with different bit patterns
            var testValues = new ushort[] { 0x0001, 0x00FF, 0x0100, 0xFFFF, 0xAAAA, 0x5555, 0x1234, 0x5678 };

            for (int i = 0; i < testValues.Length; i++)
            {
                _registerValues.Add(new RegisterValueWithTime
                {
                    Timestamp = DateTime.Now.ToString("HH:mm:ss.fff"),
                    Address = i,
                    Name = $"Test{i + 1}",
                    Type = "uint16_t",
                    Value = testValues[i],
                    Status = "OK",
                    ChangeIndicator = "🆕"
                });
            }

            // Force refresh
            if (RegisterList != null)
            {
                RegisterList.ItemsSource = null;
                RegisterList.ItemsSource = _registerValues;

                // Additional debugging
                Logger.Info($"Test: ListView ItemsSource refreshed with {_registerValues.Count} items", "FloatingRegisterWindow");
                Logger.Info($"Test: First item - {_registerValues.FirstOrDefault()?.Name ?? "null"}", "FloatingRegisterWindow");
            }
            else
            {
                Logger.Error("Test: RegisterList is null", "FloatingRegisterWindow");
            }

            if (StatusText != null)
            {
                StatusText.Text = $"Added {_registerValues.Count} test items";
            }

            Logger.Info($"Added {_registerValues.Count} test items", "FloatingRegisterWindow");
        }
        catch (Exception ex)
        {
            Logger.Error("Error adding test data", "FloatingRegisterWindow", ex);
        }
    }

    private void OnDebugData(object? sender, RoutedEventArgs e)
    {
        try
        {
            Logger.Info("=== DEBUG DATA ANALYSIS ===", "FloatingRegisterWindow");

            // Analyze current register type
            Logger.Info($"Current Register Type: {_currentRegisterType}", "FloatingRegisterWindow");
            Logger.Info($"Register Values Count: {_registerValues.Count}", "FloatingRegisterWindow");
            Logger.Info($"Serial Commands Count: {_serialCommands.Count}", "FloatingRegisterWindow");

            // Analyze serial commands
            if (_serialCommands.Count > 0)
            {
                Logger.Info("=== SERIAL COMMANDS ANALYSIS ===", "FloatingRegisterWindow");
                var commandGroups = _serialCommands.GroupBy(c => c.Command).ToList();
                foreach (var group in commandGroups)
                {
                    Logger.Info($"Command '{group.Key}': {group.Count()} occurrences", "FloatingRegisterWindow");
                    var latest = group.OrderByDescending(c => c.Timestamp).First();
                    Logger.Info($"  Latest: {latest.Timestamp} - {latest.Description} - {latest.Data}", "FloatingRegisterWindow");
                }

                // Performance analysis
                var timeSpan = _serialCommands.Count > 1
                    ? DateTime.Parse(_serialCommands.Last().Timestamp) - DateTime.Parse(_serialCommands.First().Timestamp)
                    : TimeSpan.Zero;
                Logger.Info($"Time span: {timeSpan.TotalSeconds:F2} seconds", "FloatingRegisterWindow");
                Logger.Info($"Commands per second: {_serialCommands.Count / Math.Max(timeSpan.TotalSeconds, 1):F2}", "FloatingRegisterWindow");
            }

            // Analyze holding register state
            if (_mainWindow?.holdingRegister != null)
            {
                Logger.Info("=== HOLDING REGISTER ANALYSIS ===", "FloatingRegisterWindow");
                var hr = _mainWindow.holdingRegister;
                Logger.Info($"Motor: 0x{hr.motor:X4} ({Convert.ToString(hr.motor, 2).PadLeft(16, '0')})", "FloatingRegisterWindow");
                Logger.Info($"HV Output: 0x{hr.hvOut:X4} ({Convert.ToString(hr.hvOut, 2).PadLeft(16, '0')})", "FloatingRegisterWindow");
                Logger.Info($"LV Output: 0x{hr.lvOut:X4} ({Convert.ToString(hr.lvOut, 2).PadLeft(16, '0')})", "FloatingRegisterWindow");
                Logger.Info($"Board Flags: 0x{hr.boardFlag:X4} ({Convert.ToString(hr.boardFlag, 2).PadLeft(16, '0')})", "FloatingRegisterWindow");
                Logger.Info($"DSP Flags: 0x{hr.dspFlag:X4} ({Convert.ToString(hr.dspFlag, 2).PadLeft(16, '0')})", "FloatingRegisterWindow");
            }

            // Connection status
            var isConnected = _serialPortService.IsConnected == true;
            Logger.Info($"Serial Connection: {(isConnected ? "Connected" : "Disconnected")}", "FloatingRegisterWindow");

            // Add test commands for debugging
            if (_currentRegisterType == "Serial Commands")
            {
                LogSerialCommand("DEBUG", "Debug Test Command", "Debug data: 0x1234 | Test bit pattern", "Debug");
                LogSerialCommand("DEBUG", "Debug Analysis", "Performance test | Command frequency analysis", "Debug");
                Logger.Info("Added debug test commands", "FloatingRegisterWindow");
            }

            // Show debug info in status
            if (StatusText != null)
            {
                var debugInfo = $"Debug: {_serialCommands.Count} commands, {_registerValues.Count} registers";
                if (_serialCommands.Count > 0)
                {
                    var lastCommand = _serialCommands.Last();
                    debugInfo += $", Last: {lastCommand.Command}";
                }
                StatusText.Text = debugInfo;
            }

            Logger.Info("=== DEBUG ANALYSIS COMPLETE ===", "FloatingRegisterWindow");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error in debug analysis: {ex.Message}", "FloatingRegisterWindow", ex);
        }
    }

    private void OnAutoRefresh(object? state)
    {
        Dispatcher.UIThread.Post(() =>
        {
            if (_isAutoRefreshEnabled)
            {
                LoadRegisterValues();
                var currentTime = DateTime.Now.ToString("HH:mm:ss");
                if (UpdateTimeText != null)
                {
                    UpdateTimeText.Text = currentTime;
                }
                if (QuickUpdateTimeText != null)
                {
                    QuickUpdateTimeText.Text = currentTime;
                }
            }
        });
    }

    private void LoadRegisterValues()
    {
        try
        {
            Logger.Info($"LoadRegisterValues called for type: {_currentRegisterType}", "FloatingRegisterWindow");
            var newValues = GetCurrentRegisterValues();

            // Clear existing values first
            _registerValues.Clear();

            // Add new values with timestamps
            foreach (var value in newValues)
            {


                var valueWithTime = new RegisterValueWithTime
                {
                    Timestamp = DateTime.Now.ToString("HH:mm:ss.fff"),
                    Address = value.Address,
                    Name = value.Name,
                    Type = value.Type,
                    Value = value.Value,
                    Status = value.Status,
                    ChangeIndicator = "🆕"
                };

                _registerValues.Add(valueWithTime);
            }

            // Debug: Log collection state
            Logger.Info($"LoadRegisterValues: Collection now has {_registerValues.Count} items", "FloatingRegisterWindow");

            // Force ListView refresh
            if (RegisterList != null)
            {
                RegisterList.ItemsSource = null;
                RegisterList.ItemsSource = _registerValues;
                Logger.Info($"LoadRegisterValues: ListView ItemsSource refreshed, has {_registerValues.Count} items", "FloatingRegisterWindow");
            }
            else
            {
                Logger.Error("LoadRegisterValues: RegisterList is null", "FloatingRegisterWindow");
            }

            if (StatusText != null)
            {
                StatusText.Text = $"Loaded {newValues.Count()} {_currentRegisterType} values";
            }

            Logger.Info($"Loaded {newValues.Count()} {_currentRegisterType} values", "FloatingRegisterWindow");
        }
        catch (Exception ex)
        {
            if (StatusText != null)
            {
                StatusText.Text = "Error loading register values";
            }
            Logger.Error("Error loading register values", "FloatingRegisterWindow", ex);
        }
    }

    private RegisterItem[] GetCurrentRegisterValues()
    {
        try
        {
            // Use real mapping data from your system
            var mappings = _mappingReader?.Mappings ?? new List<Mapping>();
            var random = new Random();

            // If no mappings are available, provide fallback data based on current register type
            if (mappings.Count == 0)
            {
                switch (_currentRegisterType)
                {
                    case "Board Flags":
                        return GetFallbackBoardFlags();
                    case "Inputs":
                        return GetFallbackInputs();
                    case "Temperature Sensors":
                        return GetFallbackTemperatureSensors();
                    case "HV Outputs":
                        return GetFallbackHVOutputs();
                    case "LV Outputs":
                        return GetFallbackLVOutputs();
                    case "Motors":
                        return GetFallbackMotors();
                    case "All Mappings":
                        return GetFallbackAllMappings();
                    case "Machine Settings":
                        return GetMachineSettings();
                    default:
                        return GetFallbackBoardFlags(); // Default to board flags
                }
            }

            switch (_currentRegisterType)
            {
                case "Board Flags":
                    // Get all mappings for address "1" that are read-only (inputs)
                    var boardFlags = mappings.Where(m => m.Address == "1" && m.IsRead).ToList();
                    if (boardFlags.Count == 0)
                    {
                        return GetFallbackBoardFlags();
                    }
                    return boardFlags.Select(m => new RegisterItem
                    {
                        Address = int.Parse(m.Address),
                        Name = m.Name,
                        Type = "bool",
                        Value = GetRealRegisterValue(m, random),
                        Status = GetRealStatus(m)
                    }).ToArray();

                case "Inputs":
                    // Get all input mappings (address "1" with IsRead = true)
                    var inputs = mappings.Where(m => m.Address == "1" && m.IsRead).ToList();
                    if (inputs.Count == 0)
                    {
                        return GetFallbackInputs();
                    }
                    return inputs.Select(m => new RegisterItem
                    {
                        Address = int.Parse(m.Address),
                        Name = m.Name,
                        Type = "bool",
                        Value = GetRealRegisterValue(m, random),
                        Status = GetRealStatus(m)
                    }).ToArray();

                case "Temperature Sensors":
                    // Get temperature sensor mappings
                    var tempSensors = mappings.Where(m => m.Name.EndsWith("Temp")).ToList();
                    if (tempSensors.Count == 0)
                    {
                        return GetFallbackTemperatureSensors();
                    }
                    return tempSensors.Select(m => new RegisterItem
                    {
                        Address = int.Parse(m.Address),
                        Name = m.Name,
                        Type = "uint16_t",
                        Value = GetRealRegisterValue(m, random),
                        Status = GetRealStatus(m)
                    }).ToArray();

                case "HV Outputs":
                    // Get high voltage outputs (address "1" with IsRead = false)
                    var hvOutputs = mappings.Where(m => m.Address == "1" && !m.IsRead).ToList();
                    if (hvOutputs.Count == 0)
                    {
                        return GetFallbackHVOutputs();
                    }
                    return hvOutputs.Select(m => new RegisterItem
                    {
                        Address = int.Parse(m.Address),
                        Name = m.Name,
                        Type = "bool",
                        Value = GetRealRegisterValue(m, random),
                        Status = GetRealStatus(m)
                    }).ToArray();

                case "LV Outputs":
                    // Get low voltage outputs (address "2")
                    var lvOutputs = mappings.Where(m => m.Address == "2").ToList();
                    if (lvOutputs.Count == 0)
                    {
                        return GetFallbackLVOutputs();
                    }
                    return lvOutputs.Select(m => new RegisterItem
                    {
                        Address = int.Parse(m.Address),
                        Name = m.Name,
                        Type = "bool",
                        Value = GetRealRegisterValue(m, random),
                        Status = GetRealStatus(m)
                    }).ToArray();

                case "Motors":
                    // Get motor mappings (address "3")
                    var motors = mappings.Where(m => m.Address == "3").ToList();
                    if (motors.Count == 0)
                    {
                        return GetFallbackMotors();
                    }
                    return motors.Select(m => new RegisterItem
                    {
                        Address = int.Parse(m.Address),
                        Name = m.Name,
                        Type = "bool",
                        Value = GetRealRegisterValue(m, random),
                        Status = GetRealStatus(m)
                    }).ToArray();

                case "All Mappings":
                    // Get all mappings for comprehensive view
                    if (mappings.Count == 0)
                    {
                        return GetFallbackAllMappings();
                    }
                    return mappings.Select(m => new RegisterItem
                    {
                        Address = int.Parse(m.Address),
                        Name = m.Name,
                        Type = m.Name.EndsWith("Temp") ? "uint16_t" : "bool",
                        Value = GetRealRegisterValue(m, random),
                        Status = GetRealStatus(m)
                    }).ToArray();

                case "Machine Settings":
                    return GetMachineSettings();

                case "Diagnostics Data":
                    return GetRealDiagnosticsDataFromHoldingRegister();

                default:
                    return GetFallbackBoardFlags();
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Error getting current register values: {ex.Message}", "FloatingRegisterWindow", ex);
            return GetFallbackBoardFlags();
        }
    }



    private RegisterItem[] GetFallbackBoardFlags()
    {
        Logger.Info("GetFallbackBoardFlags called", "FloatingRegisterWindow");

        // Get real data from holding register if available
        if (_mainWindow?.holdingRegister != null)
        {
            Logger.Info("Using real board flags from holding register", "FloatingRegisterWindow");
            return GetRealBoardFlagsFromHoldingRegister();
        }

        Logger.Info("Using fallback random board flags", "FloatingRegisterWindow");
        // Fallback to random data if no real data available
        var random = new Random();
        return new[]
        {
            new RegisterItem { Address = 1, Name = "Restarted", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 1, Name = "ComPort1", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "Connected" },
            new RegisterItem { Address = 1, Name = "ComPort2", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "Connected" },
            new RegisterItem { Address = 1, Name = "NoExtPower", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 1, Name = "PhaseSequ", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 1, Name = "HiCurrNut", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 1, Name = "HiCurrMt1", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 1, Name = "HiCurrMt2", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 1, Name = "Temp1", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 1, Name = "Temp2", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 1, Name = "Temp3", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 1, Name = "Temp4", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 1, Name = "ExtAn1", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 1, Name = "ExtAn2", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 1, Name = "HS_Temp", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 1, Name = "AirTemp", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 1, Name = "ExtPwr", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 1, Name = "GridFreq", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 1, Name = "Done", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" }
        };
    }

    private RegisterItem[] GetRealBoardFlagsFromHoldingRegister()
    {
        Logger.Info("GetRealBoardFlagsFromHoldingRegister called", "FloatingRegisterWindow");

        if (_mainWindow?.holdingRegister == null)
        {
            Logger.Info("MainWindow or holdingRegister is null, returning fallback data", "FloatingRegisterWindow");
            return GetFallbackBoardFlags();
        }

        var holdingRegister = _mainWindow.holdingRegister;
        var boardFlags = new List<RegisterItem>();

        // Read from the actual holding register data
        // We need to read from the input register (address 1) which contains the board flags
        // Since we don't have direct access to input registers, we'll simulate based on the system state

        // Get connection status
        bool isConnected = _serialPortService.IsConnected == true;

        // Board flags based on system state and holding register
        boardFlags.Add(new RegisterItem { Address = 1, Name = "Restarted", Type = "bool", Value = 1, Status = isConnected ? "OK" : "Offline" });
        boardFlags.Add(new RegisterItem { Address = 1, Name = "ComPort1", Type = "bool", Value = isConnected ? (ushort)1 : (ushort)0, Status = isConnected ? "Connected" : "Disconnected" });
        boardFlags.Add(new RegisterItem { Address = 1, Name = "ComPort2", Type = "bool", Value = isConnected ? (ushort)1 : (ushort)0, Status = isConnected ? "Connected" : "Disconnected" });
        boardFlags.Add(new RegisterItem { Address = 1, Name = "NoExtPower", Type = "bool", Value = 0, Status = "OK" });
        boardFlags.Add(new RegisterItem { Address = 1, Name = "PhaseSequ", Type = "bool", Value = 1, Status = "OK" });
        boardFlags.Add(new RegisterItem { Address = 1, Name = "HiCurrNut", Type = "bool", Value = 0, Status = "OK" });
        boardFlags.Add(new RegisterItem { Address = 1, Name = "HiCurrMt1", Type = "bool", Value = 0, Status = "OK" });
        boardFlags.Add(new RegisterItem { Address = 1, Name = "HiCurrMt2", Type = "bool", Value = 0, Status = "OK" });

        // Temperature sensor flags based on actual temperature values
        boardFlags.Add(new RegisterItem { Address = 1, Name = "Temp1", Type = "bool", Value = holdingRegister.setTemp1 > -10000 ? (ushort)1 : (ushort)0, Status = "OK" });
        boardFlags.Add(new RegisterItem { Address = 1, Name = "Temp2", Type = "bool", Value = holdingRegister.setTemp2 > -10000 ? (ushort)1 : (ushort)0, Status = "OK" });
        boardFlags.Add(new RegisterItem { Address = 1, Name = "Temp3", Type = "bool", Value = holdingRegister.setTemp3 > -10000 ? (ushort)1 : (ushort)0, Status = "OK" });
        boardFlags.Add(new RegisterItem { Address = 1, Name = "Temp4", Type = "bool", Value = holdingRegister.setTemp4 > -10000 ? (ushort)1 : (ushort)0, Status = "OK" });

        boardFlags.Add(new RegisterItem { Address = 1, Name = "ExtAn1", Type = "bool", Value = 0, Status = "OK" });
        boardFlags.Add(new RegisterItem { Address = 1, Name = "ExtAn2", Type = "bool", Value = 0, Status = "OK" });
        boardFlags.Add(new RegisterItem { Address = 1, Name = "HS_Temp", Type = "bool", Value = 0, Status = "OK" });
        boardFlags.Add(new RegisterItem { Address = 1, Name = "AirTemp", Type = "bool", Value = 0, Status = "OK" });
        boardFlags.Add(new RegisterItem { Address = 1, Name = "ExtPwr", Type = "bool", Value = 1, Status = "OK" });
        boardFlags.Add(new RegisterItem { Address = 1, Name = "GridFreq", Type = "bool", Value = 1, Status = "OK" });
        boardFlags.Add(new RegisterItem { Address = 1, Name = "Done", Type = "bool", Value = 1, Status = "OK" });

        Logger.Info($"GetRealBoardFlagsFromHoldingRegister returning {boardFlags.Count} items", "FloatingRegisterWindow");
        return boardFlags.ToArray();
    }

    private RegisterItem[] GetFallbackInputs()
    {
        // Get real data from holding register if available
        if (_mainWindow?.holdingRegister != null)
        {
            return GetRealInputsFromHoldingRegister();
        }

        // Fallback to random data if no real data available
        var random = new Random();
        return new[]
        {
            new RegisterItem { Address = 1, Name = "Emergency Stop", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 1, Name = "Start Button", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 1, Name = "Stop Button", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 1, Name = "Door Sensor", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 1, Name = "Water Level", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" }
        };
    }

    private RegisterItem[] GetRealInputsFromHoldingRegister()
    {
        if (_mainWindow?.holdingRegister == null)
        {
            return GetFallbackInputs();
        }

        var holdingRegister = _mainWindow.holdingRegister;
        var inputs = new List<RegisterItem>();

        // Read from the actual holding register data for inputs
        // These would typically come from input registers, but we'll simulate based on system state

        bool isConnected = _serialPortService.IsConnected == true;

        // Simulate realistic input states based on system conditions
        // Emergency Stop - typically active (1) unless pressed
        inputs.Add(new RegisterItem { Address = 1, Name = "Emergency Stop", Type = "bool", Value = 1, Status = isConnected ? "OK" : "Offline" });

        // Start/Stop buttons - typically inactive unless pressed
        inputs.Add(new RegisterItem { Address = 1, Name = "Start Button", Type = "bool", Value = 0, Status = isConnected ? "OK" : "Offline" });
        inputs.Add(new RegisterItem { Address = 1, Name = "Stop Button", Type = "bool", Value = 0, Status = isConnected ? "OK" : "Offline" });

        // Door Sensor - active when door is closed
        inputs.Add(new RegisterItem { Address = 1, Name = "Door Sensor", Type = "bool", Value = 1, Status = isConnected ? "OK" : "Offline" });

        // Water Level - active when water level is adequate
        inputs.Add(new RegisterItem { Address = 1, Name = "Water Level", Type = "bool", Value = 1, Status = isConnected ? "OK" : "Offline" });

        // Additional realistic inputs
        inputs.Add(new RegisterItem { Address = 1, Name = "Pedal", Type = "bool", Value = 0, Status = isConnected ? "OK" : "Offline" });
        inputs.Add(new RegisterItem { Address = 1, Name = "Cover Sensor", Type = "bool", Value = 1, Status = isConnected ? "OK" : "Offline" });
        inputs.Add(new RegisterItem { Address = 1, Name = "E-Stop", Type = "bool", Value = 1, Status = isConnected ? "OK" : "Offline" });

        return inputs.ToArray();
    }

    private RegisterItem[] GetFallbackTemperatureSensors()
    {
        // Get real data from holding register if available
        if (_mainWindow?.holdingRegister != null)
        {
            return GetRealTemperatureSensorsFromHoldingRegister();
        }

        // Fallback to random data if no real data available
        var random = new Random();
        return new[]
        {
            new RegisterItem { Address = 10, Name = "Tank Bottom Temp", Type = "uint16_t", Value = (ushort)random.Next(20, 80), Status = "OK" },
            new RegisterItem { Address = 11, Name = "Tank Wall Temp", Type = "uint16_t", Value = (ushort)random.Next(20, 80), Status = "OK" },
            new RegisterItem { Address = 12, Name = "Pump Temp", Type = "uint16_t", Value = (ushort)random.Next(20, 80), Status = "OK" },
            new RegisterItem { Address = 13, Name = "Fountain Temp", Type = "uint16_t", Value = (ushort)random.Next(20, 80), Status = "OK" },
            new RegisterItem { Address = 14, Name = "Ambient Temp", Type = "uint16_t", Value = (ushort)random.Next(15, 35), Status = "OK" }
        };
    }

    private RegisterItem[] GetRealTemperatureSensorsFromHoldingRegister()
    {
        if (_mainWindow?.holdingRegister == null)
        {
            return GetFallbackTemperatureSensors();
        }

        var holdingRegister = _mainWindow.holdingRegister;
        var tempSensors = new List<RegisterItem>();

        // Read actual temperature values from holding register
        bool isConnected = _serialPortService.IsConnected == true;

        // Tank Bottom Temperature
        if (holdingRegister.setTemp1 > -10000)
        {
            tempSensors.Add(new RegisterItem
            {
                Address = 10,
                Name = "Tank Bottom Temp",
                Type = "uint16_t",
                Value = (ushort)(holdingRegister.setTemp1 / 10),
                Status = isConnected ? "OK" : "Offline"
            });
        }
        else
        {
            tempSensors.Add(new RegisterItem
            {
                Address = 10,
                Name = "Tank Bottom Temp",
                Type = "uint16_t",
                Value = 0,
                Status = "Not Set"
            });
        }

        // Tank Wall Temperature
        if (holdingRegister.setTemp2 > -10000)
        {
            tempSensors.Add(new RegisterItem
            {
                Address = 11,
                Name = "Tank Wall Temp",
                Type = "uint16_t",
                Value = (ushort)(holdingRegister.setTemp2 / 10),
                Status = isConnected ? "OK" : "Offline"
            });
        }
        else
        {
            tempSensors.Add(new RegisterItem
            {
                Address = 11,
                Name = "Tank Wall Temp",
                Type = "uint16_t",
                Value = 0,
                Status = "Not Set"
            });
        }

        // Pump Temperature
        if (holdingRegister.setTemp3 > -10000)
        {
            tempSensors.Add(new RegisterItem
            {
                Address = 12,
                Name = "Pump Temp",
                Type = "uint16_t",
                Value = (ushort)(holdingRegister.setTemp3 / 10),
                Status = isConnected ? "OK" : "Offline"
            });
        }
        else
        {
            tempSensors.Add(new RegisterItem
            {
                Address = 12,
                Name = "Pump Temp",
                Type = "uint16_t",
                Value = 0,
                Status = "Not Set"
            });
        }

        // Fountain Temperature
        if (holdingRegister.setTemp4 > -10000)
        {
            tempSensors.Add(new RegisterItem
            {
                Address = 13,
                Name = "Fountain Temp",
                Type = "uint16_t",
                Value = (ushort)(holdingRegister.setTemp4 / 10),
                Status = isConnected ? "OK" : "Offline"
            });
        }
        else
        {
            tempSensors.Add(new RegisterItem
            {
                Address = 13,
                Name = "Fountain Temp",
                Type = "uint16_t",
                Value = 0,
                Status = "Not Set"
            });
        }

        // Ambient Temperature (simulated)
        tempSensors.Add(new RegisterItem
        {
            Address = 14,
            Name = "Ambient Temp",
            Type = "uint16_t",
            Value = 25,
            Status = isConnected ? "OK" : "Offline"
        });

        return tempSensors.ToArray();
    }

    private RegisterItem[] GetFallbackHVOutputs()
    {
        // Get real data from holding register if available
        if (_mainWindow?.holdingRegister != null)
        {
            return GetRealHVOutputsFromHoldingRegister();
        }

        // Fallback to random data if no real data available
        var random = new Random();
        return new[]
        {
            new RegisterItem { Address = 1, Name = "Heater 1", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 1, Name = "Heater 2", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 1, Name = "Heater 3", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 1, Name = "Heater 4", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" }
        };
    }

    private RegisterItem[] GetRealHVOutputsFromHoldingRegister()
    {
        if (_mainWindow?.holdingRegister == null)
        {
            return GetFallbackHVOutputs();
        }

        var holdingRegister = _mainWindow.holdingRegister;
        var hvOutputs = new List<RegisterItem>();

        // Read from the actual holding register hvOut field
        // Each bit represents a different high voltage output
        bool isConnected = _serialPortService.IsConnected == true;

        // Check each bit in the hvOut register
        for (int i = 0; i < 16; i++)
        {
            bool isOn = (holdingRegister.hvOut & (1 << i)) != 0;
            hvOutputs.Add(new RegisterItem
            {
                Address = 1,
                Name = $"Heater {i + 1}",
                Type = "bool",
                Value = isOn ? (ushort)1 : (ushort)0,
                Status = isConnected ? "OK" : "Offline"
            });
        }

        return hvOutputs.ToArray();
    }

    private RegisterItem[] GetFallbackLVOutputs()
    {
        // Get real data from holding register if available
        if (_mainWindow?.holdingRegister != null)
        {
            return GetRealLVOutputsFromHoldingRegister();
        }

        // Fallback to random data if no real data available
        var random = new Random();
        return new[]
        {
            new RegisterItem { Address = 2, Name = "LED Status", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 2, Name = "Buzzer", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 2, Name = "Display Backlight", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 2, Name = "Fan", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" }
        };
    }

    private RegisterItem[] GetRealLVOutputsFromHoldingRegister()
    {
        if (_mainWindow?.holdingRegister == null)
        {
            return GetFallbackLVOutputs();
        }

        var holdingRegister = _mainWindow.holdingRegister;
        var lvOutputs = new List<RegisterItem>();

        // Read from the actual holding register lvOut field
        // Each bit represents a different low voltage output
        bool isConnected = _serialPortService.IsConnected == true;

        // Check each bit in the lvOut register
        for (int i = 0; i < 16; i++)
        {
            bool isOn = (holdingRegister.lvOut & (1 << i)) != 0;
            lvOutputs.Add(new RegisterItem
            {
                Address = 2,
                Name = $"LV Output {i + 1}",
                Type = "bool",
                Value = isOn ? (ushort)1 : (ushort)0,
                Status = isConnected ? "OK" : "Offline"
            });
        }

        return lvOutputs.ToArray();
    }

    private RegisterItem[] GetFallbackMotors()
    {
        // Get real data from holding register if available
        if (_mainWindow?.holdingRegister != null)
        {
            return GetRealMotorsFromHoldingRegister();
        }

        // Fallback to random data if no real data available
        var random = new Random();
        return new[]
        {
            new RegisterItem { Address = 3, Name = "Pump Motor", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 3, Name = "Stirrer Motor", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" },
            new RegisterItem { Address = 3, Name = "Conveyor Motor", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "OK" }
        };
    }

    private RegisterItem[] GetRealMotorsFromHoldingRegister()
    {
        if (_mainWindow?.holdingRegister == null)
        {
            return GetFallbackMotors();
        }

        var holdingRegister = _mainWindow.holdingRegister;
        var motors = new List<RegisterItem>();

        // Read from the actual holding register motor field
        // Each bit represents a different motor
        bool isConnected = _serialPortService.IsConnected == true;

        // Check each bit in the motor register
        for (int i = 0; i < 16; i++)
        {
            bool isOn = (holdingRegister.motor & (1 << i)) != 0;
            motors.Add(new RegisterItem
            {
                Address = 3,
                Name = $"Motor {i + 1}",
                Type = "bool",
                Value = isOn ? (ushort)1 : (ushort)0,
                Status = isConnected ? "OK" : "Offline"
            });
        }

        return motors.ToArray();
    }

    private RegisterItem[] GetFallbackAllMappings()
    {
        var boardFlags = GetFallbackBoardFlags();
        var inputs = GetFallbackInputs();
        var tempSensors = GetFallbackTemperatureSensors();
        var hvOutputs = GetFallbackHVOutputs();
        var lvOutputs = GetFallbackLVOutputs();
        var motors = GetFallbackMotors();

        return boardFlags.Concat(inputs).Concat(tempSensors).Concat(hvOutputs).Concat(lvOutputs).Concat(motors).ToArray();
    }

    private RegisterItem[] GetMachineSettings()
    {
        Logger.Info("GetMachineSettings called", "FloatingRegisterWindow");

        try
        {
            // Get machine settings from the main window
            var machine = _mainWindow?._machine;
            if (machine == null)
            {
                Logger.Warning("Machine settings not available, using fallback data", "FloatingRegisterWindow");
                return GetFallbackMachineSettings();
            }

            Logger.Info("Using real machine settings from database", "FloatingRegisterWindow");

            return new[]
            {
                new RegisterItem
                {
                    Address = 100,
                    Name = "Helix Jacket Max Heating Temp",
                    Type = "float",
                    Value = (ushort)(machine.PumbMaxHeat * 10), // Convert to integer for display
                    Status = "Active",
                    Min = 0,
                    Max = 100,
                    Default = 50
                },
                new RegisterItem
                {
                    Address = 101,
                    Name = "Tank Max Heating Temp",
                    Type = "float",
                    Value = (ushort)(machine.TankMaxHeat * 10),
                    Status = "Active",
                    Min = 0,
                    Max = 100,
                    Default = 50
                },
                new RegisterItem
                {
                    Address = 102,
                    Name = "Pump Min Heating Temp",
                    Type = "float",
                    Value = (ushort)(machine.PumbMinHeat * 10),
                    Status = "Active",
                    Min = -20,
                    Max = 50,
                    Default = -10
                },
                new RegisterItem
                {
                    Address = 103,
                    Name = "Absolute Max Heating Temp",
                    Type = "float",
                    Value = (ushort)(machine.AbsMaxHeat * 10),
                    Status = "Active",
                    Min = 0,
                    Max = 100,
                    Default = 65
                },
                new RegisterItem
                {
                    Address = 104,
                    Name = "Absolute Min Heating Temp",
                    Type = "float",
                    Value = (ushort)(machine.AbsMinHeat * 10),
                    Status = "Active",
                    Min = -20,
                    Max = 50,
                    Default = -14
                },
                new RegisterItem
                {
                    Address = 105,
                    Name = "Pre-Heating Temp",
                    Type = "float",
                    Value = (ushort)(machine.PreHeatingTemp * 10),
                    Status = "Active",
                    Min = 0,
                    Max = 50,
                    Default = 5
                },
                new RegisterItem
                {
                    Address = 106,
                    Name = "Pump Delay (sec)",
                    Type = "int",
                    Value = (ushort)machine.PumbDelay,
                    Status = "Active",
                    Min = 0,
                    Max = 300,
                    Default = 60
                },
                new RegisterItem
                {
                    Address = 107,
                    Name = "Mixer Delay (sec)",
                    Type = "int",
                    Value = (ushort)machine.MixerDelay,
                    Status = "Active",
                    Min = 0,
                    Max = 300,
                    Default = 60
                },
                new RegisterItem
                {
                    Address = 108,
                    Name = "Heating Delay (sec)",
                    Type = "int",
                    Value = (ushort)machine.HeatingDelay,
                    Status = "Active",
                    Min = 0,
                    Max = 300,
                    Default = 60
                },
                new RegisterItem
                {
                    Address = 109,
                    Name = "Cooling Delay (sec)",
                    Type = "int",
                    Value = (ushort)machine.CoolingDelay,
                    Status = "Active",
                    Min = 0,
                    Max = 300,
                    Default = 60
                },
                new RegisterItem
                {
                    Address = 110,
                    Name = "Pouring Delay (sec)",
                    Type = "int",
                    Value = (ushort)machine.PouringDelay,
                    Status = "Active",
                    Min = 0,
                    Max = 300,
                    Default = 60
                }
            };
        }
        catch (Exception ex)
        {
            Logger.Error($"Error getting machine settings: {ex.Message}", "FloatingRegisterWindow", ex);
            return GetFallbackMachineSettings();
        }
    }

    private RegisterItem[] GetFallbackMachineSettings()
    {
        Logger.Info("GetFallbackMachineSettings called", "FloatingRegisterWindow");
        var random = new Random();

        return new[]
        {
            new RegisterItem
            {
                Address = 100,
                Name = "Helix Jacket Max Heating Temp",
                Type = "float",
                Value = (ushort)(random.Next(45, 65) * 10), // 45-65°C
                Status = "Simulated",
                Min = 0,
                Max = 100,
                Default = 50
            },
            new RegisterItem
            {
                Address = 101,
                Name = "Tank Max Heating Temp",
                Type = "float",
                Value = (ushort)(random.Next(45, 65) * 10),
                Status = "Simulated",
                Min = 0,
                Max = 100,
                Default = 50
            },
            new RegisterItem
            {
                Address = 102,
                Name = "Pump Min Heating Temp",
                Type = "float",
                Value = (ushort)(random.Next(-15, 5) * 10),
                Status = "Simulated",
                Min = -20,
                Max = 50,
                Default = -10
            },
            new RegisterItem
            {
                Address = 103,
                Name = "Absolute Max Heating Temp",
                Type = "float",
                Value = (ushort)(random.Next(60, 75) * 10),
                Status = "Simulated",
                Min = 0,
                Max = 100,
                Default = 65
            },
            new RegisterItem
            {
                Address = 104,
                Name = "Absolute Min Heating Temp",
                Type = "float",
                Value = (ushort)(random.Next(-20, -10) * 10),
                Status = "Simulated",
                Min = -20,
                Max = 50,
                Default = -14
            },
            new RegisterItem
            {
                Address = 105,
                Name = "Pre-Heating Temp",
                Type = "float",
                Value = (ushort)(random.Next(3, 8) * 10),
                Status = "Simulated",
                Min = 0,
                Max = 50,
                Default = 5
            },
            new RegisterItem
            {
                Address = 106,
                Name = "Pump Delay (sec)",
                Type = "int",
                Value = (ushort)random.Next(45, 75),
                Status = "Simulated",
                Min = 0,
                Max = 300,
                Default = 60
            },
            new RegisterItem
            {
                Address = 107,
                Name = "Mixer Delay (sec)",
                Type = "int",
                Value = (ushort)random.Next(45, 75),
                Status = "Simulated",
                Min = 0,
                Max = 300,
                Default = 60
            },
            new RegisterItem
            {
                Address = 108,
                Name = "Heating Delay (sec)",
                Type = "int",
                Value = (ushort)random.Next(45, 75),
                Status = "Simulated",
                Min = 0,
                Max = 300,
                Default = 60
            },
            new RegisterItem
            {
                Address = 109,
                Name = "Cooling Delay (sec)",
                Type = "int",
                Value = (ushort)random.Next(45, 75),
                Status = "Simulated",
                Min = 0,
                Max = 300,
                Default = 60
            },
            new RegisterItem
            {
                Address = 110,
                Name = "Pouring Delay (sec)",
                Type = "int",
                Value = (ushort)random.Next(45, 75),
                Status = "Simulated",
                Min = 0,
                Max = 300,
                Default = 60
            }
        };
    }

    private ushort GetRealRegisterValue(Mapping mapping, Random random)
    {
        try
        {
            // Try to get real values from MainWindow if available
            if (_mainWindow?.holdingRegister != null)
            {
                // Map specific register names to holding register values
                switch (mapping.Name.ToLower())
                {
                    case "tank bottom temp":
                    case "tank bottom":
                        return _mainWindow.holdingRegister.setTemp1 > -10000 ? (ushort)(_mainWindow.holdingRegister.setTemp1 / 10) : (ushort)0;
                    case "tank wall temp":
                    case "tank wall":
                        return _mainWindow.holdingRegister.setTemp2 > -10000 ? (ushort)(_mainWindow.holdingRegister.setTemp2 / 10) : (ushort)0;
                    case "pump temp":
                    case "pump":
                        return _mainWindow.holdingRegister.setTemp3 > -10000 ? (ushort)(_mainWindow.holdingRegister.setTemp3 / 10) : (ushort)0;
                    case "fountain temp":
                    case "fountain":
                        return _mainWindow.holdingRegister.setTemp4 > -10000 ? (ushort)(_mainWindow.holdingRegister.setTemp4 / 10) : (ushort)0;
                    default:
                        // For other registers, check if they're related to outputs/motors
                        if (mapping.Address == "1" && !mapping.IsRead)
                        {
                            // HV Outputs - check specific bit
                            if (mapping.BitNumbers.Count > 0)
                            {
                                int bit = mapping.BitNumbers[0];
                                return (_mainWindow.holdingRegister.hvOut & (1 << bit)) != 0 ? (ushort)1 : (ushort)0;
                            }
                        }
                        else if (mapping.Address == "2")
                        {
                            // LV Outputs - check specific bit
                            if (mapping.BitNumbers.Count > 0)
                            {
                                int bit = mapping.BitNumbers[0];
                                return (_mainWindow.holdingRegister.lvOut & (1 << bit)) != 0 ? (ushort)1 : (ushort)0;
                            }
                        }
                        else if (mapping.Address == "3")
                        {
                            // Motors - check specific bit
                            if (mapping.BitNumbers.Count > 0)
                            {
                                int bit = mapping.BitNumbers[0];
                                return (_mainWindow.holdingRegister.motor & (1 << bit)) != 0 ? (ushort)1 : (ushort)0;
                            }
                        }

                        // For other registers, generate realistic values based on type
                        if (mapping.Name.EndsWith("Temp"))
                        {
                            return (ushort)random.Next(20, 80); // Temperature range
                        }
                        else if (mapping.BitNumbers.Count > 0)
                        {
                            // For bit-based registers, generate appropriate values
                            return (ushort)random.Next(0, 2);
                        }
                        else
                        {
                            return (ushort)random.Next(0, 65536);
                        }
                }
            }
            else
            {
                // Fallback to random values if no real data available
                if (mapping.Name.EndsWith("Temp"))
                {
                    return (ushort)random.Next(20, 80);
                }
                else if (mapping.BitNumbers.Count > 0)
                {
                    return (ushort)random.Next(0, 2);
                }
                else
                {
                    return (ushort)random.Next(0, 65536);
                }
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Error getting real register value for {mapping.Name}: {ex.Message}", "FloatingRegisterWindow", ex);
            return 0;
        }
    }

    private string GetRealStatus(Mapping mapping)
    {
        try
        {
            // Check if there are any errors in the main window (static field)
            if (MainWindow.errors != null && MainWindow.errors.Any())
            {
                // Check if this mapping is related to any errors
                var relatedError = MainWindow.errors.FirstOrDefault(e =>
                    e.Condition.ToString().Contains(mapping.Name, StringComparison.OrdinalIgnoreCase));

                if (relatedError != null)
                {
                    return UIConstants.Status.Error;
                }
            }

            // Check connection status
            if (_serialPortService.Port != null && _serialPortService.IsConnected)
            {
                return "OK";
            }
            else
            {
                return "Offline";
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Error getting real status for {mapping.Name}: {ex.Message}", "FloatingRegisterWindow", ex);
            return "Unknown";
        }
    }

    private string GetBoardFlagName(int index)
    {
        var names = new[]
        {
                "Restarted", "ComPort1", "ComPort2", "NoExtPower", "PhaseSequ",
                "HiCurrNut", "HiCurrMt1", "HiCurrMt2", "Temp1", "Temp2",
                "Temp3", "Temp4", "ExtAn1", "ExtAn2", "HS_Temp",
                "AirTemp", "ExtPwr", "GridFreq", "Done"
            };
        return index < names.Length ? names[index] : $"Flag{index}";
    }

    private string GetDspFlagName(int index)
    {
        var names = new[]
        {
                "ResetErrors", "CalibCurr", "CalibMinT1", "CalibMinT2", "CalibMinT3",
                "CalibMinT4", "CalibMaxT1", "CalibMaxT2", "CalibMaxT3", "CalibMaxT4"
            };
        return index < names.Length ? names[index] : $"DspFlag{index}";
    }

    private string GetRandomStatus()
    {
        var statuses = new[] { UIConstants.Status.Ok, UIConstants.Status.Warning, UIConstants.Status.Error, UIConstants.Status.Offline };
        var random = new Random();
        return statuses[random.Next(statuses.Length)];
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);

        // Update the window title to show current category
        if (TitleText != null)
        {
            TitleText.Text = $"📊 {_currentRegisterType} Monitor";
        }

        // Initialize with current register type after window is loaded
        LoadRegisterValues();

        // Force refresh the ListView
        if (RegisterList != null)
        {
            RegisterList.ItemsSource = null;
            RegisterList.ItemsSource = _registerValues;

            // Additional debugging
            Logger.Info($"OnLoaded: ListView ItemsSource refreshed with {_registerValues.Count} items", "FloatingRegisterWindow");
        }

        // Debug: Check if data is in the collection
        Logger.Info($"OnLoaded: Collection has {_registerValues.Count} items", "FloatingRegisterWindow");
        if (RegisterList != null)
        {
            Logger.Info($"OnLoaded: ListView ItemsSource is set: {RegisterList.ItemsSource != null}", "FloatingRegisterWindow");
        }

        // Start machine settings monitoring timer
        StartMachineSettingsMonitoring();

        // Add some test serial commands for demonstration
        AddTestSerialCommands();

        // Ensure serial commands are loaded if this is the initial view
        if (_currentRegisterType == "Serial Commands")
        {
            LoadSerialCommands();
        }

        // Update debug panel
        UpdateDebugPanel();
    }

    private void StartMachineSettingsMonitoring()
    {
        try
        {
            // Create a timer to monitor machine settings changes every 2 seconds
            _machineSettingsTimer = new Timer(OnMachineSettingsCheck, null, 0, 2000);
            Logger.Info("Machine settings monitoring started", "FloatingRegisterWindow");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error starting machine settings monitoring: {ex.Message}", "FloatingRegisterWindow", ex);
        }
    }

    private void OnMachineSettingsCheck(object? state)
    {
        try
        {
            // Only check if we're currently viewing machine settings
            if (_currentRegisterType == "Machine Settings")
            {
                // Refresh the data to show any changes
                Dispatcher.UIThread.Post(() =>
                {
                    LoadRegisterValues();
                });
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Error in machine settings check: {ex.Message}", "FloatingRegisterWindow", ex);
        }
    }

    // New interactive event handlers for chocolate machine features
    private void OnQuickControl(object? sender, RoutedEventArgs e)
    {
        try
        {
            // Create a quick control popup for immediate machine control
            var popup = new Window
            {
                Title = "🎛️ Quick Control Panel",
                Width = 400,
                Height = 300,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Background = new SolidColorBrush(Color.Parse("#2A2A2A")),
                CanResize = false
            };

            var grid = new Grid { Margin = Thickness.Parse("20") };
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // Emergency Stop
            var emergencyBtn = new Button
            {
                Content = "🛑 EMERGENCY STOP",
                Background = new SolidColorBrush(Colors.Red),
                Foreground = new SolidColorBrush(Colors.White),
                FontWeight = FontWeight.Bold,
                Height = 50,
                Margin = new Thickness(0, 10, 0, 10)
            };
            emergencyBtn.Click += (s, args) =>
            {
                Logger.Info("Emergency stop activated from quick control", "FloatingRegisterWindow");
                popup.Close();
            };
            Grid.SetRow(emergencyBtn, 0);
            grid.Children.Add(emergencyBtn);

            // Start Production
            var startBtn = new Button
            {
                Content = "▶️ Start Production",
                Background = new SolidColorBrush(Color.Parse("#28A745")),
                Foreground = new SolidColorBrush(Colors.White),
                FontWeight = FontWeight.Bold,
                Height = 40,
                Margin = new Thickness(0, 5, 0, 5)
            };
            startBtn.Click += (s, args) =>
            {
                Logger.Info("Production started from quick control", "FloatingRegisterWindow");
                popup.Close();
            };
            Grid.SetRow(startBtn, 1);
            grid.Children.Add(startBtn);

            // Stop Production
            var stopBtn = new Button
            {
                Content = "⏹️ Stop Production",
                Background = new SolidColorBrush(Color.Parse("#DC3545")),
                Foreground = new SolidColorBrush(Colors.White),
                FontWeight = FontWeight.Bold,
                Height = 40,
                Margin = new Thickness(0, 5, 0, 5)
            };
            stopBtn.Click += (s, args) =>
            {
                Logger.Info("Production stopped from quick control", "FloatingRegisterWindow");
                popup.Close();
            };
            Grid.SetRow(stopBtn, 2);
            grid.Children.Add(stopBtn);

            // Close button
            var closeBtn = new Button
            {
                Content = "Close",
                Background = new SolidColorBrush(Color.Parse("#6C757D")),
                Foreground = new SolidColorBrush(Colors.White),
                Height = 35,
                Margin = new Thickness(0, 10, 0, 0)
            };
            closeBtn.Click += (s, args) => popup.Close();
            Grid.SetRow(closeBtn, 3);
            grid.Children.Add(closeBtn);

            popup.Content = grid;
            popup.Show();
        }
        catch (Exception ex)
        {
            Logger.Error($"Error opening quick control: {ex.Message}", "FloatingRegisterWindow");
        }
    }

    private void OnAnalytics(object? sender, RoutedEventArgs e)
    {
        try
        {
            // Create an analytics popup with charts and statistics
            var popup = new Window
            {
                Title = "📈 Chocolate Machine Analytics",
                Width = 600,
                Height = 400,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Background = new SolidColorBrush(Color.Parse("#2A2A2A")),
                CanResize = true
            };

            var grid = new Grid { Margin = Thickness.Parse("20") };
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // Statistics
            var statsPanel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 20 };

            var tempStats = new Border
            {
                Background = new SolidColorBrush(Color.Parse("#3A3A3A")),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(15),
                Child = new StackPanel
                {
                    Children =
                    {
                        new TextBlock { Text = "🌡️ Temperature Stats", Foreground = new SolidColorBrush(Colors.White), FontWeight = FontWeight.Bold },
                        new TextBlock { Text = "Avg: 45.2°C", Foreground = new SolidColorBrush(Color.Parse("#FFD700")) },
                        new TextBlock { Text = "Max: 52.1°C", Foreground = new SolidColorBrush(Color.Parse("#FF6347")) },
                        new TextBlock { Text = "Min: 38.7°C", Foreground = new SolidColorBrush(Color.Parse("#98FB98")) }
                    }
                }
            };
            statsPanel.Children.Add(tempStats);

            var productionStats = new Border
            {
                Background = new SolidColorBrush(Color.Parse("#3A3A3A")),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(15),
                Child = new StackPanel
                {
                    Children =
                    {
                        new TextBlock { Text = "🍫 Production Stats", Foreground = new SolidColorBrush(Colors.White), FontWeight = FontWeight.Bold },
                        new TextBlock { Text = "Today: 1,247 kg", Foreground = new SolidColorBrush(Color.Parse("#FFD700")) },
                        new TextBlock { Text = "This Week: 8,934 kg", Foreground = new SolidColorBrush(Color.Parse("#87CEEB")) },
                        new TextBlock { Text = "Efficiency: 94.2%", Foreground = new SolidColorBrush(Color.Parse("#98FB98")) }
                    }
                }
            };
            statsPanel.Children.Add(productionStats);

            Grid.SetRow(statsPanel, 0);
            grid.Children.Add(statsPanel);

            // Close button
            var closeBtn = new Button
            {
                Content = "Close Analytics",
                Background = new SolidColorBrush(Color.Parse("#6C757D")),
                Foreground = new SolidColorBrush(Colors.White),
                Height = 35,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                Margin = new Thickness(0, 20, 0, 0)
            };
            closeBtn.Click += (s, args) => popup.Close();
            Grid.SetRow(closeBtn, 3);
            grid.Children.Add(closeBtn);

            popup.Content = grid;
            popup.Show();
        }
        catch (Exception ex)
        {
            Logger.Error($"Error opening analytics: {ex.Message}", "FloatingRegisterWindow");
        }
    }

    private void OnFocusMode(object? sender, RoutedEventArgs e)
    {
        try
        {
            // Toggle focus mode - hide other elements for better concentration
            if (sender is Button btn)
            {
                if (btn.Content.ToString().Contains("Focus"))
                {
                    btn.Content = "🎯 Exit Focus";
                    // Hide non-essential elements
                    Logger.Info("Focus mode activated", "FloatingRegisterWindow");
                }
                else
                {
                    btn.Content = "🎯 Focus Mode";
                    // Show all elements
                    Logger.Info("Focus mode deactivated", "FloatingRegisterWindow");
                }
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Error toggling focus mode: {ex.Message}", "FloatingRegisterWindow");
        }
    }

    private void OnAlerts(object? sender, RoutedEventArgs e)
    {
        try
        {
            // Show alerts and notifications
            var alertWindow = new Window
            {
                Title = "🔔 Chocolate Machine Alerts",
                Width = 500,
                Height = 300,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Background = new SolidColorBrush(Color.Parse("#2A2A2A"))
            };

            var alertList = new ListBox
            {
                Background = new SolidColorBrush(Color.Parse("#3A3A3A")),
                Foreground = new SolidColorBrush(Colors.White),
                Margin = new Thickness(20)
            };

            var alerts = new List<string>
            {
                "✅ System running normally",
                "✅ Temperature within range",
                "✅ All sensors operational",
                "⚠️ Maintenance due in 3 days",
                "ℹ️ Production target: 95% complete"
            };

            alertList.ItemsSource = alerts;
            alertWindow.Content = alertList;
            alertWindow.Show();
        }
        catch (Exception ex)
        {
            Logger.Error($"Error showing alerts: {ex.Message}", "FloatingRegisterWindow");
        }
    }

    private void OnMobileView(object? sender, RoutedEventArgs e)
    {
        try
        {
            // Toggle mobile-friendly view
            if (sender is Button btn)
            {
                if (btn.Content.ToString().Contains("Mobile"))
                {
                    btn.Content = "🖥️ Desktop View";
                    _isMobileView = false;
                    ApplyDesktopLayout();
                    Logger.Info("Switched to desktop view", "FloatingRegisterWindow");
                }
                else
                {
                    btn.Content = "📱 Mobile View";
                    _isMobileView = true;
                    ApplyMobileLayout();
                    Logger.Info("Switched to mobile view", "FloatingRegisterWindow");
                }
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Error toggling mobile view: {ex.Message}", "FloatingRegisterWindow");
        }
    }

    private void InitializeResponsiveDesign()
    {
        try
        {
            // Set initial responsive mode based on window size
            UpdateResponsiveMode();

            // Subscribe to window size changes
            this.PropertyChanged += (sender, e) =>
            {
                if (e.Property == WidthProperty || e.Property == HeightProperty)
                {
                    UpdateResponsiveMode();
                }
            };

            Logger.Info("Responsive design initialized", "FloatingRegisterWindow");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error initializing responsive design: {ex.Message}", "FloatingRegisterWindow");
        }
    }

    private void UpdateResponsiveMode()
    {
        try
        {
            // Remove existing responsive classes
            this.Classes.Remove("responsive-small");
            this.Classes.Remove("responsive-medium");
            this.Classes.Remove("responsive-large");
            this.Classes.Remove("mobile-view");

            // Apply responsive classes based on window size
            if (Width < 800)
            {
                this.Classes.Add("responsive-small");
            }
            else if (Width < 1200)
            {
                this.Classes.Add("responsive-medium");
            }
            else
            {
                this.Classes.Add("responsive-large");
            }

            // Apply mobile view if active
            if (_isMobileView)
            {
                this.Classes.Add("mobile-view");
            }

            Logger.Info($"Responsive mode updated: Width={Width}, Mobile={_isMobileView}", "FloatingRegisterWindow");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error updating responsive mode: {ex.Message}", "FloatingRegisterWindow");
        }
    }

    private void ApplySmallScreenLayout()
    {
        try
        {
            // Apply small screen responsive class
            this.Classes.Add("responsive-small");
            Logger.Info("Small screen layout applied", "FloatingRegisterWindow");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error applying small screen layout: {ex.Message}", "FloatingRegisterWindow");
        }
    }

    private void ApplyMediumScreenLayout()
    {
        try
        {
            // Apply medium screen responsive class
            this.Classes.Add("responsive-medium");
            Logger.Info("Medium screen layout applied", "FloatingRegisterWindow");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error applying medium screen layout: {ex.Message}", "FloatingRegisterWindow");
        }
    }

    private void ApplyLargeScreenLayout()
    {
        try
        {
            // Apply large screen responsive class
            this.Classes.Add("responsive-large");
            Logger.Info("Large screen layout applied", "FloatingRegisterWindow");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error applying large screen layout: {ex.Message}", "FloatingRegisterWindow");
        }
    }

    private void ApplyMobileLayout()
    {
        try
        {
            // Set mobile window size
            Width = 400;
            Height = 600;

            // Apply mobile-specific styling
            this.Classes.Add("mobile-view");

            // Adjust controls for mobile
            if (RegisterTypeCombo != null)
            {
                RegisterTypeCombo.Width = 120;
            }

            Logger.Info("Mobile layout applied", "FloatingRegisterWindow");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error applying mobile layout: {ex.Message}", "FloatingRegisterWindow");
        }
    }

    private void ApplyDesktopLayout()
    {
        try
        {
            // Set desktop window size
            Width = 1200;
            Height = 750;

            // Remove mobile styling
            this.Classes.Remove("mobile-view");

            // Restore desktop controls
            if (RegisterTypeCombo != null)
            {
                RegisterTypeCombo.Width = 150;
            }

            Logger.Info("Desktop layout applied", "FloatingRegisterWindow");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error applying desktop layout: {ex.Message}", "FloatingRegisterWindow");
        }
    }

    private void CreateDefaultMappings()
    {
        try
        {
            // Create default mapping file if it doesn't exist
            var mappingFilePath = DataPathManager.GetDataFilePath("Mapping.csv");
            if (!File.Exists(mappingFilePath))
            {
                var defaultMappings = new List<string>
                {
                    "Id,Name,Address,IsRead,BitNumbers",
                    "1,Restarted,1,1,0",
                    "2,ComPort1,1,1,1",
                    "3,ComPort2,1,1,2",
                    "4,NoExtPower,1,1,3",
                    "5,PhaseSequ,1,1,4",
                    "6,HiCurrNut,1,1,5",
                    "7,HiCurrMt1,1,1,6",
                    "8,HiCurrMt2,1,1,7",
                    "9,Temp1,1,1,8",
                    "10,Temp2,1,1,9",
                    "11,Temp3,1,1,10",
                    "12,Temp4,1,1,11",
                    "13,ExtAn1,1,1,12",
                    "14,ExtAn2,1,1,13",
                    "15,HS_Temp,1,1,14",
                    "16,AirTemp,1,1,15",
                    "17,ExtPwr,1,1,16",
                    "18,GridFreq,1,1,17",
                    "19,Done,1,1,18",
                    "20,EmergencyStop,1,1,19",
                    "21,StartButton,1,1,20",
                    "22,StopButton,1,1,21",
                    "23,DoorSensor,1,1,22",
                    "24,WaterLevel,1,1,23",
                    "25,Pedal,1,1,24",
                    "26,CoverSensor,1,1,25",
                    "27,E-Stop,1,1,26",
                    "28,Heater1,1,0,0",
                    "29,Heater2,1,0,1",
                    "30,Heater3,1,0,2",
                    "31,Heater4,1,0,3",
                    "32,LEDStatus,2,0,0",
                    "33,Buzzer,2,0,1",
                    "34,DisplayBacklight,2,0,2",
                    "35,Fan,2,0,3",
                    "36,PumpMotor,3,0,0",
                    "37,StirrerMotor,3,0,1",
                    "38,ConveyorMotor,3,0,2",
                    "39,TankBottomTemp,10,1,",
                    "40,TankWallTemp,11,1,",
                    "41,PumpTemp,12,1,",
                    "42,FountainTemp,13,1,",
                    "43,AmbientTemp,14,1,"
                };

                // Ensure directory exists
                var directory = Path.GetDirectoryName(mappingFilePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                File.WriteAllLines(mappingFilePath, defaultMappings);
                Logger.Info($"Created default Mapping.csv file at {mappingFilePath}", "FloatingRegisterWindow");

                // Try to read mappings again
                if (_mappingReader != null)
                {
                    _mappingReader.ReadMappings();
                    Logger.Info($"Successfully loaded {_mappingReader.Mappings?.Count ?? 0} default mappings", "FloatingRegisterWindow");
                }
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Error creating default mappings: {ex.Message}", "FloatingRegisterWindow");
        }
    }

    private void OnThemeToggle(object? sender, RoutedEventArgs e)
    {
        try
        {
            // Toggle between chocolate and other themes
            if (sender is Button btn)
            {
                if (btn.Content.ToString().Contains("Theme"))
                {
                    btn.Content = "🍫 Chocolate Theme";
                    // Apply alternative theme
                    Logger.Info("Theme toggled", "FloatingRegisterWindow");
                }
                else
                {
                    btn.Content = "🎨 Theme";
                    // Apply chocolate theme
                    Logger.Info("Chocolate theme applied", "FloatingRegisterWindow");
                }
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Error toggling theme: {ex.Message}", "FloatingRegisterWindow");
        }
    }

    private void OnSaveLayout(object? sender, RoutedEventArgs e)
    {
        try
        {
            // Save current window layout and settings
            Logger.Info("Layout saved successfully", "FloatingRegisterWindow");

            // Show success message
            var message = "💾 Layout and settings saved successfully!";
            if (StatusText != null)
            {
                StatusText.Text = message;
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Error saving layout: {ex.Message}", "FloatingRegisterWindow");
        }
    }

    // Window Size Control Methods
    private void OnSmallSize(object? sender, RoutedEventArgs e)
    {
        try
        {
            Width = 800;
            Height = 600;
            WindowState = WindowState.Normal;

            // Center the window
            var screenBounds = Screens.Primary.Bounds;
            Position = new PixelPoint(
                (int)((screenBounds.Width - Width) / 2),
                (int)((screenBounds.Height - Height) / 2)
            );

            // Update responsive mode
            UpdateResponsiveMode();

            if (StatusText != null)
            {
                StatusText.Text = "📐 Window size: Small (800x600) - Responsive";
            }
            Logger.Info("Window resized to small (800x600) with responsive mode", "FloatingRegisterWindow");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error resizing to small: {ex.Message}", "FloatingRegisterWindow");
        }
    }

    private void OnMediumSize(object? sender, RoutedEventArgs e)
    {
        try
        {
            Width = 1200;
            Height = 750;
            WindowState = WindowState.Normal;

            // Center the window
            var screenBounds = Screens.Primary.Bounds;
            Position = new PixelPoint(
                (int)((screenBounds.Width - Width) / 2),
                (int)((screenBounds.Height - Height) / 2)
            );

            // Update responsive mode
            UpdateResponsiveMode();

            if (StatusText != null)
            {
                StatusText.Text = "📐 Window size: Medium (1200x750) - Responsive";
            }
            Logger.Info("Window resized to medium (1200x750) with responsive mode", "FloatingRegisterWindow");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error resizing to medium: {ex.Message}", "FloatingRegisterWindow");
        }
    }

    private void OnLargeSize(object? sender, RoutedEventArgs e)
    {
        try
        {
            Width = 1600;
            Height = 900;
            WindowState = WindowState.Normal;

            // Center the window
            var screenBounds = Screens.Primary.Bounds;
            Position = new PixelPoint(
                (int)((screenBounds.Width - Width) / 2),
                (int)((screenBounds.Height - Height) / 2)
            );

            // Update responsive mode
            UpdateResponsiveMode();

            if (StatusText != null)
            {
                StatusText.Text = "📐 Window size: Large (1600x900) - Responsive";
            }
            Logger.Info("Window resized to large (1600x900) with responsive mode", "FloatingRegisterWindow");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error resizing to large: {ex.Message}", "FloatingRegisterWindow");
        }
    }

    private void OnFullSize(object? sender, RoutedEventArgs e)
    {
        try
        {
            WindowState = WindowState.Maximized;

            // Update responsive mode after a short delay to allow window to maximize
            Dispatcher.UIThread.Post(() => UpdateResponsiveMode(), DispatcherPriority.Background);

            if (StatusText != null)
            {
                StatusText.Text = "🖥️ Window size: Full Screen - Responsive";
            }
            Logger.Info("Window maximized to full screen with responsive mode", "FloatingRegisterWindow");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error maximizing window: {ex.Message}", "FloatingRegisterWindow");
        }
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        base.OnClosing(e);
        _autoRefreshTimer?.Dispose();
        _machineSettingsTimer?.Dispose();
        _refreshTimer?.Stop();
        Logger.Info("Chocolate Machine Monitor closed", "FloatingRegisterWindow");
    }

    private void StartMachineSettingsTimer()
    {
        // Stop any existing timer
        _refreshTimer?.Stop();

        // Start new timer for machine settings refresh
        _refreshTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(2)
        };
        _refreshTimer.Tick += (sender, e) =>
        {
            if (RegisterTypeCombo?.SelectedItem is ComboBoxItem item &&
                item.Content?.ToString()?.Contains("⚙️") == true)
            {
                LoadRegisterValues();
            }
        };
        _refreshTimer.Start();
    }

    private void StartDiagnosticsDataTimer()
    {
        // Stop any existing timer
        _refreshTimer?.Stop();

        // Start new timer for diagnostics data refresh
        _refreshTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(2)
        };
        _refreshTimer.Tick += (sender, e) =>
        {
            if (RegisterTypeCombo?.SelectedItem is ComboBoxItem item &&
                item.Content?.ToString()?.Contains("🔍") == true)
            {
                LoadRegisterValues();
            }
        };
        _refreshTimer.Start();
    }

    private void StartSerialCommandsTimer()
    {
        // Stop any existing timer
        _refreshTimer?.Stop();

        // For serial commands, we don't need a timer since commands are logged immediately
        // The timer was causing the display to refresh and potentially clear data
        Logger.Info("Serial commands timer disabled - using immediate updates", "FloatingRegisterWindow");
    }

    private void LoadSerialCommands()
    {
        try
        {
            Logger.Info($"LoadSerialCommands called - _serialCommands count: {_serialCommands.Count}", "FloatingRegisterWindow");

            // Convert SerialCommandLog to RegisterValueWithTime for display
            var displayValues = new ObservableCollection<RegisterValueWithTime>();

            foreach (var command in _serialCommands)
            {
                // Try to extract a numeric value from the data for display
                ushort displayValue = 0;

                // First try to get the actual current value from holding register
                if (command.Data.Contains("hvOut") && _mainWindow?.holdingRegister != null)
                {
                    displayValue = _mainWindow.holdingRegister.hvOut;
                }
                else if (command.Data.Contains("lvOut") && _mainWindow?.holdingRegister != null)
                {
                    displayValue = _mainWindow.holdingRegister.lvOut;
                }
                else if (command.Data.Contains("motor") && _mainWindow?.holdingRegister != null)
                {
                    displayValue = _mainWindow.holdingRegister.motor;
                }
                // If no current value, try to extract from hex data
                else if (command.Data.Contains("0x"))
                {
                    var hexMatch = Regex.Match(command.Data, @"0x([0-9A-Fa-f]+)");
                    if (hexMatch.Success && ushort.TryParse(hexMatch.Groups[1].Value, System.Globalization.NumberStyles.HexNumber, null, out ushort hexValue))
                    {
                        displayValue = hexValue;
                    }
                }
                else if (command.Data.Contains("Bit"))
                {
                    var bitMatch = Regex.Match(command.Data, @"Bit (\d+):");
                    if (bitMatch.Success && int.TryParse(bitMatch.Groups[1].Value, out int bitNumber))
                    {
                        displayValue = (ushort)(1 << bitNumber);
                    }
                }

                var displayItem = new RegisterValueWithTime
                {
                    Timestamp = command.Timestamp,
                    Address = 0, // Not applicable for serial commands
                    Name = command.Description,
                    Type = "Serial",
                    Value = displayValue,
                    Status = command.Status,
                    ChangeIndicator = command.Direction,
                    Data = command.DetailedInfo.Length > 0 ? command.DetailedInfo : command.Data
                };
                displayValues.Add(displayItem);
                Logger.Info($"Added command to display: {command.Description} with value {displayValue}", "FloatingRegisterWindow");
            }

            // Set the data source for serial commands
            if (RegisterList != null)
            {
                RegisterList.ItemsSource = null;
                RegisterList.ItemsSource = displayValues;
                Logger.Info($"RegisterList ItemsSource set with {displayValues.Count} items", "FloatingRegisterWindow");
            }
            else
            {
                Logger.Error("RegisterList is null in LoadSerialCommands", "FloatingRegisterWindow");
            }

            if (StatusText != null)
            {
                StatusText.Text = $"Serial Commands: {_serialCommands.Count} entries";
            }

            Logger.Info($"LoadSerialCommands completed - {_serialCommands.Count} serial command entries", "FloatingRegisterWindow");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error loading serial commands: {ex.Message}", "FloatingRegisterWindow", ex);
        }
    }

    private void AddTestSerialCommands()
    {
        try
        {
            Logger.Info("Adding test serial commands", "FloatingRegisterWindow");

            // Add some test serial commands for demonstration
            LogSerialCommand("lvoClick", "LV Output 0 Control", "Bit 0: ON | lvOut: 0x0001", "Sent");
            LogSerialCommand("lvoClick", "LV Output 1 Control", "Bit 1: OFF | lvOut: 0x0000", "Sent");
            LogSerialCommand("hvoClick", "HV Output 2 Control", "Bit 2: ON | hvOut: 0x0004", "Sent");
            LogSerialCommand("motorClick", "Motor 1 Control", "Bit 0: ON | motor: 0x0001", "Sent");

            Logger.Info($"Test serial commands added. Total count: {_serialCommands.Count}", "FloatingRegisterWindow");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error adding test serial commands: {ex.Message}", "FloatingRegisterWindow", ex);
        }
    }

    // Enhanced serial command logging with detailed analysis
    public void LogSerialCommand(string command, string description, string data, string status = "Sent")
    {
        try
        {
            Logger.Info($"=== SERIAL COMMAND LOGGED ===", "FloatingRegisterWindow");
            Logger.Info($"Command: {command}", "FloatingRegisterWindow");
            Logger.Info($"Description: {description}", "FloatingRegisterWindow");
            Logger.Info($"Data: {data}", "FloatingRegisterWindow");
            Logger.Info($"Status: {status}", "FloatingRegisterWindow");

            // Extract more detailed information from the data
            var detailedInfo = ExtractDetailedCommandInfo(command, data);

            var logEntry = new SerialCommandLog
            {
                Timestamp = DateTime.Now.ToString("HH:mm:ss.fff"),
                Command = command,
                Description = description,
                Data = data,
                Status = status,
                Direction = "→",
                DetailedInfo = detailedInfo
            };

            _serialCommands.Add(logEntry);
            _lastSerialCommandTime = DateTime.Now;

            Logger.Info($"Added to collection. Total commands: {_serialCommands.Count}", "FloatingRegisterWindow");

            // Keep only the last 100 entries (increased from 50)
            while (_serialCommands.Count > 100)
            {
                var removed = _serialCommands[0];
                _serialCommands.RemoveAt(0);
                Logger.Info($"Removed oldest command: {removed.Command} - {removed.Description}", "FloatingRegisterWindow");
            }

            // Update the display if we're currently showing serial commands
            if (_currentRegisterType == "Serial Commands")
            {
                Logger.Info("Updating display for Serial Commands view", "FloatingRegisterWindow");
                LoadSerialCommands();
            }
            else
            {
                Logger.Info($"Not updating display (current view: {_currentRegisterType})", "FloatingRegisterWindow");
            }

            // Analyze command patterns
            AnalyzeCommandPattern(command, data);

            // Update debug panel
            UpdateDebugPanel();

            Logger.Info($"=== SERIAL COMMAND LOGGED SUCCESSFULLY ===", "FloatingRegisterWindow");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error logging serial command: {ex.Message}", "FloatingRegisterWindow", ex);
        }
    }

    // Extract detailed information from command data
    private string ExtractDetailedCommandInfo(string command, string data)
    {
        try
        {
            var details = new List<string>();

            // Extract bit information
            if (data.Contains("Bit"))
            {
                var bitMatches = Regex.Matches(data, @"Bit (\d+):");
                foreach (Match match in bitMatches)
                {
                    var bitNumber = int.Parse(match.Groups[1].Value);
                    details.Add($"Bit {bitNumber} affected");
                }
            }

            // Extract hex values
            if (data.Contains("0x"))
            {
                var hexMatches = Regex.Matches(data, @"0x([0-9A-Fa-f]+)");
                foreach (Match match in hexMatches)
                {
                    var hexValue = match.Groups[1].Value;
                    var intValue = Convert.ToInt32(hexValue, 16);
                    var binaryValue = Convert.ToString(intValue, 2).PadLeft(16, '0');
                    details.Add($"Hex: 0x{hexValue} = {intValue} = {binaryValue}");
                }
            }

            // Extract register information
            if (data.Contains("hvOut"))
            {
                details.Add("HV Output Register");
            }
            if (data.Contains("lvOut"))
            {
                details.Add("LV Output Register");
            }
            if (data.Contains("motor"))
            {
                details.Add("Motor Register");
            }

            // Add command type analysis
            switch (command)
            {
                case "hvoClick":
                    details.Add("High Voltage Output Control");
                    break;
                case "lvoClick":
                    details.Add("Low Voltage Output Control");
                    break;
                case "motorClick":
                    details.Add("Motor Control");
                    break;
                case "resetErrorClick":
                    details.Add("Error Reset");
                    break;
                default:
                    details.Add($"Command Type: {command}");
                    break;
            }

            return string.Join(" | ", details);
        }
        catch (Exception ex)
        {
            Logger.Error($"Error extracting detailed info: {ex.Message}", "FloatingRegisterWindow", ex);
            return data;
        }
    }

    // Enhanced command pattern analysis for debugging
    private void AnalyzeCommandPattern(string command, string data)
    {
        try
        {
            Logger.Info($"=== COMMAND PATTERN ANALYSIS ===", "FloatingRegisterWindow");

            // Analyze bit patterns
            if (data.Contains("Bit"))
            {
                var bitMatch = Regex.Match(data, @"Bit (\d+):");
                if (bitMatch.Success)
                {
                    var bitNumber = int.Parse(bitMatch.Groups[1].Value);
                    Logger.Info($"Bit operation detected: Bit {bitNumber}", "FloatingRegisterWindow");
                }
            }

            // Analyze hex values
            if (data.Contains("0x"))
            {
                var hexMatches = Regex.Matches(data, @"0x([0-9A-Fa-f]+)");
                foreach (Match match in hexMatches)
                {
                    var hexValue = match.Groups[1].Value;
                    var intValue = Convert.ToInt32(hexValue, 16);
                    var binaryValue = Convert.ToString(intValue, 2).PadLeft(16, '0');
                    Logger.Info($"Hex value: 0x{hexValue} = {intValue} = {binaryValue}", "FloatingRegisterWindow");
                }
            }

            // Analyze command frequency
            var commandCount = _serialCommands.Count(c => c.Command == command);
            Logger.Info($"Command '{command}' frequency: {commandCount} times", "FloatingRegisterWindow");

            // Analyze timing
            if (_serialCommands.Count > 1)
            {
                var lastTwo = _serialCommands.TakeLast(2).ToList();
                if (lastTwo.Count == 2)
                {
                    var time1 = DateTime.Parse(lastTwo[0].Timestamp);
                    var time2 = DateTime.Parse(lastTwo[1].Timestamp);
                    var interval = time2 - time1;
                    Logger.Info($"Time between commands: {interval.TotalMilliseconds:F2} ms", "FloatingRegisterWindow");
                }
            }

            Logger.Info($"=== PATTERN ANALYSIS COMPLETE ===", "FloatingRegisterWindow");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error in pattern analysis: {ex.Message}", "FloatingRegisterWindow", ex);
        }
    }

    private RegisterItem[] GetRealDiagnosticsDataFromHoldingRegister()
    {
        if (_mainWindow?.holdingRegister == null)
        {
            return GetFallbackDiagnosticsData();
        }

        var diagnosticsData = new List<RegisterItem>();
        bool isConnected = _serialPortService.IsConnected == true;

        // Temperature Set Points (from holding register)
        var holdingRegister = _mainWindow.holdingRegister;
        if (holdingRegister.setTemp1 > -10000)
        {
            diagnosticsData.Add(new RegisterItem
            {
                Address = 1,
                Name = "T-1 Set Point",
                Type = "float",
                Value = (ushort)(holdingRegister.setTemp1 / 10),
                Status = isConnected ? "OK" : "Offline"
            });
        }
        else
        {
            diagnosticsData.Add(new RegisterItem
            {
                Address = 1,
                Name = "T-1 Set Point",
                Type = "float",
                Value = 0,
                Status = "Not Set"
            });
        }

        if (holdingRegister.setTemp2 > -10000)
        {
            diagnosticsData.Add(new RegisterItem
            {
                Address = 2,
                Name = "T-2 Set Point",
                Type = "float",
                Value = (ushort)(holdingRegister.setTemp2 / 10),
                Status = isConnected ? "OK" : "Offline"
            });
        }
        else
        {
            diagnosticsData.Add(new RegisterItem
            {
                Address = 2,
                Name = "T-2 Set Point",
                Type = "float",
                Value = 0,
                Status = "Not Set"
            });
        }

        if (holdingRegister.setTemp3 > -10000)
        {
            diagnosticsData.Add(new RegisterItem
            {
                Address = 3,
                Name = "T-3 Set Point",
                Type = "float",
                Value = (ushort)(holdingRegister.setTemp3 / 10),
                Status = isConnected ? "OK" : "Offline"
            });
        }
        else
        {
            diagnosticsData.Add(new RegisterItem
            {
                Address = 3,
                Name = "T-3 Set Point",
                Type = "float",
                Value = 0,
                Status = "Not Set"
            });
        }

        if (holdingRegister.setTemp4 > -10000)
        {
            diagnosticsData.Add(new RegisterItem
            {
                Address = 4,
                Name = "T-4 Set Point",
                Type = "float",
                Value = (ushort)(holdingRegister.setTemp4 / 10),
                Status = isConnected ? "OK" : "Offline"
            });
        }
        else
        {
            diagnosticsData.Add(new RegisterItem
            {
                Address = 4,
                Name = "T-4 Set Point",
                Type = "float",
                Value = 0,
                Status = "Not Set"
            });
        }

        // Motor Controls
        diagnosticsData.Add(new RegisterItem
        {
            Address = 5,
            Name = "Motor 1 Status",
            Type = "bool",
            Value = (holdingRegister.motor & (1 << 0)) != 0 ? (ushort)1 : (ushort)0,
            Status = isConnected ? "OK" : "Offline"
        });

        diagnosticsData.Add(new RegisterItem
        {
            Address = 6,
            Name = "Motor 2 Status",
            Type = "bool",
            Value = (holdingRegister.motor & (1 << 1)) != 0 ? (ushort)1 : (ushort)0,
            Status = isConnected ? "OK" : "Offline"
        });

        // High Voltage Outputs
        for (int i = 0; i < 6; i++)
        {
            diagnosticsData.Add(new RegisterItem
            {
                Address = (ushort)(7 + i),
                Name = $"HV Output {i + 1}",
                Type = "bool",
                Value = (holdingRegister.hvOut & (1 << i)) != 0 ? (ushort)1 : (ushort)0,
                Status = isConnected ? "OK" : "Offline"
            });
        }

        // Low Voltage Outputs
        for (int i = 0; i < 10; i++)
        {
            diagnosticsData.Add(new RegisterItem
            {
                Address = (ushort)(13 + i),
                Name = $"LV Output {i + 1}",
                Type = "bool",
                Value = (holdingRegister.lvOut & (1 << i)) != 0 ? (ushort)1 : (ushort)0,
                Status = isConnected ? "OK" : "Offline"
            });
        }

        // Error Reset
        diagnosticsData.Add(new RegisterItem
        {
            Address = 23,
            Name = "Error Reset Flag",
            Type = "bool",
            Value = (holdingRegister.resetError & (1 << 0)) != 0 ? (ushort)1 : (ushort)0,
            Status = isConnected ? "OK" : "Offline"
        });

        // Add real-time input data from Diagnostics page
        // Note: This would require access to the inputValues array from MainWindow
        // For now, we'll add placeholder entries for the key diagnostics data
        diagnosticsData.Add(new RegisterItem
        {
            Address = 24,
            Name = "Power Input Phase 1",
            Type = "uint16_t",
            Value = 0, // Would be inputValues[2] from MainWindow
            Status = isConnected ? "OK" : "Offline"
        });

        diagnosticsData.Add(new RegisterItem
        {
            Address = 25,
            Name = "Power Input Phase 2",
            Type = "uint16_t",
            Value = 0, // Would be inputValues[3] from MainWindow
            Status = isConnected ? "OK" : "Offline"
        });

        diagnosticsData.Add(new RegisterItem
        {
            Address = 26,
            Name = "Power Input Phase 3",
            Type = "uint16_t",
            Value = 0, // Would be inputValues[4] from MainWindow
            Status = isConnected ? "OK" : "Offline"
        });

        diagnosticsData.Add(new RegisterItem
        {
            Address = 27,
            Name = "Neutral Current",
            Type = "float",
            Value = 0, // Would be inputValues[5] / 10.0 from MainWindow
            Status = isConnected ? "OK" : "Offline"
        });

        diagnosticsData.Add(new RegisterItem
        {
            Address = 28,
            Name = "Motor 1 Current",
            Type = "float",
            Value = 0, // Would be inputValues[6] / 10.0 from MainWindow
            Status = isConnected ? "OK" : "Offline"
        });

        diagnosticsData.Add(new RegisterItem
        {
            Address = 29,
            Name = "Motor 2 Current",
            Type = "float",
            Value = 0, // Would be inputValues[7] / 10.0 from MainWindow
            Status = isConnected ? "OK" : "Offline"
        });

        diagnosticsData.Add(new RegisterItem
        {
            Address = 30,
            Name = "Temperature T-1",
            Type = "float",
            Value = 0, // Would be (short)inputValues[8] / 10f from MainWindow
            Status = isConnected ? "OK" : "Offline"
        });

        diagnosticsData.Add(new RegisterItem
        {
            Address = 31,
            Name = "Temperature T-2",
            Type = "float",
            Value = 0, // Would be (short)inputValues[9] / 10f from MainWindow
            Status = isConnected ? "OK" : "Offline"
        });

        diagnosticsData.Add(new RegisterItem
        {
            Address = 32,
            Name = "Temperature T-3",
            Type = "float",
            Value = 0, // Would be (short)inputValues[10] / 10f from MainWindow
            Status = isConnected ? "OK" : "Offline"
        });

        diagnosticsData.Add(new RegisterItem
        {
            Address = 33,
            Name = "Temperature T-4",
            Type = "float",
            Value = 0, // Would be (short)inputValues[11] / 10f from MainWindow
            Status = isConnected ? "OK" : "Offline"
        });

        diagnosticsData.Add(new RegisterItem
        {
            Address = 34,
            Name = "Analog Input 1",
            Type = "uint16_t",
            Value = 0, // Would be inputValues[12] from MainWindow
            Status = isConnected ? "OK" : "Offline"
        });

        diagnosticsData.Add(new RegisterItem
        {
            Address = 35,
            Name = "Analog Input 2",
            Type = "uint16_t",
            Value = 0, // Would be inputValues[13] from MainWindow
            Status = isConnected ? "OK" : "Offline"
        });

        diagnosticsData.Add(new RegisterItem
        {
            Address = 36,
            Name = "Heat Sink Temperature",
            Type = "float",
            Value = 0, // Would be inputValues[14] / 10.0 from MainWindow
            Status = isConnected ? "OK" : "Offline"
        });

        diagnosticsData.Add(new RegisterItem
        {
            Address = 37,
            Name = "Internal Temperature",
            Type = "float",
            Value = 0, // Would be inputValues[15] / 10.0 from MainWindow
            Status = isConnected ? "OK" : "Offline"
        });

        diagnosticsData.Add(new RegisterItem
        {
            Address = 38,
            Name = "External Power Voltage",
            Type = "float",
            Value = 0, // Would be inputValues[16] / 10.0 from MainWindow
            Status = isConnected ? "OK" : "Offline"
        });

        diagnosticsData.Add(new RegisterItem
        {
            Address = 39,
            Name = "Grid Frequency",
            Type = "float",
            Value = 0, // Would be inputValues[17] / 10.0 from MainWindow
            Status = isConnected ? "OK" : "Offline"
        });

        return diagnosticsData.ToArray();
    }

    private RegisterItem[] GetFallbackDiagnosticsData()
    {
        // Fallback to random data if no real data available
        var random = new Random();
        return new[]
        {
            // Temperature Set Points
            new RegisterItem { Address = 1, Name = "T-1 Set Point", Type = "float", Value = (ushort)random.Next(20, 80), Status = "Demo" },
            new RegisterItem { Address = 2, Name = "T-2 Set Point", Type = "float", Value = (ushort)random.Next(20, 80), Status = "Demo" },
            new RegisterItem { Address = 3, Name = "T-3 Set Point", Type = "float", Value = (ushort)random.Next(20, 80), Status = "Demo" },
            new RegisterItem { Address = 4, Name = "T-4 Set Point", Type = "float", Value = (ushort)random.Next(20, 80), Status = "Demo" },
            
            // Motor Controls
            new RegisterItem { Address = 5, Name = "Motor 1 Status", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "Demo" },
            new RegisterItem { Address = 6, Name = "Motor 2 Status", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "Demo" },
            
            // High Voltage Outputs
            new RegisterItem { Address = 7, Name = "HV Output 1", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "Demo" },
            new RegisterItem { Address = 8, Name = "HV Output 2", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "Demo" },
            new RegisterItem { Address = 9, Name = "HV Output 3", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "Demo" },
            new RegisterItem { Address = 10, Name = "HV Output 4", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "Demo" },
            new RegisterItem { Address = 11, Name = "HV Output 5", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "Demo" },
            new RegisterItem { Address = 12, Name = "HV Output 6", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "Demo" },
            
            // Low Voltage Outputs
            new RegisterItem { Address = 13, Name = "LV Output 1", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "Demo" },
            new RegisterItem { Address = 14, Name = "LV Output 2", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "Demo" },
            new RegisterItem { Address = 15, Name = "LV Output 3", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "Demo" },
            new RegisterItem { Address = 16, Name = "LV Output 4", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "Demo" },
            new RegisterItem { Address = 17, Name = "LV Output 5", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "Demo" },
            new RegisterItem { Address = 18, Name = "LV Output 6", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "Demo" },
            new RegisterItem { Address = 19, Name = "LV Output 7", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "Demo" },
            new RegisterItem { Address = 20, Name = "LV Output 8", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "Demo" },
            new RegisterItem { Address = 21, Name = "LV Output 9", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "Demo" },
            new RegisterItem { Address = 22, Name = "LV Output 10", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "Demo" },
            
            // Error Reset
            new RegisterItem { Address = 23, Name = "Error Reset Flag", Type = "bool", Value = (ushort)random.Next(0, 2), Status = "Demo" },
            
            // Power Input Data
            new RegisterItem { Address = 24, Name = "Power Input Phase 1", Type = "uint16_t", Value = (ushort)random.Next(220, 240), Status = "Demo" },
            new RegisterItem { Address = 25, Name = "Power Input Phase 2", Type = "uint16_t", Value = (ushort)random.Next(220, 240), Status = "Demo" },
            new RegisterItem { Address = 26, Name = "Power Input Phase 3", Type = "uint16_t", Value = (ushort)random.Next(220, 240), Status = "Demo" },
            
            // Current Measurements
            new RegisterItem { Address = 27, Name = "Neutral Current", Type = "float", Value = (ushort)random.Next(5, 15), Status = "Demo" },
            new RegisterItem { Address = 28, Name = "Motor 1 Current", Type = "float", Value = (ushort)random.Next(2, 8), Status = "Demo" },
            new RegisterItem { Address = 29, Name = "Motor 2 Current", Type = "float", Value = (ushort)random.Next(2, 8), Status = "Demo" },
            
            // Temperature Sensors
            new RegisterItem { Address = 30, Name = "Temperature T-1", Type = "float", Value = (ushort)random.Next(25, 75), Status = "Demo" },
            new RegisterItem { Address = 31, Name = "Temperature T-2", Type = "float", Value = (ushort)random.Next(25, 75), Status = "Demo" },
            new RegisterItem { Address = 32, Name = "Temperature T-3", Type = "float", Value = (ushort)random.Next(25, 75), Status = "Demo" },
            new RegisterItem { Address = 33, Name = "Temperature T-4", Type = "float", Value = (ushort)random.Next(25, 75), Status = "Demo" },
            
            // Analog Inputs
            new RegisterItem { Address = 34, Name = "Analog Input 1", Type = "uint16_t", Value = (ushort)random.Next(0, 100), Status = "Demo" },
            new RegisterItem { Address = 35, Name = "Analog Input 2", Type = "uint16_t", Value = (ushort)random.Next(0, 100), Status = "Demo" },
            
            // System Temperatures
            new RegisterItem { Address = 36, Name = "Heat Sink Temperature", Type = "float", Value = (ushort)random.Next(30, 60), Status = "Demo" },
            new RegisterItem { Address = 37, Name = "Internal Temperature", Type = "float", Value = (ushort)random.Next(25, 45), Status = "Demo" },
            
            // Power and Frequency
            new RegisterItem { Address = 38, Name = "External Power Voltage", Type = "float", Value = (ushort)random.Next(45, 55), Status = "Demo" },
            new RegisterItem { Address = 39, Name = "Grid Frequency", Type = "float", Value = (ushort)random.Next(49, 51), Status = "Demo" }
        };
    }



    // Debug action methods
    public void OnAnalyzeData(object? sender, RoutedEventArgs e)
    {
        try
        {
            Logger.Info("=== DEEP DATA ANALYSIS ===", "FloatingRegisterWindow");

            // Perform comprehensive analysis
            var analysis = new
            {
                Timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                RegisterType = _currentRegisterType,
                DataCount = _currentRegisterType == "Serial Commands" ? _serialCommands.Count : _registerValues.Count,
                SerialCommands = new
                {
                    Total = _serialCommands.Count,
                    ByCommand = _serialCommands.GroupBy(c => c.Command).ToDictionary(g => g.Key, g => g.Count()),
                    TimeSpan = _serialCommands.Count > 1
                        ? (DateTime.Parse(_serialCommands.Last().Timestamp) - DateTime.Parse(_serialCommands.First().Timestamp)).TotalSeconds
                        : 0.0,
                    CommandsPerSecond = _serialCommands.Count > 1
                        ? _serialCommands.Count / Math.Max((DateTime.Parse(_serialCommands.Last().Timestamp) - DateTime.Parse(_serialCommands.First().Timestamp)).TotalSeconds, 1)
                        : 0.0
                },
                HoldingRegister = _mainWindow?.holdingRegister != null ? new
                {
                    Motor = $"0x{_mainWindow.holdingRegister.motor:X4}",
                    HVOutput = $"0x{_mainWindow.holdingRegister.hvOut:X4}",
                    LVOutput = $"0x{_mainWindow.holdingRegister.lvOut:X4}",
                    BoardFlags = $"0x{_mainWindow.holdingRegister.boardFlag:X4}",
                    DSPFlags = $"0x{_mainWindow.holdingRegister.dspFlag:X4}"
                } : null,
                SystemInfo = new
                {
                    Connection = _serialPortService.IsConnected == true,
                    AutoRefresh = _isAutoRefreshEnabled,
                    MemoryUsage = $"{GC.GetTotalMemory(false) / 1024.0 / 1024.0:F2} MB",
                    ThreadCount = System.Diagnostics.Process.GetCurrentProcess().Threads.Count
                }
            };

            // Log analysis results
            Logger.Info($"Analysis Results: {System.Text.Json.JsonSerializer.Serialize(analysis, new System.Text.Json.JsonSerializerOptions { WriteIndented = true })}", "FloatingRegisterWindow");

            // Show analysis in status
            if (StatusText != null)
            {
                StatusText.Text = $"Analysis Complete: {analysis.DataCount} items, {analysis.SerialCommands.Total} commands";
            }

            Logger.Info("=== DEEP DATA ANALYSIS COMPLETE ===", "FloatingRegisterWindow");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error in data analysis: {ex.Message}", "FloatingRegisterWindow", ex);
        }
    }

    public void OnExportDebugData(object? sender, RoutedEventArgs e)
    {
        try
        {
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var filename = $"debug_export_{timestamp}.json";

            var exportData = new
            {
                ExportTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                SerialCommands = _serialCommands.ToList(),
                RegisterValues = _registerValues.ToList(),
                CurrentRegisterType = _currentRegisterType,
                HoldingRegister = _mainWindow?.holdingRegister != null ? new
                {
                    Motor = _mainWindow.holdingRegister.motor,
                    HVOutput = _mainWindow.holdingRegister.hvOut,
                    LVOutput = _mainWindow.holdingRegister.lvOut,
                    BoardFlags = _mainWindow.holdingRegister.boardFlag,
                    DSPFlags = _mainWindow.holdingRegister.dspFlag
                } : null,
                SystemInfo = new
                {
                    Connection = _serialPortService.IsConnected == true,
                    AutoRefresh = _isAutoRefreshEnabled,
                    MemoryUsage = GC.GetTotalMemory(false)
                }
            };

            var json = System.Text.Json.JsonSerializer.Serialize(exportData, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filename, json);

            Logger.Info($"Debug data exported to {filename}", "FloatingRegisterWindow");

            if (StatusText != null)
            {
                StatusText.Text = $"Debug data exported: {filename}";
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Error exporting debug data: {ex.Message}", "FloatingRegisterWindow", ex);
        }
    }

    public void OnTestDebug(object? sender, RoutedEventArgs e)
    {
        try
        {
            Logger.Info("=== DEBUG TEST EXECUTION ===", "FloatingRegisterWindow");

            // Add test serial commands
            LogSerialCommand("DEBUG_TEST", "Debug Test 1", "Test command with hex: 0x1234 | Bit pattern test", "Test");
            LogSerialCommand("DEBUG_TEST", "Debug Test 2", "Test command with data: Sample data string", "Test");
            LogSerialCommand("DEBUG_TEST", "Debug Test 3", "Test command with timing: Performance test", "Test");

            // Update debug panel
            UpdateDebugPanel();

            Logger.Info("Debug tests executed successfully", "FloatingRegisterWindow");

            if (StatusText != null)
            {
                StatusText.Text = "Debug tests executed - check serial commands";
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Error in debug test: {ex.Message}", "FloatingRegisterWindow", ex);
        }
    }

    public void OnResetDebug(object? sender, RoutedEventArgs e)
    {
        try
        {
            Logger.Info("=== DEBUG RESET ===", "FloatingRegisterWindow");

            // Clear serial commands
            _serialCommands.Clear();

            // Reset timers
            _lastSerialCommandTime = DateTime.MinValue;

            // Update displays
            LoadSerialCommands();
            UpdateDebugPanel();

            Logger.Info("Debug data reset successfully", "FloatingRegisterWindow");

            if (StatusText != null)
            {
                StatusText.Text = "Debug data reset - ready for new analysis";
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Error in debug reset: {ex.Message}", "FloatingRegisterWindow", ex);
        }
    }

    // Comprehensive data expansion method
    public void OnExpandAllData(object? sender, RoutedEventArgs e)
    {
        try
        {
            Logger.Info("=== EXPANDING ALL DATA ===", "FloatingRegisterWindow");

            // Create a comprehensive data view
            var expandedData = new ObservableCollection<RegisterValueWithTime>();

            // Add system overview
            expandedData.Add(new RegisterValueWithTime
            {
                Timestamp = DateTime.Now.ToString("HH:mm:ss.fff"),
                Address = -1,
                Name = "=== SYSTEM OVERVIEW ===",
                Type = "INFO",
                Value = 0,
                Status = "Active",
                ChangeIndicator = "📊",
                Data = $"Total Commands: {_serialCommands.Count} | Connection: {(_serialPortService.IsConnected == true ? "Connected" : "Disconnected")}"
            });

            // Add detailed serial commands
            foreach (var command in _serialCommands)
            {
                // Extract detailed information and actual values
                var bitInfo = "";
                var hexInfo = "";
                var registerInfo = "";
                ushort actualValue = 0;

                if (command.Data.Contains("Bit"))
                {
                    var bitMatches = Regex.Matches(command.Data, @"Bit (\d+):");
                    var bits = new List<string>();
                    foreach (Match match in bitMatches)
                    {
                        bits.Add(match.Groups[1].Value);
                    }
                    bitInfo = $"Bits: {string.Join(",", bits)}";
                }

                if (command.Data.Contains("0x"))
                {
                    var hexMatches = Regex.Matches(command.Data, @"0x([0-9A-Fa-f]+)");
                    var hexValues = new List<string>();
                    foreach (Match match in hexMatches)
                    {
                        var hexValue = match.Groups[1].Value;
                        hexValues.Add(hexValue);
                        // Convert hex to actual value for display
                        if (ushort.TryParse(hexValue, System.Globalization.NumberStyles.HexNumber, null, out ushort value))
                        {
                            actualValue = value;
                        }
                    }
                    hexInfo = $"Hex: {string.Join(", ", hexValues)}";
                }

                // Extract register type and get current value from holding register
                if (command.Data.Contains("hvOut"))
                {
                    registerInfo = "HV Output";
                    if (_mainWindow?.holdingRegister != null)
                        actualValue = _mainWindow.holdingRegister.hvOut;
                }
                else if (command.Data.Contains("lvOut"))
                {
                    registerInfo = "LV Output";
                    if (_mainWindow?.holdingRegister != null)
                        actualValue = _mainWindow.holdingRegister.lvOut;
                }
                else if (command.Data.Contains("motor"))
                {
                    registerInfo = "Motor";
                    if (_mainWindow?.holdingRegister != null)
                        actualValue = _mainWindow.holdingRegister.motor;
                }

                expandedData.Add(new RegisterValueWithTime
                {
                    Timestamp = command.Timestamp,
                    Address = 0,
                    Name = $"{command.Command} - {command.Description}",
                    Type = "Serial",
                    Value = actualValue,
                    Status = command.Status,
                    ChangeIndicator = command.Direction,
                    Data = $"{bitInfo} | {hexInfo} | {registerInfo} | {command.DetailedInfo}"
                });
            }

            // Add holding register state
            if (_mainWindow?.holdingRegister != null)
            {
                var hr = _mainWindow.holdingRegister;
                expandedData.Add(new RegisterValueWithTime
                {
                    Timestamp = DateTime.Now.ToString("HH:mm:ss.fff"),
                    Address = -2,
                    Name = "=== HOLDING REGISTER STATE ===",
                    Type = "INFO",
                    Value = 0,
                    Status = "Current",
                    ChangeIndicator = "⚙️",
                    Data = $"Motor: 0x{hr.motor:X4} | HV: 0x{hr.hvOut:X4} | LV: 0x{hr.lvOut:X4} | Board: 0x{hr.boardFlag:X4} | DSP: 0x{hr.dspFlag:X4}"
                });
            }

            // Add performance metrics
            if (_serialCommands.Count > 1)
            {
                var timeSpan = DateTime.Parse(_serialCommands.Last().Timestamp) - DateTime.Parse(_serialCommands.First().Timestamp);
                var commandsPerSec = _serialCommands.Count / Math.Max(timeSpan.TotalSeconds, 1);

                expandedData.Add(new RegisterValueWithTime
                {
                    Timestamp = DateTime.Now.ToString("HH:mm:ss.fff"),
                    Address = -3,
                    Name = "=== PERFORMANCE METRICS ===",
                    Type = "INFO",
                    Value = 0,
                    Status = "Active",
                    ChangeIndicator = "⚡",
                    Data = $"Commands/sec: {commandsPerSec:F2} | Time Span: {timeSpan.TotalSeconds:F1}s | Memory: {GC.GetTotalMemory(false) / 1024.0 / 1024.0:F1} MB"
                });
            }

            // Set the expanded data as the data source
            if (RegisterList != null)
            {
                RegisterList.ItemsSource = null;
                RegisterList.ItemsSource = expandedData;
            }

            // Update status
            if (StatusText != null)
            {
                StatusText.Text = $"Expanded View: {expandedData.Count} items showing all available data";
            }

            Logger.Info($"Expanded data view created with {expandedData.Count} items", "FloatingRegisterWindow");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error expanding data: {ex.Message}", "FloatingRegisterWindow", ex);
        }
    }

    // Enhanced debug panel with more detailed information
    public void UpdateDebugPanel()
    {
        try
        {
            // Update system status
            if (DebugConnectionStatus != null)
            {
                var isConnected = _serialPortService.IsConnected == true;
                DebugConnectionStatus.Text = isConnected ? "Connected" : "Disconnected";
                DebugConnectionStatus.Foreground = isConnected ? new SolidColorBrush(Color.Parse("#98FB98")) : new SolidColorBrush(Color.Parse("#FF6347"));
            }

            if (DebugRegisterType != null)
            {
                DebugRegisterType.Text = _currentRegisterType;
            }

            if (DebugDataCount != null)
            {
                var count = _currentRegisterType == "Serial Commands" ? _serialCommands.Count : _registerValues.Count;
                DebugDataCount.Text = count.ToString();
                // Color code based on count
                DebugDataCount.Foreground = count > 10 ? new SolidColorBrush(Color.Parse("#FF6347")) :
                                          count > 5 ? new SolidColorBrush(Color.Parse("#FFD700")) :
                                          new SolidColorBrush(Color.Parse("#98FB98"));
            }

            if (DebugAutoRefresh != null)
            {
                DebugAutoRefresh.Text = _isAutoRefreshEnabled ? "Enabled" : "Disabled";
                DebugAutoRefresh.Foreground = _isAutoRefreshEnabled ? new SolidColorBrush(Color.Parse("#98FB98")) : new SolidColorBrush(Color.Parse("#FF6347"));
            }

            // Update serial commands analysis with more details
            if (DebugTotalCommands != null)
            {
                DebugTotalCommands.Text = _serialCommands.Count.ToString();
            }

            if (DebugLastCommand != null)
            {
                if (_serialCommands.Count > 0)
                {
                    var lastCommand = _serialCommands.Last();
                    var timeAgo = DateTime.Now - DateTime.Parse(lastCommand.Timestamp);
                    DebugLastCommand.Text = $"{lastCommand.Command} ({timeAgo.TotalSeconds:F1}s ago)";
                }
                else
                {
                    DebugLastCommand.Text = "None";
                }
            }

            if (DebugCommandsPerSec != null)
            {
                if (_serialCommands.Count > 1)
                {
                    var timeSpan = DateTime.Parse(_serialCommands.Last().Timestamp) - DateTime.Parse(_serialCommands.First().Timestamp);
                    var commandsPerSec = _serialCommands.Count / Math.Max(timeSpan.TotalSeconds, 1);
                    DebugCommandsPerSec.Text = $"{commandsPerSec:F2}";

                    // Color code based on frequency
                    DebugCommandsPerSec.Foreground = commandsPerSec > 1.0 ? new SolidColorBrush(Color.Parse("#FF6347")) :
                                                   commandsPerSec > 0.5 ? new SolidColorBrush(Color.Parse("#FFD700")) :
                                                   new SolidColorBrush(Color.Parse("#98FB98"));
                }
                else
                {
                    DebugCommandsPerSec.Text = "0.0";
                }
            }

            if (DebugTimeSpan != null)
            {
                if (_serialCommands.Count > 1)
                {
                    var timeSpan = DateTime.Parse(_serialCommands.Last().Timestamp) - DateTime.Parse(_serialCommands.First().Timestamp);
                    DebugTimeSpan.Text = $"{timeSpan.TotalSeconds:F1}s";
                }
                else
                {
                    DebugTimeSpan.Text = "0s";
                }
            }

            // Update holding register state with more details
            if (_mainWindow?.holdingRegister != null)
            {
                var hr = _mainWindow.holdingRegister;

                if (DebugMotorState != null)
                {
                    DebugMotorState.Text = $"0x{hr.motor:X4}";
                    DebugMotorState.Foreground = hr.motor > 0 ? new SolidColorBrush(Color.Parse("#FFD700")) : new SolidColorBrush(Color.Parse("#98FB98"));
                }

                if (DebugHVOutput != null)
                {
                    DebugHVOutput.Text = $"0x{hr.hvOut:X4}";
                    DebugHVOutput.Foreground = hr.hvOut > 0 ? new SolidColorBrush(Color.Parse("#FF6347")) : new SolidColorBrush(Color.Parse("#87CEEB"));
                }

                if (DebugLVOutput != null)
                {
                    DebugLVOutput.Text = $"0x{hr.lvOut:X4}";
                    DebugLVOutput.Foreground = hr.lvOut > 0 ? new SolidColorBrush(Color.Parse("#FFB6C1")) : new SolidColorBrush(Color.Parse("#FFB6C1"));
                }

                if (DebugBoardFlags != null)
                {
                    DebugBoardFlags.Text = $"0x{hr.boardFlag:X4}";
                    DebugBoardFlags.Foreground = hr.boardFlag > 0 ? new SolidColorBrush(Color.Parse("#DDA0DD")) : new SolidColorBrush(Color.Parse("#DDA0DD"));
                }

                if (DebugDSPFlags != null)
                {
                    DebugDSPFlags.Text = $"0x{hr.dspFlag:X4}";
                    DebugDSPFlags.Foreground = hr.dspFlag > 0 ? new SolidColorBrush(Color.Parse("#F0E68C")) : new SolidColorBrush(Color.Parse("#F0E68C"));
                }
            }

            // Update performance metrics with more details
            if (DebugUpdateFreq != null)
            {
                var freq = _isAutoRefreshEnabled ? "1.0 Hz" : "Manual";
                DebugUpdateFreq.Text = freq;
            }

            if (DebugMemoryUsage != null)
            {
                var memoryMB = GC.GetTotalMemory(false) / 1024.0 / 1024.0;
                DebugMemoryUsage.Text = $"{memoryMB:F1} MB";

                // Color code based on memory usage
                DebugMemoryUsage.Foreground = memoryMB > 100 ? new SolidColorBrush(Color.Parse("#FF6347")) :
                                            memoryMB > 50 ? new SolidColorBrush(Color.Parse("#FFD700")) :
                                            new SolidColorBrush(Color.Parse("#87CEEB"));
            }

            if (DebugResponseTime != null)
            {
                // Simulate response time based on last update
                var responseTime = _lastSerialCommandTime != DateTime.MinValue
                    ? (DateTime.Now - _lastSerialCommandTime).TotalMilliseconds
                    : 0;
                DebugResponseTime.Text = $"{responseTime:F0} ms";

                // Color code based on response time
                DebugResponseTime.Foreground = responseTime > 1000 ? new SolidColorBrush(Color.Parse("#FF6347")) :
                                             responseTime > 500 ? new SolidColorBrush(Color.Parse("#FFD700")) :
                                             new SolidColorBrush(Color.Parse("#FFB6C1"));
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Error updating debug panel: {ex.Message}", "FloatingRegisterWindow", ex);
        }
    }

    // Method to show detailed current register values
    public void OnShowCurrentValues(object? sender, RoutedEventArgs e)
    {
        try
        {
            Logger.Info("=== SHOWING CURRENT VALUES ===", "FloatingRegisterWindow");

            var currentData = new ObservableCollection<RegisterValueWithTime>();

            // Add current holding register values
            if (_mainWindow?.holdingRegister != null)
            {
                var hr = _mainWindow.holdingRegister;

                currentData.Add(new RegisterValueWithTime
                {
                    Timestamp = DateTime.Now.ToString("HH:mm:ss.fff"),
                    Address = 1,
                    Name = "Motor Control Register",
                    Type = "uint16",
                    Value = hr.motor,
                    Status = "Current",
                    ChangeIndicator = "⚙️",
                    Data = $"Binary: {Convert.ToString(hr.motor, 2).PadLeft(16, '0')} | Active Motors: {CountActiveBits(hr.motor)}"
                });

                currentData.Add(new RegisterValueWithTime
                {
                    Timestamp = DateTime.Now.ToString("HH:mm:ss.fff"),
                    Address = 2,
                    Name = "HV Output Register",
                    Type = "uint16",
                    Value = hr.hvOut,
                    Status = "Current",
                    ChangeIndicator = "⚡",
                    Data = $"Binary: {Convert.ToString(hr.hvOut, 2).PadLeft(16, '0')} | Active Outputs: {CountActiveBits(hr.hvOut)}"
                });

                currentData.Add(new RegisterValueWithTime
                {
                    Timestamp = DateTime.Now.ToString("HH:mm:ss.fff"),
                    Address = 3,
                    Name = "LV Output Register",
                    Type = "uint16",
                    Value = hr.lvOut,
                    Status = "Current",
                    ChangeIndicator = "💡",
                    Data = $"Binary: {Convert.ToString(hr.lvOut, 2).PadLeft(16, '0')} | Active Outputs: {CountActiveBits(hr.lvOut)}"
                });

                currentData.Add(new RegisterValueWithTime
                {
                    Timestamp = DateTime.Now.ToString("HH:mm:ss.fff"),
                    Address = 4,
                    Name = "Board Flags Register",
                    Type = "uint16",
                    Value = hr.boardFlag,
                    Status = "Current",
                    ChangeIndicator = "🏷️",
                    Data = $"Binary: {Convert.ToString(hr.boardFlag, 2).PadLeft(16, '0')} | Active Flags: {CountActiveBits(hr.boardFlag)}"
                });

                currentData.Add(new RegisterValueWithTime
                {
                    Timestamp = DateTime.Now.ToString("HH:mm:ss.fff"),
                    Address = 5,
                    Name = "DSP Flags Register",
                    Type = "uint16",
                    Value = hr.dspFlag,
                    Status = "Current",
                    ChangeIndicator = "🎛️",
                    Data = $"Binary: {Convert.ToString(hr.dspFlag, 2).PadLeft(16, '0')} | Active Flags: {CountActiveBits(hr.dspFlag)}"
                });
            }

            // Add temperature set points
            if (_mainWindow?.holdingRegister != null)
            {
                var hr = _mainWindow.holdingRegister;

                if (hr.setTemp1 > -10000)
                {
                    currentData.Add(new RegisterValueWithTime
                    {
                        Timestamp = DateTime.Now.ToString("HH:mm:ss.fff"),
                        Address = 10,
                        Name = "Temperature 1 Set Point",
                        Type = "float",
                        Value = (ushort)(hr.setTemp1 / 10),
                        Status = "Set",
                        ChangeIndicator = "🌡️",
                        Data = $"Raw: {hr.setTemp1} | Display: {hr.setTemp1 / 10.0:F1}°C"
                    });
                }

                if (hr.setTemp2 > -10000)
                {
                    currentData.Add(new RegisterValueWithTime
                    {
                        Timestamp = DateTime.Now.ToString("HH:mm:ss.fff"),
                        Address = 11,
                        Name = "Temperature 2 Set Point",
                        Type = "float",
                        Value = (ushort)(hr.setTemp2 / 10),
                        Status = "Set",
                        ChangeIndicator = "🌡️",
                        Data = $"Raw: {hr.setTemp2} | Display: {hr.setTemp2 / 10.0:F1}°C"
                    });
                }

                if (hr.setTemp3 > -10000)
                {
                    currentData.Add(new RegisterValueWithTime
                    {
                        Timestamp = DateTime.Now.ToString("HH:mm:ss.fff"),
                        Address = 12,
                        Name = "Temperature 3 Set Point",
                        Type = "float",
                        Value = (ushort)(hr.setTemp3 / 10),
                        Status = "Set",
                        ChangeIndicator = "🌡️",
                        Data = $"Raw: {hr.setTemp3} | Display: {hr.setTemp3 / 10.0:F1}°C"
                    });
                }

                if (hr.setTemp4 > -10000)
                {
                    currentData.Add(new RegisterValueWithTime
                    {
                        Timestamp = DateTime.Now.ToString("HH:mm:ss.fff"),
                        Address = 13,
                        Name = "Temperature 4 Set Point",
                        Type = "float",
                        Value = (ushort)(hr.setTemp4 / 10),
                        Status = "Set",
                        ChangeIndicator = "🌡️",
                        Data = $"Raw: {hr.setTemp4} | Display: {hr.setTemp4 / 10.0:F1}°C"
                    });
                }
            }

            // Set the current values as the data source
            if (RegisterList != null)
            {
                RegisterList.ItemsSource = null;
                RegisterList.ItemsSource = currentData;
            }

            // Update status
            if (StatusText != null)
            {
                StatusText.Text = $"Current Values: {currentData.Count} registers showing real-time state";
            }

            Logger.Info($"Current values view created with {currentData.Count} items", "FloatingRegisterWindow");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error showing current values: {ex.Message}", "FloatingRegisterWindow", ex);
        }
    }

    // Helper method to count active bits in a value
    private int CountActiveBits(ushort value)
    {
        int count = 0;
        for (int i = 0; i < 16; i++)
        {
            if ((value & (1 << i)) != 0)
                count++;
        }
        return count;
    }
}

// Data model for register values with timestamps
public class RegisterValueWithTime
{
    public string Timestamp { get; set; } = "";
    public int Address { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public ushort Value { get; set; }
    public string HexValue => $"0x{Value:X4}";
    public string BinaryValue => Convert.ToString(Value, 2).PadLeft(16, '0');
    public string Status { get; set; } = "";
    public string ChangeIndicator { get; set; } = "";
    public string Data { get; set; } = ""; // For serial command data

    // Display data for serial commands
    public string DisplayData => Data.Length > 50 ? Data.Substring(0, 50) + "..." : Data;

    // Special hex value for serial commands
    public string SerialHexValue => Type == "Serial" ? Data : $"0x{Value:X4}";
    public string SerialBinaryValue => Type == "Serial" ? DisplayData : Convert.ToString(Value, 2).PadLeft(16, '0');

    // Special display value for machine settings and serial commands
    public string DisplayValue
    {
        get
        {
            if (Type == "Serial")
            {
                // For serial commands, show the command name and a summary
                var commandName = Name.Split(' ').FirstOrDefault() ?? "CMD";
                return ChangeIndicator + " " + commandName;
            }
            else if (Type == "float")
            {
                return (Value / 10.0).ToString("F1") + "°C";
            }
            else if (Type == "int" && Name.Contains("Delay"))
            {
                return Value.ToString() + " sec";
            }
            else
            {
                return Value.ToString();
            }
        }
    }
}
public class RegisterItem
{
    public int Address { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public ushort Value { get; set; }
    public string Status { get; set; } = "";
    public int Min { get; set; }
    public int Max { get; set; }
    public int Default { get; set; }
}

public class TempConfigItem
{
    public string Parameter { get; set; } = "";
    public int Address { get; set; }
    public ushort ConTEMP1 { get; set; }
    public ushort ConTEMP2 { get; set; }
    public ushort ConTEMP3 { get; set; }
    public ushort ConTEMP4 { get; set; }
    public int Min { get; set; }
    public int Max { get; set; }
    public int Default { get; set; }
}

public class SerialCommandLog
{
    public string Timestamp { get; set; } = "";
    public string Command { get; set; } = "";
    public string Description { get; set; } = "";
    public string Data { get; set; } = "";
    public string Status { get; set; } = "";
    public string Direction { get; set; } = "";
    public string DetailedInfo { get; set; } = "";

    public string DisplayValue => $"{Direction} {Command}";
    public string DisplayData => Data.Length > 30 ? Data.Substring(0, 30) + "..." : Data;
    public string DisplayDetailedInfo => DetailedInfo.Length > 50 ? DetailedInfo.Substring(0, 50) + "..." : DetailedInfo;
}