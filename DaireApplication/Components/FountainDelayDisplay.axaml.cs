using Avalonia.Controls;

namespace DaireApplication.Components;

public partial class FountainDelayDisplay : UserControl
{
    public FountainDelayDisplay()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Gets or sets the current temperature value
    /// </summary>
    public string DelayCounter
    {
        get => currentTemp.Text;
        set => currentTemp.Text = EnsureTemperatureFormat(value);
    }

    /// <summary>
    /// Gets or sets the target temperature value
    /// </summary>
    public string TargetTemperature
    {
        get => fountainTagetTemp.Text;
        set => fountainTagetTemp.Text = EnsureTemperatureFormat(value);
    }
    
    /// <summary>
    /// Ensures temperature value includes °C format
    /// </summary>
    private string EnsureTemperatureFormat(string value)
    {
        if (string.IsNullOrEmpty(value))
            return "0.0 °C";
            
        // If already has °C, return as is
        if (value.Contains("°C"))
            return value;
            
        // Try to parse as number and format properly
        if (double.TryParse(value, out double temp))
            return $"{temp:F1} °C";
            
        // Fallback - just add °C
        return $"{value} °C";
    }

    /// <summary>
    /// Gets or sets the current temperature as an integer
    /// </summary>
    public int DelayCounterValue
    {
        get => int.TryParse(currentTemp.Text?.Replace(" °C", ""), out int value) ? value : 0;
        set => currentTemp.Text = $"{value:F1} °C";
    }

    /// <summary>
    /// Gets or sets the target temperature as an integer
    /// </summary>
    public int TargetTemperatureValue
    {
        get => int.TryParse(fountainTagetTemp.Text?.Replace(" °C", ""), out int value) ? value : 0;
        set => fountainTagetTemp.Text = $"{value:F1} °C";
    }

    /// <summary>
    /// Sets both delay counter and target temperature values
    /// </summary>
    /// <param name="delayCounter">The delay counter value</param>
    /// <param name="targetTemperature">The target temperature value</param>
    public void SetValues(int delayCounter, int targetTemperature)
    {
        DelayCounterValue = delayCounter;
        TargetTemperatureValue = targetTemperature;
    }

    /// <summary>
    /// Sets both delay counter and target temperature values as strings
    /// </summary>
    /// <param name="delayCounter">The delay counter value as string</param>
    /// <param name="targetTemperature">The target temperature value as string</param>
    public void SetValues(string delayCounter, string targetTemperature)
    {
        DelayCounter = delayCounter;
        TargetTemperature = targetTemperature;
    }

} 