namespace LP;

public record Player : IPlayer {

    public Player(IStorage<IResource>? inventory = null) {
        Inventory = inventory ?? new Storage<IResource>();
    }

    public IStorage<IResource> Inventory { get; }
    public IPlayerSettings Settings { get; init; } = new PlayerSettings();
}