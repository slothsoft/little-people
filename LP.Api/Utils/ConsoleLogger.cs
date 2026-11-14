namespace LP.Utils;

public class ConsoleLogger : ILogger {

    public void Error(string message) {
        Write(message, ConsoleColor.Red);
    }

    private static void Write(string message, ConsoleColor color) {
        var oldColor = Console.ForegroundColor;
        try {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
        } finally {
            Console.ForegroundColor = oldColor;
        }
    }

    public void Warning(string message) {
        Write(message, ConsoleColor.DarkYellow);
    }

    public void Info(string message) {
        Write(message, ConsoleColor.Black);
    }

    public void Debug(string message) {
        Write(message, ConsoleColor.Gray);
    }
}