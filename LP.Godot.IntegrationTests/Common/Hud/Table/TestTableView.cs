using LP.GodotGame.Common.Hud.Table;

namespace LP.Godot.IntegrationTests.Common.Hud.Table;

public partial class TestTableView : TableView
{
    public void InitializeModel(ITableModel model)
    {
        Initialize(model);
    }
}
