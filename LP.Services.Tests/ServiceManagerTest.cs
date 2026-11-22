using LP.Constructions;
using LP.TestHarness;

namespace LP.Services.Tests;

[TestFixture]
public class ServiceManagerTest() : AbstractManagerTest<string, ServiceDescriptor>(() => new ServiceManager())
{
    public record Service1;
    public record Service2;
    
    protected override ServiceDescriptor CreateDescriptor1()
    {
        return ServiceDescriptor.ForType(typeof(Service1));
    }

    protected override ServiceDescriptor CreateDescriptor2()
    {
        return ServiceDescriptor.ForType(typeof(Service2));
    }

    public record Service3(string id);
    
    [Test]
    public void TestGetSingletonOfType()
    {
        Manager.Register(ServiceDescriptor.ForType(typeof(Service1)));
        
        var service1 = ((IServiceManager)Manager).GetSingleton<Service1>();
        Assert.That(service1, Is.Not.Null);
        
        var service2 = ((IServiceManager)Manager).GetSingleton<Service1>();
        Assert.That(service2, Is.Not.Null);
        Assert.That(service2, Is.SameAs(service1));
    }
    
    [Test]
    public void TestGetSingleton()
    {
        const string id = "some id";
        int[] called = [ 0 ];
        Manager.Register(new ServiceDescriptor(id, () => new Service3("id=" + called[0]++)));
        Assert.That(called[0], Is.EqualTo(0));

        var service = ((IServiceManager)Manager).GetSingleton(id);
        Assert.That(((Service3)service).id, Is.EqualTo("id=0"));
        
        Assert.That(called[0], Is.EqualTo(1));
        
        service = ((IServiceManager)Manager).GetSingleton(id);
        Assert.That(((Service3)service).id, Is.EqualTo("id=0"));
        
        Assert.That(called[0], Is.EqualTo(1));
    }
}