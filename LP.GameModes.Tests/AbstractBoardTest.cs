using LP.TestHarness;

namespace LP.GameModes.Tests;

public abstract class AbstractBoardTest<TBoard, TPosition> where TBoard : IBoard<TPosition>, new() {

    protected TBoard Board;

    [SetUp]
    public void Setup() {
        Board = new TBoard();
    }

    [Test]
    public void TestBiome() {
        Assert.That(Board.GetBiome(0, 1), Is.EqualTo(Biome.Air));
    }

    [Test]
    public void TestTileKind() {
        Assert.That(Board.GetTileKind(2, 3), Is.EqualTo(TileKind.Nothing));
    }

    [Test]
    public void TestAddAndGetConstruction() {
        var construction = new TestConstruction();
        var position = CreatePosition(1, 2);
        Board.AddConstruction(position, construction);

        Assert.That(Board.GetConstruction(position), Is.SameAs(construction));
    }
    
    protected abstract TPosition CreatePosition(int x, int y);

    [Test]
    public void TestAddConstruction() {
        var construction = new TestConstruction();
        var position = CreatePosition(9, 8);
        Board.AddConstruction(position, new ConstructionDescriptor("id", () => construction, typeof(TestConstruction)));

        Assert.That(Board.GetConstruction(position), Is.SameAs(construction));
    }

    [Test]
    public void TestFindAllConstructions() {
        var construction = new TestConstruction();
        var position = CreatePosition(5, 6);
        Board.AddConstruction(position, construction);

        Assert.That(Board.FindAllConstructions().Single(), Is.SameAs(construction));
    }

    [Test]
    public void TestRemoveConstruction() {
        var construction = new TestConstruction();
        var position = CreatePosition(7, 8);
        Board.AddConstruction(position, construction);
        Board.RemoveConstruction(construction.Id);

        Assert.That(Board.GetConstruction(position), Is.Null);
    }

    [Test]
    public void TestRemoveConstructionByObject() {
        var construction = new TestConstruction();
        var position = CreatePosition(7, 8);
        Board.AddConstruction(position, construction);
        Board.RemoveConstruction(construction);

        Assert.That(Board.GetConstruction(position), Is.Null);
    }
}