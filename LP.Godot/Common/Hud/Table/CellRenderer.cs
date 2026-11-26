using Godot;

namespace LP.GodotGame.Common.Hud.Table;

public class CellRenderer : ICellRenderer
{
    public Control Create(object value)
    {
        var result = new Label();
        result.Text = value.ToString();
        return result;
    }
}