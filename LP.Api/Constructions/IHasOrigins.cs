namespace LP;

public interface IHasOrigins : IConstruction {
    IEnumerable<IConstruction> Origins { get; }
}