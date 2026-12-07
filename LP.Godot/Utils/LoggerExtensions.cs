using Godot;
using LP.Utils;

namespace LP.GodotGame.Utils;

public static class LoggerExtensions
{
    public static void SafeError(this ILogger? logger, string message)
    {
        if (logger is null) 
            GD.PrintErr(message); 
        else 
            logger.Error(message);
    }
}