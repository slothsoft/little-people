using LP.Constructions.Resources;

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
        // RockySource
        var rockyPeople = 3;
        yield return new ConstructionsTestCase(
            gameObject: new RockySource
            {
                People = {
                    new Peop {Count = rockyPeople},
                },   
            },
            expectedInventory: [
                new Resource(IResource.IdStone) {Count = (int) (rockyPeople * ExecutionTimeInMs / RockySource.TimeToForStoneInMs)},
            ],
            displayName: nameof(RockySource) + "_SimplePeople"
        );
        var betterRockyPeople = 2;
        yield return new ConstructionsTestCase(
            gameObject: new RockySource
            {
                People = {
                    new Peop
                    {
                        Count = betterRockyPeople, 
                        Inventory = new Storage<IResource>
                        {
                            new Resource(IResource.IdPickaxe)
                        },
                    },
                },   
            },
            expectedInventory: [
                new Resource(IResource.IdBlock) {Count = (int) (betterRockyPeople * ExecutionTimeInMs / RockySource.TimeToForBlockInMs)},
            ],
            displayName: nameof(RockySource) + "_BetterPeople"
        );
        rockyPeople = 2;
        betterRockyPeople = 1;
        yield return new ConstructionsTestCase(
            gameObject: new RockySource
            {
                People = {
                    new Peop {Count = rockyPeople},
                    new Peop
                    {
                        Count = betterRockyPeople, 
                        Inventory = new Storage<IResource>
                        {
                            new Resource(IResource.IdPickaxe)
                        },
                    },
                },   
            },
            expectedInventory: [
                new Resource(IResource.IdStone) {Count = (int) (rockyPeople * ExecutionTimeInMs / RockySource.TimeToForStoneInMs)},
                new Resource(IResource.IdBlock) {Count = (int) (betterRockyPeople * ExecutionTimeInMs / RockySource.TimeToForBlockInMs)},
            ],
            displayName: nameof(RockySource) + "_AnyPeople"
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
                // but after these initial 10 seconds, people should start coming in each second 
                new Peop {
                    Count = (int) ((ExecutionTimeInMs - PeopSlide.TimeToExecutePerLengthInMs * peopSlideLength)
                                   / PeopleSource.TimeToExecuteInMs),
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