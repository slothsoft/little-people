namespace LP.Peops;

public class PeopSimulator
{
    internal const float MinValue = 0f;
    internal const float MaxValue = 100f;
    
    public Task UpdateAsync(IPeop peop, PeopDescriptor descriptor, float timePassedInSecs)
    {
        // needs need to be sorted according to importance
        if (peop is ICanEat eater)
        {
            UpdateEater(eater, descriptor, timePassedInSecs);
        }
        if (peop is ICanSleep sleeper)
        {
            UpdateSleeper(sleeper, descriptor, timePassedInSecs);
        }

        return Task.CompletedTask;
    }
    
    private void UpdateEater(ICanEat eater, PeopDescriptor descriptor, float timePassedInSecs)
    {
        eater.IncrementHunger(timePassedInSecs * descriptor.HungerIncrementPerSecond);
    }
    
    private void UpdateSleeper(ICanSleep sleeper, PeopDescriptor descriptor, float timePassedInSecs)
    {
        sleeper.IncrementFatigue(timePassedInSecs * descriptor.FatigueIncrementPerSecond);
    }
}