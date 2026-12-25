using Godot;

namespace LP.GodotGame.Utils;

public static class GodotUtils
{
    public static TType? LoadOptionalResource<TType>(string path) where TType : Godot.Resource
    {
        return ResourceLoader.Exists(path)
            ? GD.Load<TType>(path)
            : null;
    }
}