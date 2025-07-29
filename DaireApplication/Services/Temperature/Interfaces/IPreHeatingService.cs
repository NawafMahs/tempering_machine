using DaireApplication.DataBase;
using DaireApplication.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DaireApplication.Services.Temperature.Interfaces;

public interface IPreHeatingService
{
    /// <summary>
    /// Gets or sets the pre-heating start state (0 = stopped, 1 = started)
    /// </summary>
    int StartPreHeating { get; set; }
    
    /// <summary>
    /// Gets or sets the writing max temperature state (0 = stopped, 1 = writing)
    /// </summary>
    int WritingMaxTemp { get; set; }
    
    /// <summary>
    /// Gets whether pre-heating is currently active
    /// </summary>
    bool IsPreHeatingActive { get; }
    
    Task HandlePreHeatingAsync(HoldingRegister holdingRegister, List<Mapping> mapping, MachineTable machine);
    Task ApplyPreHeatingAsync(HoldingRegister holdingRegister, List<Mapping> mapping, MachineTable? machine);
    Task StopPreHeatingAsync(HoldingRegister holdingRegister, List<Mapping> mapping);
    Task EnablePreHeatingAsync(HoldingRegister holdingRegister, List<Mapping> mapping, MachineTable machine);
    Task DisablePreHeatingAsync(HoldingRegister holdingRegister, List<Mapping> mapping);
    
    /// <summary>
    /// Resets the pre-heating state to initial values
    /// </summary>
    void ResetState();
}
