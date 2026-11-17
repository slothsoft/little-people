using LP.GameModes.Tumble;
using LP.TestHarness;

namespace LP.GameModes.Tests;

public class TumbleBoardTest : AbstractBoardTest<TumbleBoard, WorldPosition> {
    
    protected override WorldPosition CreatePosition(int x, int y)
    {
        return new WorldPosition(x, y);
    }

    [Test]
    public void TestGetConstructionBetweenTiles() {
        var construction = new TestConstruction();
        Board.AddConstruction(CreatePosition(8, 24), construction);

        Assert.That(Board.GetConstruction(new WorldPosition(8, 24)), Is.SameAs(construction));
        Assert.That(Board.GetConstruction(new WorldPosition(8.5f, 24)), Is.SameAs(construction));
        Assert.That(Board.GetConstruction(new WorldPosition(8, 24.5f)), Is.SameAs(construction));
    }
}