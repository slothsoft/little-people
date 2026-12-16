using GdUnit4;
using Godot;
using LP.GodotGame.Common.Hud.Table;
using static GdUnit4.Assertions;

namespace LP.Godot.IntegrationTests.Common.Hud.Table;

[TestSuite]
[RequireGodotRuntime]
public class TableViewTest
{
    [TestCase]
    public void Model_RecreateTableNodes()
    {
        var runner = ISceneRunner.Load<TableView>(TableView.ResourcePath, true);
        var view = runner.Scene();

        var model = CreateTableModel();
        view.Model = model;

        AssertThat(view.Headers.GetChildCount()).IsEqual(2);
        AssertThat(view.Cells.Columns).IsEqual(2);
        AssertThat(view.Cells.GetChildCount()).IsEqual(2);

        var firstHeader = view.Headers.GetChild<Control>(0);
        AssertThat(firstHeader.CustomMinimumSize.X).IsEqual(120f);
        AssertThat(firstHeader.GetChild<Label>(0).Text).IsEqual("Name");

        var firstCell = view.Cells.GetChild<Control>(0);
        AssertThat(firstCell.CustomMinimumSize.X).IsEqual(120f);
        AssertThat(firstCell.GetChild<Label>(0).Text).IsEqual("Ada");
        AssertThat(view.Cells.GetChild<Control>(1).GetChild<Label>(0).Text).IsEqual("3");

        model.AddElement("Grace");

        AssertThat(view.Cells.GetChildCount()).IsEqual(4);
        AssertThat(view.Cells.GetChild<Control>(2).GetChild<Label>(0).Text).IsEqual("Grace");

        model.RemoveElement("Ada");

        AssertThat(view.Cells.GetChildCount()).IsEqual(2);
        AssertThat(view.Cells.GetChild<Control>(0).GetChild<Label>(0).Text).IsEqual("Grace");
    }

    private static TableModel<string> CreateTableModel()
    {
        var model = new TableModel<string>();
        model.AddColumn(new ColumnConfig<string>("Name", value => value)
        {
            Width = 120,
        });
        model.AddColumn(new ColumnConfig<string>("Length", value => value.Length)
        {
            Width = 48,
        });
        model.AddElement("Ada");
        return model;
    }
}
