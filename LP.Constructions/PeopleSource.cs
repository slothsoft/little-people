namespace LP.Constructions;

public class PeopleSource : AbstractConstruction {
    public const long TimeToExecuteInMs = 1000;

    private long _leftOverTimeInMs;
    
    public override Task UpdateAsync(long timePassedInMs) {
        _leftOverTimeInMs += timePassedInMs;
        var timeForOneExecution = TimeToExecuteInMs;
        (var timesItHappened, _leftOverTimeInMs) = _leftOverTimeInMs.CalculateTimesToExecute(timeForOneExecution);
        if (timesItHappened > 0) {
            People.Add(new Peop {Count = timesItHappened});
        }
        return Task.CompletedTask;
    }
}