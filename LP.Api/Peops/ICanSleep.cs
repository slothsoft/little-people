namespace LP;

public interface ICanSleep : IHasState
{
    public const string DefaultState = "sleeping";
    /// <summary>
    /// 0 = not sleepy, 100 = max fatigue
    /// </summary>
    float Fatigue { get; set; }
}