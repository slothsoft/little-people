namespace LP.GameModes.Tests;

[TestFixture]
public class BiomeTest {

    [Test]
    public void TestUniqueId() {
        var allBiomes = Biome.All.OrderBy(b => b.Id).ToArray();
        var distinctIds = allBiomes.Select(b => b.Id).Distinct().ToArray();

        Console.WriteLine($"All IDs: {string.Join(", ", allBiomes.Select(b => b.Id))}");
        Console.WriteLine($"Distinct IDs: {string.Join(", ", distinctIds)}");

        Assert.That(distinctIds, Has.Length.EqualTo(allBiomes.Length));
    }

    [Test]
    public void TestUniqueOrdinal() {
        var allBiomes = Biome.All.OrderBy(b => b.Ordinal).ToArray();
        var distinctOrdinals = allBiomes.Select(b => b.Ordinal).Distinct().ToArray();

        Console.WriteLine($"All Ordinals: {string.Join(", ", allBiomes.Select(b => b.Ordinal))}");
        Console.WriteLine($"Distinct Ordinals: {string.Join(", ", distinctOrdinals)}");

        Assert.That(distinctOrdinals, Has.Length.EqualTo(allBiomes.Length));
    }
}