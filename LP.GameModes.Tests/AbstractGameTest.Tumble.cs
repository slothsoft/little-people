using LP.GameModes.Tumble;

namespace LP.GameModes.Tests;

public class TumbleGameTest : AbstractGameTest<TumbleGame, TumbleBoard, WorldPosition> {
    protected override WorldPosition CreatePosition(int x, int y)
    {
        return new WorldPosition(x, y);
    }
}