namespace LP.GameModes.Classic;

/// <summary>
///  This game is the one I originally wanted, with the buildings
///  connected by chutes and ladders. This only needs the regular API.
/// </summary>
public class ClassicGame : AbstractGame<ClassicBoard> {

}

public class ClassicBoard : AbstractBoard<IConstruction> {

    public override IConstruction? GetConstruction(int x, int y) {
        return Constructions.TryGetValue((x, y), out var construction) ? GetConstructionFrom(construction) : null;
    }

    protected override IConstruction CreateConstructionInfo(IConstruction construction) {
        return construction;
    }
    protected override IConstruction GetConstructionFrom(IConstruction constructionInfo) {
        return constructionInfo;
    }
}