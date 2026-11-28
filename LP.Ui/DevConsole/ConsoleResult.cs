namespace LP.Ui.DevConsole;

public record ConsoleResult(params ConsoleLine[] Lines)
{
    public static ConsoleResult operator +(ConsoleResult a, ConsoleResult b)
    {
        return new ConsoleResult(a.Lines.Concat(b.Lines).ToArray());
    }
}