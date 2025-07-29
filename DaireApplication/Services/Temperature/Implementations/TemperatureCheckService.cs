using DaireApplication.Services.Temperature.Interfaces;
using DaireApplication.Helpers;
using System.Threading.Tasks;

namespace DaireApplication.Services.Temperature.Implementations
{
    public class TemperatureCheckService : ITemperatureCheckService
    {
        public bool IsTankTemperatureInRange(double currentTankTemp, double targetTemp, double warningLimit)
        {
            double minTemp = targetTemp - warningLimit;
            double maxTemp = targetTemp + warningLimit;
            
            bool inRange = currentTankTemp >= minTemp && currentTankTemp <= maxTemp;
            
            Logger.Info($"TemperatureCheck: Current={currentTankTemp:F1}°C, Target={targetTemp:F1}°C, Range=[{minTemp:F1}-{maxTemp:F1}°C], InRange={inRange}");
            
            return inRange;
        }

        public async Task<TemperatureValidationResult> ValidateMixerMotorStart(double currentTankTemp, double targetTemp, double warningLimit, double coolingGoal)
        {
            Logger.Info($"Validating mixer motor start - Current: {currentTankTemp:F1}°C, Target: {targetTemp:F1}°C, Cooling Goal: {coolingGoal:F1}°C");

            var result = new TemperatureValidationResult();

            // Check if temperature is in the acceptable range
            if (IsTankTemperatureInRange(currentTankTemp, targetTemp, warningLimit))
            {
                result.IsValid = true;
                result.Status = TemperatureStatus.InRange;
                result.Message = $"Temperature {currentTankTemp:F1}°C is within acceptable range. Mixer can start.";
                Logger.Info($"Temperature validation PASSED: {result.Message}");
            }
            else
            {
                result.IsValid = false;
                
                // Determine if too hot or too cold
                if (currentTankTemp < targetTemp - warningLimit)
                {
                    result.Status = TemperatureStatus.TooCold;
                    result.Message = $"Temperature {currentTankTemp:F1}°C is too cold. Target: {targetTemp:F1}°C. Mixer will blink until temperature reaches target.";
                }
                else if (currentTankTemp > targetTemp + warningLimit)
                {
                    result.Status = TemperatureStatus.TooHot;
                    result.Message = $"Temperature {currentTankTemp:F1}°C is too hot. Target: {targetTemp:F1}°C. Mixer will blink until temperature reaches target.";
                }
                
                Logger.Info($"Temperature validation FAILED: {result.Message}");
            }

            // Additional check for cooling goal (if temperature is too high and needs cooling)
            if (currentTankTemp > coolingGoal + 3)
            {
                result.IsValid = false;
                result.Status = TemperatureStatus.TooHot;
                result.Message = $"Temperature {currentTankTemp:F1}°C exceeds cooling goal {coolingGoal:F1}°C by more than 3°C. Mixer will stop and blink.";
                Logger.Info($"Cooling goal check FAILED: {result.Message}");
            }

            return result;
        }

        public string GetTemperatureStatus(double currentTankTemp, double targetTemp, double warningLimit)
        {
            double minTemp = targetTemp - warningLimit;
            double maxTemp = targetTemp + warningLimit;
            
            if (currentTankTemp < minTemp)
            {
                return $"Too Cold: {currentTankTemp:F1}°C (Need {targetTemp:F1}°C)";
            }
            else if (currentTankTemp > maxTemp)
            {
                return $"Too Hot: {currentTankTemp:F1}°C (Need {targetTemp:F1}°C)";
            }
            else
            {
                return $"Perfect: {currentTankTemp:F1}°C";
            }
        }
    }
} 