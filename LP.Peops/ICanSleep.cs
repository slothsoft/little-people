namespace LP.Peops;

public interface ICanSleep : IHasState
{
    /// <summary>
    /// 0 = not sleepy, 100 = max fatigue
    /// </summary>
    float Fatigue { get; set; }
}