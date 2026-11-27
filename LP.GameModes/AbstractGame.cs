namespace LP.GameModes;

/// <summary>
/// A basic game implementation that doesn't make assumptions about the
/// board or which mode to play.
/// </summary>
/// <typeparam name="TBoard"></typeparam>
public abstract class AbstractGame<TBoard> : IGame<TBoard>, IUpdateContext
    where TBoard : IBoard, new()
{

    public TBoard Board { get; }
    public IBoard BaseBoard => Board;
    public IPlayer Player { get; } = new Player();
    public IGameContext GameContext { get; }
    public IEnumerable<IConstruction> GameObjects => Board.FindAllConstructions();
    
    public abstract bool AllowPeopsMerge { get; }
    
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

    public ConstructionPlacement CanPlaceAt(IPosition position, ConstructionDescriptor descriptor)
    {
        var localPosition = ToLocalPosition(position);
        var tilePosition = position.ToTilePosition();
        var biome = Board.GetBiome(tilePosition);
        if (!biome.AllowsPlacement)
        {
            return new ConstructionPlacement(localPosition, false, ConstructionPlacement.InvalidReason.WrongBiome);
        }

        var existingConstruction = Board.GetConstruction(localPosition);
        if (existingConstruction is not null)
        {
            return new ConstructionPlacement(localPosition, false, ConstructionPlacement.InvalidReason.ConstructionInWay);
        }

        return new ConstructionPlacement(localPosition);
    }

    protected abstract IPosition ToLocalPosition(IPosition position);

    public void PlaceAt(IPosition position, ConstructionDescriptor descriptor)
    {
        var newConstruction = descriptor.Factory();
        Board.AddConstruction(position, newConstruction);
    }
}