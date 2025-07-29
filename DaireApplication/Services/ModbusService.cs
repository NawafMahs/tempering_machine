using DaireApplication.Helpers;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;

namespace DaireApplication.Services;

/// <summary>
/// Comprehensive Modbus service for chocolate machine communication
/// </summary>
internal class ModbusService : IModbusService, IDisposable
{
    private SerialPort _serialPort;
    private readonly object _lockObject = new object();
    private bool _isConnected = false;
    private readonly Timer _heartbeatTimer;
    private readonly Timer _dataRefreshTimer;

    // Configuration
    public string PortName { get; set; } = "COM1";
    public int BaudRate { get; set; } = 19200;
    public Parity Parity { get; set; } = Parity.None;
    public int DataBits { get; set; } = 8;
    public StopBits StopBits { get; set; } = StopBits.One;
    public int Timeout { get; set; } = 3000;

    // Machine state
    public MachineState CurrentState { get; private set; } = new MachineState();
    public List<RegisterValue> InputRegisters { get; private set; } = new List<RegisterValue>();
    public List<RegisterValue> HoldingRegisters { get; private set; } = new List<RegisterValue>();

    // Events
    public event EventHandler<MachineState> OnStateChanged;
    public event EventHandler<RegisterValue> OnRegisterChanged;
    public event EventHandler<string> OnConnectionStatusChanged;
    public event EventHandler<string> OnError;

    public ModbusService()
    {
        _heartbeatTimer = new Timer(HeartbeatCallback, null, -1, -1);
        _dataRefreshTimer = new Timer(DataRefreshCallback, null, -1, -1);
        InitializeRegisters();
    }

    /// <summary>
    /// Initialize default register structure for chocolate machine
    /// </summary>
    private void InitializeRegisters()
    {
        // Input Registers (Read-only from machine)
        InputRegisters.Clear();
        for (int i = 1; i <= 20; i++)
        {
            InputRegisters.Add(new RegisterValue
            {
                Address = i,
                Name = GetInputRegisterName(i),
                Value = 0,
                LastUpdate = DateTime.Now,
                IsValid = false
            });
        }

        // Holding Registers (Read/Write to machine)
        HoldingRegisters.Clear();
        for (int i = 100; i <= 120; i++)
        {
            HoldingRegisters.Add(new RegisterValue
            {
                Address = i,
                Name = GetHoldingRegisterName(i),
                Value = 0,
                LastUpdate = DateTime.Now,
                IsValid = false
            });
        }
    }

    /// <summary>
    /// Get descriptive name for input register
    /// </summary>
    private string GetInputRegisterName(int address)
    {
        return address switch
        {
            1 => "Tank Bottom Temperature",
            2 => "Tank Wall Temperature",
            3 => "Pump Temperature",
            4 => "Fountain Temperature",
            5 => "System Pressure",
            6 => "Flow Rate",
            7 => "Level Sensor",
            8 => "Ambient Temperature",
            9 => "Humidity Sensor",
            10 => "Power Consumption",
            11 => "Pedal Status",
            12 => "Cover Sensor",
            13 => "E-Stop Status",
            14 => "Mixer Status",
            15 => "Pump Status",
            16 => "Heater Status",
            17 => "Vibration Status",
            18 => "Alarm Status",
            19 => "System Status",
            20 => "Error Code",
            _ => $"Input Register {address}"
        };
    }

    /// <summary>
    /// Get descriptive name for holding register
    /// </summary>
    private string GetHoldingRegisterName(int address)
    {
        return address switch
        {
            100 => "Temperature Set Point",
            101 => "Heater Control Status",
            102 => "Pump Speed Control",
            103 => "Valve Position Control",
            104 => "Alarm Threshold High",
            105 => "Alarm Threshold Low",
            106 => "System Status Code",
            107 => "Auto/Manual Mode",
            108 => "PID Proportional Gain",
            109 => "PID Integral Time",
            110 => "PID Derivative Time",
            111 => "Mixer Speed",
            112 => "Vibration Intensity",
            113 => "Recipe Mode",
            114 => "Emergency Stop",
            115 => "System Reset",
            116 => "Calibration Mode",
            117 => "Maintenance Mode",
            118 => "Test Mode",
            119 => "Backup Mode",
            120 => "Factory Reset",
            _ => $"Holding Register {address}"
        };
    }

