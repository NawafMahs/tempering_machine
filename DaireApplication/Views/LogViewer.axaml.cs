using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using DaireApplication.Helpers;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace DaireApplication.Views;

public partial class LogViewer : Window
{
    private readonly string _logFilePath;
    private readonly System.Timers.Timer _refreshTimer;

    public LogViewer()
    {
        InitializeComponent();
        _logFilePath = Logger.GetLogFilePath();

        // Set up auto-refresh timer (every 2 seconds)
        _refreshTimer = new System.Timers.Timer(2000);
        _refreshTimer.Elapsed += async (sender, e) => await RefreshLogsAsync();
        _refreshTimer.Start();

        // Initial load
        _ = RefreshLogsAsync();

        // Update status
        LogFilePathText.Text = $"Log file: {_logFilePath}";
        StatusText.Text = "Log viewer ready";
    }

    private async Task RefreshLogsAsync()
    {
        try
        {
            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                if (File.Exists(_logFilePath))
                {
                    var logContent = File.ReadAllText(_logFilePath);
                    LogTextBox.Text = logContent;

                    // Count log entries
                    var logCount = logContent.Split('\n').Count(line => !string.IsNullOrWhiteSpace(line));
                    LogCountText.Text = $"{logCount} logs";

                    // Auto-scroll to bottom
                    LogTextBox.CaretIndex = LogTextBox.Text.Length;
                }
                else
                {
                    LogTextBox.Text = "No log file found. Logs will appear here when the application runs.";
                    LogCountText.Text = "0 logs";
                }
            });
        }
        catch (Exception ex)
        {
            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                StatusText.Text = $"Error reading logs: {ex.Message}";
            });
        }
    }

    private async void OnRefreshLogsClick(object? sender, RoutedEventArgs e)
    {
        StatusText.Text = "Refreshing logs...";
        await RefreshLogsAsync();
        StatusText.Text = "Logs refreshed";
    }

    private void OnClearLogsClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            Logger.ClearLogFile();
            LogTextBox.Text = "Logs cleared";
            LogCountText.Text = "0 logs";
            StatusText.Text = "Logs cleared";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Error clearing logs: {ex.Message}";
        }
    }

    private void OnOpenLogFileClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (File.Exists(_logFilePath))
            {
                // Open log file with default text editor
                Process.Start(new ProcessStartInfo
                {
                    FileName = _logFilePath,
                    UseShellExecute = true
                });
                StatusText.Text = "Log file opened";
            }
            else
            {
                StatusText.Text = "Log file not found";
            }
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Error opening log file: {ex.Message}";
        }
    }

    protected override void OnUnloaded(RoutedEventArgs e)
    {
        _refreshTimer?.Stop();
        _refreshTimer?.Dispose();
        base.OnUnloaded(e);
    }
}
