namespace LP.GameModes.Tests;

public class WorldPositionTest
{
    [Test]
    public void TestUniqueOrdinal() {
        var position = new WorldPosition(3, 4);
        var size = new WorldPosition(1, 2);

        var worldPositions = position.GenerateTilePositions(size).ToArray();
        Assert.That(worldPositions, Has.Length.EqualTo((size.X + 1) * (size.Y + 1)));
        
        Assert.That(worldPositions, Has.Member(new WorldPosition(3, 4)));
        Assert.That(worldPositions, Has.Member(new WorldPosition(4, 4)));
        Assert.That(worldPositions, Has.Member(new WorldPosition(3, 5)));
        Assert.That(worldPositions, Has.Member(new WorldPosition(4, 5)));
        Assert.That(worldPositions, Has.Member(new WorldPosition(3, 6)));
        Assert.That(worldPositions, Has.Member(new WorldPosition(4, 6)));
    }
}