    /// <summary>
    /// Connect to the chocolate machine
    /// </summary>
    public async Task<bool> ConnectAsync()
    {
        try
        {
            lock (_lockObject)
            {
                if (_isConnected) return true;

                _serialPort = new SerialPort
                {
                    PortName = PortName,
                    BaudRate = BaudRate,
                    Parity = Parity,
                    DataBits = DataBits,
                    StopBits = StopBits,
                    ReadTimeout = Timeout,
                    WriteTimeout = Timeout
                };

                _serialPort.Open();
                _isConnected = true;
            }

            OnConnectionStatusChanged?.Invoke(this, "Connected");
            Logger.Info($"Connected to chocolate machine on {PortName}", "ModbusService");

            // Start timers
            _heartbeatTimer.Change(0, 5000); // Heartbeat every 5 seconds
            _dataRefreshTimer.Change(0, 1000); // Data refresh every second

            // Initial data read
            await ReadAllRegistersAsync();

            return true;
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to connect to chocolate machine: {ex.Message}", "ModbusService", ex);
            OnError?.Invoke(this, $"Connection failed: {ex.Message}");
            OnConnectionStatusChanged?.Invoke(this, "Disconnected");
            return false;
        }
    }

    /// <summary>
    /// Disconnect from the chocolate machine
    /// </summary>
    public void Disconnect()
    {
        try
        {
            lock (_lockObject)
            {
                if (!_isConnected) return;

                _heartbeatTimer.Change(-1, -1);
                _dataRefreshTimer.Change(-1, -1);

                _serialPort?.Close();
                _serialPort?.Dispose();
                _serialPort = null;
                _isConnected = false;
            }

            OnConnectionStatusChanged?.Invoke(this, "Disconnected");
            Logger.Info("Disconnected from chocolate machine", "ModbusService");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error disconnecting: {ex.Message}", "ModbusService", ex);
        }
    }

    /// <summary>
    /// Read all registers from the machine
    /// </summary>
    public async Task ReadAllRegistersAsync()
    {
        if (!_isConnected) return;

        try
        {
            // Read input registers
            foreach (var register in InputRegisters)
            {
                await ReadInputRegisterAsync(register.Address);
            }

            // Read holding registers
            foreach (var register in HoldingRegisters)
            {
                await ReadHoldingRegisterAsync(register.Address);
            }

            // Update machine state
            UpdateMachineState();
        }
        catch (Exception ex)
        {
            Logger.Error($"Error reading registers: {ex.Message}", "ModbusService", ex);
            OnError?.Invoke(this, $"Read error: {ex.Message}");
        }
    }

