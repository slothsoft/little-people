using Godot;
using LP.GodotGame.Common.Hud.Table;

namespace LP.Godot.Tests.Common.Hud.Table;

[TestFixture]
public class TableModelTest
{
    [Test]
    public void AddElement_IncreasesRowCount()
    {
        var model = new TableModel<string>();

        model.AddElement("A");
        model.AddElement("B");

        Assert.That(model.RowCount, Is.EqualTo(2));
    }

    [Test]
    public void RemoveElement_DecreasesRowCount()
    {
        var model = new TableModel<string>();
        model.AddElement("A");
        model.AddElement("B");

        model.RemoveElement("A");

        Assert.That(model.RowCount, Is.EqualTo(1));
    }

    [Test]
    public void RemoveUnknownElement_DoesNotChangeRowCount()
    {
        var model = new TableModel<string>();
        model.AddElement("A");

        model.RemoveElement("B");

        Assert.That(model.RowCount, Is.EqualTo(1));
    }

    [Test]
    public void AddColumn_IncreasesColumnCount()
    {
        var model = new TableModel<string>();

        model.AddColumn(new ColumnConfig<string>("A", s => s));
        model.AddColumn(new ColumnConfig<string>("B", s => s));

        Assert.That(model.ColumnCount, Is.EqualTo(2));
    }

    [Test]
    public void RemoveColumn_DecreasesColumnCount()
    {
        var model = new TableModel<string>();
        var column = new ColumnConfig<string>("A", s => s);

        model.AddColumn(column);
        model.AddColumn(new ColumnConfig<string>("B", s => s));

        model.RemoveColumn(column);

        Assert.That(model.ColumnCount, Is.EqualTo(1));
    }

    [Test]
    public void CreateHeaderNode_UsesHeaderRendererAndColumnWidth()
    {
        var model = new TableModel<string>();
        var renderer = new TestCellRenderer();

        var column = new ColumnConfig<string>("Header", s => s)
        {
            Width = 120,
            HeaderRenderer = renderer,
        };

        model.AddColumn(column);

        model.CreateHeaderNode(0);

        Assert.That(renderer.LastCellInfo, Is.EqualTo(new CellInfo(0)));
    }

    [Test]
    public void CreateCellNode_UsesGetterRendererAndColumnWidth()
    {
        var model = new TableModel<string>();
        var renderer = new TestCellRenderer();

        var column = new ColumnConfig<string>("Length", s => s.Length)
        {
            Width = 80,
            CellRenderer = renderer,
        };

        model.AddColumn(column);
        model.AddElement("Hello");

        model.CreateCellNode(0, 0);

        Assert.That(renderer.LastCellInfo, Is.EqualTo(new CellInfo(0, 0)));
        Assert.That(renderer.LastValue, Is.EqualTo(5));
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