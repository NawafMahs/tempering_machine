using System;
using System.Diagnostics;
using System.IO;

namespace DaireApplication.Helpers;

/// <summary>
/// Centralized logging system for the DaireApplication
/// </summary>
public static class Logger
{
    private static readonly string LogFilePath = "DaireApplication.log";
    private static readonly object LogLock = new object();

    /// <summary>
    /// Log levels for different types of messages
    /// </summary>
    public enum LogLevel
    {
        Info,
        Warning,
        Error,
        Debug
    }

    /// <summary>
    /// Logs an informational message
    /// </summary>
    public static void Info(string message, string? component = null)
    {
        Log(LogLevel.Info, message, component);
    }

    /// <summary>
    /// Logs a warning message
    /// </summary>
    public static void Warning(string message, string? component = null)
    {
        Log(LogLevel.Warning, message, component);
    }

    /// <summary>
    /// Logs an error message
    /// </summary>
    public static void Error(string message, string? component = null, Exception? exception = null)
    {
        Log(LogLevel.Error, message, component, exception);
    }

    /// <summary>
    /// Logs a debug message (only in debug builds)
    /// </summary>
    [Conditional("DEBUG")]
    public static void Debug(string message, string? component = null)
    {
        Log(LogLevel.Debug, message, component);
    }

    /// <summary>
    /// Central logging method
    /// </summary>
    private static void Log(LogLevel level, string message, string? component = null, Exception? exception = null)
    {
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        var componentInfo = !string.IsNullOrEmpty(component) ? $"[{component}] " : "";
        var levelText = GetLevelText(level);

        var logMessage = $"[{timestamp}] {levelText} {componentInfo}{message}";

        if (exception != null)
        {
            logMessage += $"\nException: {exception.Message}";
            if (exception.StackTrace != null)
            {
                logMessage += $"\nStackTrace: {exception.StackTrace}";
            }
        }

        // Write to console with appropriate colors
        WriteToConsole(level, logMessage);

        // Write to file
        WriteToFile(logMessage);
    }

    /// <summary>
    /// Gets the display text for log levels
    /// </summary>
    private static string GetLevelText(LogLevel level)
    {
        return level switch
        {
            LogLevel.Info => "ℹ️  INFO",
            LogLevel.Warning => "⚠️  WARN",
            LogLevel.Error => "❌ ERROR",
            LogLevel.Debug => "🔍 DEBUG",
            _ => "❓ UNKNOWN"
        };
    }

    /// <summary>
    /// Writes colored output to console
    /// </summary>
    private static void WriteToConsole(LogLevel level, string message)
    {
        var originalColor = Console.ForegroundColor;

        try
        {
            Console.ForegroundColor = level switch
            {
                LogLevel.Info => ConsoleColor.Cyan,
                LogLevel.Warning => ConsoleColor.Yellow,
                LogLevel.Error => ConsoleColor.Red,
                LogLevel.Debug => ConsoleColor.Gray,
                _ => ConsoleColor.White
            };

            Console.WriteLine(message);
        }
        finally
        {
            Console.ForegroundColor = originalColor;
        }
    }

    /// <summary>
    /// Writes log message to file
    /// </summary>
    private static void WriteToFile(string message)
    {
        try
        {
            lock (LogLock)
            {
                File.AppendAllText(LogFilePath, message + Environment.NewLine);
            }
        }
        catch (Exception ex)
        {
            // If we can't write to file, at least try to write to console
            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] ❌ ERROR [Logger] Failed to write to log file: {ex.Message}");
        }
    }

    /// <summary>
    /// Gets the path to the log file
    /// </summary>
    public static string GetLogFilePath()
    {
        return Path.GetFullPath(LogFilePath);
    }

    /// <summary>
    /// Clears the log file
    /// </summary>
    public static void ClearLogFile()
    {
        try
        {
            lock (LogLock)
            {
                if (File.Exists(LogFilePath))
                {
                    File.Delete(LogFilePath);
                }
            }
            Info("Log file cleared", "Logger");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] ❌ ERROR [Logger] Failed to clear log file: {ex.Message}");
        }
    }

    /// <summary>
    /// Logs a specific error for missing or null dependencies
    /// </summary>
    public static void LogNullDependency(string dependencyName, string methodName, string? component = null)
    {
        Warning($"'{dependencyName}' is null or not initialized in {methodName}. This may cause issues.", component);
    }

    /// <summary>
    /// Logs a specific error for empty collections
    /// </summary>
    public static void LogEmptyCollection(string collectionName, string methodName, string? component = null)
    {
        Warning($"'{collectionName}' is empty or null in {methodName}. Using default values.", component);
    }

    /// <summary>
    /// Logs a specific error for file operations
    /// </summary>
    public static void LogFileOperation(string operation, string filePath, string? component = null, Exception? exception = null)
    {
        if (exception != null)
        {
            Error($"Failed to {operation} file: {filePath}", component, exception);
        }
        else
        {
            Info($"Successfully {operation} file: {filePath}", component);
        }
    }

    /// <summary>
    /// Logs application startup information
    /// </summary>
    public static void LogApplicationStart()
    {
        Info("🚀 DaireApplication starting up...", "Application");
        Info($"📅 Date: {DateTime.Now:yyyy-MM-dd}", "Application");
        Info($"⏰ Time: {DateTime.Now:HH:mm:ss}", "Application");
        Info($"📝 Log file location: {GetLogFilePath()}", "Application");
    }

    /// <summary>
    /// Logs component initialization
    /// </summary>
    public static void LogComponentInit(string componentName, bool success = true)
    {
        if (success)
        {
            Info($"✅ {componentName} initialized successfully", componentName);
        }
        else
        {
            Error($"❌ Failed to initialize {componentName}", componentName);
        }
    }
}
