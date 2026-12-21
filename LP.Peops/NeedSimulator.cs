namespace LP.Peops;

public class NeedSimulator(NeedDescriptor needDescriptor, Func<IPeop, bool> hasNeed, Func<IPeop, float> getter, Action<IPeop, float> setter)
{
    internal const int MilisecondsPerSecond = 1000;
    
    public static NeedSimulator OfHasState<TCanDo>(
        NeedDescriptor needDescriptor, 
        Func<TCanDo, float> getter,
        Action<TCanDo, float> setter)
        where TCanDo : IHasState
    {
        return new NeedSimulator(
            needDescriptor, 
            p => p is TCanDo,
            p => getter((TCanDo) p), 
            (p, v) => setter((TCanDo) p, v));
    }
    
    
    public string RecoveryState => needDescriptor.RecoveryState;
    public bool HasNeed(IPeop peop) => hasNeed(peop);
    
    /// <summary>
    /// Progresses time in the current state, without any changes in state even if it would be appropriate.
    /// </summary>
    /// <param name="peop"></param>
    /// <param name="timePassedInMs"></param>
    public void ProgressTime(IPeop peop, long timePassedInMs)
    {
        var value = getter(peop);
        var incrementPerSecond = GetIncrementForState(peop);
        var additionalValue = incrementPerSecond * timePassedInMs / MilisecondsPerSecond;
        setter(peop, Math.Max(PeopSimulator.MinValue, Math.Min(PeopSimulator.MaxValue, value + additionalValue)));
    }

    private float GetIncrementForState(IPeop peop) => GetIncrementForState(((IHasState)peop).CurrentState);
    
    private float GetIncrementForState(string currentState)
    {
        if (currentState == PeopSimulator.StateWorking)
        {
            return needDescriptor.IncrementPerSecond;
        } 
        if (currentState == needDescriptor.RecoveryState)
        {
            // peop is recovering this need right now
            return -needDescriptor.RecoveryPerSecond;
        } 
        
        // peop is recovering another state, which slows this states increment 
        return needDescriptor.PassiveIncrementPerSecond;
    }

    public (long timePassedInMs, string newState) NeedStateChangeInSeconds(IPeop peop)
    {
        var currentValue = getter(peop);
        var currentState = ((IHasState)peop).CurrentState;
        var incrementPerSecond = GetIncrementForState(peop);

        if (incrementPerSecond == 0)
        {
            // we will not reach any state change ever
            return (long.MaxValue, currentState);
        }

        if (incrementPerSecond < 0)
        {
            // since we are decrementing, we compare the value to the back to work limit
            var diffWorking = needDescriptor.BackToWorkLimit - currentValue; // diff < 0
            var secondsNeededWorking =  MilisecondsPerSecond * diffWorking / incrementPerSecond;
            return ((long) Math.Round(Math.Max(0, secondsNeededWorking)), PeopSimulator.StateWorking);
        }
        
        // since we are incrementing, we compare the value to the do something limit
        var diff = needDescriptor.DoSomethingAboutItLimit - currentValue; // diff > 0
        var secondsNeeded = MilisecondsPerSecond * diff / incrementPerSecond;
        return ((long) Math.Round(Math.Max(0, secondsNeeded)), needDescriptor.RecoveryState);
    }
}