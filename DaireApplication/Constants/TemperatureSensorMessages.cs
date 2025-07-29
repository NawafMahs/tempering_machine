namespace DaireApplication.Constants;

public static class TemperatureSensorMessages
{
    public const string SensorNotFound = "Temperature sensor '{0}' mapping not found.";
    public const string SensorValueInvalid = "Temperature sensor '{0}' returned an invalid value.";
    public const string SensorReadSuccess = "Temperature sensor '{0}' value read successfully: {1}°C.";
    public const string SensorReadFailed = "Failed to read temperature sensor '{0}'.";
}
