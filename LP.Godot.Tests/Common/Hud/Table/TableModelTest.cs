using Godot;
using LP.GodotGame.Common.Hud.Table;

namespace LP.Godot.Tests.Common.Hud.Table;

[TestFixture]
public class TableModelTest
{
    private TableModel<string> _model = null!;

    [SetUp]
    public void Setup()
    {
        _model = new TableModel<string>();
    }
    
    [Test]
    public void AddElement_IncreasesRowCount()
    {
        _model.AddElement("A");
        _model.AddElement("B");

        Assert.That(_model.RowCount, Is.EqualTo(2));
    }

    [Test]
    public void RemoveElement_DecreasesRowCount()
    {
        _model.AddElement("A");
        _model.AddElement("B");

        _model.RemoveElement("A");

        Assert.That(_model.RowCount, Is.EqualTo(1));
    }

    [Test]
    public void RemoveUnknownElement_DoesNotChangeRowCount()
    {
        _model.AddElement("A");

        _model.RemoveElement("B");

        Assert.That(_model.RowCount, Is.EqualTo(1));
    }

    [Test]
    public void AddColumn_IncreasesColumnCount()
    {
        _model.AddColumn(new ColumnConfig<string>("A", s => s));
        _model.AddColumn(new ColumnConfig<string>("B", s => s));

        Assert.That(_model.ColumnCount, Is.EqualTo(2));
    }

    [Test]
    public void RemoveColumn_DecreasesColumnCount()
    {
        var column = new ColumnConfig<string>("A", s => s);

        _model.AddColumn(column);
        _model.AddColumn(new ColumnConfig<string>("B", s => s));

        _model.RemoveColumn(column);

        Assert.That(_model.ColumnCount, Is.EqualTo(1));
    }

    [Test]
    public void CreateHeaderNode_UsesHeaderRendererAndColumnWidth()
    {
        var renderer = new TestCellRenderer();

        var column = new ColumnConfig<string>("Header", s => s)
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

        var column = new ColumnConfig<string>("Length", s => s.Length)
        {
            Width = 80,
            CellRenderer = renderer,
        };

        _model.AddColumn(column);
        _model.AddElement("Hello");

        _model.CreateCellNode(0, 0);

        Assert.That(renderer.LastCellInfo, Is.EqualTo(new CellInfo(0, 0)));
        Assert.That(renderer.LastValue, Is.EqualTo(5));
    }

    [Test]
    public void AddElement_FiresChangedEvent()
    {
        var eventCount = 0;
        _model.OnChange += (_, _) => eventCount++;

        _model.AddElement("wood");

        Assert.That(eventCount, Is.EqualTo(1));
    }

    [Test]
    public void RemoveElement_FiresChangedEvent()
    {
        _model.AddElement("wood");

        var eventCount = 0;
        _model.OnChange += (_, _) => eventCount++;

        _model.RemoveElement("wood");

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