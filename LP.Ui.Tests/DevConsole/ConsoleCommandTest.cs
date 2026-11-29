using LP.Ui.DevConsole;
using NUnit.Framework;

namespace LP.Ui.Tests.DevConsole;

[TestFixture]
public class ConsoleCommandTest
{
    [Test]
    public void Execute_CallsDelegate()
    {
        var called = false;
        var command = new ConsoleCommand("test", _ =>
        {
            called = true;
            return new ConsoleResult();
        });

        command.Execute(Array.Empty<string>());

        Assert.That(called, Is.True);
    }

    [Test]
    public void Execute_PassesArguments()
    {
        IReadOnlyList<string>? received = null;
        var arguments = new[] { "stone", "10" };

        var command = new ConsoleCommand("test", args =>
        {
            received = args;
            return new ConsoleResult();
        });

        command.Execute(arguments);

        Assert.That(received, Is.SameAs(arguments));
    }

    [Test]
    public void Execute_ReturnsDelegateResult()
    {
        var expected = new ConsoleResult(
            new ConsoleLine("Hello", ConsoleStyle.Normal));

        var command = new ConsoleCommand("test", _ => expected);

        var actual = command.Execute(Array.Empty<string>());

        Assert.That(actual, Is.SameAs(expected));
    }

    [Test]
    public void Execute_WhenDelegateThrows_ReturnsExceptionResult()
    {
        var command = new ConsoleCommand("test",
            _ => throw new InvalidOperationException("Test exception"));

        var result = command.Execute(Array.Empty<string>());

        Assert.That(result.Lines, Has.Length.EqualTo(1));
        Assert.That(result.Lines[0].Text, Is.EqualTo("Test exception"));
        Assert.That(result.Lines[0].Style, Is.EqualTo(ConsoleStyle.Exception));
    }

    [Test]
    public void Id_IsSet()
    {
        var command = new ConsoleCommand("test", _ => new ConsoleResult());

        Assert.That(command.Id, Is.EqualTo("test"));
    }

    [Test]
    public void Name_DefaultsToId()
    {
        var command = new ConsoleCommand("test", _ => new ConsoleResult());

        Assert.That(command.Name, Is.EqualTo("test"));
    }

    [Test]
    public void Description_DefaultsToEmpty()
    {
        var command = new ConsoleCommand("test", _ => new ConsoleResult());

        Assert.That(command.Description, Is.Empty);
    }

    [Test]
    public void Name_CanBeChanged()
    {
        var command = new ConsoleCommand("test", _ => new ConsoleResult())
        {
            Name = "Test Command"
        };

        Assert.That(command.Name, Is.EqualTo("Test Command"));
    }

    [Test]
    public void IsSameAs_SameIdAndType_ReturnsTrue()
    {
        var command1 = new ConsoleCommand("test", _ => new ConsoleResult());
        var command2 = new ConsoleCommand("test", _ => new ConsoleResult());

        Assert.That(command1.IsSameAs(command2), Is.True);
    }

    [Test]
    public void IsSameAs_DifferentId_ReturnsFalse()
    {
        var command1 = new ConsoleCommand("test1", _ => new ConsoleResult());
        var command2 = new ConsoleCommand("test2", _ => new ConsoleResult());

        Assert.That(command1.IsSameAs(command2), Is.False);
    }

    [Test]
    public void IsSameAs_DifferentType_ReturnsFalse()
    {
        var command = new ConsoleCommand("test", _ => new ConsoleResult());
        var other = new OtherCommand("test");

        Assert.That(command.IsSameAs(other), Is.False);
    }

    private class OtherCommand(string id) : IConsoleCommand
    {
        public string Id { get; } = id;
        public string Name => id;
        public string Description => string.Empty;

        public ConsoleResult Execute(IReadOnlyList<string> arguments) => new();
        
        public bool IsSameAs(IHasId<string> other)
        {
            if (GetType() != other.GetType()) return false;
            return Id == (other as IHasIdAndCount)?.Id;
        }
    }
}