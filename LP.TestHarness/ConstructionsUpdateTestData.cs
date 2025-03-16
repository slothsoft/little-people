using LP.Constructions;
using LP.Constructions.Resources;

namespace LP.TestHarness;

public class ConstructionsUpdateTestData {
    // The tests contain the expected output after 100 seconds!
    public const int ExecutionTimeInSec = 100;
    public const int ExecutionTimeInMs = ExecutionTimeInSec * 1000;

    public static IEnumerable<TestCaseData> CreateConstructionsData() {
        // PeopleSource
        yield return new ConstructionsTestCase(
            construction: new PeopleSource(),
            expectedPeople: [
                new Peop {Count = (int) (ExecutionTimeInMs / PeopleSource.TimeToExecuteInMs)},
            ]
        );

        // RockySource
        var rockyPeople = 3;
        yield return new ConstructionsTestCase(
            construction: new RockySource {
                People = {
                    new Peop {Count = rockyPeople},
                },
            },
            expectedInventory: [
                new Resource(ResourceIds.IdStone) {Count = (int) (rockyPeople * ExecutionTimeInMs / RockySource.TimeForStoneInMs)},
            ],
            displayName: nameof(RockySource) + "_SimplePeople"
        );

        var betterRockyPeople = 2;
        yield return new ConstructionsTestCase(
            construction: new RockySource {
                People = {
                    new Peop {
                        Count = betterRockyPeople,
                        Inventory = new Storage<IResource> {
                            new Resource(ResourceIds.IdPickaxe),
                        },
                    },
                },
            },
            expectedInventory: [
                new Resource(ResourceIds.IdBlock) {Count = (int) (betterRockyPeople * ExecutionTimeInMs / RockySource.TimeForBlockInMs)},
            ],
            displayName: nameof(RockySource) + "_BetterPeople"
        );

        rockyPeople = 2;
        betterRockyPeople = 1;
        yield return new ConstructionsTestCase(
            construction: new RockySource {
                People = {
                    new Peop {Count = rockyPeople},
                    new Peop {
                        Count = betterRockyPeople,
                        Inventory = new Storage<IResource> {
                            new Resource(ResourceIds.IdPickaxe),
                        },
                    },
                },
            },
            expectedInventory: [
                new Resource(ResourceIds.IdStone) {Count = (int) (rockyPeople * ExecutionTimeInMs / RockySource.TimeForStoneInMs)},
                new Resource(ResourceIds.IdBlock) {Count = (int) (betterRockyPeople * ExecutionTimeInMs / RockySource.TimeForBlockInMs)},
            ],
            displayName: nameof(RockySource) + "_AnyPeople"
        );

        // WoodenSource
        var woodenPeople = 3;
        yield return new ConstructionsTestCase(
            construction: new WoodenSource {
                People = {
                    new Peop {Count = woodenPeople},
                },
            },
            expectedInventory: [
                new Resource(ResourceIds.IdBranch) {Count = (int) (woodenPeople * ExecutionTimeInMs / WoodenSource.TimeForBranchInMs)},
            ],
            displayName: nameof(WoodenSource) + "_SimplePeople"
        );

        var betterWoodenPeople = 2;
        yield return new ConstructionsTestCase(
            construction: new WoodenSource {
                People = {
                    new Peop {
                        Count = betterWoodenPeople,
                        Inventory = new Storage<IResource> {
                            new Resource(ResourceIds.IdHatchet),
                        },
                    },
                },
            },
            expectedInventory: [
                new Resource(ResourceIds.IdLog) {Count = (int) (betterWoodenPeople * ExecutionTimeInMs / WoodenSource.TimeForLogInMs)},
            ],
            displayName: nameof(WoodenSource) + "_BetterPeople"
        );

        woodenPeople = 2;
        betterWoodenPeople = 1;
        yield return new ConstructionsTestCase(
            construction: new WoodenSource {
                People = {
                    new Peop {Count = woodenPeople},
                    new Peop {
                        Count = betterWoodenPeople,
                        Inventory = new Storage<IResource> {
                            new Resource(ResourceIds.IdHatchet),
                        },
                    },
                },
            },
            expectedInventory: [
                new Resource(ResourceIds.IdBranch) {Count = (int) (woodenPeople * ExecutionTimeInMs / WoodenSource.TimeForBranchInMs)},
                new Resource(ResourceIds.IdLog) {Count = (int) (betterWoodenPeople * ExecutionTimeInMs / WoodenSource.TimeForLogInMs)},
            ],
            displayName: nameof(WoodenSource) + "_AnyPeople"
        );
    }

    public static IEnumerable<TestCaseData> CreatePipelineData() {
        // PeopleSlide
        var peopSlideOrigin = new PeopleSource();
        var peopSlideTarget = new TestConstruction();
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
    ICollection<IConstruction> gameObjects,
    ICollection<IPeop>? expectedPeople = null,
    ICollection<IResource>? expectedInventory = null,
    string? displayName = null)
    : TestCaseData(displayName ?? gameObjects.Stringify(o => o.GetType().Name, " -> "), gameObjects, expectedPeople, expectedInventory) {
    public ConstructionsTestCase(IConstruction construction, ICollection<IPeop>? expectedPeople = null, ICollection<IResource>? expectedInventory = null,
        string? displayName = null)
        : this([construction],
            expectedPeople,
            expectedInventory,
            displayName ?? construction.GetType().Name) {
    }
}