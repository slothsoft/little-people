using LP.TestHarness;

namespace LP.Constructions.Tests;

public class PeopleSourceTest
{
    [Test]
    public void BeforeUpdate_Empty()
    {
        var source = new PeopleSource();
        Assert.That(source.People, Is.Empty);
    }

    [Test]
    public void UpdateZero_Empty()
    {
        var source = new PeopleSource();
        source.UpdateSelf(0);
        Assert.That(source.People, Is.Empty);
    }

    [Test]
    public void UpdateEnoughTime_CreatedSingle()
    {
        var source = new PeopleSource();
        source.UpdateSelf(PeopleSource.TimeToExecuteInMs);
        Assert.That(source.People, Is.Not.Empty);
        Assert.That(source.People.Count(), Is.EqualTo(1));
    }

    [Test]
    public void UpdateMoreThanEnoughTime_CreatedMany()
    {
        var source = new PeopleSource();
        source.UpdateSelf(3 * PeopleSource.TimeToExecuteInMs);
        Assert.That(source.People, Is.Not.Empty);
        Assert.That(source.People.CountElements(), Is.EqualTo(3));
    }

    [Test]
    public void UpdateCollectedTime_CreatedSingle()
    {
        var source = new PeopleSource();

        source.UpdateSelf(PeopleSource.TimeToExecuteInMs / 2);
        Assert.That(source.People, Is.Empty);

        source.UpdateSelf(PeopleSource.TimeToExecuteInMs / 2);
        Assert.That(source.People, Is.Not.Empty);
        Assert.That(source.People.CountElements(), Is.EqualTo(1));
    }

    [Test]
    public void UpdateMoreThanEnoughTime_CreateManyUntilLimit()
    {
        var source = new PeopleSource
        {
            MaxCount = 3,
        };
        source.UpdateSelf(5 * PeopleSource.TimeToExecuteInMs);
        Assert.That(source.People, Is.Not.Empty);
        Assert.That(source.People.CountElements(), Is.EqualTo(3));
    }
}