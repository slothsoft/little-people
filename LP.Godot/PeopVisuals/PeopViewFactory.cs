using Godot;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Common;

namespace LP.GodotGame.PeopVisuals;

public class PeopViewFactory(IGame game, Node2D peopleContainer)
{
    private readonly IDictionary<string, PeopView> _peopleViews = new Dictionary<string, PeopView>();
    
    public IEnumerable<PeopView> CreatePeopleAsViews(IEnumerable<IPeop> people, Vector2 position)
    {
        var packedScene = GD.Load<PackedScene>("res://PeopVisuals/PeopView.tscn");
        foreach (var peop in people.Where(p => !_peopleViews.ContainsKey(p.Id)))
        {
            yield return CreatePeopAsView(packedScene, peop, position);
        }
    }
    
    public PeopView CreatePeopAsView(IPeop peop, Vector2 position)
    {
        var packedScene = GD.Load<PackedScene>("res://PeopVisuals/PeopView.tscn");
        return CreatePeopAsView(packedScene, peop, position);
    }

    private PeopView CreatePeopAsView(PackedScene packedScene, IPeop peop, Vector2 position)
    {
        var peopView = packedScene.Instantiate<PeopView>();
        peopleContainer.AddChild(peopView);
        peopView.Initialize(game.GameContext, peop);
        peopView.DestroyIfFallsBelow(() => game.BaseBoard.CalculateMaxY() * BoardView.TileDisplaySize.Y);
        peopView.OnDestroy += _ =>
        {
            _peopleViews.Remove(peop.Id);
            GD.Print($"Removed people view {peop.Id}");
        };
        peopView.Position = position;
        _peopleViews.Add(peop.Id, peopView);

        return peopView;
    }
}