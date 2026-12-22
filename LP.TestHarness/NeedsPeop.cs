namespace LP.TestHarness;

public record NeedsPeop(
    string TypeId,
    float Hunger,
    float Fatigue,
    float Suffocation = 0)
    : TestPeop(TypeId: TypeId), ICanEat, ICanSleep, ICanBreathe
{
    public string CurrentState { get; set; } = StateWorking;
    public float Hunger { get; set; } = Hunger;
    public float Fatigue { get; set; } = Fatigue;
    public float Suffocation { get; set; } = Suffocation;
}

public record HungryPeop(string TypeId, float Hunger) : TestPeop(TypeId: TypeId), ICanEat
{
    public string CurrentState { get; set; } = StateWorking;
    public float Hunger { get; set; } = Hunger;
}

public record SleepyPeop(string TypeId, float Fatigue) : TestPeop(TypeId: TypeId), ICanSleep
{
    public string CurrentState { get; set; } = StateWorking;
    public float Fatigue { get; set; } = Fatigue;
}

public record BreathingPeop(string TypeId, float Suffocation) : TestPeop(TypeId: TypeId), ICanBreathe
{
    public string CurrentState { get; set; } = StateWorking;
    public float Suffocation { get; set; } = Suffocation;
}