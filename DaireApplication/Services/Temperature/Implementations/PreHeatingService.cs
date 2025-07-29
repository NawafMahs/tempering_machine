using DaireApplication.Constants;
using DaireApplication.DataBase;
using DaireApplication.Helpers;
using DaireApplication.Services.Serial.Interfaces;
using DaireApplication.Services.Temperature.Interfaces;
using DaireApplication.ViewModels;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DaireApplication.Services.Temperature.Implementations;

internal class PreHeatingService : IPreHeatingService
{
    private int _startPreHeating = 0;
    private int _writingMaxTemp = 0;
    private readonly ISerialWriter _serialWriter;

    /// <summary>
    /// Gets or sets the pre-heating start state (0 = stopped, 1 = started)
    /// </summary>
    public int StartPreHeating 
    { 
        get => _startPreHeating; 
        set => _startPreHeating = value; 
    }
    
    /// <summary>
    /// Gets or sets the writing max temperature state (0 = stopped, 1 = writing)
    /// </summary>
    public int WritingMaxTemp 
    { 
        get => _writingMaxTemp; 
        set => _writingMaxTemp = value; 
    }
    
    /// <summary>
    /// Gets whether pre-heating is currently active
    /// </summary>
    public bool IsPreHeatingActive => StartPreHeating == 1;

    public PreHeatingService(ISerialWriter serialWrite)
    {
        _serialWriter = serialWrite;
    }
    public PreHeatingService()
    {
        
    }
    public async Task EnablePreHeatingAsync(HoldingRegister holdingRegister, List<Mapping> mapping, MachineTable machine)
    {
        StartPreHeating = 1;
        WritingMaxTemp = 1;

        await ApplyPreHeatingAsync(holdingRegister, mapping, machine);
    }

    public async Task DisablePreHeatingAsync(HoldingRegister holdingRegister, List<Mapping> mapping)
    {
        StartPreHeating = 0;
        WritingMaxTemp = 0;

        await ApplyPreHeatingAsync(holdingRegister, mapping, null);
    }
    public async Task HandlePreHeatingAsync(
    HoldingRegister holdingRegister,
    List<Mapping> mapping,
    MachineTable machine
    )
    {
       
        if (StartPreHeating != 1 && WritingMaxTemp != 0)
            return;

        var setTempValues = new List<int>
    {
        holdingRegister.setTemp1,
        holdingRegister.setTemp2,
        holdingRegister.setTemp3,
        holdingRegister.setTemp4
    };

        var mappingDict = mapping.ToDictionary(m => m.Name, m => m);

        var sensors = new Dictionary<string, Mapping?>
    {
        { TemperatureSensorNames.TankBottom, GetSensorOrLog(mappingDict, TemperatureSensorNames.TankBottom) },
        { TemperatureSensorNames.TankWall, GetSensorOrLog(mappingDict, TemperatureSensorNames.TankWall) },
        { TemperatureSensorNames.Pump, GetSensorOrLog(mappingDict, TemperatureSensorNames.Pump) },
        { TemperatureSensorNames.Fountain, GetSensorOrLog(mappingDict, TemperatureSensorNames.Fountain) }
    };

        var tempMap = new Dictionary<string, int>();

        if (StartPreHeating == 1)
        {
            tempMap = new Dictionary<string, int>
        {
            { TemperatureSensorNames.TankBottom, (int)machine.TankMaxHeat * 10 },
            { TemperatureSensorNames.TankWall, (int)machine.TankMaxHeat * 10 },
            { TemperatureSensorNames.Pump, (int)machine.PumbMaxHeat * 10 },
            { TemperatureSensorNames.Fountain, -10000 }
        };
        }
        else if (StartPreHeating == 0)
        {
            tempMap = sensors.Keys.ToDictionary(k => k, _ => -10000);
        }

        foreach (var kvp in tempMap)
        {
            if (sensors.TryGetValue(kvp.Key, out var sensor) && sensor?.BitNumbers?.Count > 0)
            {
                foreach (var bit in sensor.BitNumbers)
                {
                    if (bit >= 8 && bit - 8 < setTempValues.Count)
                        setTempValues[bit - 8] = kvp.Value;
                }
            }
        }

        UpdateHoldingRegisters(holdingRegister, setTempValues);

        await _serialWriter?.WriteAsync("PreHeating");
    }
  
