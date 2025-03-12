namespace LP.TestHarness;

public static class AssertionUtils {

    public static void AssertPeopleAre(this IConstruction target, ICollection<IPeop> expectedPeople) {
        var expectedPeopleString = Stringify(expectedPeople);
        var actualPeopleString = Stringify(target!.People);
        Console.WriteLine("Expected people: " + expectedPeopleString);
        Assert.That(actualPeopleString, Is.EqualTo(expectedPeopleString));
    }

    public static void AssertInventoryIs(this IConstruction target, ICollection<IResource> expectedInventory) {
        var expectedInventoryString = expectedInventory.Stringify();
        var actualInventoryString = target!.Inventory.Stringify();
        Console.WriteLine("Expected inventory: " + expectedInventoryString);
        Assert.That(actualInventoryString, Is.EqualTo(expectedInventoryString));
    }

    public static string Stringify(this IEnumerable<IPeop> people) {
        return string.Join(", ", people.Select(p => p.Count + ": " + p.Inventory.Stringify()));
    }
}