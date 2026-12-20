namespace LP.Peops;

public interface ICanEat : IHasState
{
    /// <summary>
    /// 0 = not hungry, 100 = max hunger
    /// </summary>
    float Hunger { get; set; }
}