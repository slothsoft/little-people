using Godot;

namespace LP.GodotGame.Common.Hud.Table;

public class StyledCellRenderer : ICellRenderer
{
    public Control Create(CellInfo info, object value)
    {
        var result = new PanelContainer();
        result.ThemeTypeVariation = new StringName(info.GetVariation());
        result.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        result.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        
        var label = new Label();
        label.Text = value.ToString();
        label.ThemeTypeVariation = new StringName(info.GetVariation() + "Label");
        label.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        label.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        
        result.AddChild(label);
        return result;
    }
}