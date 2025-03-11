namespace LP.Savegame;

internal static class JsonUtils {
    public const string CountSeparator = ":";
    public const string StorageSeparator = "|";

    public static string ToJson(this IResource resource) {
        return $"{resource.Id}{CountSeparator}{resource.Count}";
    }

    public static IResource ResourceFromJson(this string resource) {
        var split = resource.Split(CountSeparator);
        return new Resource(split[0], int.Parse(split[1]));
    }
}