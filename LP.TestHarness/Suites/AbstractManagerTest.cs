namespace LP.TestHarness;

public abstract class AbstractManagerTest<TId, TDescriptor>(Func<IManager<TId, TDescriptor>> factory)
    where TId : class
    where TDescriptor : IHasId<TId> 
{
    protected IManager<TId, TDescriptor> Manager;
    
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
    public void TestUnknownGet()
    {
        // we actually don't need a specific exception here, but ¯\_( ͡° ͜ʖ ͡°)_/¯
        var exception = Assert.Throws<KeyNotFoundException>(() => Manager.Get(CreateDescriptor1().Id));
        
        Assert.That(exception, Is.Not.Null);
    }
    
    [Test]
    public void TestRegisterAndFind()
    {
        var descriptor = CreateDescriptor1();
        
        Manager.Register(descriptor);
        Assert.That(Manager.Find(descriptor.Id), Is.EqualTo(descriptor));
    }
    
    [Test]
    public void TestUnknownFind()
    {
        Assert.That(Manager.Find(CreateDescriptor1().Id), Is.Null);
    }
    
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