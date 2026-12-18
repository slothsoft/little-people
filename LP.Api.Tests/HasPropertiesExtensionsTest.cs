namespace LP.Api.Tests;

[TestFixture]
public class HasPropertiesExtensionsTest
{
    private readonly HasProperties _classUnderTest = new();

    [Test]
    [TestCase("value")]
    [TestCase("")]
    [TestCase(null)]
    public void StringProperty(string? value)
    {
        var key = Guid.NewGuid().ToString();
        _classUnderTest.SetProperty(key, value);

        Assert.That(_classUnderTest.GetProperty(key), Is.EqualTo(value));
    }

    [Test]
    [TestCase(-7)]
    [TestCase(0)]
    [TestCase(42)]
    [TestCase(null)]
    public void IntProperty(int? value)
    {
        var key = Guid.NewGuid().ToString();
        _classUnderTest.SetProperty(key, value);

        Assert.That(_classUnderTest.GetIntProperty(key), Is.EqualTo(value));
    }
    
    [Test]
    public void CreateIntProperty()
    {
        var key = Guid.NewGuid().ToString();
        var expectedValue = 42;
        
        var value = _classUnderTest.GetOrCreateIntProperty(key, () => expectedValue);
        Assert.That(value, Is.EqualTo(expectedValue));
        
        value = _classUnderTest.GetOrCreateIntProperty(key, () => 23);
        Assert.That(value, Is.EqualTo(expectedValue));
        
        var nullValue = _classUnderTest.GetIntProperty(key);
        Assert.That(nullValue, Is.EqualTo(expectedValue));
    }
}