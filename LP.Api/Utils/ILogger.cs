namespace LP.Utils;

/// <summary>
/// Interface for logging within the engine
/// </summary>
public interface ILogger {
    /// <summary>
    /// Logs the specified message at the error level.
    /// </summary>
    /// <param name="message">The message.</param>
    void Error(string message);

    /// <summary>
    /// Logs the specified message at the warning level.
    /// </summary>
    /// <param name="message">The message.</param>
    void Warning(string message);

    /// <summary>
    /// Logs the specified message at the info level.
    /// </summary>
    /// <param name="message">The message.</param>
    void Info(string message);

    /// <summary>
    /// Logs the specified message at the debug level.
    /// </summary>
    /// <param name="message">The message.</param>
    void Debug(string message);
}