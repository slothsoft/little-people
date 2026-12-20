namespace LP.Peops;

public class PeopSimulator(PeopDescriptor descriptor)
{
    internal const float MinValue = 0f;
    internal const float MaxValue = 100f;
    internal const string StateWorking = "working";

    private readonly List<NeedSimulator> _needSimulators =
    [
        NeedSimulator.OfHasState<ICanEat>(descriptor.Hunger, p => p.Hunger, (p, v) => p.Hunger = v),
        NeedSimulator.OfHasState<ICanSleep>(descriptor.Fatigue, p => p.Fatigue, (p, v) => p.Fatigue = v)
    ];

    public void Update<TPeop>(TPeop peop, float timePassedInSecs)
        where TPeop : IPeop, IHasState
    {
        peop.TimeLeftToSimulate = (long)(timePassedInSecs * 1_000); // TODO: set this here?
            
        var needs = _needSimulators.Where(s => s.HasNeed(peop)).ToArray();
        if (needs.Length == 0)
        {
            // no needs means time changes are irrelevant here
            return; 
        }

        while (timePassedInSecs > 0)
        {
            var (timeToStateChange, newState) = needs.Select(n => n.NeedStateChangeInSeconds(peop)).MinBy(ts => ts.timePassedInSecs);
            if (newState == null)
            {
                // this should never happen if needs.Length > 0, but just in case - if no one suggests a state change, just progress time
                ProgressTime(peop, timePassedInSecs);
                timePassedInSecs = 0;
                continue;
            }
            // so we  have a state change pending
            var timeToProgress = Math.Min(timeToStateChange, timePassedInSecs);
            ProgressTime(peop, timeToProgress);
            if (peop.CurrentState != StateWorking)
            {
                // the peop did not work, so the time is wasted 
                peop.TimeLeftToSimulate -= (long)(timeToProgress * 1_000); 
            }
            peop.CurrentState = newState;
            timePassedInSecs -= timeToProgress;
        }
    }
    
    internal void ProgressTime(IPeop peop, float timePassedInSecs)
    {
        foreach (var needSimulator in _needSimulators.Where(s => s.HasNeed(peop)))
        {
            needSimulator.ProgressTime(peop, timePassedInSecs);
        }
    }
}