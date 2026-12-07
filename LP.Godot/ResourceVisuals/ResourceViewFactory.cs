using Godot;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Common;

namespace LP.GodotGame.ResourceVisuals;

public class ResourceViewFactory(IGame game, Node2D resourceContainer)
{
    public IEnumerable<ResourceView> CreateResourcesAsViews(IEnumerable<IResource> resources, Vector2 position)
    {
        var packedScene = GD.Load<PackedScene>("res://ResourceVisuals/ResourceView.tscn");
        foreach (var resource in resources)
        {
            yield return CreateResourceAsView(packedScene, resource, position);
        }
    }
    
    public ResourceView CreateResourceAsView(IResource resource, Vector2 position)
    {
        var packedScene = GD.Load<PackedScene>("res://ResourceVisuals/ResourceView.tscn");
        return CreateResourceAsView(packedScene, resource, position);
    }
    
    private ResourceView CreateResourceAsView(PackedScene packedScene, IResource resource, Vector2 position)
    {
        var resourceView = packedScene.Instantiate<ResourceView>();
        resourceContainer.AddChild(resourceView);
        resourceView.Initialize(game.GameContext, resource);
        resourceView.DestroyIfFallsBelow(() => game.BaseBoard.CalculateMaxY() * BoardView.TileDisplaySize.Y);
        resourceView.OnDestroy += _ =>
        {
            GD.Print($"Removed resource view {resource.Id}");
        };
        // move from top left to center of the construction
        resourceView.Position = position;

        return resourceView;
    }
}