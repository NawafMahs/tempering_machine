using DaireApplication.DataBase;
using DaireApplication.ViewModels;
using System.Collections.Generic;

namespace DaireApplication.Services.Temperature.Interfaces;

public interface ITemperatureService
{
    TemperatureValues GetTemperatureValues(Dictionary<string, double> valueMap);
    List<TemperaturePoint> BuildTemperaturePoints(Dictionary<string, double> valueMap, params string[] names);
    Dictionary<string, double> GetTemperatureValues();
}
