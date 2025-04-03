using Newtonsoft.Json;

namespace LP.Savegame.Tests.Json;

public class ResourceJsonConverterTest {
    [Test]
    [TestCaseSource(nameof(CreateJsonData))]
    public void Serialize(string expected, IResource input) {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new ResourceJsonConverter());

        var actual = JsonConvert.SerializeObject(input, settings);

        Assert.That(actual, Is.EqualTo(expected));
    }

    internal static IEnumerable<TestCaseData> CreateJsonData() {
        yield return new TestCaseData("\"1234567890:123:::\"",
            new Resource("1234567890") {
                Count = 123,
            });

        yield return new TestCaseData("\"0987654321:1:456::\"",
            new Resource("0987654321") {
                CurrentProgress = 456,
            });

        yield return new TestCaseData("\"1122334455:1::987:\"",
            new Resource("1122334455") {
                TimeLeftToSimulate = 987,
            });
    }

    [Test]
    [TestCaseSource(nameof(CreateJsonData))]
    public void Deserialize(string input, IResource expected) {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new ResourceJsonConverter());

        var actual = JsonConvert.DeserializeObject<IResource>(input, settings);

        Assert.That(actual, Is.EqualTo(expected));
    }
}