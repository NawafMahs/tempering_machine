using DaireApplication.Constants;
using DaireApplication.DataBase;
using DaireApplication.Services.Temperature.Interfaces;
using DaireApplication.ViewModels;
using System.Collections.Generic;
using System.Linq;

namespace DaireApplication.Services.Temperature.Implementations;

internal class TemperatureService : ITemperatureService
{
    public TemperatureValues GetTemperatureValues(Dictionary<string, double> valueMap)
    {
        double GetValue(string name) => valueMap.TryGetValue(name, out var val) ? val : -1;

        return new TemperatureValues
        {
            TankBottom = GetValue(TemperatureSensorNames.TankBottom),
            TankWall = GetValue(TemperatureSensorNames.TankWall),
            Pump = GetValue(TemperatureSensorNames.Pump),
            Fountain = GetValue(TemperatureSensorNames.Fountain)
        };
    }

    public List<TemperaturePoint> BuildTemperaturePoints(Dictionary<string, double> valueMap, params string[] names)
    {
        return names.Select(name => new TemperaturePoint
        {
            Name = name,
            Value = valueMap.TryGetValue(name, out var val) ? val : -1
        }).ToList();
    }
    public Dictionary<string, double> GetTemperatureValues()
    {
        return new Dictionary<string, double>
        {
            { TemperatureSensorNames.TankBottom, 52.4 },
            { TemperatureSensorNames.TankWall, 48.9 },
            { TemperatureSensorNames.Pump, 60.3 },
            { TemperatureSensorNames.Fountain, 55.2 }
        };
    }
}
