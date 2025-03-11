using System.Text.Json;

namespace LP.Savegame.Tests.Json;

// the converter used is the usual ones for collections etc.
public class StorageJsonConverterTest {
    [Test]
    [TestCaseSource(nameof(CreateJsonData))]
    public void Serialize<TItem>(string expected, IStorage<TItem> input)
        where TItem : class, IHasId, IHasCount {
        var options = new JsonSerializerOptions();
        options.Converters.Add(new PeopJsonConverter());
        options.Converters.Add(new ResourceJsonConverter());

        var actual = JsonSerializer.Serialize(input, options);

        Assert.That(actual, Is.EqualTo(expected));
    }

    internal static IEnumerable<TestCaseData> CreateJsonData() {
        yield return new TestCaseData("[]", new Storage<IResource>());
        yield return new TestCaseData("[\"123456789:3\"]",
            new Storage<IResource> {
                new Resource("123456789", 3),
            });

        yield return new TestCaseData("[\"abcdef:7\",\"ghijkl:1\"]",
            new Storage<IResource> {
                new Resource("abcdef", 7),
                new Resource("ghijkl"),
            });

        yield return new TestCaseData("[]", new Storage<IPeop>());
    }

    [Test]
    [TestCaseSource(nameof(CreateJsonData))]
    public void Deserialize<TItem>(string input, IStorage<TItem> expected)
        where TItem : class, IHasId, IHasCount {
        var options = new JsonSerializerOptions();
        options.Converters.Add(new PeopJsonConverter());
        options.Converters.Add(new ResourceJsonConverter());

        var actual = (IStorage<TItem>) JsonSerializer.Deserialize(input, expected.GetType(), options)!;

        Assert.That(actual.Stringify(), Is.EqualTo(expected.Stringify()));
    }
}