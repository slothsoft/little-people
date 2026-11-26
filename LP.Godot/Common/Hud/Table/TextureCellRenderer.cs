using Godot;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Utils;

namespace LP.GodotGame.Common.Hud.Table;

public class TextureCellRenderer: ICellRenderer
{
    public Rect2? Region { get; set; }
    
    public Control Create(CellInfo info, object value)
    {
        var result = new PanelContainer();
        result.ThemeTypeVariation = new StringName(info.GetVariation());
        result.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        result.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        
        var sprite = new Sprite2D();
        sprite.Texture = (Texture2D) value;
        sprite.Centered = false;

        if (Region is not null)
        {
            sprite.RegionEnabled = true;
            sprite.RegionRect = Region.Value;
        }
        
        sprite.SetScaleToTargetSize(BoardView.ResourceDisplaySize.ToVector2());
        sprite.Position = BoardView.ResourceDisplaySize.ToVector2() / 2;
        
        result.AddChild(sprite);
        return result;
    }
}