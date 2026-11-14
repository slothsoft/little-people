namespace LP.Utils;

internal class TypedLogger<TType>(ILogger actualLogger) : ILogger {

    public void Error(string message) {
        actualLogger.Error(AddType(message));
    }

    private string AddType(string message) {
        return $"[{typeof(TType).Name}] {message}";
    }

    public void Warning(string message) {
        actualLogger.Warning(AddType(message));
    }

    public void Info(string message) {
        actualLogger.Info(AddType(message));
    }

    public void Debug(string message) {
        actualLogger.Debug(AddType(message));
    }
}