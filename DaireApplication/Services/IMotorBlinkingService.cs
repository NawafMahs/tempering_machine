using Avalonia.Controls;
using Avalonia.Media;
using DaireApplication.Enums;
using System.Threading.Tasks;

namespace DaireApplication.Services;

public interface IMotorBlinkingService
{
    Task HandleUnifiedBlinking(Settings settings);
    void ToggleBlinkingVisibility();
    void HandleButtonTextBlinking(Settings settings);
    void UpdateMotorDelay(Settings settings, TimerType type, int delaySeconds);
    void BlinkMixer(Settings settings);
    void BlinkMotorButtonText(Panel motorPanel, TimerType motorType, int labelIndex = 1, int rectIndex = 2, Brush textColor = null, string passiveColor = "#666666");
}
