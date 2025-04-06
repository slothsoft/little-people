namespace LP.Savegame;

internal static class JsonUtils {
    public const char CountSeparator = ':';
    public const char StorageSeparator = '|';

    public static string? ToJson(this IResource? resource) {
        if (resource == null) return null;
        return
            $"{resource!.Id}{CountSeparator}{resource.Count}{CountSeparator}{resource.CurrentProgress}{CountSeparator}{resource.TimeLeftToSimulate}{CountSeparator}";
    }

    public static IResource? ResourceFromJson(this string? resource) {
        if (string.IsNullOrEmpty(resource)) return null;
        var split = resource!.Split(CountSeparator);
        return new Resource(split[0]) {
            Count = int.Parse(split[1]),
            CurrentProgress = split[2].Length == 0 ? null : long.Parse(split[2]),
            TimeLeftToSimulate = split[3].Length == 0 ? null : long.Parse(split[3]),
        };
    }
}