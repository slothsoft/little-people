using Godot;
using LP.Utils;

namespace LP.GodotGame;

public class GodotLogger : ILogger
{
    public void Error(string message)
    {
        GD.PrintErr(message);
    }

    public void Warning(string message)
    {
        GD.Print(message);
    }

    public void Info(string message)
    {
        GD.Print(message);
    }

    public void Debug(string message)
    {
        GD.Print(message);
    }
}