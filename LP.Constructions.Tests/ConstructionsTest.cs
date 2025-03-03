namespace LP.Constructions.Tests;

/// <summary>
///     No matter how the time is split, if 100s are gone since the last update, the result should be the same.
///     So we test all kind of structures and pipelines to test that this will work no matter if the time skip is 100s
///     or a couple ms.
/// </summary>
public partial class ConstructionsTest {
    [Test]
    [TestCaseSource(nameof(CreatePipelineData))]
    [TestCaseSource(nameof(CreateConstructionsData))]
    public void OneLargeStep(string displayName, ICollection<IGameObject> gameObjects, ICollection<IPeop>? expectedPeople,
        ICollection<IResource>? expectedInventory) {
        // prepare
        Console.WriteLine(displayName);
        var origin = gameObjects.First();
        var target = gameObjects.Last();

        // act
        UpdateInSteps(gameObjects, 1);

        // assert
        AssertPeople(target, expectedPeople);
        AssertInventory(target, expectedInventory);
    }

    private static void UpdateInSteps(ICollection<IGameObject> gameObjects, int numberOfSteps) {
        var stepSizeInMs = ExecutionTimeInMs / numberOfSteps;

        // update all the steps
        for (var i = 0; i < numberOfSteps; i++) {
            gameObjects.UpdateAll(stepSizeInMs);
        }

        // if the stops don't add up to the execution time, update a mini step for the rest of the miliseconds
        var restInMs = ExecutionTimeInMs % numberOfSteps;
        if (restInMs > 0) {
            gameObjects.UpdateAll(restInMs);
        }
    }

    private static void AssertInventory(IGameObject target, ICollection<IResource>? expectedInventory) {
        if (expectedInventory == null) {
            Assert.That((target as IHasInventory)?.Inventory, Is.Empty.Or.Null);
        } else {
            var expectedInventoryString = expectedInventory.Stringify();
            var actualInventoryString = ((IHasInventory) target).Inventory.Stringify();
            Assert.That(actualInventoryString, Is.EqualTo(expectedInventoryString));
        }
    }

    private static void AssertPeople(IGameObject target, ICollection<IPeop>? expectedPeople) {
        if (expectedPeople == null) {
            Assert.That((target as IHasPeople)?.People, Is.Empty.Or.Null);
        } else {
            var expectedPeopleString = expectedPeople.Stringify();
            var actualPeopleString = ((IHasPeople) target).People.Stringify();
            Assert.That(actualPeopleString, Is.EqualTo(expectedPeopleString));
        }
    }

    [Test]
    [TestCaseSource(nameof(CreatePipelineData))]
    [TestCaseSource(nameof(CreateConstructionsData))]
    public void HundredBigSteps(string displayName, ICollection<IGameObject> gameObjects, ICollection<IPeop>? expectedPeople,
        ICollection<IResource>? expectedInventory) {
        // prepare
        Console.WriteLine(displayName);
        var origin = gameObjects.First();
        var target = gameObjects.Last();

        // act
        UpdateInSteps(gameObjects, ExecutionTimeInSec);

        // assert
        AssertPeople(target, expectedPeople);
        AssertInventory(target, expectedInventory);
    }

    [Test]
    [TestCaseSource(nameof(CreatePipelineData))]
    [TestCaseSource(nameof(CreateConstructionsData))]
    public void ManyBigSteps(string displayName, ICollection<IGameObject> gameObjects, ICollection<IPeop>? expectedPeople,
        ICollection<IResource>? expectedInventory) {
        // prepare
        Console.WriteLine(displayName);
        var origin = gameObjects.First();
        var target = gameObjects.Last();

        // act (for 30 frames per second)
        UpdateInSteps(gameObjects, ExecutionTimeInSec * 30);

        // assert
        AssertPeople(target, expectedPeople);
        AssertInventory(target, expectedInventory);
    }
}