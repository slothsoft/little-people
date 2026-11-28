namespace LP.GameModes.Classic;

/// <summary>
///  This game is the one I originally wanted, with the buildings
///  connected by chutes and ladders. This only needs the regular API.
/// </summary>
public class ClassicGame(IGameContext gameContext, ClassicBoard board) : AbstractGame<ClassicBoard>(gameContext, board) {

    public ClassicGame(IGameContext gameContext) : this(gameContext, new ClassicBoard())
    {
    }

    public override bool AllowPeopsMerge => true;

    protected override IPosition ToLocalPosition(IPosition position) => position.ToTilePosition();
}

public class ClassicBoard : AbstractBoard {
    protected override ConstructionInfo? GetConstructionInfo(IPosition position)
    {
        var tilePosition = position.ToTilePosition();
        return Constructions.Where(c =>
        {
            var cPos = c.Position.ToTilePosition();
            var maxX = cPos.X + c.Size.X;
            var maxY = cPos.Y + c.Size.Y;
            return cPos.X <= tilePosition.X && tilePosition.X <= maxX && cPos.Y <= tilePosition.Y && tilePosition.Y <= maxY;
        }).FirstOrDefault();
    }
}