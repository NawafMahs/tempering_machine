using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DaireApplication.Helpers;
using DaireApplication.DataBase;
using DaireApplication.Services.Config.Interfaces;
using DaireApplication.Services.Temperature.Interfaces;

namespace DaireApplication.Services.Temperature.Implementations;

internal class TemperatureControlService : ITemperatureControlService
{
    private readonly IMappingReaderService _mappingReaderService;
    private readonly ModbusService _modbusService;

    public event EventHandler OnTemperatureCheckCompleted;
    public event EventHandler<WarningEventArgs> OnWarningOccurred;

    public TemperatureControlService(IMappingReaderService mappingReaderService, ModbusService modbusService)
    {
        _mappingReaderService = mappingReaderService ?? throw new ArgumentNullException(nameof(mappingReaderService));
        _modbusService = modbusService ?? throw new ArgumentNullException(nameof(modbusService));
    }

    public async Task CheckTemperatureAsync()
    {
        try
        {
            Logger.Info("Starting temperature check operation", "TemperatureControlService");

            var mappings = _mappingReaderService.ReadMappings();
            if (mappings == null || !mappings.Any())
            {
                Logger.Warning("No temperature mappings found in configuration", "TemperatureControlService");
                return;
            }

            var temperatureMappings = mappings.Where(m => m.Name.Contains("Temp", StringComparison.OrdinalIgnoreCase)).ToList();
            if (!temperatureMappings.Any())
            {
                Logger.Warning("No temperature sensors configured in mappings", "TemperatureControlService");
                return;
            }

            Logger.Info($"Found {temperatureMappings.Count} temperature sensors to check", "TemperatureControlService");

            var temperatureReadings = new Dictionary<string, double>();

            foreach (var mapping in temperatureMappings)
            {
                try
                {
                    if (mapping.BitNumbers == null || !mapping.BitNumbers.Any())
                    {
                        Logger.Warning($"Temperature mapping '{mapping.Name}' has no bit numbers configured", "TemperatureControlService");
                        continue;
                    }

                    var readings = new List<double>();
                    foreach (var bitNumber in mapping.BitNumbers)
                    {
                        var temperatureValue = await ReadTemperatureFromRegister(bitNumber);
                        readings.Add(temperatureValue);
                    }

                    var averageTemperature = readings.Any() ? readings.Average() : 0.0;
                    temperatureReadings[mapping.Name] = Math.Round(averageTemperature, 1);

                    Logger.Debug($"Temperature reading for {mapping.Name}: {averageTemperature:F1}°C", "TemperatureControlService");
                }
                catch (Exception ex)
                {
                    Logger.Error($"Failed to read temperature for sensor '{mapping.Name}'", "TemperatureControlService", ex);
                    temperatureReadings[mapping.Name] = -999.0; // Error indicator
                }
            }

            await ValidateTemperatureReadings(temperatureReadings);

            Logger.Info("Temperature check operation completed successfully", "TemperatureControlService");

            OnTemperatureCheckCompleted?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            Logger.Error("An error occurred during temperature check operation", "TemperatureControlService", ex);
            throw;
        }
    }

    public async Task<double> ReadTemperatureFromRegister(int registerAddress)
    {
        try
        {
            var registerValue = await _modbusService.ReadHoldingRegisterAsync(registerAddress);
            return ConvertToTemperature(registerValue);
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to read temperature from register {registerAddress}", "TemperatureControlService", ex);
            throw;
        }
    }

    private double ConvertToTemperature(ushort? registerValue)
    {
        // Assuming register value is in a format that needs to be converted to Celsius
        // This conversion will depend on your Modbus register data format.
        return registerValue.Value / 10.0; // Example conversion
    }

    private async Task ValidateTemperatureReadings(Dictionary<string, double> temperatureReadings)
    {
        try
        {
            var machineTable = new MachineTable();
            var machineConfig = machineTable.ReadMachine();

            if (machineConfig == null)
            {
                Logger.Warning("Machine configuration not found, skipping temperature validation", "TemperatureControlService");
                return;
            }

            foreach (var reading in temperatureReadings)
            {
                if (reading.Value == -999.0)
                {
                    Logger.Warning($"Temperature sensor '{reading.Key}' is not responding", "TemperatureControlService");
                    continue;
                }

                if (reading.Key.Contains("Tank", StringComparison.OrdinalIgnoreCase))
                {
                    if (reading.Value > machineConfig.TankMaxHeat)
                    {
                        Logger.Warning($"Tank temperature ({reading.Value:F1}°C) exceeds maximum threshold ({machineConfig.TankMaxHeat}°C)", "TemperatureControlService");
                        OnWarningOccurred?.Invoke(this, new WarningEventArgs($"Tank temperature exceeds maximum threshold"));
                    }
                }
                else if (reading.Key.Contains("Pump", StringComparison.OrdinalIgnoreCase))
                {
                    if (reading.Value > machineConfig.PumbMaxHeat)
                    {
                        Logger.Warning($"Pump temperature ({reading.Value:F1}°C) exceeds maximum threshold ({machineConfig.PumbMaxHeat}°C)", "TemperatureControlService");
                        OnWarningOccurred?.Invoke(this, new WarningEventArgs($"Pump temperature exceeds maximum threshold"));
                    }
                }

                if (reading.Value < -10.0)
                {
                    Logger.Warning($"Temperature sensor '{reading.Key}' reading ({reading.Value:F1}°C) is below minimum threshold", "TemperatureControlService");
                    OnWarningOccurred?.Invoke(this, new WarningEventArgs($"Temperature sensor reading below minimum threshold"));
                }
            }
        }
        catch (Exception ex)
        {
            Logger.Error("An error occurred during temperature validation", "TemperatureControlService", ex);
            throw;
        }
    }
}

public class WarningEventArgs : EventArgs
{
    public string WarningMessage { get; }

    public WarningEventArgs(string warningMessage)
    {
        WarningMessage = warningMessage;
    }
}

