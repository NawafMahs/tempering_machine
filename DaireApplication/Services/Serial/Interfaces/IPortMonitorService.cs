using System.Threading.Tasks;

namespace DaireApplication.Services.Serial.Interfaces;

// ============================
// File: IPortMonitorService.cs
// ============================

using System.Threading.Tasks;

public interface IPortMonitorService
{
    /// <summary>
    /// Starts the asynchronous monitoring process of the serial port and updates data.
    /// </summary>
    Task StartMonitoringAsync();

    /// <summary>
    /// Stops the monitoring loop safely using a cancellation token.
    /// </summary>
    void StopMonitoring();
}
