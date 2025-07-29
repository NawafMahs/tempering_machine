using System.Threading.Tasks;

namespace DaireApplication.Services.Serial.Interfaces;

public interface ISerialWriter
{
    Task WriteAsync(string command);
}
