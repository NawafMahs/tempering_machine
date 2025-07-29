using DaireApplication.DataBase;
using DaireApplication.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DaireApplication.Services.Serial.Interfaces;

public interface ISerialTransmissionService
{
    Task SendConfigAsync(HoldingRegister reg, List<ConfigrationTable> config, ScreenTable screen);
}
