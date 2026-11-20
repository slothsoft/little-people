namespace LP.GameModes;

/// <summary>
/// A basic game implementation that doesn't make assumptions about the
/// board or which mode to play.
/// </summary>
/// <typeparam name="TBoard"></typeparam>
/// <typeparam name="TPosition"></typeparam>
public abstract class AbstractGame<TBoard, TPosition> : IGame<TBoard, TPosition>, IUpdateContext
    where TBoard : IBoard<TPosition>, new()
    where TPosition : IPosition<TPosition>
{

    public TBoard Board { get; }
    public IBoard BaseBoard => Board;
    public IPlayer Player { get; } = new Player();
    public IGameContext GameContext { get; }
    public IEnumerable<IConstruction> GameObjects => Board.FindAllConstructions();

    public AbstractGame(IGameContext gameContext) : this(gameContext, new TBoard())
    {
    }

    public AbstractGame(IGameContext gameContext, TBoard board)
    {
        GameContext = gameContext;
        Board = board;
    }

    public async Task UpdateAsync(float timePassedInSecs)
    {
        await GameObjects.ToArray().UpdateAsync(this, (long)(timePassedInSecs * 1000));
    }

    public ConstructionPlacement CanPlaceAt(WorldPosition position, ConstructionDescriptor descriptor)
    {
        var localPosition = ToLocalPosition(position);
    
        var biome = Board.GetBiome(position.ToTilePosition());
        if (!biome.AllowsPlacement)
        {
            return new ConstructionPlacement(localPosition, false,
                ConstructionPlacement.InvalidReason.WrongBiome);
        }

        var existingConstruction = Board.GetConstruction(localPosition);
        if (existingConstruction is not null)
        {
            return new ConstructionPlacement(localPosition, false,
                ConstructionPlacement.InvalidReason.ConstructionInWay);
        }

        return new ConstructionPlacement(localPosition);
    }

    protected abstract TPosition ToLocalPosition(WorldPosition position);

    public void PlaceAt(IPosition position, ConstructionDescriptor descriptor)
    {
        var newConstruction = descriptor.Factory();
        var localPosition = ToLocalPosition(position.ToWorldPosition());
        Board.AddConstruction(localPosition, newConstruction);
    }
}