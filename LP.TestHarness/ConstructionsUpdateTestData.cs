using LP.Constructions;
using LP.Constructions.Resources;

namespace LP.TestHarness;

public static class ConstructionsUpdateTestData {
    // The tests contain the expected output after 100 seconds!
    public const int ExecutionTimeInSec = 100;
    public const int ExecutionTimeInMs = ExecutionTimeInSec * 1000;

    public static IEnumerable<TestCaseData> CreateConstructionsData() {
        // PeopleSource
        yield return new ConstructionsTestCase(
            construction: new PeopleSource
            {
                MaxCount = 7,
            },
            expectedPeople: Enumerable.Repeat(string.Empty, 7).Select(_ => new TestPeop()).ToArray()
        );

        // ResourceSource
        var resourceId = ResourceIds.IdHatchet;
        yield return new ConstructionsTestCase(
            construction: new ResourceSource(resourceId),
            expectedInventory: [
                new Resource(resourceId, (int) (ExecutionTimeInMs / PeopleSource.TimeToExecuteInMs)),
            ]
        );

        resourceId = ResourceIds.IdLog;
        yield return new ConstructionsTestCase(
            construction: new ResourceSource(resourceId),
            expectedInventory: [
                new Resource(resourceId, (int) (ExecutionTimeInMs / PeopleSource.TimeToExecuteInMs)),
            ]
        );

        // UnknownPeopleSource
        yield return new ConstructionsTestCase(
            construction: new UnknownPeopleSource
            {
                MaxCount = 2,
            },
            expectedPeople: Enumerable.Repeat(string.Empty, 2).Select(_ => new TestPeop(TypeId: PeopIds.IdUnknown)).ToArray()
        );

        // ResourceSource
        resourceId = ResourceIds.IdHatchet;
        yield return new ConstructionsTestCase(
            construction: new ResourceSource(resourceId),
            expectedInventory: [
                new Resource(resourceId, (int) (ExecutionTimeInMs / PeopleSource.TimeToExecuteInMs)),
            ]
        );

        resourceId = ResourceIds.IdLog;
        yield return new ConstructionsTestCase(
            construction: new ResourceSource(resourceId),
            expectedInventory: [
                new Resource(resourceId, (int) (ExecutionTimeInMs / PeopleSource.TimeToExecuteInMs)),
            ]
        );

        // RockySource
        var rockyPeople = 3;
        yield return new ConstructionsTestCase(
            construction: new RockySource {
                People = {
                    new TestPeop {Count = rockyPeople},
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
                    new TestPeop {
                        Count = betterRockyPeople,
                        Inventory = new Storage<IResource> {
                            new Resource(ResourceIds.IdPickaxe),
                        },
                    },
                },
            },
            expectedInventory: [
                new Resource(ResourceIds.IdStone) {Count = (int) (betterRockyPeople * ExecutionTimeInMs / RockySource.TimeForPickaxeStoneInMs)},
            ],
            displayName: nameof(RockySource) + "_BetterPeople"
        );

        rockyPeople = 2;
        betterRockyPeople = 1;
        yield return new ConstructionsTestCase(
            construction: new RockySource {
                People = {
                    new TestPeop {Count = rockyPeople},
                    new TestPeop {
                        Count = betterRockyPeople,
                        Inventory = new Storage<IResource> {
                            new Resource(ResourceIds.IdPickaxe),
                        },
                    },
                },
            },
            expectedInventory: [
                new Resource(ResourceIds.IdStone) {Count 
                    = (int) (rockyPeople * ExecutionTimeInMs / RockySource.TimeForStoneInMs) 
                    + (int) (betterRockyPeople * ExecutionTimeInMs / RockySource.TimeForPickaxeStoneInMs) },
            ],
            displayName: nameof(RockySource) + "_AnyPeople"
        );

        // WoodenSource
        var woodenPeople = 3;
        yield return new ConstructionsTestCase(
            construction: new WoodenSource {
                People = {
                    new TestPeop {Count = woodenPeople},
                },
            },
            expectedInventory: [
                new Resource(ResourceIds.IdLog) {Count = (int) (woodenPeople * ExecutionTimeInMs / WoodenSource.TimeForLogInMs)},
            ],
            displayName: nameof(WoodenSource) + "_SimplePeople"
        );

        var betterWoodenPeople = 2;
        yield return new ConstructionsTestCase(
            construction: new WoodenSource {
                People = {
                    new TestPeop {
                        Count = betterWoodenPeople,
                        Inventory = new Storage<IResource> {
                            new Resource(ResourceIds.IdHatchet),
                        },
                    },
                },
            },
            expectedInventory: [
                new Resource(ResourceIds.IdLog) {Count = (int) (betterWoodenPeople * ExecutionTimeInMs / WoodenSource.TimeForHatchetLogInMs)},
            ],
            displayName: nameof(WoodenSource) + "_BetterPeople"
        );

        woodenPeople = 2;
        betterWoodenPeople = 1;
        yield return new ConstructionsTestCase(
            construction: new WoodenSource {
                People = {
                    new TestPeop {Count = woodenPeople},
                    new TestPeop {
                        Count = betterWoodenPeople,
                        Inventory = new Storage<IResource> {
                            new Resource(ResourceIds.IdHatchet),
                        },
                    },
                },
            },
            expectedInventory: [
                new Resource(ResourceIds.IdLog) {Count 
                    = (int) (woodenPeople * ExecutionTimeInMs / WoodenSource.TimeForLogInMs)
                    + (int) (betterWoodenPeople * ExecutionTimeInMs / WoodenSource.TimeForHatchetLogInMs)},
            ],
            displayName: nameof(WoodenSource) + "_AnyPeople"
        );
    }

