using Godot;

namespace LP.GodotGame.Common.Hud.Table;

public class HeaderRenderer : ICellRenderer
{
    public Control Create(object value)
    {
        var result = new Label();
        result.Text = value.ToString();
        result.LabelSettings ??= new LabelSettings();
        result.LabelSettings.FontColor = Colors.Aqua;
        return result;
    }
}