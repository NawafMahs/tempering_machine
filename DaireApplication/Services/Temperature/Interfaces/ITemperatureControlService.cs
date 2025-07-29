using DaireApplication.Services.Temperature.Implementations;
using System;
using System.Threading.Tasks;

namespace DaireApplication.Services.Temperature.Interfaces;

public interface ITemperatureControlService
{
    /// <summary>
    /// Event that is triggered when the temperature check operation is completed
    /// </summary>
    event EventHandler OnTemperatureCheckCompleted;

    /// <summary>
    /// Event that is triggered when a warning occurs during temperature validation
    /// </summary>
    event EventHandler<WarningEventArgs> OnWarningOccurred;

    /// <summary>
    /// Asynchronously checks the temperature from all temperature sensors
    /// </summary>
    /// <returns>A task that represents the asynchronous temperature check operation</returns>
    Task CheckTemperatureAsync();

    /// <summary>
    /// Reads temperature value from a specific Modbus register
    /// </summary>
    /// <param name="registerAddress">The register address to read from</param>
    /// <returns>The temperature value in degrees Celsius</returns>
    Task<double> ReadTemperatureFromRegister(int registerAddress);
}
