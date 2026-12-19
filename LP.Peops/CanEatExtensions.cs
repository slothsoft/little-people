namespace LP.Peops;

public static class CanEatExtensions
{
    public static void IncrementHunger(this ICanEat eater, float additionalValue)
    {
        eater.Hunger = Math.Max(PeopSimulator.MinValue, Math.Min(PeopSimulator.MaxValue, eater.Hunger + additionalValue));
    }
}