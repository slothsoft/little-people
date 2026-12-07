using Godot;
using LP.GodotGame.Common.Hud.Table;
using LP.GodotGame.ResourceVisuals;

namespace LP.Godot.Tests.ResourceVisuals;

[TestFixture]
public class StorageTableModelTest
{
    private IStorage<Resource> _storage = null!;
    private StorageTableModel<Resource> _model = null!;

    [SetUp]
    public void Setup()
    {
        _storage = new Storage<Resource>();
        _model = new StorageTableModel<Resource>(_storage);
    }
    
    [Test]
    public void AddElement_IncreasesRowCount()
    {
        _storage.Add(new Resource("A"));
        _storage.Add(new Resource("B"));

        Assert.That(_model.RowCount, Is.EqualTo(2));
    }

    [Test]
    public void RemoveElement_DecreasesRowCount()
    {
        _storage.Add(new Resource("A"));
        _storage.Add(new Resource("B"));

        _storage.Remove(new Resource("A"));

        Assert.That(_model.RowCount, Is.EqualTo(1));
    }

    [Test]
    public void RemoveUnknownElement_DoesNotChangeRowCount()
    {
        _storage.Add(new Resource("A"));

        _storage.Remove(new Resource("B"));

        Assert.That(_model.RowCount, Is.EqualTo(1));
    }

    [Test]
    public void AddColumn_IncreasesColumnCount()
    {
        _model.AddColumn(new ColumnConfig<Resource>("A", s => s));
        _model.AddColumn(new ColumnConfig<Resource>("B", s => s));

        Assert.That(_model.ColumnCount, Is.EqualTo(2));
    }

    [Test]
    public void RemoveColumn_DecreasesColumnCount()
    {
        var column = new ColumnConfig<Resource>("A", s => s);

        _model.AddColumn(column);
        _model.AddColumn(new ColumnConfig<Resource>("B", s => s));

        _model.RemoveColumn(column);

        Assert.That(_model.ColumnCount, Is.EqualTo(1));
    }

    [Test]
    public void CreateHeaderNode_UsesHeaderRendererAndColumnWidth()
    {
        var renderer = new TestCellRenderer();

        var column = new ColumnConfig<Resource>("Header", s => s)
        {
            Width = 120,
            HeaderRenderer = renderer,
        };

        _model.AddColumn(column);

        _model.CreateHeaderNode(0);

        Assert.That(renderer.LastCellInfo, Is.EqualTo(new CellInfo(0)));
    }

    [Test]
    public void CreateCellNode_UsesGetterRendererAndColumnWidth()
    {
        var renderer = new TestCellRenderer();

        var column = new ColumnConfig<Resource>("Length", s => s.Id.Length)
        {
            Width = 80,
            CellRenderer = renderer,
        };

        _model.AddColumn(column);
        _storage.Add(new Resource("Hello"));

        _model.CreateCellNode(0, 0);

        Assert.That(renderer.LastCellInfo, Is.EqualTo(new CellInfo(0, 0)));
        Assert.That(renderer.LastValue, Is.EqualTo(5));
    }

    [Test]
    public void AddElement_FiresChangedEvent()
    {
        var eventCount = 0;
        _model.OnChange += (_, _) => eventCount++;

        _storage.Add(new Resource("wood"));

        Assert.That(eventCount, Is.EqualTo(1));
    }

    [Test]
    public void RemoveElement_FiresChangedEvent()
    {
        _storage.Add(new Resource("wood"));

        var eventCount = 0;
        _model.OnChange += (_, _) => eventCount++;

        _storage.Remove(new Resource("wood"));

        Assert.That(eventCount, Is.EqualTo(1));
    }
    
    private class TestCellRenderer : ICellRenderer
    {
        public CellInfo? LastCellInfo { get; private set; }
        public object? LastValue { get; private set; }

        public Control Create(CellInfo info, object value)
        {
            LastCellInfo = info;
            LastValue = value;
            return null!; // we cannot construct Controls in test
        }
    }
}