using Godot;

namespace LP.GodotGame.Common.Hud.Table;

public interface ITableModel
{
    public event EventHandler<ChangedEvent>? OnChange;
    
    int RowCount { get; }
    int ColumnCount { get; }

    Control CreateHeaderNode(int column);
    Control CreateCellNode(int row, int column);
}