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

    public void Update<TPeop>(IUpdateContext context, TPeop peop, long timePassedInMs)
        where TPeop : IPeop, IHasState
    {
        var needs = _needSimulators.Where(s => s.HasNeed(peop)).ToArray();
        if (needs.Length == 0)
        {
            // no needs means time changes are irrelevant here
            return; 
        }

        while (timePassedInMs > 0)
        {
            // we can go from working to every state, but from these states only back to working
            var allowedStateChanges = StateWorking == peop.CurrentState ? needs : [needs.Single(n => n.RecoveryState == peop.CurrentState)];
            var (newTimePassedInMs, newState) = allowedStateChanges.Select(n => n.NeedStateChangeInSeconds(peop)).MinBy(ts => ts.timePassedInMs);
            if (newState == null)
            {
                // this should never happen if needs.Length > 0, but just in case - if no one suggests a state change, just progress time
                ProgressTime(peop, timePassedInMs);
                timePassedInMs = 0;
                continue;
            }
            // so we  have a state change pending
            var timeToProgress = Math.Min(newTimePassedInMs, timePassedInMs);
            ProgressTime(peop, timeToProgress);
            if (peop.CurrentState != StateWorking)
            {
                // the peop did not work, so the time is wasted 
                peop.TimeLeftToSimulate -= timeToProgress; 
            }
            if (timeToProgress <= 0 && peop.CurrentState == newState)
            {
                // no time was progressed AND no state was changed, so we are at an impasse here
                throw new InvalidOperationException($"Peop simulator cannot make progress from state '{peop.CurrentState}'.");
            }

            if (peop.CurrentState != newState)
            {
                context.Logger.Warning($"After {timeToProgress}ms changed to {newState}");
            }
            peop.CurrentState = newState;
            timePassedInMs -= timeToProgress;
        }
    }
    
    internal void ProgressTime(IPeop peop, long timePassedInMs)
    {
        foreach (var needSimulator in _needSimulators.Where(s => s.HasNeed(peop)))
        {
            needSimulator.ProgressTime(peop, timePassedInMs);
        }
    }
}