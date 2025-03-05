namespace LP.Constructions;

public class PeopleSource : AbstractConstruction {
    public const long TimeToExecuteInMs = 1000;

    private long _leftOverTimeInMs;

    public override Task UpdateSelfAsync(IUpdateContext context, long timePassedInMs) {
        var entireWorkingTime = _leftOverTimeInMs + timePassedInMs;
        var timeForOneExecution = TimeToExecuteInMs;
        (var timesItHappened, _leftOverTimeInMs) = entireWorkingTime.CalculateTimesToExecute(timeForOneExecution);
        foreach (var timeItHappened in timesItHappened) {
            People.Add(new Peop {TimeLeftToSimulate = entireWorkingTime - timeItHappened});
        }

        if (timesItHappened.Count != 0) {
            return context.UpdateGameObjectsFollowingAsync(this);
        }

        return Task.CompletedTask;
    }
}