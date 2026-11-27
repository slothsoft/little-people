namespace LP;

public interface IPeop : IHasIdAndCount, IHasInventory, IHasStringify, ISlidable {
    string TypeId { get; }
    bool AllowPeopsMerge { get; }
}