using System.Text.Json;

namespace LP.Savegame.Tests.Json;

public class ResourceJsonConverterTest {
    [Test]
    [TestCaseSource(nameof(CreateJsonData))]
    public void Serialize(string expected, IResource input) {
        var options = new JsonSerializerOptions();
        options.Converters.Add(new ResourceJsonConverter());

        var actual = JsonSerializer.Serialize(input, options);

        Assert.That(actual, Is.EqualTo(expected));
    }

    internal static IEnumerable<TestCaseData> CreateJsonData() {
        yield return new TestCaseData("\"1234567890:123\"",
            new Resource("1234567890") {
                Count = 123,
            });
    }

    [Test]
    [TestCaseSource(nameof(CreateJsonData))]
    public void Deserialize(string input, IResource expected) {
        var options = new JsonSerializerOptions();
        options.Converters.Add(new ResourceJsonConverter());

        var actual = JsonSerializer.Deserialize<IResource>(input, options);

        Assert.That(actual, Is.EqualTo(expected));
    }
}