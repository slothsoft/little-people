namespace LP.TestHarness;

public record NeedsPeop(
    string TypeId,
    float Hunger,
    float Fatigue)
    : TestPeop(TypeId: TypeId), ICanEat, ICanSleep
{
    public string CurrentState { get; set; } = StateWorking;
    public float Hunger { get; set; } = Hunger;
    public float Fatigue { get; set; } = Fatigue;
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