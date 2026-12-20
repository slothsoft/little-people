using LP.TestHarness;
using LP.Utils;

namespace LP.Constructions.Tests;

public class WarehouseTest : IUpdateContext {
    public ILogger Logger { get; } = new ConsoleLogger();
    public IEnumerable<IConstruction> GameObjects { get; }
    public IGameSettings GameSettings { get; } = new GameSettings();
    public IPlayer Player { get; }
    private Warehouse _classUnderTest;

    public WarehouseTest() {
        _classUnderTest = new Warehouse();
        GameObjects = [_classUnderTest];
        Player = new Player();
    }

    [Test]
    public void BeforeUpdate_Empty() {
        _classUnderTest = new Warehouse();
        Assert.That(_classUnderTest.Inventory, Is.Empty);
    }

    [Test]
    public void UpdateZero_Empty() {
        _classUnderTest = new Warehouse();
        _classUnderTest.UpdateSelf(0);
        Assert.That(_classUnderTest.People, Is.Empty);
    }

    [Test]
    public void UpdateEnoughTime_CreatedSingle() {
        var resource = new Resource(ResourceIds.IdLog);
        _classUnderTest = new Warehouse();
        _classUnderTest.Inventory.Add(resource);

        _classUnderTest.UpdateSelf(this, 123L);
        Assert.Multiple(() => {
            Assert.That(_classUnderTest.Inventory, Is.Empty);
            Assert.That(Player.Inventory.Count(), Is.EqualTo(1));
            Assert.That(Player.Inventory.Single(), Is.EqualTo(resource));
        });
    }
    
    public PeopDescriptor GetPeopDescriptor(string id)
    {
        Assert.Fail("Should never have been called!");
        throw new Exception();
    }
}