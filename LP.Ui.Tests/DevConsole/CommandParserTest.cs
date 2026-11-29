using LP.Ui.DevConsole;
using NUnit.Framework;

namespace LP.Ui.Tests.DevConsole;

[TestFixture]
public class CommandParserTest
{
    private CommandManager _registry;
    private CommandParser _parser;
    private TestCommand _command;

    [SetUp]
    public void SetUp()
    {
        _registry = new CommandManager();
        _command = new TestCommand("test");
        _registry.Register(_command); // ggf. an deine Registry-API anpassen
        _parser = new CommandParser(_registry);
    }

    [Test]
    public void Parse_EmptyInput_DoesNotExecuteCommand()
    {
        var result = _parser.Parse("");

        Assert.That(_command.Executed, Is.False);
    }

    [Test]
    public void Parse_WhitespaceInput_DoesNotExecuteCommand()
    {
        var result = _parser.Parse("   ");

        Assert.That(_command.Executed, Is.False);
    }

    [Test]
    public void Parse_CommandWithoutArguments_ExecutesCommand()
    {
        _parser.Parse("test");

        Assert.That(_command.Executed, Is.True);
        Assert.That(_command.Arguments, Is.Empty);
    }

    [Test]
    public void Parse_CommandWithOneArgument_PassesArgument()
    {
        _parser.Parse("test stone");

        Assert.That(_command.Arguments, Is.EqualTo(new[] { "stone" }));
    }

    [Test]
    public void Parse_CommandWithMultipleArguments_PassesArguments()
    {
        _parser.Parse("test stone 10");

        Assert.That(_command.Arguments, Is.EqualTo(new[] { "stone", "10" }));
    }

    [Test]
    public void Parse_LeadingWhitespace_IsIgnored()
    {
        _parser.Parse("   test stone");

        Assert.That(_command.Executed, Is.True);
        Assert.That(_command.Arguments, Is.EqualTo(new[] { "stone" }));
    }

    [Test]
    public void Parse_TrailingWhitespace_IsIgnored()
    {
        _parser.Parse("test stone   ");

        Assert.That(_command.Arguments, Is.EqualTo(new[] { "stone" }));
    }

    [Test]
    public void Parse_MultipleWhitespaceSeparatesArguments()
    {
        _parser.Parse("test   stone    10");

        Assert.That(_command.Arguments, Is.EqualTo(new[] { "stone", "10" }));
    }

    [Test]
    public void Parse_UnknownCommand_ReturnsError()
    {
        var result = _parser.Parse("unknown");

        Assert.That(result.Lines, Is.Not.Empty);
        Assert.That(result.Lines, Has.Length.EqualTo(2));
        Assert.That(result.Lines[0].Text, Is.EqualTo("> unknown"));
        Assert.That(result.Lines[0].Style, Is.EqualTo(ConsoleStyle.Normal));
        Assert.That(result.Lines[1].Text, Is.EqualTo("Command unknown was not found!"));
        Assert.That(result.Lines[1].Style, Is.EqualTo(ConsoleStyle.Error));
    }

    [Test]
    public void Parse_ReturnsCommandResult()
    {
        var expected = new ConsoleResult(new ConsoleLine("Executed", ConsoleStyle.Normal));

        _command.Result = expected;

        var actual = _parser.Parse("test");

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.Lines, Has.Length.EqualTo(2));
        Assert.That(actual.Lines[0].Text, Is.EqualTo("> test"));
        Assert.That(actual.Lines[0].Style, Is.EqualTo(ConsoleStyle.Normal));
        Assert.That(actual.Lines[1].Text, Is.EqualTo("Executed"));
        Assert.That(actual.Lines[1].Style, Is.EqualTo(ConsoleStyle.Normal));
    }
    
    [Test]
    public void Parse_Help_ReturnsAllCommands()
    {
        _registry.Register(new HelpCommand(_registry));
        var actual = _parser.Parse("help");

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.Lines, Has.Length.EqualTo(3));
        Assert.That(actual.Lines[0].Text, Is.EqualTo("> help"));
        Assert.That(actual.Lines[0].Style, Is.EqualTo(ConsoleStyle.Normal));
        Assert.That(actual.Lines[1].Text, Is.EqualTo("help                 Shows the help"));
        Assert.That(actual.Lines[1].Style, Is.EqualTo(ConsoleStyle.Normal));
        Assert.That(actual.Lines[2].Text, Is.EqualTo("test                 test"));
        Assert.That(actual.Lines[2].Style, Is.EqualTo(ConsoleStyle.Normal));
    }
    
    [Test]
    public void Parse_Help_ForSpecificCommand()
    {
        _registry.Register(new HelpCommand(_registry));
        var actual = _parser.Parse("help test");

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.Lines, Has.Length.EqualTo(2));
        Assert.That(actual.Lines[0].Text, Is.EqualTo("> help test"));
        Assert.That(actual.Lines[0].Style, Is.EqualTo(ConsoleStyle.Normal));
        Assert.That(actual.Lines[1].Text, Is.EqualTo("this is a description"));
        Assert.That(actual.Lines[1].Style, Is.EqualTo(ConsoleStyle.Normal));
    }

    [Test]
    public void Parse_Help_ForSpecificUnknownCommand()
    {
        _registry.Register(new HelpCommand(_registry));
        var actual = _parser.Parse("help blob");

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.Lines, Has.Length.EqualTo(4));
        Assert.That(actual.Lines[0].Text, Is.EqualTo("> help blob"));
        Assert.That(actual.Lines[0].Style, Is.EqualTo(ConsoleStyle.Normal));
        Assert.That(actual.Lines[1].Text, Is.EqualTo("Command blob was not found!"));
        Assert.That(actual.Lines[1].Style, Is.EqualTo(ConsoleStyle.Error));
        Assert.That(actual.Lines[2].Text, Is.EqualTo("help                 Shows the help"));
        Assert.That(actual.Lines[2].Style, Is.EqualTo(ConsoleStyle.Normal));
        Assert.That(actual.Lines[3].Text, Is.EqualTo("test                 test"));
        Assert.That(actual.Lines[3].Style, Is.EqualTo(ConsoleStyle.Normal));
    }
    
    [Test]
    public void Parse_ArgumentsPreserveOrder()
    {
        _parser.Parse("test one two three");

        Assert.That(_command.Arguments, Is.EqualTo(new[] { "one", "two", "three" }));
    }
}