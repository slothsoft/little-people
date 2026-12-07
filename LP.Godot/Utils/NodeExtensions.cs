using Godot;

namespace LP.GodotGame.Utils;

public static class NodeExtensions
{
    public static void ClearChildren(this Node node)
    {
        foreach (var child in node.GetChildren())
        {
            node.RemoveChild(child);
            child.QueueFree();
        }
    }
}