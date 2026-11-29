namespace LP.Ui.DevConsole;

public static class ConsoleParameters
{
    private static readonly IDictionary<string, bool> BoolValues = new Dictionary<string, bool>
    {
        { "on", true }, { "off", false },
        { "true", true }, { "false", false },
        { "1", true }, { "0", false },
    };

    public static bool ParseBool(string value, out bool? parsed)
    {
        var cleanedUp = value.Trim().ToLowerInvariant();
        if (BoolValues.TryGetValue(cleanedUp, out var outValue))
        {
            parsed = outValue;
            return true;
        }

        parsed = null;
        return false;
    }
}