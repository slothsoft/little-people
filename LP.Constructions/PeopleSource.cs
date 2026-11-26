namespace LP.Constructions;

public class PeopleSource : AbstractConstruction {
    public const long TimeToExecuteInMs = 1000;

    public long LeftOverTimeInMs { get; set; }

    public PeopleSource()
    {
        ProducesPeople = true;
        NeedsPeople = 0;
    }

    public override Task UpdateSelfAsync(IUpdateContext context, long timePassedInMs) {
        var entireWorkingTime = LeftOverTimeInMs + timePassedInMs;
        (var timesItHappened, LeftOverTimeInMs) = entireWorkingTime.CalculateTimesToExecute(TimeToExecuteInMs);
        foreach (var timeItHappened in timesItHappened) {
            People.Add(new Peop {TimeLeftToSimulate = entireWorkingTime - timeItHappened});
        }

        if (timesItHappened.Count != 0) {
            return context.UpdateGameObjectsFollowingAsync(this);
        }

        return Task.CompletedTask;
    }
}