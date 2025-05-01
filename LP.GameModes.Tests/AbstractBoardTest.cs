using LP.TestHarness;

namespace LP.GameModes.Tests;

public abstract class AbstractBoardTest<TBoard> where TBoard : IBoard, new() {

    protected TBoard Game;

    [SetUp]
    public void Setup() {
        Game = new TBoard();
    }

    [Test]
    public void TestBiom() {
        Assert.That(Game.GetBiome(0, 1), Is.EqualTo(Biome.Rocky));
    }

    [Test]
    public void TestTileKind() {
        Assert.That(Game.GetTileKind(2, 3), Is.EqualTo(TileKind.Nothing));
    }

    [Test]
    public void TestAddAndGetConstruction() {
        var construction = new TestConstruction();
        Game.AddConstruction(1, 2, construction);

        Assert.That(Game.GetConstruction(1, 2), Is.SameAs(construction));
    }

    [Test]
    public void TestAddConstruction() {
        var construction = new TestConstruction();
        Game.AddConstruction(9, 8, new ConstructionDescriptor("id", () => construction, typeof(TestConstruction)));

        Assert.That(Game.GetConstruction(9, 8), Is.SameAs(construction));
    }

    [Test]
    public void TestFindAllConstructions() {
        var construction = new TestConstruction();
        Game.AddConstruction(5, 6, construction);

        Assert.That(Game.FindAllConstructions().Single(), Is.SameAs(construction));
    }

    [Test]
    public void TestRemoveConstruction() {
        var construction = new TestConstruction();
        Game.AddConstruction(7, 8, construction);
        Game.RemoveConstruction(construction.Id);

        Assert.That(Game.GetConstruction(7, 8), Is.Null);
    }

    [Test]
    public void TestRemoveConstructionByObject() {
        var construction = new TestConstruction();
        Game.AddConstruction(7, 8, construction);
        Game.RemoveConstruction(construction);

        Assert.That(Game.GetConstruction(7, 8), Is.Null);
    }
}