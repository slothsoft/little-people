using LP.GameModes.Creation;

namespace LP.GameModes.Tests.Creation;

public class PartOfBoardTest {

    [Test]
    public void TestUniqueId() {
        var allParts = PartOfBoard.All.OrderBy(b => b.Id).ToArray();
        var distinctIds = allParts.Select(b => b.Id).Distinct().ToArray();

        Console.WriteLine($"All IDs: {string.Join(", ", allParts.Select(b => b.Id))}");
        Console.WriteLine($"Distinct IDs: {string.Join(", ", distinctIds)}");

        Assert.That(distinctIds, Has.Length.EqualTo(allParts.Length));
    }
}