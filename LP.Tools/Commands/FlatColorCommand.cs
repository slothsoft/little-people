using System.Drawing;
using System.Drawing.Imaging;
using System.Text.Json;
using LP.Ui.DevConsole;

namespace LP.Tools.Commands;

public class FlatColorCommand : IConsoleCommand
{
    private const string DefaultConfigFile = "flatcolor.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    public string Id => "flatcolor";
    public string Name => "Recolors sprites using material palettes to only use a handfull of colors";
    public string Description =>
        "Recolors sprites using material palettes to only use a handfull of colors" +
        "Usage: flatcolor <file> [config]";

    public ConsoleResult Execute(IReadOnlyList<string> args)
    {
        if (args.Count < 1 || args.Count > 2)
        {
            return Error($"Usage: {Id} <file> [config]");
        }

        var inputFile = args[0];

        if (!File.Exists(inputFile))
            return Error($"File not found: {inputFile}");

        var configFile = args.Count == 2
            ? args[1]
            : Path.Combine(AppContext.BaseDirectory, DefaultConfigFile);

        if (!File.Exists(configFile))
            return Error($"Configuration not found: {configFile}");

        try
        {
            var config = LoadConfig(configFile);
            var palette = BuildPalette(config);

            var source = new Bitmap(inputFile);
            using var result = Recolor(source, palette, config.MaxColorDistance);
            source.Dispose();

            var directory = Path.GetDirectoryName(Path.GetFullPath(inputFile))!;
            // use "outputFile == inputFile;" to overwrite file
            var outputFile = Path.Combine(directory, $"{Path.GetFileNameWithoutExtension(inputFile)}-flat.png");

            result.Save(outputFile, ImageFormat.Png);

            return new ConsoleResult(
                new ConsoleLine(
                    $"Saved recolored sprite: {outputFile} " +
                    $"({palette.Count} reference colors, {config.Materials.Count} materials)"));
        }
        catch (Exception ex)
        {
            return new ConsoleResult(
                new ConsoleLine(
                    $"Could not recolor image: {ex.Message}",
                    ConsoleStyle.Exception));
        }
    }

    private static RecolorConfig LoadConfig(string fileName)
    {
        var json = File.ReadAllText(fileName);

        var config = JsonSerializer.Deserialize<RecolorConfig>(
            json,
            JsonOptions);

        if (config?.Materials == null || config.Materials.Count == 0)
            throw new InvalidDataException("No materials defined in configuration.");

        if (config.MaxColorDistance < 0)
            throw new InvalidDataException("MaxColorDistance must not be negative.");

        return config;
    }

    private static List<PaletteEntry> BuildPalette(RecolorConfig config)
    {
        var result = new List<PaletteEntry>();

        foreach (var material in config.Materials)
        {
            if (string.IsNullOrWhiteSpace(material.Name))
                throw new InvalidDataException("Material name must not be empty.");

            if (material.SourceColors.Count == 0)
                throw new InvalidDataException(
                    $"Material '{material.Name}' has no source colors.");

            var targetColor = ParseColor(material.TargetColor);

            foreach (var sourceColor in material.SourceColors)
            {
                var color = ParseColor(sourceColor);

                result.Add(new PaletteEntry(
                    material.Name,
                    ColorToLab(color),
                    targetColor));
            }
        }

        return result;
    }

    private static Bitmap Recolor(
        Bitmap source,
        IReadOnlyList<PaletteEntry> palette,
        double maxColorDistance)
    {
        var result = new Bitmap(
            source.Width,
            source.Height,
            PixelFormat.Format32bppArgb);

        for (var y = 0; y < source.Height; y++)
        {
            for (var x = 0; x < source.Width; x++)
            {
                var pixel = source.GetPixel(x, y);

                if (pixel.A == 0)
                {
                    result.SetPixel(x, y, Color.Transparent);
                    continue;
                }

                var lab = ColorToLab(pixel);
                var match = FindNearest(lab, palette);

                var outputColor = match.Distance <= maxColorDistance
                    ? match.Entry.TargetColor
                    : Color.Magenta;

                result.SetPixel(
                    x,
                    y,
                    Color.FromArgb(pixel.A, outputColor));
            }
        }

        return result;
    }

    private static (PaletteEntry Entry, double Distance) FindNearest(
        LabColor color,
        IReadOnlyList<PaletteEntry> palette)
    {
        PaletteEntry? nearest = null;
        var nearestDistance = double.MaxValue;

        foreach (var entry in palette)
        {
            var distance = color.DistanceTo(entry.SourceColor);

            if (distance >= nearestDistance)
                continue;

            nearest = entry;
            nearestDistance = distance;
        }

        return (nearest!, nearestDistance);
    }

    private static Color ParseColor(string value)
    {
        return ColorTranslator.FromHtml(
            value.StartsWith('#') ? value : $"#{value}");
    }

    // Convert sRGB to CIE Lab using the D65 reference white.
    private static LabColor ColorToLab(Color color)
    {
        static double Linearize(byte channel)
        {
            var value = channel / 255.0;

            return value <= 0.04045
                ? value / 12.92
                : Math.Pow((value + 0.055) / 1.055, 2.4);
        }

        var r = Linearize(color.R);
        var g = Linearize(color.G);
        var b = Linearize(color.B);

        var x = (r * 0.4124564 + g * 0.3575761 + b * 0.1804375) / 0.95047;
        var y = (r * 0.2126729 + g * 0.7151522 + b * 0.0721750);
        var z = (r * 0.0193339 + g * 0.1191920 + b * 0.9503041) / 1.08883;

        static double Transform(double value)
        {
            const double delta = 6.0 / 29.0;
            const double threshold = delta * delta * delta;

            return value > threshold
                ? Math.Cbrt(value)
                : value / (3 * delta * delta) + 4.0 / 29.0;
        }

        var fx = Transform(x);
        var fy = Transform(y);
        var fz = Transform(z);

        return new LabColor(
            116 * fy - 16,
            500 * (fx - fy),
            200 * (fy - fz));
    }

    private static ConsoleResult Error(string message)
    {
        return new ConsoleResult(
            new ConsoleLine(message, ConsoleStyle.Error));
    }

    public bool IsSameAs(IHasId<string> other)
    {
        return other.GetType() == GetType() && Id == other.Id;
    }

    private sealed record PaletteEntry(
        string Material,
        LabColor SourceColor,
        Color TargetColor);

    private sealed record LabColor(double L, double A, double B)
    {
        public double DistanceTo(LabColor other)
        {
            var deltaL = L - other.L;
            var deltaA = A - other.A;
            var deltaB = B - other.B;

            return Math.Sqrt(
                deltaL * deltaL +
                deltaA * deltaA +
                deltaB * deltaB);
        }
    }

    private sealed class RecolorConfig
    {
        public double MaxColorDistance { get; set; } = 20;
        public List<MaterialConfig> Materials { get; set; } = [];
    }

    private sealed class MaterialConfig
    {
        public string Name { get; set; } = "";
        public string TargetColor { get; set; } = "#FFFFFF";
        public List<string> SourceColors { get; set; } = [];
    }
}
