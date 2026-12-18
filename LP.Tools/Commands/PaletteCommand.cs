using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Text.Json;
using LP.Ui.DevConsole;

namespace LP.Tools.Commands;

public class PaletteCommand : IConsoleCommand
{
    private const int SwatchSize = 16;
    private const int LabelWidth = 116;
    private const int ColumnWidth = 42;
    private const int HeaderHeight = 28;
    private const int RowHeight = 22;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    public string Id => "palette";
    public string Name => "Creates a palette overview from material JSON files";
    public string Description =>
        "Creates palette.png from all *.json files in a directory. " +
        "Usage: palette [directory]";

    public ConsoleResult Execute(IReadOnlyList<string> args)
    {
        if (args.Count > 1)
            return Error($"Usage: {Id} [directory]");

        var directory = args.Count == 1
            ? args[0]
            : Environment.CurrentDirectory;

        if (!Directory.Exists(directory))
            return Error($"Directory not found: {directory}");

        try
        {
            var groups = LoadMaterials(directory, out var warnings);

            if (groups.Count == 0)
                return Error($"No materials found in JSON files in: {directory}");

            using var image = CreatePaletteImage(groups);
            var outputFile = Path.Combine(directory, "palette.png");
            image.Save(outputFile, ImageFormat.Png);

            var lines = new List<ConsoleLine>
            {
                new($"Saved palette: {outputFile} ({groups.Count} materials)")
            };
            lines.AddRange(warnings.Select(
                warning => new ConsoleLine(warning, ConsoleStyle.Warning)));

            return new ConsoleResult(lines.ToArray());
        }
        catch (Exception ex)
        {
            return new ConsoleResult(
                new ConsoleLine(
                    $"Could not create palette: {ex.Message}",
                    ConsoleStyle.Exception));
        }
    }

    private static List<PaletteGroup> LoadMaterials(
        string directory,
        out List<string> warnings)
    {
        warnings = [];
        var groups = new Dictionary<string, PaletteGroup>(
            StringComparer.OrdinalIgnoreCase);

        foreach (var file in Directory.GetFiles(directory, "*.json")
                     .OrderBy(file => file, StringComparer.OrdinalIgnoreCase))
        {
            try
            {
                var json = File.ReadAllText(file);
                var config = JsonSerializer.Deserialize<PaletteConfig>(
                    json,
                    JsonOptions);

                if (config?.Materials == null)
                    continue;

                foreach (var material in config.Materials)
                {
                    if (string.IsNullOrWhiteSpace(material.Name) ||
                        string.IsNullOrWhiteSpace(material.TargetColor))
                    {
                        continue;
                    }

                    var (groupName, slot) = GetMaterialSlot(material.Name);
                    var color = ColorTranslator.FromHtml(
                        material.TargetColor.StartsWith('#')
                            ? material.TargetColor
                            : $"#{material.TargetColor}");

                    if (!groups.TryGetValue(groupName, out var group))
                    {
                        group = new PaletteGroup(groupName);
                        groups.Add(groupName, group);
                    }

                    var existing = group.GetColor(slot);
                    if (existing.HasValue && existing.Value.ToArgb() != color.ToArgb())
                    {
                        warnings.Add(
                            $"Conflicting color for '{material.Name}' in {Path.GetFileName(file)}. " +
                            "The first color was kept.");
                        continue;
                    }

                    group.SetColor(slot, color);
                }
            }
            catch (Exception ex)
            {
                warnings.Add($"Skipped {Path.GetFileName(file)}: {ex.Message}");
            }
        }

        return groups.Values
            .OrderBy(group => group.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static (string GroupName, MaterialSlot Slot) GetMaterialSlot(
        string materialName)
    {
        if (materialName.EndsWith("Light", StringComparison.OrdinalIgnoreCase))
        {
            return (
                materialName[..^"Light".Length],
                MaterialSlot.Light);
        }

        if (materialName.EndsWith("Shadow", StringComparison.OrdinalIgnoreCase))
        {
            return (
                materialName[..^"Shadow".Length],
                MaterialSlot.Shadow);
        }

        return (materialName, MaterialSlot.Normal);
    }

    private static Bitmap CreatePaletteImage(
        IReadOnlyList<PaletteGroup> groups)
    {
        var width = LabelWidth + ColumnWidth * 3 + 8;
        var height = HeaderHeight + RowHeight * groups.Count + 8;

        var image = new Bitmap(width, height, PixelFormat.Format32bppArgb);

        using var graphics = Graphics.FromImage(image);
        using var backgroundBrush = new SolidBrush(Color.FromArgb(255, 34, 34, 38));
        using var textBrush = new SolidBrush(Color.WhiteSmoke);
        using var font = new Font("Segoe UI", 9, FontStyle.Regular);
        using var borderPen = new Pen(Color.FromArgb(150, 210, 210, 210));

        graphics.Clear(Color.Transparent);
        graphics.FillRectangle(backgroundBrush, 0, 0, width, height);
        graphics.TextRenderingHint = TextRenderingHint.AntiAlias;

        DrawHeader(graphics, font, textBrush);

        for (var index = 0; index < groups.Count; index++)
        {
            var group = groups[index];
            var y = HeaderHeight + index * RowHeight;

            graphics.DrawString(group.Name, font, textBrush, 8, y + 3);

            DrawSwatch(graphics, group.Light, LabelWidth, y + 3, borderPen);
            DrawSwatch(graphics, group.Normal, LabelWidth + ColumnWidth, y + 3, borderPen);
            DrawSwatch(graphics, group.Shadow, LabelWidth + ColumnWidth * 2, y + 3, borderPen);
        }

        return image;
    }

    private static void DrawHeader(
        Graphics graphics,
        Font font,
        Brush textBrush)
    {
        graphics.DrawString("Light", font, textBrush, LabelWidth, 7);
        graphics.DrawString("Normal", font, textBrush, LabelWidth + ColumnWidth, 7);
        graphics.DrawString("Shadow", font, textBrush, LabelWidth + ColumnWidth * 2, 7);
    }

    private static void DrawSwatch(
        Graphics graphics,
        Color? color,
        int x,
        int y,
        Pen borderPen)
    {
        if (!color.HasValue)
            return;

        using var brush = new SolidBrush(color.Value);
        graphics.FillRectangle(brush, x, y, SwatchSize, SwatchSize);
        graphics.DrawRectangle(borderPen, x, y, SwatchSize - 1, SwatchSize - 1);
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

    private enum MaterialSlot
    {
        Light,
        Normal,
        Shadow
    }

    private sealed class PaletteGroup(string name)
    {
        public string Name { get; } = name;
        public Color? Light { get; private set; }
        public Color? Normal { get; private set; }
        public Color? Shadow { get; private set; }

        public Color? GetColor(MaterialSlot slot) => slot switch
        {
            MaterialSlot.Light => Light,
            MaterialSlot.Normal => Normal,
            MaterialSlot.Shadow => Shadow,
            _ => null
        };

        public void SetColor(MaterialSlot slot, Color color)
        {
            switch (slot)
            {
                case MaterialSlot.Light:
                    Light = color;
                    break;
                case MaterialSlot.Normal:
                    Normal = color;
                    break;
                case MaterialSlot.Shadow:
                    Shadow = color;
                    break;
            }
        }
    }

    private sealed class PaletteConfig
    {
        public List<MaterialConfig> Materials { get; set; } = [];
    }

    private sealed class MaterialConfig
    {
        public string Name { get; set; } = "";
        public string TargetColor { get; set; } = "";
    }
}
