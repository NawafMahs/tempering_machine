using DaireApplication.DataBase;
using System;

namespace DaireApplication.ViewModels;

/// <summary>
/// Handles machine configuration and communication settings
/// </summary>
public class MachineConfiguration
{
    // Communication Configuration
    public bool SendConfig { get; set; } = true;
    public bool RestBoard { get; set; } = true;
    public bool ResetPort { get; set; } = false;
    public bool KeepSendingFlag { get; set; } = false;
    public bool IsRunning { get; set; } = true;

    // Temperature Reading Configuration
    public bool IsReadingTemp { get; set; } = true;
    public bool IsWriting { get; set; }

    // Process Control Flags
    public bool Pause { get; set; }
    public bool UnPause { get; set; }
    public bool PauseTimer { get; set; }
    public bool PauseTempTracking { get; set; }
    public bool StopRecipeFlag { get; set; }

    // Screen and Communication Configuration
    public ScreenTable ScreenData { get; set; } = new();

    // Warning and Status
    public string WarningMessage { get; set; } = string.Empty;
    public DateTime LastActivity { get; set; } = DateTime.Now;

    /// <summary>
    /// Resets all configuration flags to their default states
    /// </summary>
    public void ResetToDefaults()
    {
        SendConfig = true;
        RestBoard = true;
        ResetPort = false;
        KeepSendingFlag = false;
        IsRunning = true;
        IsReadingTemp = true;
        IsWriting = false;
        Pause = false;
        UnPause = false;
        PauseTimer = false;
        PauseTempTracking = false;
        StopRecipeFlag = false;
        WarningMessage = string.Empty;
        LastActivity = DateTime.Now;
        // Note: ScreenData is typically loaded from database, so not reset here
    }

    /// <summary>
    /// Updates the last activity timestamp
    /// </summary>
    public void UpdateLastActivity()
    {
        LastActivity = DateTime.Now;
    }

    /// <summary>
    /// Loads screen configuration from database
    /// </summary>
    public void LoadScreenConfiguration()
    {
        var screenTable = new ScreenTable();
        var screens = screenTable.ReadScreens();
        if (screens?.Count > 0)
        {
            ScreenData = screens[0];
        }
    }
}
