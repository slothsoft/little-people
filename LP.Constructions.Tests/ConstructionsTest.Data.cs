namespace LP.Constructions.Tests;

public partial class ConstructionsTest {
    // The tests contain the expected output after 100 seconds!
    private const int ExecutionTimeInSec = 100;
    private const int ExecutionTimeInMs = ExecutionTimeInSec * 1000;

    private static IEnumerable<TestCaseData> CreateConstructionsData() {
        // PeopleSource
        yield return new ConstructionsTestCase(
            gameObject: new PeopleSource(),
            expectedPeople: [
                new Peop {Count = (int) (ExecutionTimeInMs / PeopleSource.TimeToExecuteInMs)},
            ]
        );
        // TODO: Wood and stone source
    }

    private static IEnumerable<TestCaseData> CreatePipelineData() {
        // PeopleSlide
        var peopSlideOrigin = new PeopleSource();
        var peopSlideTarget = new TestGameObject();
        const int peopSlideLength = 9;
        yield return new ConstructionsTestCase(
            gameObjects: [peopSlideOrigin, new PeopSlide(peopSlideOrigin, peopSlideTarget, peopSlideLength), peopSlideTarget],
            expectedPeople: [
                // it takes 1s for the source to start producing people, after that it should be 9 second until they arrive at target
                new Peop {
                    Count = (int) ((ExecutionTimeInMs - PeopleSource.TimeToExecuteInMs - PeopSlide.TimeToExecutePerLengthInMs * peopSlideLength)
                                   / (PeopSlide.TimeToExecutePerLengthInMs * peopSlideLength)),
                },
            ]
        );
    }
}

public class ConstructionsTestCase(
    ICollection<IGameObject> gameObjects,
    ICollection<IPeop>? expectedPeople = null,
    ICollection<IResource>? expectedInventory = null,
    string? displayName = null)
    : TestCaseData(displayName ?? gameObjects.Stringify(o => o.GetType().Name, " -> "), gameObjects, expectedPeople, expectedInventory) {
    public ConstructionsTestCase(IGameObject gameObject, ICollection<IPeop>? expectedPeople = null, ICollection<IResource>? expectedInventory = null,
        string? displayName = null)
        : this([gameObject],
            expectedPeople,
            expectedInventory,
            displayName ?? gameObject.GetType().Name) {
    }
}