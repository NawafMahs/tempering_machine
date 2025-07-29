using System.Threading.Tasks;

namespace DaireApplication.Services.Temperature.Interfaces;

public interface ITemperatureCheckService
{
    /// <summary>
    /// Checks if the tank temperature is within the acceptable range for mixer operation
    /// </summary>
    /// <param name="currentTankTemp">Current tank temperature</param>
    /// <param name="targetTemp">Target temperature</param>
    /// <param name="warningLimit">Warning limit tolerance</param>
    /// <returns>True if temperature is in acceptable range, false otherwise</returns>
    bool IsTankTemperatureInRange(double currentTankTemp, double targetTemp, double warningLimit);

    /// <summary>
    /// Validates if mixer motor can be started based on current temperature conditions
    /// </summary>
    /// <param name="currentTankTemp">Current tank temperature</param>
    /// <param name="targetTemp">Target temperature</param>
    /// <param name="warningLimit">Warning limit tolerance</param>
    /// <param name="coolingGoal">Cooling goal from recipe</param>
    /// <returns>Temperature validation result</returns>
    Task<TemperatureValidationResult> ValidateMixerMotorStart(double currentTankTemp, double targetTemp, double warningLimit, double coolingGoal);

    /// <summary>
    /// Gets the current temperature status for display purposes
    /// </summary>
    /// <param name="currentTankTemp">Current tank temperature</param>
    /// <param name="targetTemp">Target temperature</param>
    /// <param name="warningLimit">Warning limit tolerance</param>
    /// <returns>Temperature status message</returns>
    string GetTemperatureStatus(double currentTankTemp, double targetTemp, double warningLimit);
}

public class TemperatureValidationResult
{
    public bool IsValid { get; set; }
    public string Message { get; set; }
    public TemperatureStatus Status { get; set; }
}

public enum TemperatureStatus
{
    TooCold,
    TooHot,
    InRange,
    Perfect
}
