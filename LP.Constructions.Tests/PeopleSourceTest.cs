namespace LP.Constructions.Tests;

public class PeopleSourceTest {

    [Test]
    public void BeforeUpdate_Empty() {
        var source = new PeopleSource();
        Assert.That(source.People, Is.Empty);
    }
    
    [Test]
    public void UpdateZero_Empty() {
        var source = new PeopleSource();
        source.Update(0);
        Assert.That(source.People, Is.Empty);
    }
    
    [Test]
    public void UpdateEnoughTime_CreatedSingle() {
        var source = new PeopleSource();
        source.Update(PeopleSource.TimeToExecuteInMs);
        Assert.That(source.People, Is.Not.Empty);
        Assert.That(source.People.Count(), Is.EqualTo(1));
    }
    
    [Test]
    public void UpdateMoreThanEnoughTime_CreatedMany() {
        var source = new PeopleSource();
        source.Update(3 * PeopleSource.TimeToExecuteInMs);
        Assert.That(source.People, Is.Not.Empty);
        Assert.That(source.People.Count(), Is.EqualTo(1));
        Assert.That(source.People.Single().Count, Is.EqualTo(3));
    }
    
    [Test]
    public void UpdateCollectedTime_CreatedSingle() {
        var source = new PeopleSource();
        
        source.Update(PeopleSource.TimeToExecuteInMs / 2);
        Assert.That(source.People, Is.Empty);
        
        source.Update(PeopleSource.TimeToExecuteInMs / 2);
        Assert.That(source.People, Is.Not.Empty);
        Assert.That(source.People.Count(), Is.EqualTo(1));
    }
}