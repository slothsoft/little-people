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
    public void Initialize_CreatesHeadersAndCells_AndRefreshesWhenModelChanges()
    {
        var runner = ISceneRunner.Load<TestTableView>(
            "res://Common/Hud/Table/TestTableView.tscn",
            true
        );
        var view = runner.Scene();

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

        view.InitializeModel(model);

        var headers = view.GetNode<HBoxContainer>("TwoRows/Headers");
        var cells = view.GetNode<GridContainer>("TwoRows/Data/Cells");

        AssertThat(headers.GetChildCount()).IsEqual(2);
        AssertThat(cells.Columns).IsEqual(2);
        AssertThat(cells.GetChildCount()).IsEqual(2);

        var firstHeader = headers.GetChild<Control>(0);
        AssertThat(firstHeader.CustomMinimumSize.X).IsEqual(120f);
        AssertThat(firstHeader.GetChild<Label>(0).Text).IsEqual("Name");

        var firstCell = cells.GetChild<Control>(0);
        AssertThat(firstCell.CustomMinimumSize.X).IsEqual(120f);
        AssertThat(firstCell.GetChild<Label>(0).Text).IsEqual("Ada");
        AssertThat(cells.GetChild<Control>(1).GetChild<Label>(0).Text).IsEqual("3");

        model.AddElement("Grace");

        AssertThat(cells.GetChildCount()).IsEqual(4);
        AssertThat(cells.GetChild<Control>(2).GetChild<Label>(0).Text).IsEqual("Grace");

        model.RemoveElement("Ada");

        AssertThat(cells.GetChildCount()).IsEqual(2);
        AssertThat(cells.GetChild<Control>(0).GetChild<Label>(0).Text).IsEqual("Grace");
    }
}
