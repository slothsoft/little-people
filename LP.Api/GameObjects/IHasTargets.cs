namespace LP;

public interface IHasTargets : IConstruction {
    IEnumerable<IConstruction> Targets { get; }
}