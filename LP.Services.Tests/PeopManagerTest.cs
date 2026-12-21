using LP.TestHarness;

namespace LP.Services.Tests;

[TestFixture]
public class PeopManagerTest() : AbstractManagerTest<string, PeopDescriptor>(() => new PeopManager())
{
    protected override PeopDescriptor CreateDescriptor1()
    {
        return new PeopDescriptor("one", _ => new TestPeop());
    }

    protected override PeopDescriptor CreateDescriptor2()
    {
        return new PeopDescriptor("two", _ => new TestPeop());
    }
}