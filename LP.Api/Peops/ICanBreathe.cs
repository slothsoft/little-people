namespace LP;

public interface ICanBreathe : IHasState
{
    /// <summary>
    /// 0 = breathing normally, 100 = suffocating
    /// </summary>
    float Suffocation { get; set; }
}