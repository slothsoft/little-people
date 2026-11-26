namespace LP.Constructions;

public class ResourceSource(string resourceId) : AbstractConstruction {
    public const long TimeToExecuteInMs = 1000;

    public long LeftOverTimeInMs { get; set; }
    public string ResourceId { get; set; } = resourceId;

    public ResourceSource() : this(null!)
    {
        // only for serialization
    }
    
    public override Task UpdateSelfAsync(IUpdateContext context, long timePassedInMs) {
        var entireWorkingTime = LeftOverTimeInMs + timePassedInMs;
        var timeForOneExecution = TimeToExecuteInMs;
        (var timesItHappened, LeftOverTimeInMs) = entireWorkingTime.CalculateTimesToExecute(timeForOneExecution);
        foreach (var timeItHappened in timesItHappened) {
            Inventory.Add(new Resource(ResourceId) {TimeLeftToSimulate = entireWorkingTime - timeItHappened});
        }

        if (timesItHappened.Count != 0) {
            return context.UpdateGameObjectsFollowingAsync(this);
        }

        return Task.CompletedTask;
    }
}