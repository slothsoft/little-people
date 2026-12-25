using LP.GodotGame.Utils;

namespace LP.Godot.Tests.Utils;

[TestFixture]
public class FallbackResolverTest {
    
    private FallbackResolver<string, string> _classUnderTest = null!;
    
    [SetUp]
    public void SetUp() {
        _classUnderTest = new();
        _classUnderTest.Fallbacks.Add("en", "default");
        _classUnderTest.Fallbacks.Add("en_us", "en");
        
        // Saxon falls back to German as spoken in Germany falls back to German falls back to default
        _classUnderTest.Fallbacks.Add("de", "default");
        _classUnderTest.Fallbacks.Add("de_de", "de");
        _classUnderTest.Fallbacks.Add("de_sn", "de_de");
        _classUnderTest.Fallbacks.Add("de_at", "de");
    }
    
    [Test]
    public void Add_Simple() {
        _classUnderTest.Add("default", "kapo");
        
        Assert.That(_classUnderTest["default"], Is.EqualTo("kapo"));
    }
    
    [Test]
    public void AddKeyValue_Simple() {
        _classUnderTest.Add(new KeyValuePair<string, string>("default", "kapo"));
        
        Assert.That(_classUnderTest["default"], Is.EqualTo("kapo"));
    }
    
    [Test]
    public void Set_Simple() {
        _classUnderTest["default"] = "kapo";
        
        Assert.That(_classUnderTest["default"], Is.EqualTo("kapo"));
    }
    
    [Test]
    public void Remove_Simple() {
        _classUnderTest["default"] = "kapo";
        _classUnderTest.Remove("default");
        
        Assert.That(_classUnderTest.ContainsKey("default"), Is.False);
    }
    
    [Test]
    public void Get_FallbackOnce() {
        _classUnderTest["default"] = "kapo";
        
        Assert.That(_classUnderTest["en"], Is.EqualTo("kapo"));
    }
    
    [Test]
    public void Get_NoFallbackOnce() {
        _classUnderTest["default"] = "kapo";
        _classUnderTest["de"] = "Kopf";
        
        Assert.That(_classUnderTest["de"], Is.EqualTo("Kopf"));
    }
    
    [Test]
    public void Get_NoFallback() {
        _classUnderTest["default"] = "kapo";
        
        var exception = Assert.Throws<KeyNotFoundException>(() => _ = _classUnderTest["ru"]);
        
        Assert.That(exception.Message, Is.EqualTo("The given key 'ru' was not present in the dictionary."));
    }
    
    [Test]
    public void Get_FallbackTwice() {
        _classUnderTest["default"] = "kapo";
        
        Assert.That(_classUnderTest["en_us"], Is.EqualTo("kapo"));
    }
    
    [Test]
    public void Get_NoFallbackTwice() {
        _classUnderTest["default"] = "kapo";
        _classUnderTest["de_sn"] = "Nischel";
        
        Assert.That(_classUnderTest["de_sn"], Is.EqualTo("Nischel"));
    }
    
    [Test]
    public void Get_FallbackOnceNotTwice() {
        _classUnderTest["default"] = "kapo";
        _classUnderTest["de"] = "Kopf";
        
        Assert.That(_classUnderTest["de_sn"], Is.EqualTo("Kopf"));
    }
    
    [Test]
    public void Get_Unknown() {
        var exception = Assert.Throws<KeyNotFoundException>(() => _ = _classUnderTest["default"]);
        
        Assert.That(exception.Message, Is.EqualTo("The given key 'default' was not present in the dictionary."));
    }

    [Test]
    public void Clear() {
        _classUnderTest["default"] = "kapo";
        
        _classUnderTest.Clear();
        
        Assert.That(_classUnderTest.ContainsKey("default"), Is.False);
    }
    
    [Test]
    public void Keys_Simple() {
        _classUnderTest["ru"] = "голова";
        
        Assert.That(_classUnderTest.Keys, Is.EquivalentTo(new List<string> { "ru" }));
    }

