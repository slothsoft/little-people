using LP.Constructions.Resources;
using LP.Resources;

namespace LP.Constructions.Tests.Resources;

public class WoodenSourceTest {
    
    [Test]
    public void BeforeUpdate_Empty() {
        var source = new WoodenSource();
        Assert.That(source.Inventory, Is.Empty);
    }
    
    [Test]
    public void UpdateZero_Empty() {
        var source = new WoodenSource();
        source.Update(0);
        Assert.That(source.Inventory, Is.Empty);
    }
    
    [Test]
    public void UpdateWithoutPeople_Empty() {
        var source = new WoodenSource();
        source.Update(Math.Max(WoodenSource.TimeToForBranchInMs, WoodenSource.TimeToForLogInMs));
        Assert.That(source.Inventory, Is.Empty);
    }
    
    [Test]
    public void UpdateBranch_CreatedSingle() {
        var source = new WoodenSource();
        source.People.Add(new Peop());
        
        source.Update(Math.Max(WoodenSource.TimeToForBranchInMs, WoodenSource.TimeToForLogInMs));
        
        Assert.Multiple(() =>
        {
            Assert.That(source.Inventory, Is.Not.Empty);
            Assert.That(source.Inventory.Count(), Is.EqualTo(1));
            
            var branch = source.Inventory.SingleOrDefault(i => i.Id == IResource.IdBranch);
            Assert.That(branch, Is.Not.Null);
            Assert.That(branch?.Count, Is.EqualTo(1));
        });
    }
    
    [Test]
    public void UpdateLog_CreatedSingle() {
        var source = new WoodenSource();
        source.People.Add(new Peop {Inventory = [new Resource(IResource.IdHatchet)]});
        
        source.Update(Math.Max(WoodenSource.TimeToForBranchInMs, WoodenSource.TimeToForLogInMs));
        
        Assert.Multiple(() =>
        {
            Assert.That(source.Inventory, Is.Not.Empty);
            Assert.That(source.Inventory.Count(), Is.EqualTo(1));
            
            var log = source.Inventory.SingleOrDefault(i => i.Id == IResource.IdLog);
            Assert.That(log, Is.Not.Null);
            Assert.That(log?.Count, Is.EqualTo(1));
        });
    }
    
    [Test]
    public void UpdateWrongTool_CreatedSingle() {
        var source = new WoodenSource();
        source.People.Add(new Peop {Inventory = [new Resource(IResource.IdPickaxe)]});
        
        source.Update(Math.Max(WoodenSource.TimeToForBranchInMs, WoodenSource.TimeToForLogInMs));
        
        Assert.Multiple(() =>
        {
            Assert.That(source.Inventory, Is.Not.Empty);
            Assert.That(source.Inventory.Count(), Is.EqualTo(1));
            
            var branch = source.Inventory.SingleOrDefault(i => i.Id == IResource.IdBranch);
            Assert.That(branch, Is.Not.Null);
            Assert.That(branch?.Count, Is.EqualTo(1));
        });
    }
    
    [Test]
    public void UpdateMoreThanEnoughTime_CreatedMany() {
        var source = new WoodenSource();
        source.People.Add(new Peop {Count = 2});
        source.People.Add(new Peop {Inventory = [new Resource(IResource.IdHatchet)]});
        
        source.Update(2 * WoodenSource.TimeToForLogInMs);
        
        Assert.Multiple(() =>
        {
            Assert.That(source.Inventory, Is.Not.Empty);
            Assert.That(source.Inventory.Count(), Is.EqualTo(2));

            var branch = source.Inventory.SingleOrDefault(i => i.Id == IResource.IdBranch);
            Assert.That(branch, Is.Not.Null);
            Assert.That(branch?.Count, Is.EqualTo(6));
            
            var log = source.Inventory.SingleOrDefault(i => i.Id == IResource.IdLog);
            Assert.That(log, Is.Not.Null);
            Assert.That(log?.Count, Is.EqualTo(2));
        });
    }
}