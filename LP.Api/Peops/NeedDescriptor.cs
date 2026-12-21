namespace LP;

public record NeedDescriptor(string RecoveryState)
{
    // this need will not be taken into account in the calculation, because it will not change at all
    public static NeedDescriptor NoNeed(string recoveryState) => new(recoveryState)
    {
        IncrementPerSecond = 0,
        PassiveIncrementPerSecond = 0,
        RecoveryPerSecond = 0,
    };
    
    public string RecoveryState { get; set; } = RecoveryState;
    /// How the value gets worse during work 
    public float IncrementPerSecond { get; set; } = 1;
    /// How the value gets worse during offtime
    public float PassiveIncrementPerSecond { get; set; } = 0.5f;
    /// How the value gets better during self-care (e.g. eating, sleeping, ...)
    public float RecoveryPerSecond { get; set; } = 10;
    /// When to start self-care
    public float DoSomethingAboutItLimit { get; set; } = 90;
    // When to stop self-care
    public float BackToWorkLimit { get; set; } = 10;
}