    [Test]
    public void Keys_OneFallback() {
        _classUnderTest["de_de"] = "Kopf";
        
        Assert.That(_classUnderTest.Keys, Is.EquivalentTo(new List<string> { "de_de",  "de_sn" }));
    }
    
    [Test]
    public void Keys_TwoFallbacks() {
        _classUnderTest["de"] = "Kopf";
        
        Assert.That(_classUnderTest.Keys, Is.EquivalentTo(new List<string> { "de", "de_de", "de_at", "de_sn" }));
    }
    
    [Test]
    public void Keys_AllFallbacks() {
        _classUnderTest["default"] = "kapo";
        
        Assert.That(_classUnderTest.Keys, Is.EquivalentTo(new List<string> { "default", "en", "en_us", "de", "de_de", "de_at", "de_sn" }));
    }
    
    [Test]
    public void Count_Simple() {
        _classUnderTest["ru"] = "голова";
        
        Assert.That(_classUnderTest.Count, Is.EqualTo(1));
    }

    [Test]
    public void Count_OneFallback() {
        _classUnderTest["de_de"] = "Kopf";
        
        Assert.That(_classUnderTest.Count, Is.EqualTo(2));
    }
    
    [Test]
    public void Count_TwoFallbacks() {
        _classUnderTest["de"] = "Kopf";
        
        Assert.That(_classUnderTest.Count, Is.EqualTo(4));
    }
    
    [Test]
    public void Count_AllFallbacks() {
        _classUnderTest["default"] = "kapo";
        
        Assert.That(_classUnderTest.Count, Is.EqualTo(7));
    }
    
    [Test]
    public void Keys() {
        _classUnderTest["de_de"] = "Kopf";
        
        Assert.That(_classUnderTest.Values, Is.EquivalentTo(new List<string> { "Kopf" }));
    }
    
    [Test]
    public void TryGetValue_Simple() {
        _classUnderTest["default"] = "kapo";
        
        Assert.That(_classUnderTest.TryGetValue("default", out var value), Is.True);
        Assert.That(value, Is.EqualTo("kapo"));
    }
    
    [Test]
    public void TryGetValue_FallbackOnce() {
        _classUnderTest["default"] = "kapo";
        
        Assert.That(_classUnderTest.TryGetValue("en", out var value), Is.True);
        Assert.That(value, Is.EqualTo("kapo"));
    }
    
    [Test]
    public void TryGetValue_NoFallbackOnce() {
        _classUnderTest["default"] = "kapo";
        _classUnderTest["de"] = "Kopf";
        
        Assert.That(_classUnderTest.TryGetValue("de", out var value), Is.True);
        Assert.That(value, Is.EqualTo("Kopf"));
    }
    
    [Test]
    public void TryGetValue_NoFallback() {
        _classUnderTest["default"] = "kapo";
        
        Assert.That(_classUnderTest.TryGetValue("ru", out var _), Is.False);
    }
    
    [Test]
    public void TryGetValue_FallbackTwice() {
        _classUnderTest["default"] = "kapo";
        
        Assert.That(_classUnderTest.TryGetValue("en_us", out var value), Is.True);
        Assert.That(value, Is.EqualTo("kapo"));
    }
    
    [Test]
    public void TryGetValue_NoFallbackTwice() {
        _classUnderTest["default"] = "kapo";
        _classUnderTest["de_sn"] = "Nischel";
        
        Assert.That(_classUnderTest.TryGetValue("de_sn", out var value), Is.True);
        Assert.That(value, Is.EqualTo("Nischel"));
    }
    
    [Test]
    public void TryGetValue_FallbackOnceNotTwice() {
        _classUnderTest["default"] = "kapo";
        _classUnderTest["de"] = "Kopf";
        
        Assert.That(_classUnderTest.TryGetValue("de_sn", out var value), Is.True);
        Assert.That(value, Is.EqualTo("Kopf"));
    }
    
