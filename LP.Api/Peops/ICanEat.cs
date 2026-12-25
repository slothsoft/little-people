namespace LP;

public interface ICanEat : IHasState
{
    public const string DefaultState = "eating";
    
    /// <summary>
    /// 0 = not hungry, 100 = max hunger
    /// </summary>
    float Hunger { get; set; }
}