using DaireApplication.Services.Serial.Interfaces;
using System.Threading.Tasks;

namespace DaireApplication.Services.Serial.Implementations;

public class SerialWriter : ISerialWriter
{
    private readonly SerialPortService _serialPortService;

    public SerialWriter(SerialPortService serialPortService)
    {
        _serialPortService = serialPortService;
    }
    public SerialWriter()
    {
        
    }

    public async Task WriteAsync(string command)
    {
        if(_serialPortService is null) return;
        // Implement how to write the command to serial port
        await _serialPortService.WriteToSerialAsync(command);
    }
}

