namespace LP;

public interface IPeop : IHasIdAndCount, IHasInventory, IHasStringify, ISlidable, IHasProperties {
    string TypeId { get; }
    bool AllowPeopsMerge { get; }
}