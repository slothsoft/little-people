namespace LP.Constructions.Tests;

public partial class ConstructionsTest {
    // The tests contain the expected output after 100 seconds!
    private const int ExecutionTimeInSec = 100;
    private const int ExecutionTimeInMs = ExecutionTimeInSec * 1000;

    public static IEnumerable<TestCaseData> CreateConstructionsData() {
        // PeopleSource
        yield return new ConstructionsTestCase(
            new PeopleSource(),
            [
                new Peop {Count = (int) (ExecutionTimeInMs / PeopleSource.TimeToExecuteInMs)},
            ]
        );
    }

    public static IEnumerable<TestCaseData> CreatePipelineData() {
        yield break;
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
        : this([gameObject], expectedPeople, expectedInventory, displayName ?? gameObject.GetType().Name) {
    }
}