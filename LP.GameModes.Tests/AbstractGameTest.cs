using LP.TestHarness;

namespace LP.GameModes.Tests;

public abstract class AbstractGameTest<TGame, TBoard, TPosition>(Func<IGameContext, TGame> gameContextConstructor)
    where TGame : IGame<TBoard, TPosition>
    where TBoard : AbstractBoard<TPosition>
    where TPosition : IPosition<TPosition>
{
    protected TGame Game;

    [SetUp]
    public void Setup()
    {
        Game = gameContextConstructor(new TestGameContext());
    }

    [Test]
    public void TestBoard() {
        Assert.That(Game.Board, Is.Not.Null);
        Assert.That(Game.Board.GetType(), Is.EqualTo(typeof(TBoard)));
    }

    [Test]
    public void TestUpdate() {
        var wasUpdated = new[] {false};
        var construction = new TestConstruction(updateMethod: (_, __) => wasUpdated[0] = true);
        Game.Board.AddConstruction(CreatePosition(0, 0), construction);

        Assert.That(wasUpdated[0], Is.False);
        Game.Update(1);
        Assert.That(wasUpdated[0], Is.True);
    }

    protected abstract TPosition CreatePosition(int x, int y);
    
    [Test]
    public async Task TestUpdateAsync() {
        var wasUpdated = new[] {false};
        var construction = new TestConstruction(updateMethod: (_, __) => wasUpdated[0] = true);
        Game.Board.AddConstruction(CreatePosition(1, 1), construction);

        Assert.That(wasUpdated[0], Is.False);
        await Game.UpdateAsync(1);
        Assert.That(wasUpdated[0], Is.True);
    }
    
    [Test]
    public void TestCanPlaceAt_Valid() {
        Game.Board.Biomes[new TilePosition(0, 0)] = Biome.Grassy;
        var placement = Game.CanPlaceAt(new WorldPosition(), ConstructionDescriptor.OfType<TestConstruction>());

        Assert.Multiple(() =>
        {
            Assert.That(placement.Valid, Is.EqualTo(true));
            Assert.That(placement.InvalidBecause, Is.EqualTo(ConstructionPlacement.InvalidReason.Unknown));
        });
    }
    
    [Test]
    public void TestCanPlaceAt_InValidBecauseConstruction() {
        Game.Board.Biomes[new TilePosition(2, 3)] = Biome.Grassy;
        Game.Board.AddConstruction(CreatePosition(2, 3), new TestConstruction());
        
        var placement = Game.CanPlaceAt(new WorldPosition(2.3f, 3.3f), ConstructionDescriptor.OfType<TestConstruction>());

        Assert.Multiple(() =>
        {
            Assert.That(placement.Valid, Is.EqualTo(false));
            Assert.That(placement.InvalidBecause, Is.EqualTo(ConstructionPlacement.InvalidReason.ConstructionInWay));
        });
    }
    
    
    [Test]
    public void TestCanPlaceAt_InValidBecauseOfBiome()
    {
        Game.Board.Biomes[new TilePosition(2, 3)] = Biome.Air;
        
        var placement = Game.CanPlaceAt(new WorldPosition(2.3f, 3.3f), ConstructionDescriptor.OfType<TestConstruction>());

        Assert.Multiple(() =>
        {
            Assert.That(placement.Valid, Is.EqualTo(false));
            Assert.That(placement.InvalidBecause, Is.EqualTo(ConstructionPlacement.InvalidReason.WrongBiome));
        });
    }
}