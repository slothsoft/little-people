namespace LP.GameModes.Tests;

public class PartOfBoardTest {

    [Test]
    public void TestUniqueId() {
        var allBioms = Biome.All.OrderBy(b => b.Id).ToArray();
        var distinctIds = allBioms.Select(b => b.Id).Distinct().ToArray();

        Console.WriteLine($"All IDs: {string.Join(", ", allBioms.Select(b => b.Id))}");
        Console.WriteLine($"Distinct IDs: {string.Join(", ", distinctIds)}");

        Assert.That(distinctIds, Has.Length.EqualTo(allBioms.Length));
    }

    [Test]
    public void TestUniqueOrdinal() {
        var allBioms = Biome.All.OrderBy(b => b.Ordinal).ToArray();
        var distinctOrdinals = allBioms.Select(b => b.Ordinal).Distinct().ToArray();

        Console.WriteLine($"All Ordinals: {string.Join(", ", allBioms.Select(b => b.Ordinal))}");
        Console.WriteLine($"Distinct Ordinals: {string.Join(", ", distinctOrdinals)}");

        Assert.That(distinctOrdinals, Has.Length.EqualTo(allBioms.Length));
    }
}