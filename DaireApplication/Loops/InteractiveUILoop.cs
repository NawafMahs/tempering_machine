using Avalonia.Media;
using Avalonia.Threading;
using AvaloniaApplication1.ViewModels;
using DaireApplication.DataBase;
using DaireApplication.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DaireApplication.Loops
{
    public class InteractiveUILoop
    {
        public static async void Flashing(MainWindow _mainWindow)
        {
            while (true) 
            {
                // Flashing Pre Heater on
                if (_mainWindow.isFlashPreHeating)
                {
                    Dispatcher.UIThread.Post(() =>
                    {
                        if (_mainWindow.PreHeatingBtn.Foreground == Brushes.White)
                        {
                            _mainWindow.PreHeatingBtn.Foreground = Brush.Parse("#d45500");
                        }
                        else
                        {
                            _mainWindow.PreHeatingBtn.Foreground = Brushes.White;
                        }

                    });
                }
                // Flashing Pre Heater off
                if (!_mainWindow.isFlashPreHeating)
                {
                    Dispatcher.UIThread.Post(() =>
                    {
                        _mainWindow.PreHeatingBtn.Foreground = Brushes.White;
                    });
                }
                // Flashing Mixer on
                if (_mainWindow.startMixerMotorFlashing == 1)
                {
                    Dispatcher.UIThread.Post(() =>
                    {
                        if (_mainWindow.ContentArea.Content is Settings result)
                        {
                            var motorLable = result.MixerSP.Children[1] as Avalonia.Controls.Label;
                            var motorRectangel = result.MixerSP.Children[2] as Avalonia.Controls.Shapes.Rectangle;
                            if (motorLable.Foreground.ToString() == "#ff231f20")
                            {
                                motorLable.Foreground = Brush.Parse("#F9F9F9");
                                motorRectangel.Fill = Brush.Parse("#F9F9F9");
                            }
                            else
                            {
                                motorLable.Foreground = Brush.Parse("#ff231f20");
                                motorRectangel.Fill = Brush.Parse(_mainWindow.PassiveColor);


                            }
                        }


                    });
                }
                
                // Flashing Fountain on
                if (_mainWindow.startFountainMotorFlashing == 1)
                {
                    Dispatcher.UIThread.Post(() =>
                    {
                        if (_mainWindow.ContentArea.Content is Settings result)
                        {
                            var fountainLable = result.FountainSP.Children[1] as Avalonia.Controls.Label;
                            var fountainRectangel = result.FountainSP.Children[2] as Avalonia.Controls.Shapes.Rectangle;
                            if (fountainLable.Foreground.ToString() == "#ff231f20")
                            {
                                fountainLable.Foreground = Brush.Parse("#F9F9F9");
                                fountainRectangel.Fill = Brush.Parse("#F9F9F9");
                            }
                            else
                            {
                                fountainLable.Foreground = Brush.Parse("#ff231f20");
                                fountainRectangel.Fill = Brush.Parse(_mainWindow.PassiveColor);


                            }
                        }


                    });
                }
                Thread.Sleep(250);
            }
        }
    }
}
