using DaireApplication.DataBase;

namespace DaireApplication.ViewModels;

public class TemperaturePoint
{
    public string Name { get; set; } = default!;
    public double Value { get; set; } = -1;
    public Mapping Mapping { get; set; } = default!;
}

public class TemperatureValues
{
    public double TankBottom { get; set; }
    public double TankWall { get; set; }
    public double Pump { get; set; }
    public double Fountain { get; set; }
}

