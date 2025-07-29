using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using AvaloniaApplication1.ViewModels;
using DaireApplication.Services.Recipes;
using DaireApplication.Services.Serial.Interfaces;
using DaireApplication.ViewModels;
using DaireApplication.Views;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DaireApplication.Services.Serial.Implementations;

public class PortMonitorService : IPortMonitorService
{
    public SerialPort _port { get; set; }
    private readonly IModBusMaster _modBusMaster;
    private readonly IErrorService _errorService;
    private readonly IUIUpdater _uiUpdater;
    private CancellationTokenSource _cts;
    private bool isReadingTemp;

    public PortMonitorService(
        IModBusMaster modBusMaster,
        IErrorService errorService,
        IUIUpdater uiUpdater)
    {
        _modBusMaster = modBusMaster;
        _errorService = errorService;
        _uiUpdater = uiUpdater;
        _cts = new CancellationTokenSource();
    }

    public async Task StartMonitoringAsync()
    {
        while (!_cts.IsCancellationRequested)
        {
            try
            {
                _uiUpdater.UpdateFooterDateTime(DateTime.Now);

                if (!_port.IsOpen)
                {
                    TryOpenPort();
                }

                if (_port.IsOpen && isReadingTemp)
                {
                    await ReadAndProcessInputRegistersAsync();
                }
            }
            catch (Exception ex)
            {
                _uiUpdater.ShowError($"Error: {ex.Message}");
            }

            await Task.Delay(1000, _cts.Token); // Delay between each iteration
        }
    }

    public void StopMonitoring()
    {
        _cts.Cancel();
    }

    private void TryOpenPort()
    {
        try
        {
            if (!_port.IsOpen)
                _port.Open();
        }
        catch (Exception ex)
        {
            _uiUpdater.ShowError($"Cannot open port: {ex.Message}");
        }
    }

    private async Task ReadAndProcessInputRegistersAsync()
    {
        var inputValues = await _modBusMaster.ReadInputRegisters(0, 18);

        if (inputValues != null && inputValues.Length > 0)
        {
            var binaryFlags = ToBinary(inputValues[0]);

            _errorService.CheckVoltage(inputValues);
            _errorService.CheckFrequency(inputValues);
            _errorService.CheckExternalPower(binaryFlags);
            _errorService.CheckMissingPhase(binaryFlags);

            _uiUpdater.UpdateSensorValues(inputValues);
        }
    }


    private static List<bool> ToBinary(int number)
    {
        return Convert.ToString(number, 2)
                     .PadLeft(16, '0')
                     .Reverse()
                     .Select(c => c == '1')
                     .ToList();
    }
}
internal class UIUpdater : IUIUpdater
{
    private TextBlock footerDate { get; set; }
    private TextBlock footerTime { get; set; }
    private TextBlock footerMsg { get; set; }
    private TextBlock lblTemperature { get; set; }
    private TextBlock lblVoltage { get; set; }
    private List<Error> _errors { get; set; } = [];
    public UIUpdater()
    {

    }
    public UIUpdater(TextBlock date, TextBlock time, TextBlock msg, List<Error> errors)
    {
        footerDate = date;
        footerTime = time;
        footerMsg = msg;
        _errors = errors;
    }

    public void UpdateFooterDateTime(DateTime now)
    {
        Dispatcher.UIThread.Post(() =>
        {
            footerDate.Text = now.ToString("dd/MM/yyyy");
            footerTime.Text = now.ToString("hh:mm tt");
        });
    }
    public void ShowPortNotFoundError()
    {
        Dispatcher.UIThread.Post(() =>
        {
            _errors.Clear(); // clear all existing errors
            footerMsg.Text = "Not Connected:Port Name Not Found";
            footerMsg.Foreground = Brushes.DarkRed;
            footerMsg.IsVisible = true;
        });
    }

    public void ShowPortConnected()
    {
        Dispatcher.UIThread.Post(() =>
        {
            footerMsg.Text = "Connected";
        });
    }
    public void ShowError(string message)
    {

        Dispatcher.UIThread.Post(() =>
        {
            footerMsg.Text = message;
            footerMsg.Foreground = Brushes.DarkRed;
            footerMsg.IsVisible = true;
        });
    }

