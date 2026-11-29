using LP.Ui.DevConsole;
using NUnit.Framework;

namespace LP.Ui.Tests.DevConsole;

[TestFixture]
public class ConsoleResultTest
{
    [Test]
    public void Constructor_WithSingleLine_StoresLine()
    {
        var line = new ConsoleLine("Hello", ConsoleStyle.Normal);
        var result = new ConsoleResult(line);

        Assert.That(result.Lines, Has.Length.EqualTo(1));
        Assert.That(result.Lines[0], Is.SameAs(line));
    }

    [Test]
    public void Constructor_WithMultipleLines_StoresAllLines()
    {
        var lines = new[]
        {
            new ConsoleLine("First", ConsoleStyle.Normal),
            new ConsoleLine("Second", ConsoleStyle.Warning),
            new ConsoleLine("Third", ConsoleStyle.Error),
        };

        var result = new ConsoleResult(lines);

        Assert.That(result.Lines, Has.Length.EqualTo(3));
        Assert.That(result.Lines, Is.EqualTo(lines));
    }

    [Test]
    public void Constructor_WithNoLines_CreatesEmptyResult()
    {
        var result = new ConsoleResult();

        Assert.That(result.Lines, Is.Empty);
    }

    [Test]
    public void Lines_PreserveOrder()
    {
        var result = new ConsoleResult(
            new ConsoleLine("A", ConsoleStyle.Normal),
            new ConsoleLine("B", ConsoleStyle.Normal));

        Assert.That(result.Lines[0].Text, Is.EqualTo("A"));
        Assert.That(result.Lines[1].Text, Is.EqualTo("B"));
    }
}