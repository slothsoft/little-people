namespace LP.Constructions.Tests;

/// <summary>
///     No matter how the time is split, if 100s are gone since the last update, the result should be the same.
///     So we test all kind of structures and pipelines to test that this will work no matter if the time skip is 100s
///     or a couple ms.
/// </summary>
public partial class ConstructionsUpdateTest {
    [Test]
    [TestCaseSource(nameof(CreatePipelineData))]
    [TestCaseSource(nameof(CreateConstructionsData))]
    public void OneGiantStep(string displayName, ICollection<IConstruction> gameObjects, ICollection<IPeop>? expectedPeople,
        ICollection<IResource>? expectedInventory) {
        // prepare
        Console.WriteLine(displayName);
        var origin = gameObjects.First();
        var target = gameObjects.Last();
        var initialPeople = target.People.ToList();
        var initialInventory = target.Inventory.ToList();
        
        // act
        UpdateInSteps(gameObjects, 1);

        // assert (null marks "we are not interested", so the assumption is the store didn't change)
        AssertPeople(target, expectedPeople ?? initialPeople);
        AssertInventory(target, expectedInventory ?? initialInventory);
    }

    internal static void UpdateInSteps(ICollection<IConstruction> gameObjects, int numberOfSteps) {
        var stepSizeInMs = ExecutionTimeInMs / numberOfSteps;

        // update all the steps
        for (var i = 0; i < numberOfSteps; i++) {
            gameObjects.Update(stepSizeInMs);
        }

        // if the stops don't add up to the execution time, update a mini step for the rest of the miliseconds
        var restInMs = ExecutionTimeInMs % numberOfSteps;
        if (restInMs > 0) {
            gameObjects.Update(restInMs);
        }
    }

    internal static void AssertInventory(IConstruction target, ICollection<IResource> expectedInventory)
    {
        var expectedInventoryString = expectedInventory.Stringify();
        var actualInventoryString = target!.Inventory.Stringify();
        Console.WriteLine("Expected inventory: " + expectedInventoryString);
        Assert.That(actualInventoryString, Is.EqualTo(expectedInventoryString));
    }

    internal static void AssertPeople(IConstruction target, ICollection<IPeop> expectedPeople)
    {
        var expectedPeopleString = Stringify(expectedPeople);
        var actualPeopleString = Stringify(target!.People);
        Console.WriteLine("Expected people: " + expectedPeopleString);
        Assert.That(actualPeopleString, Is.EqualTo(expectedPeopleString));
    }

    internal static string Stringify(IEnumerable<IPeop> people)
    {
        return string.Join(", ", people.Select(p => p.Count + ": " + p.Inventory.Stringify()));
    }

    [Test]
    [TestCaseSource(nameof(CreatePipelineData))]
    [TestCaseSource(nameof(CreateConstructionsData))]
    public void TwoLargeStep(string displayName, ICollection<IConstruction> gameObjects, ICollection<IPeop>? expectedPeople,
        ICollection<IResource>? expectedInventory) {
        // prepare
        Console.WriteLine(displayName);
        var origin = gameObjects.First();
        var target = gameObjects.Last();
        var initialPeople = target.People.ToList();
        var initialInventory = target.Inventory.ToList();

        // act
        UpdateInSteps(gameObjects, 2);

        // assert
        AssertPeople(target, expectedPeople ?? initialPeople);
        AssertInventory(target, expectedInventory ?? initialInventory);
    }

    [Test]
    [TestCaseSource(nameof(CreatePipelineData))]
    [TestCaseSource(nameof(CreateConstructionsData))]
    public void HundredBigSteps(string displayName, ICollection<IConstruction> gameObjects, ICollection<IPeop>? expectedPeople,
        ICollection<IResource>? expectedInventory) {
        // prepare
        Console.WriteLine(displayName);
        var origin = gameObjects.First();
        var target = gameObjects.Last();
        var initialPeople = target.People.ToList();
        var initialInventory = target.Inventory.ToList();

        // act
        UpdateInSteps(gameObjects, ExecutionTimeInSec);

        // assert
        AssertPeople(target, expectedPeople ?? initialPeople);
        AssertInventory(target, expectedInventory ?? initialInventory);
    }

    [Test]
    [TestCaseSource(nameof(CreatePipelineData))]
    [TestCaseSource(nameof(CreateConstructionsData))]
    public void ManySmallSteps(string displayName, ICollection<IConstruction> gameObjects, ICollection<IPeop>? expectedPeople,
        ICollection<IResource>? expectedInventory) {
        // prepare
        Console.WriteLine(displayName);
        var origin = gameObjects.First();
        var target = gameObjects.Last();
        var initialPeople = target.People.ToList();
        var initialInventory = target.Inventory.ToList();

        // act (for 30 frames per second)
        UpdateInSteps(gameObjects, ExecutionTimeInSec * 30);

        // assert
        AssertPeople(target, expectedPeople ?? initialPeople);
        AssertInventory(target, expectedInventory ?? initialInventory);
    }
}