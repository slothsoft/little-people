namespace LP.Api.Tests.Utils;

public class StringExtensionsTest {
    [Test]
    [TestCase("StringUtils", "string-utils")]
    [TestCase("otherString", "other-string")]
    public void PascalCaseToKebabCase(string input, string output) {
        Assert.That(input.PascalCaseToKebabCase(), Is.EqualTo(output));
    }
}