using System.Drawing;
using Godot;
using LP.GameModes;

namespace LP.GodotGame.Utils;

public static class RectangleExtensions
{
    public static Rect2 ToRect2(this Rectangle rect)
    {
        return new Rect2(
            rect.X,
            rect.Y,
            rect.Width,
            rect.Height
        );
    }
    
    public static Vector2 ToVector2(this TilePosition position)
    {
        return new Vector2(position.X, position.Y);
    }
    
    public static Vector2 ToVector2(this WorldPosition position)
    {
        return new Vector2(position.X, position.Y);
    }
}