namespace LP;

public interface IPeop : IHasIdAndCount, IHasInventory, IHasStringify, ISlidable, IHasProperties, IGameObject {
    string TypeId { get; }
}