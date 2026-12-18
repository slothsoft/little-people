using Godot;
using LP.GodotGame.Utils;

namespace LP.Godot.Tests.Utils;

[TestFixture]
public class GodotHasPropertiesExtensionsTest
{
    private readonly HasProperties _classUnderTest = new();

    [Test]
    [TestCase("#FF7700")]
    [TestCase("#004488bb")]
    [TestCase(null)]
    public void ColorProperty(string? hex)
    {
        var key = Guid.NewGuid().ToString();
        var value = hex == null ? (Color?) null : Color.FromHtml(hex);
        _classUnderTest.SetProperty(key, value);

        Assert.That(_classUnderTest.GetColorProperty(key), Is.EqualTo(value));
    }
    
    [Test]
    public void CreateColorProperty()
    {
        var key = Guid.NewGuid().ToString();
        var expectedValue = Colors.Chartreuse;
        
        var value = _classUnderTest.GetOrCreateColorProperty(key, () => expectedValue);
        Assert.That(value, Is.EqualTo(expectedValue));
        
        value = _classUnderTest.GetOrCreateColorProperty(key, () => Colors.Red);
        Assert.That(value, Is.EqualTo(expectedValue));
        
        var nullValue = _classUnderTest.GetColorProperty(key);
        Assert.That(nullValue, Is.EqualTo(expectedValue));
    }
}