    // This is your existing UpdateSensorValues method - just for updating sensor UI
    public void UpdateSensorValues(byte[] inputValues)
    {
        if (inputValues == null || inputValues.Length < 36)
            return;

        ushort[] registers = new ushort[inputValues.Length / 2];
        for (int i = 0; i < registers.Length; i++)
        {
            registers[i] = (ushort)(inputValues[2 * i] << 8 | inputValues[2 * i + 1]);
        }

        double temperatureC = registers[0] / 10.0;
        double voltage = registers[1] / 100.0;

        Dispatcher.UIThread.Post(() =>
        {
            //lblTemperature.Text = $"{temperatureC:F1} °C";
            //lblVoltage.Text = $"{voltage:F2} V";
            footerMsg.IsVisible = false;
        });
    }
    public override bool Equals(object? obj)
    {
        return obj is UIUpdater updater &&
               EqualityComparer<TextBlock>.Default.Equals(lblTemperature, updater.lblTemperature) &&
               EqualityComparer<TextBlock>.Default.Equals(lblVoltage, updater.lblVoltage);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(lblTemperature, lblVoltage);
    }

    public void ShowPortNotConnected()
    {
        Dispatcher.UIThread.Post(() =>
        {
            _errors.Clear();
            footerMsg.Text = "Port not found";
        });
    }
    public void PostUiUpdate(Action action)
    {
        Dispatcher.UIThread.Post(action);
    }
}
public class ErrorService : IErrorService
{
    public void CheckVoltage(byte[] inputValues)
    {
        if (inputValues == null || inputValues.Length < 10) return;

        // Check voltage values at indices 2, 3, 4 (after converting from bytes to ushort)
        // Convert byte pairs to voltage values
        double voltage1 = ((inputValues[4] << 8) | inputValues[5]) / 100.0;  // inputValues[2] equivalent
        double voltage2 = ((inputValues[6] << 8) | inputValues[7]) / 100.0;  // inputValues[3] equivalent  
        double voltage3 = ((inputValues[8] << 8) | inputValues[9]) / 100.0;  // inputValues[4] equivalent

        double highThreshold = 220 * 1.1; // 242V
        double lowThreshold = 220 * 0.9;  // 198V

        // Check if any voltage exceeds the high threshold
        if (voltage1 > highThreshold || voltage2 > highThreshold || voltage3 > highThreshold)
            AddError(Error.GridCondition.GridVACHigh);
        // Check if any voltage is below the low threshold
        else if (voltage1 < lowThreshold || voltage2 < lowThreshold || voltage3 < lowThreshold)
            AddError(Error.GridCondition.GridVACLow);
    }

    public void CheckFrequency(byte[] inputValues)
    {
        if (inputValues == null || inputValues.Length < 36) return; // Need at least 18 registers * 2 bytes

        // Frequency is typically at inputValues[17] (register 17)
        // Convert byte pairs to frequency value
        double frequency = ((inputValues[34] << 8) | inputValues[35]) / 10.0; // inputValues[17] equivalent

        // Use 10% tolerance for frequency (50Hz ± 5Hz = 45-55Hz, 60Hz ± 6Hz = 54-66Hz)
        double baseFrequency = 50.0; // Default to 50Hz, could be made configurable
        double highThreshold = baseFrequency * 1.1; // 55Hz for 50Hz base
        double lowThreshold = baseFrequency * 0.9;  // 45Hz for 50Hz base

        if (frequency > highThreshold)
            AddError(Error.GridCondition.GridFrequencyHigh);
        else if (frequency < lowThreshold)
            AddError(Error.GridCondition.GridFrequencyLow);
    }

    public void CheckExternalPower(List<bool> flags)
    {
        if (flags == null || flags.Count < 1) return;

        // Assuming bit 0 represents External Power status
        if (!flags[0])
            AddError(Error.GridCondition.NoExternalPower);
    }

    public void CheckMissingPhase(List<bool> flags)
    {
        if (flags == null || flags.Count < 3) return;

        // Assuming bits 1 and 2 represent phase presence
        if (!flags[1] || !flags[2])
            AddError(Error.GridCondition.MissingPhase);
    }

    private void AddError(Error.GridCondition condition)
    {
        if (!MainWindow.errors.Any(e => e.Condition == condition && !e.isDeleted))
        {
            MainWindow.errors.Add(new Error
            {
                errorDate = DateTime.Now,
                Condition = condition
            });
        }
    }
}
