namespace LP.Services.Tests;

public abstract class AbstractManagerTest<TId, TDescriptor>(Func<AbstractManager<TId, TDescriptor>> factory)
    where TId : class
    where TDescriptor : IHasId<TId> 
{
    protected AbstractManager<TId, TDescriptor> Manager;
    
    [SetUp]
    public void SetUp()
    {
        Manager = factory();
    }
    
    [Test]
    public void TestRegisterAndGet()
    {
        var descriptor = CreateDescriptor1();
        
        Manager.Register(descriptor);
        Assert.That(Manager.Get(descriptor.Id), Is.EqualTo(descriptor));
    }

    protected abstract TDescriptor CreateDescriptor1();
    
    [Test]
    public void TestFindAll()
    {
        var descriptor = CreateDescriptor1();
        
        Manager.Register(descriptor);
        Assert.That(Manager.FindAll(), Is.EquivalentTo(new List<TDescriptor> { descriptor }));
    }
    
    [Test]
    public void TestFindAllMultiple()
    {
        var descriptor1 = CreateDescriptor1();
        var descriptor2 = CreateDescriptor2();
        
        Manager.Register(descriptor1);
        Manager.Register(descriptor2);
        Assert.That(Manager.FindAll(), Is.EquivalentTo(new List<TDescriptor> { descriptor1, descriptor2 }));
    }
    
    protected abstract TDescriptor CreateDescriptor2();

    [Test]
    public void TestRegisterTwice()
    {
        var descriptor = CreateDescriptor1();
        
        Manager.Register(descriptor);
        var exception = Assert.Throws(typeof(ArgumentException), () => Manager.Register(descriptor));
        
        Assert.That(exception.Message, Is.EqualTo($"Descriptor with ID {descriptor.Id} is already registered!"));
    }
}