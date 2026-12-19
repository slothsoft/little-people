namespace LP.Peops;

public static class CanSleepExtensions
{
    public static void IncrementFatigue(this ICanSleep sleeper, float additionalValue)
    {
        sleeper.Fatigue = Math.Max(PeopSimulator.MinValue, Math.Min(PeopSimulator.MaxValue, sleeper.Fatigue + additionalValue));
    }
}