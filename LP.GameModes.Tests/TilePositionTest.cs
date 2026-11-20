namespace LP.GameModes.Tests;

public class TilePositionTest
{
    [Test]
    public void TestUniqueOrdinal() {
        var position = new TilePosition(3, 4);
        var size = new TilePosition(1, 2);

        var tilePositions = position.GenerateTilePositions(size).ToArray();
        Assert.That(tilePositions, Has.Length.EqualTo((size.X + 1) * (size.Y + 1)));
        
        Assert.That(tilePositions, Has.Member(new TilePosition(3, 4)));
        Assert.That(tilePositions, Has.Member(new TilePosition(4, 4)));
        Assert.That(tilePositions, Has.Member(new TilePosition(3, 5)));
        Assert.That(tilePositions, Has.Member(new TilePosition(4, 5)));
        Assert.That(tilePositions, Has.Member(new TilePosition(3, 6)));
        Assert.That(tilePositions, Has.Member(new TilePosition(4, 6)));
    }
}