namespace LP;

public interface ICanBreathe : IHasState
{
    public const string DefaultState = "breathing";
    /// <summary>
    /// 0 = breathing normally, 100 = suffocating
    /// </summary>
    float Suffocation { get; set; }
}