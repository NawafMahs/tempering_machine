using DaireApplication.DataBase;
using DaireApplication.Services.Serial.Interfaces;
using System;
using System.IO.Ports;
using System.Linq;
using System.Threading.Tasks;

namespace DaireApplication.Services.Serial.Implementations;

// Services/SerialPortService.cs
public class SerialPortService : ISerialPortService
{
    public SerialPort Port { get; set; } = new();
    private readonly object _lock = new();
    public event EventHandler<string> StatusChanged;
    public bool IsConnected
    {
        get
        {
            try
            {
                lock (_lock)
                {
                    var isConnected = Port != null && Port.IsOpen;
                    Console.WriteLine($"[IsConnected] Port: {Port?.PortName}, Open: {isConnected}");
                    return isConnected;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[IsConnected] Error checking connection: {ex.Message}");
                return false;
            }
        }
    }
    public int BytesToRead
    {
        get
        {
            try
            {
                lock (_lock)
                {
                    return Port != null && Port.IsOpen ? Port.BytesToRead : 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[BytesToRead] Error checking bytes to read: {ex.Message}");
                return 0;
            }
        }
    }



    public bool Connect(ScreenTable screenData)
    {
        Disconnect(); // Close any previous port

        if (!SerialPort.GetPortNames().Contains(screenData.port))
        {
            OnStatusChanged("Port not found");
            return false;
        }

        try
        {
            var tempPort = new SerialPort(screenData.port, screenData.boundRate)
            {
                Parity = (Parity)screenData.parity,
                StopBits = screenData.stopBits == 2 ? StopBits.Two : StopBits.One,
                DataBits = 8,
                Handshake = Handshake.None,
                DtrEnable = true
            };

            tempPort.Open(); // Try opening it first

            Port = tempPort; // Only assign if successful
            OnStatusChanged($"Connected to {screenData.port}");
            return true;
        }
        catch (Exception ex)
        {
            OnStatusChanged($"Error: {ex.Message}");
            Port = null;
            return false;
        }
    }


    public void Disconnect()
    {
        if (Port?.IsOpen == true) Port?.Close();
        Port = default!;
        OnStatusChanged("Disconnected");
    }

    protected void OnStatusChanged(string msg)
        => StatusChanged?.Invoke(this, msg);

    public async Task WriteToSerialAsync(string message)
    {
        if (Port != null && Port.IsOpen)
        {
            await Task.Run(() => Port.WriteLine(message));
        }
    }
    public void DiscardBuffers()
    {
        if (Port != null && Port.IsOpen)
        {
            Port.DiscardInBuffer();
            Port.DiscardOutBuffer();
        }
    }
    public async Task<byte[]> SendCommandAsync(byte[] command)
    {
        if (!IsConnected)
            throw new InvalidOperationException("Serial port is not connected.");

        byte[] buffer = new byte[256];

        return await Task.Run(() =>
        {
            try
            {
                lock (_lock)
                {
                    Port.DiscardInBuffer();
                    Port.DiscardOutBuffer();

                    Port.Write(command, 0, command.Length);

                    int bytesRead = Port.Read(buffer, 0, buffer.Length);
                    byte[] response = new byte[bytesRead];
                    Array.Copy(buffer, response, bytesRead);
                    return response;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SerialPortService] Send error: {ex.Message}");
                return Array.Empty<byte>();
            }
        });
    }
    public void Write(byte[] buffer, int offset, int count)
    {
        try
        {
            lock (_lock)
            {
                if (Port != null && Port.IsOpen)
                {
                    Port.Write(buffer, offset, count);
                }
                else
                {
                    throw new InvalidOperationException("Serial port is not open.");
                }
            }
        }
        catch (Exception ex)
        {
            // Log the error and rethrow with more context
            Console.WriteLine($"[SerialPortService] Write error: {ex.Message}");
            throw new InvalidOperationException($"Serial port write failed: {ex.Message}", ex);
        }
    }
    public int Read(byte[] buffer, int offset, int count)
    {
        try
        {
            lock (_lock)
            {
                if (Port != null && Port.IsOpen)
                {
                    return Port.Read(buffer, offset, count);
                }

                throw new InvalidOperationException("Serial port is not open.");
            }
        }
        catch (Exception ex)
        {
            // Log the error and rethrow with more context
            Console.WriteLine($"[SerialPortService] Read error: {ex.Message}");
            throw new InvalidOperationException($"Serial port read failed: {ex.Message}", ex);
        }
    }


}

