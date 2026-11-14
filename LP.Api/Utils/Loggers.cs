namespace LP.Utils;

public static class Loggers {
    public static ILogger Instance = new ConsoleLogger();

    public static ILogger OfType<TType>() {
        return Instance.OfType<TType>();
    }

    public static ILogger OfType<TType>(this ILogger logger) {
        return new TypedLogger<TType>(logger);
    }
}