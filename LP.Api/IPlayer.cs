namespace LP;

public interface IPlayer : IHasInventory {
    IPlayerSettings Settings { get; }
}