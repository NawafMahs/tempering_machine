using DaireApplication.DataBase;
using System;
using System.IO.Ports;
using System.Threading.Tasks;

namespace DaireApplication.Services.Serial.Interfaces;

public interface ISerialPortService
{
    public SerialPort Port { get; set; }
    int BytesToRead { get; } // 👈 Add this
    Task WriteToSerialAsync(string message);
    event EventHandler<string> StatusChanged;
    bool Connect(ScreenTable screenData);
    void DiscardBuffers();
    void Disconnect();
    Task<byte[]> SendCommandAsync(byte[] command);
    bool IsConnected { get; }
    void Write(byte[] buffer, int offset, int count);
    int Read(byte[] buffer, int offset, int count);
}

