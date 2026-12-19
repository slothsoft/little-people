namespace LP.GameModes.Tests;

public class ClassicBoardTest : BoardTest<Board, TilePosition> {
    protected override TilePosition CreatePosition(int x, int y)
    {
        return new TilePosition(x, y);
    }
}