    /// <summary>
    /// Read a single input register
    /// </summary>
    public async Task<ushort?> ReadInputRegisterAsync(int address)
    {
        if (!_isConnected) return null;

        try
        {
            var command = BuildReadCommand(address, true);
            var response = await SendCommandAsync(command);

            if (response != null && response.Length >= 3)
            {
                var value = (ushort)((response[1] << 8) | response[2]);

                // Update register value
                var register = InputRegisters.Find(r => r.Address == address);
                if (register != null)
                {
                    if (register.Value != value)
                    {
                        register.Value = value;
                        register.LastUpdate = DateTime.Now;
                        register.IsValid = true;
                        OnRegisterChanged?.Invoke(this, register);
                    }
                }

                return value;
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Error reading input register {address}: {ex.Message}", "ModbusService", ex);
        }

        return null;
    }

    /// <summary>
    /// Read a single holding register
    /// </summary>
    public async Task<ushort?> ReadHoldingRegisterAsync(int address)
    {
        if (!_isConnected) return null;

        try
        {
            var command = BuildReadCommand(address, false);
            var response = await SendCommandAsync(command);

            if (response != null && response.Length >= 3)
            {
                var value = (ushort)((response[1] << 8) | response[2]);

                // Update register value
                var register = HoldingRegisters.Find(r => r.Address == address);
                if (register != null)
                {
                    if (register.Value != value)
                    {
                        register.Value = value;
                        register.LastUpdate = DateTime.Now;
                        register.IsValid = true;
                        OnRegisterChanged?.Invoke(this, register);
                    }
                }

                return value;
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Error reading holding register {address}: {ex.Message}", "ModbusService", ex);
        }

        return null;
    }

    /// <summary>
    /// Write to a holding register
    /// </summary>
    public async Task<bool> WriteHoldingRegisterAsync(int address, ushort value)
    {
        if (!_isConnected) return false;

        try
        {
            var command = BuildWriteCommand(address, value);
            var response = await SendCommandAsync(command);

            if (response != null && response.Length >= 2)
            {
                // Update local register value
                var register = HoldingRegisters.Find(r => r.Address == address);
                if (register != null)
                {
                    register.Value = value;
                    register.LastUpdate = DateTime.Now;
                    register.IsValid = true;
                    OnRegisterChanged?.Invoke(this, register);
                }

                Logger.Info($"Successfully wrote value {value} to holding register {address}", "ModbusService");
                return true;
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Error writing to holding register {address}: {ex.Message}", "ModbusService", ex);
            OnError?.Invoke(this, $"Write error: {ex.Message}");
        }

        return false;
    }

    /// <summary>
    /// Build Modbus read command
    /// </summary>
    private byte[] BuildReadCommand(int address, bool isInputRegister)
    {
        var command = new byte[8];
        command[0] = 0x01; // Device address
        command[1] = isInputRegister ? (byte)0x04 : (byte)0x03; // Function code
        command[2] = (byte)((address - 1) >> 8); // Starting address high
        command[3] = (byte)((address - 1) & 0xFF); // Starting address low
        command[4] = 0x00; // Quantity high
        command[5] = 0x01; // Quantity low (1 register)

        // Calculate CRC
        var crc = CalculateCRC(command, 6);
        command[6] = (byte)(crc & 0xFF); // CRC low
        command[7] = (byte)(crc >> 8); // CRC high

        return command;
    }

    /// <summary>
    /// Build Modbus write command
    /// </summary>
    private byte[] BuildWriteCommand(int address, ushort value)
    {
        var command = new byte[8];
        command[0] = 0x01; // Device address
        command[1] = 0x06; // Function code (write single register)
        command[2] = (byte)((address - 1) >> 8); // Register address high
        command[3] = (byte)((address - 1) & 0xFF); // Register address low
        command[4] = (byte)(value >> 8); // Value high
        command[5] = (byte)(value & 0xFF); // Value low

        // Calculate CRC
        var crc = CalculateCRC(command, 6);
        command[6] = (byte)(crc & 0xFF); // CRC low
        command[7] = (byte)(crc >> 8); // CRC high

        return command;
    }

    /// <summary>
    /// Send command to the machine
    /// </summary>
    private async Task<byte[]> SendCommandAsync(byte[] command)
    {
        if (!_isConnected || _serialPort == null) return null;

        try
        {
            lock (_lockObject)
            {
                _serialPort.DiscardInBuffer();
                _serialPort.DiscardOutBuffer();
                _serialPort.Write(command, 0, command.Length);
            }

            // Wait for response
            await Task.Delay(100);

            var response = new byte[256];
            var bytesRead = 0;

            lock (_lockObject)
            {
                bytesRead = _serialPort.Read(response, 0, response.Length);
            }

            if (bytesRead > 0)
            {
                var actualResponse = new byte[bytesRead];
                Array.Copy(response, actualResponse, bytesRead);
                return actualResponse;
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Error sending command: {ex.Message}", "ModbusService", ex);
        }

        return null;
    }

    /// <summary>
    /// Calculate CRC for Modbus communication
    /// </summary>
    private ushort CalculateCRC(byte[] data, int length)
    {
        ushort crc = 0xFFFF;

        for (int i = 0; i < length; i++)
        {
            crc ^= data[i];
            for (int j = 0; j < 8; j++)
            {
                if ((crc & 0x0001) != 0)
                {
                    crc >>= 1;
                    crc ^= 0xA001;
                }
                else
                {
                    crc >>= 1;
                }
            }
        }

        return crc;
    }

    /// <summary>
    /// Update machine state based on register values
    /// </summary>
    private void UpdateMachineState()
    {
        var newState = new MachineState
        {
            TankTemperature = GetRegisterValue(1, true) ?? 0,
            PumpTemperature = GetRegisterValue(3, true) ?? 0,
            FountainTemperature = GetRegisterValue(4, true) ?? 0,
            SystemPressure = GetRegisterValue(5, true) ?? 0,
            FlowRate = GetRegisterValue(6, true) ?? 0,
            LevelSensor = GetRegisterValue(7, true) ?? 0,
            AmbientTemperature = GetRegisterValue(8, true) ?? 0,
            PowerConsumption = GetRegisterValue(10, true) ?? 0,
            PedalStatus = GetRegisterValue(11, true) ?? 0,
            CoverSensor = GetRegisterValue(12, true) ?? 0,
            EStopStatus = GetRegisterValue(13, true) ?? 0,
            MixerStatus = GetRegisterValue(14, true) ?? 0,
            PumpStatus = GetRegisterValue(15, true) ?? 0,
            HeaterStatus = GetRegisterValue(16, true) ?? 0,
            VibrationStatus = GetRegisterValue(17, true) ?? 0,
            AlarmStatus = GetRegisterValue(18, true) ?? 0,
            SystemStatus = GetRegisterValue(19, true) ?? 0,
            ErrorCode = GetRegisterValue(20, true) ?? 0,
            TemperatureSetPoint = GetRegisterValue(100, false) ?? 0,
            HeaterControl = GetRegisterValue(101, false) ?? 0,
            PumpSpeed = GetRegisterValue(102, false) ?? 0,
            ValvePosition = GetRegisterValue(103, false) ?? 0,
            AlarmThresholdHigh = GetRegisterValue(104, false) ?? 0,
            AlarmThresholdLow = GetRegisterValue(105, false) ?? 0,
            SystemStatusCode = GetRegisterValue(106, false) ?? 0,
            AutoManualMode = GetRegisterValue(107, false) ?? 0,
            MixerSpeed = GetRegisterValue(111, false) ?? 0,
            VibrationIntensity = GetRegisterValue(112, false) ?? 0,
            RecipeMode = GetRegisterValue(113, false) ?? 0,
            LastUpdate = DateTime.Now
        };

        // Check if state has changed
        if (!CurrentState.Equals(newState))
        {
            CurrentState = newState;
            OnStateChanged?.Invoke(this, CurrentState);
        }
    }

    /// <summary>
    /// Get register value by address
    /// </summary>
    private ushort? GetRegisterValue(int address, bool isInput)
    {
        var registers = isInput ? InputRegisters : HoldingRegisters;
        var register = registers.Find(r => r.Address == address);
        return register?.IsValid == true ? register.Value : null;
    }

    /// <summary>
    /// Heartbeat callback to maintain connection
    /// </summary>
    private async void HeartbeatCallback(object state)
    {
        if (!_isConnected) return;

        try
        {
            // Read a simple register to check connection
            await ReadInputRegisterAsync(1);
        }
        catch (Exception ex)
        {
            Logger.Warning($"Heartbeat failed: {ex.Message}", "ModbusService");
            OnError?.Invoke(this, "Connection lost");
        }
    }

    /// <summary>
    /// Data refresh callback
    /// </summary>
    private async void DataRefreshCallback(object state)
    {
        if (!_isConnected) return;

        try
        {
            await ReadAllRegistersAsync();
        }
        catch (Exception ex)
        {
            Logger.Error($"Data refresh failed: {ex.Message}", "ModbusService", ex);
        }
    }

    /// <summary>
    /// Get available serial ports
    /// </summary>
    public static string[] GetAvailablePorts()
    {
        return SerialPort.GetPortNames();
    }

    /// <summary>
    /// Test connection to a specific port
    /// </summary>
    public static async Task<bool> TestConnectionAsync(string portName, int baudRate = 19200)
    {
        try
        {
            using var testPort = new SerialPort(portName, baudRate)
            {
                ReadTimeout = 1000,
                WriteTimeout = 1000
            };

            testPort.Open();
            await Task.Delay(100);
            testPort.Close();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public void Dispose()
    {
        Disconnect();
        _heartbeatTimer?.Dispose();
        _dataRefreshTimer?.Dispose();
    }
}

/// <summary>
/// Represents a register value
/// </summary>
public class RegisterValue
{
    public int Address { get; set; }
    public string Name { get; set; } = "";
    public ushort Value { get; set; }
    public DateTime LastUpdate { get; set; }
    public bool IsValid { get; set; }
}

/// <summary>
/// Represents the current state of the chocolate machine
/// </summary>
public class MachineState
{
    // Input values (read from machine)
    public ushort TankTemperature { get; set; }
    public ushort PumpTemperature { get; set; }
    public ushort FountainTemperature { get; set; }
    public ushort SystemPressure { get; set; }
    public ushort FlowRate { get; set; }
    public ushort LevelSensor { get; set; }
    public ushort AmbientTemperature { get; set; }
    public ushort PowerConsumption { get; set; }
    public ushort PedalStatus { get; set; }
    public ushort CoverSensor { get; set; }
    public ushort EStopStatus { get; set; }
    public ushort MixerStatus { get; set; }
    public ushort PumpStatus { get; set; }
    public ushort HeaterStatus { get; set; }
    public ushort VibrationStatus { get; set; }
    public ushort AlarmStatus { get; set; }
    public ushort SystemStatus { get; set; }
    public ushort ErrorCode { get; set; }

    // Control values (written to machine)
    public ushort TemperatureSetPoint { get; set; }
    public ushort HeaterControl { get; set; }
    public ushort PumpSpeed { get; set; }
    public ushort ValvePosition { get; set; }
    public ushort AlarmThresholdHigh { get; set; }
    public ushort AlarmThresholdLow { get; set; }
    public ushort SystemStatusCode { get; set; }
    public ushort AutoManualMode { get; set; }
    public ushort MixerSpeed { get; set; }
    public ushort VibrationIntensity { get; set; }
    public ushort RecipeMode { get; set; }

    public DateTime LastUpdate { get; set; }

    public override bool Equals(object obj)
    {
        if (obj is MachineState other)
        {
            return TankTemperature == other.TankTemperature &&
                   PumpTemperature == other.PumpTemperature &&
                   FountainTemperature == other.FountainTemperature &&
                   SystemPressure == other.SystemPressure &&
                   FlowRate == other.FlowRate &&
                   LevelSensor == other.LevelSensor &&
                   AmbientTemperature == other.AmbientTemperature &&
                   PowerConsumption == other.PowerConsumption &&
                   PedalStatus == other.PedalStatus &&
                   CoverSensor == other.CoverSensor &&
                   EStopStatus == other.EStopStatus &&
                   MixerStatus == other.MixerStatus &&
                   PumpStatus == other.PumpStatus &&
                   HeaterStatus == other.HeaterStatus &&
                   VibrationStatus == other.VibrationStatus &&
                   AlarmStatus == other.AlarmStatus &&
                   SystemStatus == other.SystemStatus &&
                   ErrorCode == other.ErrorCode &&
                   TemperatureSetPoint == other.TemperatureSetPoint &&
                   HeaterControl == other.HeaterControl &&
                   PumpSpeed == other.PumpSpeed &&
                   ValvePosition == other.ValvePosition &&
                   AlarmThresholdHigh == other.AlarmThresholdHigh &&
                   AlarmThresholdLow == other.AlarmThresholdLow &&
                   SystemStatusCode == other.SystemStatusCode &&
                   AutoManualMode == other.AutoManualMode &&
                   MixerSpeed == other.MixerSpeed &&
                   VibrationIntensity == other.VibrationIntensity &&
                   RecipeMode == other.RecipeMode;
        }
        return false;
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int hash = 17;
            hash = hash * 23 + TankTemperature.GetHashCode();
            hash = hash * 23 + PumpTemperature.GetHashCode();
            hash = hash * 23 + FountainTemperature.GetHashCode();
            hash = hash * 23 + SystemPressure.GetHashCode();
            hash = hash * 23 + FlowRate.GetHashCode();
            hash = hash * 23 + LevelSensor.GetHashCode();
            hash = hash * 23 + AmbientTemperature.GetHashCode();
            hash = hash * 23 + PowerConsumption.GetHashCode();
            hash = hash * 23 + PedalStatus.GetHashCode();
            hash = hash * 23 + CoverSensor.GetHashCode();
            hash = hash * 23 + EStopStatus.GetHashCode();
            hash = hash * 23 + MixerStatus.GetHashCode();
            hash = hash * 23 + PumpStatus.GetHashCode();
            hash = hash * 23 + HeaterStatus.GetHashCode();
            hash = hash * 23 + VibrationStatus.GetHashCode();
            hash = hash * 23 + AlarmStatus.GetHashCode();
            hash = hash * 23 + SystemStatus.GetHashCode();
            hash = hash * 23 + ErrorCode.GetHashCode();
            hash = hash * 23 + TemperatureSetPoint.GetHashCode();
            hash = hash * 23 + HeaterControl.GetHashCode();
            hash = hash * 23 + PumpSpeed.GetHashCode();
            hash = hash * 23 + ValvePosition.GetHashCode();
            hash = hash * 23 + AlarmThresholdHigh.GetHashCode();
            hash = hash * 23 + AlarmThresholdLow.GetHashCode();
            hash = hash * 23 + SystemStatusCode.GetHashCode();
            hash = hash * 23 + AutoManualMode.GetHashCode();
            hash = hash * 23 + MixerSpeed.GetHashCode();
            hash = hash * 23 + VibrationIntensity.GetHashCode();
            hash = hash * 23 + RecipeMode.GetHashCode();
            return hash;
        }
    }
}
