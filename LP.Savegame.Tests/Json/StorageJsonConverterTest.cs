using Newtonsoft.Json;

namespace LP.Savegame.Tests.Json;

// the converter used is the usual ones for collections etc.
public class StorageJsonConverterTest {
    [Test]
    [TestCaseSource(nameof(CreateJsonData))]
    public void Serialize<TItem>(string expected, IStorage<TItem> input)
        where TItem : class, IHasId, IHasCount {
        var settings = new JsonSerializerSettings {
            TypeNameHandling = TypeNameHandling.Auto,
        };

        settings.Converters.Add(new PeopJsonConverter());
        settings.Converters.Add(new ResourceJsonConverter());
        settings.Converters.Add(new StorageJsonConverter<IPeop>());
        settings.Converters.Add(new StorageJsonConverter<IResource>());

        var actual = JsonConvert.SerializeObject(input, settings);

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
        yield return new TestCaseData("[\"QWERTY:1:::()\"]",
            new Storage<IPeop> {
                new Peop("QWERTY"),
            });

        yield return new TestCaseData("[\"ASDFG:1:::(abcdef:1)\",\"YXCVB:1:::()\"]",
            new Storage<IPeop> {
                new Peop("ASDFG") {
                    Inventory = new Storage<IResource>([new Resource("abcdef")]),
                },
                new Peop("YXCVB"),
            });
    }

    [Test]
    [TestCaseSource(nameof(CreateJsonData))]
    public void Deserialize<TItem>(string input, IStorage<TItem> expected)
        where TItem : class, IHasId, IHasCount {
        var settings = new JsonSerializerSettings {
            TypeNameHandling = TypeNameHandling.Auto,
        };

        settings.Converters.Add(new PeopJsonConverter());
        settings.Converters.Add(new ResourceJsonConverter());
        settings.Converters.Add(new StorageJsonConverter<IPeop>());
        settings.Converters.Add(new StorageJsonConverter<IResource>());

        var actual = JsonConvert.DeserializeObject<IStorage<TItem>>(input, settings);

        Assert.That(actual!.Stringify(), Is.EqualTo(expected.Stringify()));
    }
}