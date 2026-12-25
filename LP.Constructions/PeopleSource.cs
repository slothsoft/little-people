namespace LP.Constructions;

public class PeopleSource : AbstractConstruction {
    public const long TimeToExecuteInMs = 1000;

    private readonly string _descriptorId;
    private PeopDescriptor? _descriptor;
    public long LeftOverTimeInMs { get; set; }
    public int MaxCount { get; set; } = 5;

    public PeopleSource() : this(PeopIds.IdBirb)
    {
    }

    public PeopleSource(string descriptorId)
    {
        _descriptorId = descriptorId;
        
        ProducesPeople = true;
        NeedsPeople = 0;
    }

    public override Task UpdateSelfAsync(IUpdateContext context, long timePassedInMs) {
        var entireWorkingTime = LeftOverTimeInMs + timePassedInMs;
        (var timesItHappened, LeftOverTimeInMs) = entireWorkingTime.CalculateTimesToExecute(TimeToExecuteInMs);
        foreach (var timeItHappened in timesItHappened)
        {
            if (People.CountElements() >= MaxCount) break;

            _descriptor ??= context.GetPeopDescriptor(_descriptorId);
            People.Add(_descriptor.Factory(entireWorkingTime - timeItHappened));
        }

        if (timesItHappened.Count != 0) {
            return context.UpdateGameObjectsFollowingAsync(this);
        }

        return Task.CompletedTask;
    }
}

public class UnknownPeopleSource() : PeopleSource(PeopIds.IdUnknown);