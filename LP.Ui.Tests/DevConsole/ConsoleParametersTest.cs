using LP.Ui.DevConsole;

namespace LP.Ui.Tests.DevConsole;

public class ConsoleParametersTest
{
    [Test]
    [TestCase("true", true)]
    [TestCase("True", true)]
    [TestCase("TRUE", true)]
    [TestCase("faLse", false)]
    [TestCase("ON", true)]
    [TestCase("off", false)]
    [TestCase("1", true)]
    [TestCase("0", false)]
    public void ParseBool_ValidValues(string value, bool expected)
    {
        Assert.That(ConsoleParameters.ParseBool(value, out var actual), Is.True);

        Assert.That(actual, Is.EqualTo(expected));
    }
    
    [Test]
    [TestCase("bla")]
    [TestCase("-")]
    public void ParseBool_InvalidValues(string value)
    {
        Assert.That(ConsoleParameters.ParseBool(value, out var actual), Is.False);

        Assert.That(actual, Is.Null);
    }
}