    [Test]
    public void GetEnumerator_Simple()
    {
        _classUnderTest["ru"] = "голова";

        var result = _classUnderTest.ToList();

        Assert.That(result, Is.EquivalentTo(new[]
        {
            new KeyValuePair<string, string>("ru", "голова")
        }));
    }

    [Test]
    public void GetEnumerator_AllFallbacks()
    {
        _classUnderTest["default"] = "kapo";

        var result = _classUnderTest.ToList();

        Assert.That(result, Is.EquivalentTo(new[]
        {
            new KeyValuePair<string, string>("default", "kapo"),
            new KeyValuePair<string, string>("en", "kapo"),
            new KeyValuePair<string, string>("en_us", "kapo"),
            new KeyValuePair<string, string>("de", "kapo"),
            new KeyValuePair<string, string>("de_de", "kapo"),
            new KeyValuePair<string, string>("de_sn", "kapo"),
            new KeyValuePair<string, string>("de_at", "kapo")
        }));
    }
    
    [Test]
    public void CopyTo_Simple()
    {
        _classUnderTest["ru"] = "голова";

        var result = new KeyValuePair<string, string>[1];

        _classUnderTest.CopyTo(result, 0);

        Assert.That(result, Is.EquivalentTo(new[]
        {
            new KeyValuePair<string, string>("ru", "голова")
        }));
    }

    [Test]
    public void CopyTo_WithFallbacks()
    {
        _classUnderTest["de"] = "Kopf";

        var result = new KeyValuePair<string, string>[4];

        _classUnderTest.CopyTo(result, 0);

        Assert.That(result, Is.EquivalentTo(new[]
        {
            new KeyValuePair<string, string>("de", "Kopf"),
            new KeyValuePair<string, string>("de_de", "Kopf"),
            new KeyValuePair<string, string>("de_at", "Kopf"),
            new KeyValuePair<string, string>("de_sn", "Kopf")
        }));
    }

    [Test]
    public void CopyTo_WithArrayOffset()
    {
        _classUnderTest["ru"] = "голова";
        
        var result = new KeyValuePair<string, string>[2];

        _classUnderTest.CopyTo(result, 1);

        Assert.That(result[0], Is.EqualTo(default(KeyValuePair<string, string>)));
        Assert.That(result[1].Key, Is.EqualTo("ru"));
    }

    [Test]
    public void CopyTo_ArrayTooSmall()
    {
        _classUnderTest["default"] = "kapo";

        var result = Array.Empty<KeyValuePair<string, string>>();

        Assert.Throws<ArgumentException>(() => _classUnderTest.CopyTo(result, 0));
    }

    [Test]
    public void CopyTo_NegativeIndex()
    {
        var result = new KeyValuePair<string, string>[1];

        Assert.Throws<ArgumentOutOfRangeException>(() => _classUnderTest.CopyTo(result, -1));
    }

    [Test]
    public void Contains_Simple()
    {
        _classUnderTest["default"] = "kapo";

        Assert.That(_classUnderTest.Contains(new KeyValuePair<string, string>("default", "kapo")),  Is.True);
    }

    [Test]
    public void Contains_Fallback()
    {
        _classUnderTest["default"] = "kapo";

        Assert.That(_classUnderTest.Contains(new KeyValuePair<string, string>("de_sn", "kapo")), Is.True);
    }

    [Test]
    public void Contains_WrongValue()
    {
        _classUnderTest["default"] = "kapo";

        Assert.That(_classUnderTest.Contains(new KeyValuePair<string, string>("default", "Kopf")), Is.False);
    }

    [Test]
    public void Contains_Unknown()
    {
        Assert.That(_classUnderTest.Contains(new KeyValuePair<string, string>("ru", "голова")), Is.False);
    }
}