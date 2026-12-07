using LP.TestHarness;

namespace LP.GameModes.Tests;

public abstract class AbstractBoardTest<TBoard, TPosition> 
    where TBoard : IBoard, new() 
    where TPosition : IPosition
{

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
        Board.AddConstruction(position, new ConstructionDescriptor("id", () => construction, new ResourceCost(new Dictionary<string, int>()), typeof(TestConstruction)));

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
    
    [Test]
    public void TestChangeEvent_ConstructionAdded()
    {
        BoardChangeEvent? changeEvent = null;
        Board.OnChange += e => changeEvent = e;

        var construction = new TestConstruction();
        var position = CreatePosition(2, 3);

        Board.AddConstruction(position, construction);

        Assert.That(changeEvent, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(changeEvent.Type, Is.EqualTo(BoardChangeType.ConstructionAdded));
            Assert.That(changeEvent.Position, Is.EqualTo(position));
            Assert.That(changeEvent.Board, Is.EqualTo(Board));
        });
    }
    
    [Test]
    public void TestChangeEvent_ConstructionRemoved()
    {
        var construction = new TestConstruction();
        var position = CreatePosition(2, 3);
        Board.AddConstruction(position, construction);
        
        BoardChangeEvent? changeEvent = null;
        Board.OnChange += e => changeEvent = e;

        Board.RemoveConstruction(construction);

        Assert.That(changeEvent, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(changeEvent.Type, Is.EqualTo(BoardChangeType.ConstructionRemoved));
            Assert.That(changeEvent.Position, Is.EqualTo(position));
            Assert.That(changeEvent.Board, Is.EqualTo(Board));
        });
    }
}