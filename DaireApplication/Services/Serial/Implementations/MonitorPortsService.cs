using Avalonia.Controls;
using Avalonia.Threading;
using DaireApplication.DataBase;
using DaireApplication.Helpers;
using DaireApplication.Services.Temperature.Implementations;
using DaireApplication.Services.Temperature.Interfaces;
using DaireApplication.ViewModels;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Ports;
using System.Linq;
using System.Threading.Tasks;

namespace DaireApplication.Services.Serial.Implementations;

public class MonitorPortsService
{
    private readonly ITemperatureControlService _temperatureControlService;
    private bool isRunning = true;
    private bool resetPort = false;
    private SerialPort _port;
    private ScreenTable _screeen;
    private List<Error> errors = new List<Error>();
    private readonly TextBlock footerMsg;


    public MonitorPortsService(ITemperatureControlService temperatureControlService)
    {
        _temperatureControlService = temperatureControlService ?? throw new ArgumentNullException(nameof(temperatureControlService));

        // Subscribe to events
        _temperatureControlService.OnTemperatureCheckCompleted += OnTemperatureCheckCompleted;
        _temperatureControlService.OnWarningOccurred += OnWarningOccurred;
    }

    public async Task MonitorPortsLoop()
    {
        while (isRunning)
        {
            // Periodic updates
            Dispatcher.UIThread.Post(() =>
            {
                footerMsg.Text = DateTime.Now.ToString("dd/MM/yyyy");
                footerMsg.Text = DateTime.Now.ToString("hh:mm tt");
            });

            try
            {
                // Read the screen data
                var screenData = _screeen.ReadScreens()?[0];

                if (!SerialPort.GetPortNames().Contains(screenData.port))
                {
                    if (_port != null && _port.IsOpen)
                    {
                        _port.Close();
                    }
                    _port = null!;

                    Dispatcher.UIThread.Post(() =>
                    {
                        errors.Clear();
                        footerMsg.Text = "Not Connected: Port Name Not Found";
                        footerMsg.Foreground = Avalonia.Media.Brushes.DarkRed;
                        footerMsg.IsVisible = true;
                    });
                }
                else
                {
                    if (resetPort)
                    {
                        Debug.WriteLine("Port reset initiated");
                        resetAll();

                        if (_port != null && _port.IsOpen)
                        {
                            Debug.WriteLine("Closing existing port");
                            _port.Close();
                        }
                        _port = null;

                        // Use the TemperatureControlService to reset and check temperatures
                        await _temperatureControlService.CheckTemperatureAsync();

                        resetPort = false;
                    }
                    else
                    {
                        // Connect to the port if needed
                        if (_port == null)
                        {
                            if (!ConnectToSerialPort())
                            {
                                Dispatcher.UIThread.Post(() =>
                                {
                                    errors.Clear();
                                    footerMsg.Text = "Not Connected";
                                });
                            }
                            else
                            {
                                Dispatcher.UIThread.Post(() =>
                                {
                                    footerMsg.Text = "Connected";
                                });
                            }
                        }
                        else
                        {
                            if (!_port.IsOpen)
                            {
                                _port.Open();
                            }

                            // Call TemperatureControlService to handle temperature reading
                            await _temperatureControlService.CheckTemperatureAsync();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle any errors in the loop here
                Logger.Error("Error in MonitorPortsLoop", "MonitorPortsService", ex);
            }
        }
    }

    // Callback when temperature check is completed
    private void OnTemperatureCheckCompleted(object sender, EventArgs e)
    {
        Dispatcher.UIThread.Post(() =>
        {
            footerMsg.Text = "Temperature check completed";
            footerMsg.IsVisible = true;
        });
    }

    // Callback when warning occurs during temperature validation
    private void OnWarningOccurred(object sender, WarningEventArgs e)
    {
        Dispatcher.UIThread.Post(() =>
        {
            footerMsg.Text = e.WarningMessage;
            footerMsg.Foreground = Avalonia.Media.Brushes.Red;
            footerMsg.IsVisible = true;
        });
    }

    private bool ConnectToSerialPort()
    {
        // Connect to the port logic here
        return true; // placeholder logic
    }

    private void resetAll()
    {
        // Reset port and other necessary components
    }
}
