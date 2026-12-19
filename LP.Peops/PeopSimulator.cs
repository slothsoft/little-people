namespace LP.Peops;

public class PeopSimulator
{
    internal const float MinValue = 0f;
    internal const float MaxValue = 100f;
    
    internal Task UpdateAsync(IPeop peop, PeopDescriptor descriptor, float timePassedInSecs)
    {
        // needs need to be sorted according to importance
        if (peop is ICanEat eater)
        {
            UpdateEater(eater, descriptor, timePassedInSecs);
        }

        return Task.CompletedTask;
    }
    
    private void UpdateEater(ICanEat eater, PeopDescriptor descriptor, float timePassedInSecs)
    {
        eater.IncrementHunger(timePassedInSecs * descriptor.HungerDepletionPerSecond);
    }
}