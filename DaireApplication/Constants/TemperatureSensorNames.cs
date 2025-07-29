namespace DaireApplication.Constants;

public static class TemperatureSensorNames
{
    public const string TankBottom = "Tank Bottom Temp";
    public const string TankWall = "Tank Wall Temp";
    public const string Pump = "Pump Temp";
    public const string Fountain = "Fountain Temp";

    public static readonly string[] All =
    [
            TankBottom,
            TankWall,
            Pump,
            Fountain
        ];
}