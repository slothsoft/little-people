using LP.Constructions.Registry;

namespace LP.Constructions.Tests.Registry;

public class StringUtilsTest {
    [Test]
    [TestCase("StringUtils", "string-utils")]
    [TestCase("otherString", "other-string")]
    public void PascalCaseToKebabCase(string input, string output) {
        Assert.That(input.PascalCaseToKebabCase(), Is.EqualTo(output));
    }
}