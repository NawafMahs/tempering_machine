namespace DaireApplication.Helpers;

/// <summary>
/// Centralized UI string constants for the Daire Application
/// Provides reusable string definitions to maintain consistency across the UI
/// and reduce magic strings throughout the codebase
/// </summary>
public static class UIConstants
{
    // State Constants
    public static class States
    {
        /// <summary>
        /// Represents the ON state for motors, switches, and other toggleable components
        /// </summary>
        public const string On = "ON";

        /// <summary>
        /// Represents the OFF state for motors, switches, and other toggleable components
        /// </summary>
        public const string Off = "OFF";

        /// <summary>
        /// Represents a ready state for system components
        /// </summary>
        public const string Ready = "Ready";
    }

    // Status Constants
    public static class Status
    {
        /// <summary>
        /// Status indicating normal operation
        /// </summary>
        public const string Ok = "OK";

        /// <summary>
        /// Status indicating a warning condition
        /// </summary>
        public const string Warning = "Warning";

        /// <summary>
        /// Status indicating an error condition
        /// </summary>
        public const string Error = "Error";

        /// <summary>
        /// Status indicating system is offline
        /// </summary>
        public const string Offline = "Offline";
    }

    // Dialog Messages
    public static class Messages
    {
        /// <summary>
        /// Error message for password change failure
        /// </summary>
        public const string PasswordChangeError = "Password Does Not Changed Try Again";

        /// <summary>
        /// Error message for AutoOff value validation
        /// </summary>
        public const string AutoOffValueError = "AutoOff Value must be greater than AutoDim Value";

        /// <summary>
        /// Error message for duplicate name validation
        /// </summary>
        public const string DuplicateNameError = "this name is already in use";

        /// <summary>
        /// Error message for log viewer opening failure
        /// </summary>
        public const string LogViewerOpenError = "Error opening log viewer: {0}";

        /// <summary>
        /// Error message for floating register monitor opening failure
        /// </summary>
        public const string FloatingRegisterOpenError = "Error opening floating register monitor: {0}";
    }

    // Motor and Control Messages
    public static class Motors
    {
        /// <summary>
        /// Log message format for fountain motor state changes
        /// </summary>
        public const string FountainMotorLogMessage = "Fountain motor turned {0}";

        /// <summary>
        /// Log message format for mixer motor state changes
        /// </summary>
        public const string MixerMotorLogMessage = "Mixer motor turned {0}";

        /// <summary>
        /// Log message format for mold heater motor state changes
        /// </summary>
        public const string MoldHeaterMotorLogMessage = "Mold heater motor turned {0}";

        /// <summary>
        /// Log message format for vibration motor state changes
        /// </summary>
        public const string VibrationMotorLogMessage = "Vibration motor turned {0}";

        /// <summary>
        /// Log message format for vib heater motor state changes
        /// </summary>
        public const string VibHeaterMotorLogMessage = "Vib heater motor turned {0}";
    }

    // Component Names
    public static class Components
    {
        /// <summary>
        /// Component name for the mold heater motor
        /// </summary>
        public const string MoldHeater = "MOLD HEATER";

        /// <summary>
        /// Component name for the vibration motor
        /// </summary>
        public const string Vibration = "VIBRATION";

        /// <summary>
        /// Component name for the vibration heater motor
        /// </summary>
        public const string VibrationHeater = "VIB. HEATER";
    }

    // Utility Methods
    /// <summary>
    /// Gets the opposite state string (ON/OFF toggle)
    /// </summary>
    /// <param name="currentState">The current state</param>
    /// <returns>The opposite state</returns>
    public static string GetOppositeState(string currentState)
    {
        return currentState == States.On ? States.Off : States.On;
    }

    /// <summary>
    /// Gets the state string based on a boolean value
    /// </summary>
    /// <param name="isOn">True for ON, false for OFF</param>
    /// <returns>The corresponding state string</returns>
    public static string GetStateString(bool isOn)
    {
        return isOn ? States.On : States.Off;
    }

    /// <summary>
    /// Checks if a state string represents an ON state
    /// </summary>
    /// <param name="state">The state string to check</param>
    /// <returns>True if the state is ON</returns>
    public static bool IsOnState(string state)
    {
        return state == States.On;
    }

    /// <summary>
    /// Checks if a state string represents an OFF state
    /// </summary>
    /// <param name="state">The state string to check</param>
    /// <returns>True if the state is OFF</returns>
    public static bool IsOffState(string state)
    {
        return state == States.Off;
    }
}
