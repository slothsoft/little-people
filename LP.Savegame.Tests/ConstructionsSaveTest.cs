using LP.GameModes;
using LP.GameModes.Classic;
using LP.TestHarness;

namespace LP.Savegame.Tests;

public class ConstructionsSaveTest {
    private static int ExecutionTimeInMs => ConstructionsUpdateTestData.ExecutionTimeInMs;
    private static readonly int Seed = (int) DateTime.Now.ToBinary();
    private static readonly Random Random = new(Seed);
    private static readonly IGameContext GameContext = new GameContext(
        new BaseConstructionsComponent(), 
        new ClassicConstructionsComponent(), 
        new TestBaseConstructionsComponent()
    );

    [Test]
    [TestCaseSource(nameof(CreatePipelineData))]
    [TestCaseSource(nameof(CreateConstructionsData))]
    public void SaveAndLoadFromMemory(string displayName, ICollection<IConstruction> gameObjects, ICollection<IPeop>? expectedPeople,
        ICollection<IResource>? expectedInventory, ICollection<IResource>? expectedPlayerInventory) {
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
        target.AssertPeopleAre(expectedPeople ?? initialPeople);
        target.AssertInventoryIs(expectedInventory ?? initialInventory);
    }

    private static IEnumerable<TestCaseData> CreateConstructionsData() {
        return ConstructionsUpdateTestData.CreateConstructionsData();
    }
    private static IEnumerable<TestCaseData> CreatePipelineData() {
        return ConstructionsUpdateTestData.CreatePipelineData();
    }
}