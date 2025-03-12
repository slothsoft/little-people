using System.Text.RegularExpressions;

namespace LP.Constructions.Registry;

public static partial class StringUtils {
    public static string PascalCaseToKebabCase(this string value) {
        if (string.IsNullOrEmpty(value)) {
            return value;
        }

        return PascalCase().Replace(value, "-$1")
            .Trim()
            .ToLower();
    }

    [GeneratedRegex("(?<!^)([A-Z][a-z]|(?<=[a-z])[A-Z0-9])", RegexOptions.Compiled)]
    private static partial Regex PascalCase();
}