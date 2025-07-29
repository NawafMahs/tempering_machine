using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Threading.Tasks;

namespace DaireApplication.Services;

public interface IModbusService : IDisposable
{
    // Configuration
    string PortName { get; set; }
    int BaudRate { get; set; }
    Parity Parity { get; set; }
    int DataBits { get; set; }
    StopBits StopBits { get; set; }
    int Timeout { get; set; }

    // Machine state
    MachineState CurrentState { get; }
    List<RegisterValue> InputRegisters { get; }
    List<RegisterValue> HoldingRegisters { get; }

    // Events
    event EventHandler<MachineState> OnStateChanged;
    event EventHandler<RegisterValue> OnRegisterChanged;
    event EventHandler<string> OnConnectionStatusChanged;
    event EventHandler<string> OnError;

    // Core methods
    Task<bool> ConnectAsync();
    void Disconnect();
    Task ReadAllRegistersAsync();
    Task<ushort?> ReadInputRegisterAsync(int address);
    Task<ushort?> ReadHoldingRegisterAsync(int address);
    Task<bool> WriteHoldingRegisterAsync(int address, ushort value);

    // Utility methods
    static string[] GetAvailablePorts() => SerialPort.GetPortNames();
    static Task<bool> TestConnectionAsync(string portName, int baudRate = 19200)
        => ModbusService.TestConnectionAsync(portName, baudRate);
}