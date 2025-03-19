namespace LP.GameModes.Tumble;

/// <summary>
/// This game is physics-engine based and would let people tumble
/// through the cliff level.
/// </summary>
public class TumbleGame : AbstractGame<TumbleBoard> {

}

public class TumbleBoard : AbstractBoard<TumbleInfo> {

    public override IConstruction? GetConstruction(int x, int y) {
        return Constructions.FirstOrDefault(c =>
            c.Key.X <= x && x <= c.Key.X + c.Value.Width && c.Key.Y <= y && y <= c.Key.Y + c.Value.Height).Value?.Construction;
    }

    protected override TumbleInfo CreateConstructionInfo(IConstruction construction) {
        return new TumbleInfo(construction, 16, 16);
    }

    protected override IConstruction GetConstructionFrom(TumbleInfo constructionInfo) {
        return constructionInfo.Construction;
    }
}

public record TumbleInfo(IConstruction Construction, int Width, int Height) {
    public IConstruction Construction { get; } = Construction;
    public int Width { get; } = Width;
    public int Height { get; } = Height;
}