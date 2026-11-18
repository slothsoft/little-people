using LP.Constructions;

namespace LP.Services.Tests;

[TestFixture]
public class GameContextTest {

    private static readonly IGameComponent[] GameExtensions = [new BaseConstructionsComponent()];

    [Test]
    public void TestAllRegistrations() {
        var context = new GameContext(typeof(GameContextTest).Assembly);
        var constructions = context.Constructions.FindAll().ToArray();
        Console.WriteLine($"Found {constructions.Length} constructions: {string.Join(", ", constructions.Select(c => c.Id))}");

        var rockySource = context.Constructions.Get("slothsoft.rocky-source");
        Assert.That(rockySource, Is.Not.Null);
    }

    [Test]
    public void TestSelectedRegistrations() {
        Console.WriteLine($"Should be {GameExtensions.Length} extensions: {string.Join(", ", GameExtensions.Select(c => c.Id))}");

        var context = new GameContext(GameExtensions);
        var constructions = context.Constructions.FindAll().ToArray();
        Console.WriteLine($"Found {constructions.Length} constructions: {string.Join(", ", constructions.Select(c => c.Id))}");

        var rockySource = context.Constructions.Get("slothsoft.rocky-source");
        Assert.That(rockySource, Is.Not.Null);
    }
}