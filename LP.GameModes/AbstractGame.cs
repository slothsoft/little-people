using LP.Utils;

namespace LP.GameModes;

/// <summary>
/// A basic game implementation that doesn't make assumptions about the
/// board or which mode to play.
/// </summary>
/// <typeparam name="TBoard"></typeparam>
public abstract class AbstractGame<TBoard> : IGame<TBoard>, IUpdateContext
    where TBoard : IBoard, new()
{
    public ILogger Logger  => GameContext.Logger;
    public TBoard Board { get; }
    public IBoard BaseBoard => Board;
    public IPlayer Player { get; init; } = new Player();
    public IGameContext GameContext { get; }
    public IEnumerable<IConstruction> GameObjects => Board.FindAllConstructions();
    public IGameSettings GameSettings { get; }
    
    public AbstractGame(IGameContext gameContext) : this(gameContext, new TBoard(), new GameSettings())
    {
    }

    public AbstractGame(IGameContext gameContext, TBoard board, IGameSettings gameSettings)
    {
        GameContext = gameContext;
        Board = board;
        GameSettings = gameSettings;

        Player.Inventory.Add(new Resource(ResourceIds.IdLog, 20));
        Player.Inventory.Add(new Resource(ResourceIds.IdStone, 20));
    }

    public async Task UpdateAsync(float timePassedInSecs)
    {
        await GameObjects.ToArray().UpdateAsync(this, (long)(timePassedInSecs * 1000));
    }

    public PlacementResult CanPlaceAt(IPosition position, ConstructionDescriptor descriptor)
    {
        var localPosition = ToLocalPosition(position);
        var tilePosition = position.ToTilePosition();
        if (!descriptor.ResourceCosts.CanBuild(Board.FindAllConstructions()))
        {
            return new PlacementResult(localPosition, false, PlacementResult.InvalidReason.Unplaceable);
        }
        
        var biome = Board.GetBiome(tilePosition);
        if (!biome.AllowsPlacement)
        {
            return new PlacementResult(localPosition, false, PlacementResult.InvalidReason.WrongBiome);
        }
        
        var kind = Board.GetTileKind(tilePosition);
        if (!descriptor.AllowedTileKinds.Contains(kind))
        {
            return new PlacementResult(localPosition, false, PlacementResult.InvalidReason.WrongKind);
        }

        var existingConstruction = Board.GetConstruction(localPosition);
        if (existingConstruction is not null)
        {
            return new PlacementResult(localPosition, false, PlacementResult.InvalidReason.ConstructionInWay);
        }

        var resourceCosts = GetBuyCosts(descriptor).CalculateResourceCosts(Board.FindAllConstructions());
        if (!CanPay(resourceCosts))
        {
            return new PlacementResult(localPosition, false, PlacementResult.InvalidReason.MissingResources);
        }
        
        return new PlacementResult(localPosition);
    }

    private bool CanPay(IDictionary<string, int> resourceCosts)
    {
        foreach (var (resource, cost) in resourceCosts)
        {
            if (Player.Inventory.CountElements(resource) < cost)
            {
                return false;
            }
        }
        return true;
    }

    protected abstract IPosition ToLocalPosition(IPosition position);

    public void PlaceAt(IPosition position, ConstructionDescriptor descriptor)
    {
        // TODO: I think this method is not tested yet
        var resourceCosts = GetBuyCosts(descriptor).CalculateResourceCosts(Board.FindAllConstructions());
        var newConstruction = descriptor.Factory();
        Board.AddConstruction(position, newConstruction);
        Pay(resourceCosts);
    }
    
    private void Pay(IDictionary<string, int> resourceCosts)
    {
        foreach (var (resource, cost) in resourceCosts)
        {
            Player.Inventory.RemoveById(resource, cost);
        }
    }
    
    private IResourceCost GetBuyCosts(ConstructionDescriptor descriptor)
    {
        return Player.Settings.Sandbox ? new NoResourceCost() : descriptor.ResourceCosts; 
    }
    
    public void DemolishConstruction(IConstruction construction)
    {
        // TODO: I think this method is not tested yet
        var descriptor = GameContext.Constructions.GetByType(construction.GetType());
        var resourceCosts = descriptor.ResourceCosts.CalculateResourceCosts(Board.FindAllConstructions().Where(c => c != construction));
        Board.RemoveConstruction(construction);
        Refund(resourceCosts);
    }
    
    private void Refund(IDictionary<string, int> resourceCosts, float percentage = 1.0f)
    {
        foreach (var (resource, cost) in resourceCosts)
        {
            var deductedCost = (int) Math.Round(cost * percentage);
            if (deductedCost > 0)
            {
                Player.Inventory.Add(new Resource(resource, deductedCost));
            }
        }
    }

    public PeopDescriptor GetPeopDescriptor(string id)
    {
        return GameContext.Peops.Get(id);
    }
}