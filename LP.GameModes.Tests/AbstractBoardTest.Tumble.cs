using LP.GameModes.Tumble;
using LP.TestHarness;

namespace LP.GameModes.Tests;

public class TumbleBoardTest : AbstractBoardTest<TumbleBoard> {

    [Test]
    public void TestGetConstructionBetweenTiles() {
        var construction = new TestConstruction();
        Game.AddConstruction(8, 24, construction);

        Assert.That(Game.GetConstruction(8, 24), Is.SameAs(construction));
        Assert.That(Game.GetConstruction(23, 39), Is.SameAs(construction));
        Assert.That(Game.GetConstruction(24, 40), Is.SameAs(construction));
    }
}