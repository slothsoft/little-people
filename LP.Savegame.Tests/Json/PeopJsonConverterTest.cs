using LP.Savegame.Json;
using Newtonsoft.Json;

namespace LP.Savegame.Tests.Json;

public class PeopJsonConverterTest {
    [Test]
    [TestCaseSource(nameof(CreateJsonData))]
    public void Serialize(string expected, IPeop input) {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new PeopJsonConverter());

        var actual = JsonConvert.SerializeObject(input, settings);

        Assert.That(actual, Is.EqualTo(expected));
    }

    internal static IEnumerable<TestCaseData> CreateJsonData() {
        yield return new TestCaseData("\"1234567890:birb:123:456:789:True:()\"",
            new Peop("1234567890") {
                Count = 123,
                CurrentProgress = 456,
                TimeLeftToSimulate = 789,
            });

        yield return new TestCaseData("\"1234567890:birb:123:456:789:True:(abcd:111:::)\"",
            new Peop("1234567890") {
                Count = 123,
                CurrentProgress = 456,
                TimeLeftToSimulate = 789,
                Inventory = new Storage<IResource> {
                    new Resource("abcd", 111),
                },
            });

        yield return new TestCaseData("\"1234567890:fishi:123:456:789:False:(abcd:111:::|defg:222:::)\"",
            new Peop("1234567890", "fishi") {
                Count = 123,
                CurrentProgress = 456,
                TimeLeftToSimulate = 789,
                AllowPeopsMerge = false,
                Inventory = new Storage<IResource> {
                    new Resource("abcd", 111),
                    new Resource("defg", 222),
                },
            });
    }

    [Test]
    [TestCaseSource(nameof(CreateJsonData))]
    public void Deserialize(string input, IPeop expected) {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new PeopJsonConverter());

        var actual = JsonConvert.DeserializeObject<IPeop>(input, settings);

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.Stringify(), Is.EqualTo(expected.Stringify()));
    }
}