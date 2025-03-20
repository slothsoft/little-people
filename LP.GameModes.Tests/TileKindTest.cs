namespace LP.GameModes.Tests;

public class TileKindTest {

    [Test]
    public void TestUniqueId() {
        var allTileKinds = TileKind.All.OrderBy(b => b.Id).ToArray();
        var distinctIds = allTileKinds.Select(b => b.Id).Distinct().ToArray();

        Console.WriteLine($"All IDs: {string.Join(", ", allTileKinds.Select(b => b.Id))}");
        Console.WriteLine($"Distinct IDs: {string.Join(", ", distinctIds)}");

        Assert.That(distinctIds, Has.Length.EqualTo(allTileKinds.Length));
    }

    [Test]
    public void TestUniqueOrdinal() {
        var allTileKinds = TileKind.All.OrderBy(b => b.Ordinal).ToArray();
        var distinctOrdinals = allTileKinds.Select(b => b.Ordinal).Distinct().ToArray();

        Console.WriteLine($"All Ordinals: {string.Join(", ", allTileKinds.Select(b => b.Ordinal))}");
        Console.WriteLine($"Distinct Ordinals: {string.Join(", ", distinctOrdinals)}");

        Assert.That(distinctOrdinals, Has.Length.EqualTo(allTileKinds.Length));
    }
}