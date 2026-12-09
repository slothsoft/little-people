using LP.GameModes.Classic;

namespace LP.GameModes.Tests;

public class ClassicGameTest() : AbstractGameTest<ClassicGame, ClassicBoard, TilePosition>((c, s) => new ClassicGame(c)
{
    Player = new Player
    {
        Settings = s
    }
})
{
    protected override TilePosition CreatePosition(int x, int y)
    {
        return new TilePosition(x, y);
    }

    [Test]
    public void TestCanPlaceAt_Snap()
    {
        Game.Board.Biomes[new TilePosition(2, 3)] = Biome.Grassy;
        Game.Player.Inventory.Add(new Resource(ResourceIds.IdLog, 10));

        var placement = Game.CanPlaceAt(new WorldPosition(2.3f, 3.3f), CreateTestConstruction());

        Assert.Multiple(() =>
        {
            Assert.That(placement.Valid, Is.EqualTo(true));
            Assert.That(placement.InvalidBecause, Is.EqualTo(PlacementResult.InvalidReason.Unknown));
            Assert.That(placement.Position, Is.EqualTo(new TilePosition(2, 3)));
        });
    }
}