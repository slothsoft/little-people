using LP.GameModes.Classic;

namespace LP.GameModes.Tests;

public class ClassicBoardTest : AbstractBoardTest<ClassicBoard, TilePosition> {
    protected override TilePosition CreatePosition(int x, int y)
    {
        return new TilePosition(x, y);
    }
}