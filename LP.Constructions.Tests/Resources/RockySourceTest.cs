using LP.Constructions.Resources;

namespace LP.Constructions.Tests.Resources;

public class RockySourceTest {
    [Test]
    public void BeforeUpdate_Empty() {
        var source = new RockySource();
        Assert.That(source.Inventory, Is.Empty);
    }

    [Test]
    public void UpdateZero_Empty() {
        var source = new RockySource();
        source.Update(0);
        Assert.That(source.Inventory, Is.Empty);
    }

    [Test]
    public void UpdateWithoutPeople_Empty() {
        var source = new RockySource();
        source.Update(Math.Max(RockySource.TimeForStoneInMs, RockySource.TimeForBlockInMs));
        Assert.That(source.Inventory, Is.Empty);
    }

    [Test]
    public void UpdateStone_CreatedSingle() {
        var source = new RockySource();
        source.People.Add(new Peop());

        source.Update(Math.Max(RockySource.TimeForStoneInMs, RockySource.TimeForBlockInMs));

        Assert.Multiple(() => {
            Assert.That(source.Inventory, Is.Not.Empty);
            Assert.That(source.Inventory.Count(), Is.EqualTo(1));

            var stone = source.Inventory.SingleOrDefault(i => i.Id == ResourceIds.IdStone);
            Assert.That(stone, Is.Not.Null);
            Assert.That(stone?.Count, Is.EqualTo(2)); // you can create 2 stones in time of 1 block
        });
    }

    [Test]
    public void UpdateBlock_CreatedSingle() {
        var source = new RockySource();
        source.People.Add(new Peop {Inventory = new Resource(ResourceIds.IdPickaxe).InStorage<IResource>()});

        source.Update(Math.Max(RockySource.TimeForStoneInMs, RockySource.TimeForBlockInMs));

        Assert.Multiple(() => {
            Assert.That(source.Inventory, Is.Not.Empty);
            Assert.That(source.Inventory.Count(), Is.EqualTo(1));

            var block = source.Inventory.SingleOrDefault(i => i.Id == ResourceIds.IdBlock);
            Assert.That(block, Is.Not.Null);
            Assert.That(block?.Count, Is.EqualTo(1));
        });
    }

    [Test]
    public void UpdateWrongTool_CreatedSingle() {
        var source = new RockySource();
        source.People.Add(new Peop {Inventory = new Resource(ResourceIds.IdHatchet).InStorage<IResource>()});

        source.Update(Math.Max(RockySource.TimeForStoneInMs, RockySource.TimeForBlockInMs));

        Assert.Multiple(() => {
            Assert.That(source.Inventory, Is.Not.Empty);
            Assert.That(source.Inventory.Count(), Is.EqualTo(1));

            var stone = source.Inventory.SingleOrDefault(i => i.Id == ResourceIds.IdStone);
            Assert.That(stone, Is.Not.Null);
            Assert.That(stone?.Count, Is.EqualTo(2));
        });
    }

    [Test]
    public void UpdateMoreThanEnoughTime_CreatedMany() {
        var source = new RockySource();
        source.People.Add(new Peop());
        source.People.Add(new Peop {
            Inventory = new Resource(ResourceIds.IdPickaxe).InStorage<IResource>(),
            Count = 2,
        });

        source.Update(2 * RockySource.TimeForBlockInMs);

        Assert.Multiple(() => {
            Assert.That(source.Inventory, Is.Not.Empty);
            Assert.That(source.Inventory.Count(), Is.EqualTo(2));

            var stone = source.Inventory.SingleOrDefault(i => i.Id == ResourceIds.IdStone);
            Assert.That(stone, Is.Not.Null);
            Assert.That(stone?.Count, Is.EqualTo(4));

            var block = source.Inventory.SingleOrDefault(i => i.Id == ResourceIds.IdBlock);
            Assert.That(block, Is.Not.Null);
            Assert.That(block?.Count, Is.EqualTo(4));
        });
    }
}