using DaireApplication.DataBase;
using DaireApplication.Helpers;
using System.Threading.Tasks;
using System.Linq;
using System;
using DaireApplication.Services.Config.Interfaces;
using DaireApplication.Services.Serial.Interfaces;

namespace DaireApplication.Services.MotorControl;

internal class MotorControlService: IMotorControlService
{
    private readonly ISerialPortService _serialPortService;
    private readonly IMappingReaderService _mappingReaderService;

    public MotorControlService(ISerialPortService serialPortService, IMappingReaderService mappingReaderService)
    {
        _serialPortService = serialPortService ?? throw new ArgumentNullException(nameof(serialPortService));
        _mappingReaderService = mappingReaderService ?? throw new ArgumentNullException(nameof(mappingReaderService));
    }

    public async Task TurnOnMotorAsync(string motorName)
    {
        try
        {
            var motorMapping = FindMotorMappingByName(motorName);
            if (motorMapping != null)
            {
                await SetMotorStateAsync(motorMapping, true);
                await _serialPortService.WriteToSerialAsync($"{motorName} On");
                Logger.Info($"Motor {motorName} turned ON", "MotorControlService");
            }
            else
            {
                Logger.Warning($"Motor mapping not found for: {motorName}", "MotorControlService");
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to turn on motor {motorName}", "MotorControlService", ex);
            throw;
        }
    }

    public async Task TurnOffMotorAsync(string motorName)
    {
        try
        {
            var motorMapping = FindMotorMappingByName(motorName);
            if (motorMapping != null)
            {
                await SetMotorStateAsync(motorMapping, false);
                await _serialPortService.WriteToSerialAsync($"{motorName} Off");
                Logger.Info($"Motor {motorName} turned OFF", "MotorControlService");
            }
            else
            {
                Logger.Warning($"Motor mapping not found for: {motorName}", "MotorControlService");
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to turn off motor {motorName}", "MotorControlService", ex);
            throw;
        }
    }

    /// <summary>
    /// Sets the motor state by updating the appropriate bits in the motor register
    /// </summary>
    /// <param name="motorMapping">The motor mapping configuration</param>
    /// <param name="isOn">True to turn motor on, false to turn off</param>
    private async Task SetMotorStateAsync(Mapping motorMapping, bool isOn)
    {
        try
        {
            if (motorMapping.BitNumbers == null || !motorMapping.BitNumbers.Any())
            {
                Logger.Warning($"Motor mapping '{motorMapping.Name}' has no bit numbers configured", "MotorControlService");
                return;
            }

            // This is a placeholder implementation
            // In a real implementation, you would update the actual motor register
            // through the ModbusService or SerialPortService
            
            foreach (var bitNumber in motorMapping.BitNumbers)
            {
                // Update the motor register bit
                // Example: await _modbusService.SetMotorBit(bitNumber, isOn);
                Logger.Debug($"Setting motor bit {bitNumber} to {(isOn ? "ON" : "OFF")} for {motorMapping.Name}", "MotorControlService");
            }

            await Task.CompletedTask; // Ensure async signature
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to set motor state for {motorMapping.Name}", "MotorControlService", ex);
            throw;
        }
    }

    /// <summary>
    /// Finds a motor mapping by name from the configuration
    /// </summary>
    /// <param name="motorName">The name of the motor to find</param>
    /// <returns>The motor mapping if found, null otherwise</returns>
    private Mapping? FindMotorMappingByName(string motorName)
    {
        try
        {
            var mappings = _mappingReaderService.ReadMappings();
            if (mappings == null || !mappings.Any())
            {
                Logger.Warning("No motor mappings found in configuration", "MotorControlService");
                return null;
            }

            // Look for motor mappings (typically those with address "3" for motor register)
            var motorMapping = mappings.FirstOrDefault(m => 
                m.Name.Equals(motorName, StringComparison.OrdinalIgnoreCase) && 
                m.Address == "3");

            if (motorMapping == null)
            {
                // Try alternative search patterns
                motorMapping = mappings.FirstOrDefault(m => 
                    m.Name.Contains(motorName, StringComparison.OrdinalIgnoreCase) && 
                    m.Address == "3");
            }

            return motorMapping;
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to find motor mapping for {motorName}", "MotorControlService", ex);
            return null;
        }
    }

    /// <summary>
    /// Gets the current state of a motor
    /// </summary>
    /// <param name="motorName">The name of the motor</param>
    /// <returns>True if motor is on, false if off, null if motor not found</returns>
    public async Task<bool?> GetMotorStateAsync(string motorName)
    {
        try
        {
            var motorMapping = FindMotorMappingByName(motorName);
            if (motorMapping == null)
            {
                return null;
            }

            // This is a placeholder implementation
            // In a real implementation, you would read the actual motor register
            // through the ModbusService or SerialPortService
            
            // Example: var motorRegister = await _modbusService.ReadMotorRegister();
            // return (motorRegister & (1 << bitNumber)) != 0;
            
            Logger.Debug($"Getting motor state for {motorName}", "MotorControlService");
            return false; // Placeholder return
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to get motor state for {motorName}", "MotorControlService", ex);
            return null;
        }
    }
}
