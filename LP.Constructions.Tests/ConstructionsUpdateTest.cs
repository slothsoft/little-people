using LP.TestHarness;

namespace LP.Constructions.Tests;

/// <summary>
///     No matter how the time is split, if 100s are gone since the last update, the result should be the same.
///     So we test all kinds of structures and pipelines to test that this will work no matter if the time skip is 100s
///     or a couple ms.
/// </summary>
public class ConstructionsUpdateTest {
    private static int ExecutionTimeInMs => ConstructionsUpdateTestData.ExecutionTimeInMs;
    private static int ExecutionTimeInSec => ConstructionsUpdateTestData.ExecutionTimeInSec;

    [Test]
    [TestCaseSource(nameof(CreatePipelineData))]
    [TestCaseSource(nameof(CreateConstructionsData))]
    public void OneGiantStep(string displayName, ICollection<IConstruction> gameObjects, ICollection<IPeop>? expectedPeople,
        ICollection<IResource>? expectedInventory, ICollection<IResource>? expectedPlayerInventory) {
        // prepare
        Console.WriteLine(displayName);
        var origin = gameObjects.First();
        var target = gameObjects.Last();
        var initialPeople = target.People.ToList();
        var initialInventory = target.Inventory.ToList();

        // act
        UpdateInSteps(gameObjects, 1);

        // assert (null marks "we are not interested", so the assumption is the store didn't change)
        target.AssertPeopleAre(expectedPeople ?? initialPeople);
        target.AssertInventoryIs(expectedInventory ?? initialInventory);
    }

    private static IEnumerable<TestCaseData> CreateConstructionsData() {
        return ConstructionsUpdateTestData.CreateConstructionsData();
    }
    private static IEnumerable<TestCaseData> CreatePipelineData() {
        return ConstructionsUpdateTestData.CreatePipelineData();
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

    [Test]
    [TestCaseSource(nameof(CreatePipelineData))]
    [TestCaseSource(nameof(CreateConstructionsData))]
    public void TwoLargeStep(string displayName, ICollection<IConstruction> gameObjects, ICollection<IPeop>? expectedPeople,
        ICollection<IResource>? expectedInventory, ICollection<IResource>? expectedPlayerInventory) {
        // prepare
        Console.WriteLine(displayName);
        var origin = gameObjects.First();
        var target = gameObjects.Last();
        var initialPeople = target.People.ToList();
        var initialInventory = target.Inventory.ToList();

        // act
        UpdateInSteps(gameObjects, 2);

        // assert
        target.AssertPeopleAre(expectedPeople ?? initialPeople);
        target.AssertInventoryIs(expectedInventory ?? initialInventory);
    }

    [Test]
    [TestCaseSource(nameof(CreatePipelineData))]
    [TestCaseSource(nameof(CreateConstructionsData))]
    public void HundredBigSteps(string displayName, ICollection<IConstruction> gameObjects, ICollection<IPeop>? expectedPeople,
        ICollection<IResource>? expectedInventory, ICollection<IResource>? expectedPlayerInventory) {
        // prepare
        Console.WriteLine(displayName);
        var origin = gameObjects.First();
        var target = gameObjects.Last();
        var initialPeople = target.People.ToList();
        var initialInventory = target.Inventory.ToList();

        // act
        UpdateInSteps(gameObjects, ExecutionTimeInSec);

        // assert
        target.AssertPeopleAre(expectedPeople ?? initialPeople);
        target.AssertInventoryIs(expectedInventory ?? initialInventory);
    }

    [Test]
    [TestCaseSource(nameof(CreatePipelineData))]
    [TestCaseSource(nameof(CreateConstructionsData))]
    public void ManySmallSteps(string displayName, ICollection<IConstruction> gameObjects, ICollection<IPeop>? expectedPeople,
        ICollection<IResource>? expectedInventory, ICollection<IResource>? expectedPlayerInventory) {
        // prepare
        Console.WriteLine(displayName);
        var origin = gameObjects.First();
        var target = gameObjects.Last();
        var initialPeople = target.People.ToList();
        var initialInventory = target.Inventory.ToList();

        // act (for 30 frames per second)
        UpdateInSteps(gameObjects, ExecutionTimeInSec * 30);

        // assert
        target.AssertPeopleAre(expectedPeople ?? initialPeople);
        target.AssertInventoryIs(expectedInventory ?? initialInventory);
    }
}