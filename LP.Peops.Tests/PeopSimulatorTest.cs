namespace LP.Peops.Tests;

[TestFixture]
public partial class PeopSimulatorTest
{
    private PeopSimulator _simulator = null!;

    [SetUp]
    public void SetUp()
    {
        _simulator = new PeopSimulator();
    }
}