using System.Threading.Tasks;

namespace DaireApplication.Services.MotorControl;

public interface IMotorControlService
{
    Task TurnOnMotorAsync(string motorName);
    Task TurnOffMotorAsync(string motorName);
}
