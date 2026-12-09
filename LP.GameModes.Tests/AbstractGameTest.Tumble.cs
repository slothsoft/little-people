using LP.GameModes.Tumble;

namespace LP.GameModes.Tests;

public class TumbleGameTest() : AbstractGameTest<TumbleGame, TumbleBoard, WorldPosition>((c, s) => new TumbleGame(c)
{
    Player = new Player
    {
        Settings = s
    }
})
{
    protected override WorldPosition CreatePosition(int x, int y)
    {
        return new WorldPosition(x, y);
    }

    [Test]
    public void TestCanPlaceAt_DoNotSnap()
    {
        Game.Board.Biomes[new TilePosition(2, 3)] = Biome.Grassy;
        Game.Player.Inventory.Add(new Resource(ResourceIds.IdLog, 10));

        var placement = Game.CanPlaceAt(new WorldPosition(2.3f, 3.3f), CreateTestConstruction());

        Assert.Multiple(() =>
        {
            Assert.That(placement.Valid, Is.EqualTo(true));
            Assert.That(placement.InvalidBecause, Is.EqualTo(PlacementResult.InvalidReason.Unknown));
            Assert.That(placement.Position, Is.EqualTo(new WorldPosition(2.3f, 3.3f)));
        });
    }
}