    public static IEnumerable<TestCaseData> CreatePipelineData() {
        // PeopleSlide
        var peopSlideOrigin = new PeopleSource
        {
            MaxCount = int.MaxValue,
        };
        var peopSlideTarget = new TestConstruction();
        const int peopSlideLength = 9;
        yield return new ConstructionsTestCase(
            gameObjects: [
                peopSlideOrigin,
                new GeneralSlide(peopSlideOrigin, peopSlideTarget, peopSlideLength, GeneralSlide.SlideType.People),
                peopSlideTarget,
            ],
            // it takes 1s for the source to start producing people, after that it should be 9 second until they arrive at target
            // but after these initial 10 seconds, people should start coming in each second 
            expectedPeople: Enumerable.Repeat(string.Empty, 
                (int) ((ExecutionTimeInMs - GeneralSlide.TimeToExecutePerLengthInMs * peopSlideLength) / PeopleSource.TimeToExecuteInMs)
            ).Select(_ => new TestPeop()).ToArray()
        );

        peopSlideOrigin = new PeopleSource();
        peopSlideTarget = new TestConstruction();
        yield return new ConstructionsTestCase(
            gameObjects: [
                peopSlideOrigin,
                new GeneralSlide(peopSlideOrigin, peopSlideTarget, peopSlideLength, GeneralSlide.SlideType.Resource),
                peopSlideTarget,
            ],
            // nothing should be sliding
            expectedPeople: [],
            expectedInventory: []
        );

        // ResourceSlide - resources only
        var resourceSlideOrigin = new ResourceSource(ResourceIds.IdHatchet);
        var resourceSlideTarget = new TestConstruction();
        const int resourceSlideLength = 7;
        yield return new ConstructionsTestCase(
            gameObjects: [
                resourceSlideOrigin,
                new GeneralSlide(resourceSlideOrigin, resourceSlideTarget, resourceSlideLength, GeneralSlide.SlideType.Resource),
                resourceSlideTarget,
            ],
            expectedInventory: [
                // it takes 1s for the source to start producing resources, after that it should be 7 second until they arrive at target
                // but after these initial 8 seconds, resources should start coming in each second 
                new Resource(
                    ResourceIds.IdHatchet,
                    (int) ((ExecutionTimeInMs - GeneralSlide.TimeToExecutePerLengthInMs * resourceSlideLength)
                           / GeneralSlide.TimeToExecutePerLengthInMs)
                ),
            ]
        );

        // ResourceSlide - people only
        resourceSlideOrigin = new ResourceSource(ResourceIds.IdHatchet);
        resourceSlideTarget = new TestConstruction();
        yield return new ConstructionsTestCase(
            gameObjects: [
                resourceSlideOrigin,
                new GeneralSlide(resourceSlideOrigin, resourceSlideTarget, resourceSlideLength, GeneralSlide.SlideType.People),
                resourceSlideTarget,
            ],
            // nothing should be sliding
            expectedPeople: [],
            expectedInventory: []
        );

        // Warehouse
        resourceSlideOrigin = new ResourceSource(ResourceIds.IdBlock);
        var warehouse = new Warehouse();
        yield return new ConstructionsTestCase(
            gameObjects: [
                resourceSlideOrigin,
                new GeneralSlide(resourceSlideOrigin, warehouse, 0, GeneralSlide.SlideType.Resource),
                warehouse,
            ],
            expectedPlayerInventory: [
                // the ResourceSource produces resources, the slide's length is 0 so it takes no time to move
                new Resource(
                    ResourceIds.IdBlock,
                    (int) (ExecutionTimeInMs / GeneralSlide.TimeToExecutePerLengthInMs)
                ),
            ]
        );
    }
}

public class ConstructionsTestCase(
    ICollection<IConstruction> gameObjects,
    ICollection<IPeop>? expectedPeople = null,
    ICollection<IResource>? expectedInventory = null,
    ICollection<IResource>? expectedPlayerInventory = null,
    string? displayName = null)
    : TestCaseData(displayName ?? gameObjects.Stringify(o => o.GetType().Name, " -> "),
        gameObjects,
        expectedPeople,
        expectedInventory,
        expectedPlayerInventory) {
    public ConstructionsTestCase(IConstruction construction, ICollection<IPeop>? expectedPeople = null, ICollection<IResource>? expectedInventory = null,
        ICollection<IResource>? expectedPlayerInventory = null, string? displayName = null)
        : this([construction],
            expectedPeople,
            expectedInventory,
            expectedPlayerInventory,
            displayName ?? construction.GetType().Name) {
    }
}