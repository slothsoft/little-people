using Godot;

namespace LP.GodotGame.Common.Hud.Table;

public interface ICellRenderer
{
        
    Control Create(CellInfo info, object value);
}