using LP.Ui.DevConsole;
using NUnit.Framework;

namespace LP.Ui.Tests.DevConsole;

[TestFixture]
public class ConsoleLineTest
{
    [Test]
    public void Constructor_SetsText()
    {
        var line = new ConsoleLine("Hello", ConsoleStyle.Normal);

        Assert.That(line.Text, Is.EqualTo("Hello"));
    }

    [Test]
    public void Constructor_SetsStyle()
    {
        var line = new ConsoleLine("Hello", ConsoleStyle.Warning);

        Assert.That(line.Style, Is.EqualTo(ConsoleStyle.Warning));
    }
}