using LP.TestHarness;

namespace LP.GameModes.Tests;

public abstract class AbstractGameTest<TGame, TBoard, TPosition>(Func<IGameContext, TGame> gameContextConstructor)
    where TGame : IGame<TBoard>
    where TBoard : IBoard<TPosition>
{
    private TGame _game;

    [SetUp]
    public void Setup()
    {
        _game = gameContextConstructor(new TestGameContext());
    }

    [Test]
    public void TestBoard() {
        Assert.That(_game.Board, Is.Not.Null);
        Assert.That(_game.Board.GetType(), Is.EqualTo(typeof(TBoard)));
    }

    [Test]
    public void TestUpdate() {
        var wasUpdated = new[] {false};
        var construction = new TestConstruction(updateMethod: (_, __) => wasUpdated[0] = true);
        _game.Board.AddConstruction(CreatePosition(0, 0), construction);

        Assert.That(wasUpdated[0], Is.False);
        _game.Update(1);
        Assert.That(wasUpdated[0], Is.True);
    }

    protected abstract TPosition CreatePosition(int x, int y);
    
    [Test]
    public async Task TestUpdateAsync() {
        var wasUpdated = new[] {false};
        var construction = new TestConstruction(updateMethod: (_, __) => wasUpdated[0] = true);
        _game.Board.AddConstruction(CreatePosition(1, 1), construction);

        Assert.That(wasUpdated[0], Is.False);
        await _game.UpdateAsync(1);
        Assert.That(wasUpdated[0], Is.True);
    }
}