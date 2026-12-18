using LP.TestHarness;

namespace LP.GameModes.Tests;

public abstract class AbstractGameTest<TGame, TBoard, TPosition>(Func<IGameContext, IPlayerSettings, TGame> gameContextConstructor)
    where TGame : IGame<TBoard>
    where TBoard : AbstractBoard
    where TPosition : IPosition
{
    protected TGame Game;

    [SetUp]
    public void Setup()
    {
        Game = gameContextConstructor(new TestGameContext(), new PlayerSettings
        {
            Sandbox = false,
        });
    }

    [Test]
    public void TestBoard() {
        Assert.That(Game.Board, Is.Not.Null);
        Assert.That(Game.Board.GetType(), Is.EqualTo(typeof(TBoard)));
    }

    [Test]
    public void TestUpdate() {
        var wasUpdated = new[] {false};
        var construction = new TestConstruction(updateMethod: (_, _) => wasUpdated[0] = true);
        Game.Board.AddConstruction(CreatePosition(0, 0), construction);

        Assert.That(wasUpdated[0], Is.False);
        Game.Update(1);
        Assert.That(wasUpdated[0], Is.True);
    }

    protected abstract TPosition CreatePosition(int x, int y);
    
    [Test]
    public async Task TestUpdateAsync() {
        var wasUpdated = new[] {false};
        var construction = new TestConstruction(updateMethod: (_, _) => wasUpdated[0] = true);
        Game.Board.AddConstruction(CreatePosition(1, 1), construction);

        Assert.That(wasUpdated[0], Is.False);
        await Game.UpdateAsync(1);
        Assert.That(wasUpdated[0], Is.True);
    }
    
    [Test]
    public void TestCanPlaceAt_Valid() {
        Game.Board.Biomes[new TilePosition(0, 0)] = Biome.Grassy;
        Game.Player.Inventory.Add(new Resource(ResourceIds.IdLog, 10));
        
        var placement = Game.CanPlaceAt(new WorldPosition(), CreateTestConstruction());

        Assert.Multiple(() =>
        {
            Assert.That(placement.Valid, Is.EqualTo(true));
            Assert.That(placement.InvalidBecause, Is.EqualTo(PlacementResult.InvalidReason.Unknown));
        });
    }

    protected static ConstructionDescriptor CreateTestConstruction()
    {
        return ConstructionDescriptor.OfType<TestConstruction>(new Dictionary<string, int>
        {
            { ResourceIds.IdLog, 1 },
        });
    }

    [Test]
    public void TestCanPlaceAt_InValidBecauseConstruction() {
        Game.Board.Biomes[new TilePosition(2, 3)] = Biome.Grassy;
        Game.Board.AddConstruction(CreatePosition(2, 3), new TestConstruction());
        Game.Player.Inventory.Add(new Resource(ResourceIds.IdLog, 10));
        
        var placement = Game.CanPlaceAt(new WorldPosition(2.3f, 3.3f), CreateTestConstruction());

        Assert.Multiple(() =>
        {
            Assert.That(placement.Valid, Is.EqualTo(false));
            Assert.That(placement.InvalidBecause, Is.EqualTo(PlacementResult.InvalidReason.ConstructionInWay));
        });
    }
    
    [Test]
    public void TestCanPlaceAt_InValidBecauseOfBiome()
    {
        Game.Board.Biomes[new TilePosition(2, 3)] = Biome.Air;
        Game.Player.Inventory.Add(new Resource(ResourceIds.IdLog, 10));
        
        var placement = Game.CanPlaceAt(new WorldPosition(2.3f, 3.3f), CreateTestConstruction());

        Assert.Multiple(() =>
        {
            Assert.That(placement.Valid, Is.EqualTo(false));
            Assert.That(placement.InvalidBecause, Is.EqualTo(PlacementResult.InvalidReason.WrongBiome));
        });
    }
    
    [Test]
    public void TestCanPlaceAt_InValidBecauseOfKind()
    {
        Game.Board.Biomes[new TilePosition(2, 3)] = Biome.Grassy;
        Game.Player.Inventory.Add(new Resource(ResourceIds.IdLog, 10));

        var descriptor = CreateTestConstruction();
        descriptor.AllowedTileKinds = [TileKind.RockySpot];
        var placement = Game.CanPlaceAt(new WorldPosition(2.3f, 3.3f), descriptor);

        Assert.Multiple(() =>
        {
            Assert.That(placement.Valid, Is.EqualTo(false));
            Assert.That(placement.InvalidBecause, Is.EqualTo(PlacementResult.InvalidReason.WrongKind));
        });
    }
    
    [Test]
    public void TestCanPlaceAt_InValidBecauseUnplaceable() {
        Game.Board.Biomes[new TilePosition(0, 0)] = Biome.Grassy;
        Game.Player.Inventory.Add(new Resource(ResourceIds.IdLog, 10));
        
        var placement = Game.CanPlaceAt(new WorldPosition(2.3f, 3.3f), ConstructionDescriptor.OfType<TestConstruction>(new Dictionary<string, int>()));

        Assert.Multiple(() =>
        {
            Assert.That(placement.Valid, Is.EqualTo(false));
            Assert.That(placement.InvalidBecause, Is.EqualTo(PlacementResult.InvalidReason.Unplaceable));
        });
    }
    
    [Test]
    public void TestCanPlaceAt_InValidBecauseMissingResources()
    {
        Game.Board.Biomes[new TilePosition(2, 3)] = Biome.Grassy;
        
        var placement = Game.CanPlaceAt(new WorldPosition(2.3f, 3.3f), CreateTestConstruction());

        Assert.Multiple(() =>
        {
            Assert.That(placement.Valid, Is.EqualTo(false), placement.InvalidBecause.ToString());
            Assert.That(placement.InvalidBecause, Is.EqualTo(PlacementResult.InvalidReason.MissingResources));
        });
    }
}