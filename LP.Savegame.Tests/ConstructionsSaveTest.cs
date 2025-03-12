using LP.Constructions.Tests;
using LP.Services;

namespace LP.Savegame.Tests;

public class ConstructionsSaveTest {
    private static int ExecutionTimeInMs => ConstructionsUpdateTest.ExecutionTimeInMs;
    private static readonly int Seed = (int) DateTime.Now.ToBinary();
    private static readonly Random Random = new(Seed);
    private static readonly IGameContext GameContext = new GameContext(typeof(ConstructionsSaveTest).Assembly);

    [Test]
    [TestCaseSource(nameof(CreatePipelineData))]
    [TestCaseSource(nameof(CreateConstructionsData))]
    public void SaveAndLoadFromMemory(string displayName, ICollection<IConstruction> gameObjects, ICollection<IPeop>? expectedPeople,
        ICollection<IResource>? expectedInventory) {
        // prepare
        var saveAtTime = Random.Next(0, ExecutionTimeInMs);
        Console.WriteLine($"{displayName}: seed={Seed}, saveAtTime={saveAtTime}/{ExecutionTimeInMs} ({(int) (saveAtTime * 100.0 / ExecutionTimeInMs)}%)");
        var initialTarget = gameObjects.Last();
        var initialPeople = initialTarget.People.ToList();
        var initialInventory = initialTarget.Inventory.ToList();

        // act
        gameObjects.Update(saveAtTime);
        var savedAndLoaded = GameContext.SaveAndLoadFromMemory(new Savegame {
            GameObjects = gameObjects,
        });

        savedAndLoaded.GameObjects.Update(ExecutionTimeInMs - saveAtTime);
        var target = savedAndLoaded.GameObjects.Last();

        // assert 
        AssertPeople(target, expectedPeople ?? initialPeople);
        AssertInventory(target, expectedInventory ?? initialInventory);
    }

    private static IEnumerable<TestCaseData> CreateConstructionsData() {
        return ConstructionsUpdateTest.CreateConstructionsData();
    }
    private static IEnumerable<TestCaseData> CreatePipelineData() {
        return ConstructionsUpdateTest.CreatePipelineData();
    }
    private static void AssertInventory(IConstruction target, ICollection<IResource> expectedInventory) {
        ConstructionsUpdateTest.AssertInventory(target, expectedInventory);
    }
    private static void AssertPeople(IConstruction target, ICollection<IPeop> expectedPeople) {
        ConstructionsUpdateTest.AssertPeople(target, expectedPeople);
    }
}