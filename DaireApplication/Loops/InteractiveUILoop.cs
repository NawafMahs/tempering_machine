using Avalonia.Media;
using Avalonia.Threading;
using DaireApplication.Views;
using DaireApplication.Enums;
using System.Threading.Tasks;
using DaireApplication.Services.Motors.Implementations;
using DaireApplication.Services.Motors.Interfaces;

namespace DaireApplication.Loops;

public class InteractiveUILoop
{
    public static async void Flashing(MainWindow _mainWindow, IMixerMotorService _mixerMotor,IFountainMotorService _fountainMotor)
    {

        while (true)
        {
            // Flashing Pre Heater on
            if (_mainWindow.isFlashPreHeating)
            {
                Dispatcher.UIThread.Post(() =>
                {
                    if (_mainWindow.PreHeatingBtn.Foreground == Brushes.Transparent)
                    {
                        _mainWindow.PreHeatingBtn.Foreground = Brushes.White;
                    }
                    else
                    {
                        _mainWindow.PreHeatingBtn.Foreground = Brushes.Transparent;
                    }

                });
            }
            // Flashing Pre Heater off...Nawaff
            if (!_mainWindow.isFlashPreHeating)
            {
                Dispatcher.UIThread.Post(() =>
              {
                  _mainWindow.PreHeatingBtn.Foreground = Brushes.White;
              });
            }
            // Only handle mixer blinking if unified timer is not running
            if (_mixerMotor.MixerMotorFlashingState == 1 && !_mainWindow.IsUnifiedBlinkingTimerRunning())
            {
                Dispatcher.UIThread.Post(() =>
                {
                    if (_mainWindow.ContentArea.Content is Settings result)
                    {
                        var motorLable = result.MixerSP.Children[1] as Avalonia.Controls.Label;
                        var motorRectangel = result.MixerSP.Children[2] as Avalonia.Controls.Shapes.Rectangle;

                        // Only change text color, keep rectangle always visible to maintain button height
                        if (motorLable.Foreground.ToString() == "#ff231f20")
                        {
                            motorLable.Foreground = Brushes.Transparent;
                        }
                        else
                        {
                            motorLable.Foreground = Brush.Parse("#ff231f20");
                        }

                        // Always keep rectangle visible to maintain button height
                        motorRectangel.Fill = Brush.Parse(_mainWindow.PassiveColor);
                    }
                });
            }

            // Flashing Fountain on - only if unified timer is not running
            if (_fountainMotor.FountainMotorFlashingState== 1 && !_mainWindow.IsUnifiedBlinkingTimerRunning())
            {
                Dispatcher.UIThread.Post(() =>
                {
                    if (_mainWindow.ContentArea.Content is Settings result)
                    {
                        var fountainLable = result.FountainSP.Children[1] as Avalonia.Controls.Label;
                        var fountainRectangel = result.FountainSP.Children[2] as Avalonia.Controls.Shapes.Rectangle;

                        // Only change text color, keep rectangle always visible to maintain button height
                        if (fountainLable.Foreground.ToString() == "#ff231f20")
                        {
                            fountainLable.Foreground = Brushes.Transparent;
                        }
                        else
                        {
                            fountainLable.Foreground = Brush.Parse("#ff231f20");
                        }

                        // Always keep rectangle visible to maintain button height
                        fountainRectangel.Fill = Brush.Parse(_mainWindow.PassiveColor);
                    }
                });
            }
            await Task.Delay(250);
        }
    }
}