    public async Task ApplyPreHeatingAsync(HoldingRegister holdingRegister, List<Mapping> mapping, MachineTable? machine)
    {
        if (WritingMaxTemp != 1 && WritingMaxTemp != 0)
            return;

        var setTempValues = new List<int>
        {
            holdingRegister.setTemp1,
            holdingRegister.setTemp2,
            holdingRegister.setTemp3,
            holdingRegister.setTemp4
        };

        var mappingDict = mapping.ToDictionary(m => m.Name, m => m);

        var sensors = new Dictionary<string, Mapping?>
        {
            { TemperatureSensorNames.TankBottom, GetSensor(mappingDict, TemperatureSensorNames.TankBottom) },
            { TemperatureSensorNames.TankWall, GetSensor(mappingDict, TemperatureSensorNames.TankWall) },
            { TemperatureSensorNames.Pump, GetSensor(mappingDict, TemperatureSensorNames.Pump) },
            { TemperatureSensorNames.Fountain, GetSensor(mappingDict, TemperatureSensorNames.Fountain) }
        };

        var tempMap = StartPreHeating == 1 && machine != null
            ? new Dictionary<string, int>
            {
                { TemperatureSensorNames.TankBottom, (int)machine.TankMaxHeat * 10 },
                { TemperatureSensorNames.TankWall, (int)machine.TankMaxHeat * 10 },
                { TemperatureSensorNames.Pump, (int)machine.PumbMaxHeat * 10 },
                { TemperatureSensorNames.Fountain, -10000 }
            }
            : sensors.Keys.ToDictionary(k => k, _ => -10000);

        foreach (var kvp in tempMap)
        {
            if (sensors.TryGetValue(kvp.Key, out var sensor) && sensor?.BitNumbers?.Count > 0)
            {
                foreach (var bit in sensor.BitNumbers)
                {
                    if (bit >= 8 && bit - 8 < setTempValues.Count)
                    {
                        setTempValues[bit - 8] = kvp.Value;
                    }
                }
            }
        }

        UpdateHoldingRegisters(holdingRegister, setTempValues);

        await _serialWriter.WriteAsync("PreHeating");
    }

    private Mapping? GetSensor(Dictionary<string, Mapping> mappings, string name)
    {
        return mappings.TryGetValue(name, out var mapping) ? mapping : null;
    }


    public async Task StopPreHeatingAsync(HoldingRegister holdingRegister, List<Mapping> mapping)
    {
        if (StartPreHeating != 0 || WritingMaxTemp != 0)
            return;

        var setTempValues = new List<int>
    {
        holdingRegister.setTemp1,
        holdingRegister.setTemp2,
        holdingRegister.setTemp3,
        holdingRegister.setTemp4
    };

        var mappingDict = mapping.ToDictionary(m => m.Name, m => m);

        var sensors = new Dictionary<string, Mapping?>
    {
        { TemperatureSensorNames.TankBottom, GetSensorOrLog(mappingDict, TemperatureSensorNames.TankBottom) },
        { TemperatureSensorNames.TankWall, GetSensorOrLog(mappingDict, TemperatureSensorNames.TankWall) },
        { TemperatureSensorNames.Pump, GetSensorOrLog(mappingDict, TemperatureSensorNames.Pump) },
        { TemperatureSensorNames.Fountain, GetSensorOrLog(mappingDict, TemperatureSensorNames.Fountain) }
    };

        var tempMap = sensors.Keys.ToDictionary(k => k, _ => -10000);

        foreach (var kvp in tempMap)
        {
            if (sensors.TryGetValue(kvp.Key, out var sensor) && sensor?.BitNumbers?.Count > 0)
            {
                foreach (var bit in sensor.BitNumbers)
                {
                    if (bit >= 8 && bit - 8 < setTempValues.Count)
                        setTempValues[bit - 8] = kvp.Value;
                }
            }
        }

        UpdateHoldingRegisters(holdingRegister, setTempValues);
        await _serialWriter.WriteAsync("PreHeating Stoped");
    }

    /// <summary>
    /// Resets the pre-heating state to initial values
    /// </summary>
    public void ResetState()
    {
        StartPreHeating = 0;
        WritingMaxTemp = 0;
    }


    #region Private Methodes
    private Mapping? GetSensorOrLog(Dictionary<string, Mapping> dict, string sensorName)
    {
        if (!dict.TryGetValue(sensorName, out var sensor) || sensor == null)
        {
            Logger.Info(string.Format(TemperatureSensorMessages.SensorNotFound, sensorName));
            return null;
        }
        return sensor;
    }

    private void ApplyTemperatures(List<int> setTempValues, Dictionary<string, Mapping?> sensors, MachineTable machine)
    {
        var tempMap = new Dictionary<string, int>
        {
            { TemperatureSensorNames.TankBottom, (int)(machine.TankMaxHeat * 10) },
            { TemperatureSensorNames.TankWall, (int)(machine.TankMaxHeat * 10) },
            { TemperatureSensorNames.Pump, (int)(machine.PumbMaxHeat * 10) },
            { TemperatureSensorNames.Fountain, -10000 }
        };

        foreach (var (name, sensor) in sensors)
        {
            if (sensor?.BitNumbers?.Count > 0 && tempMap.TryGetValue(name, out var value))
            {
                foreach (var index in sensor.BitNumbers)
                {
                    int arrayIndex = index - 8;
                    if (arrayIndex >= 0 && arrayIndex < setTempValues.Count)
                    {
                        setTempValues[arrayIndex] = value;
                    }
                    else
                    {
                        Logger.Warning($"BitNumber index {index} for sensor '{name}' is out of range.");
                    }
                }
            }
        }
    }

    private void UpdateHoldingRegisters(HoldingRegister holdingRegister, List<int> setTempValues)
    {
        holdingRegister.setTemp1 = setTempValues[0];
        holdingRegister.setTemp2 = setTempValues[1];
        holdingRegister.setTemp3 = setTempValues[2];
        holdingRegister.setTemp4 = setTempValues[3];
    }

    
    #endregion
}
