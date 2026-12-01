using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using LP.Ui.DevConsole;

namespace LP.Tools.Commands;

public class MergeCommand : IConsoleCommand
{
    private const int PreviewSize = 100;

    public string Id => "merge";
    public string Name => "Merges all tiles of an image together";
    public string Description => "Merges all tiles of an image together; can be used to figure out which collision shape to use for an object with more than one graphic";
    
    public ConsoleResult Execute(IReadOnlyList<string> args){
        if (args.Count == 0) return new ConsoleResult(new ConsoleLine($"Missing argument! Use \"{Id} <file>\"", ConsoleStyle.Error));

        var result = new List<ConsoleLine>();
        if (args.Count != 1)
        {
            result.Add(new ConsoleLine($"Wrong argument count! Use \"{Id} <file>\"", ConsoleStyle.Warning));
        }

        var fileName = args[0];
        if (!File.Exists(fileName))
        {
            result.Add(new ConsoleLine($"File not found: {fileName}", ConsoleStyle.Error));
            return new  ConsoleResult(result.ToArray());
        }

        try
        {
            result.AddRange(ProcessTileset(fileName));
            return new  ConsoleResult(result.ToArray());
        }
        catch (Exception ex)
        {
            result.Add(new ConsoleLine($"Could not process file: {ex.Message}", ConsoleStyle.Exception));
            return new  ConsoleResult(result.ToArray());
        }
    }

    private IEnumerable<ConsoleLine> ProcessTileset(string fileName)
    {
        using var source = new Bitmap(fileName);

        var tileSize = Math.Min(source.Width, source.Height);
        var tileCount = Math.Max(source.Width, source.Height) / tileSize;
        var opacity = 1f / tileCount;

        yield return new ConsoleLine($"Tile size: {tileSize} x {tileSize}");
        yield return new ConsoleLine($"Tiles found: {tileCount}");

        using var canvas = new Bitmap(
            PreviewSize,
            PreviewSize,
            PixelFormat.Format32bppArgb);

        using (var graphics = Graphics.FromImage(canvas))
        {
            graphics.Clear(Color.White);

            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            graphics.SmoothingMode = SmoothingMode.HighQuality;

            for (var i = 0; i < tileCount; i++)
            {
                var rectangle = source.Width >= source.Height
                    ? new Rectangle(i * tileSize, 0, tileSize, tileSize)
                    : new Rectangle(0, i * tileSize, tileSize, tileSize);

                using var tile = new Bitmap(
                    tileSize,
                    tileSize,
                    PixelFormat.Format32bppArgb);

                using (var tileGraphics = Graphics.FromImage(tile))
                {
                    tileGraphics.DrawImage(
                        source,
                        new Rectangle(0, 0, tileSize, tileSize),
                        rectangle,
                        GraphicsUnit.Pixel);
                }

                using var resizedTile = new Bitmap(
                    PreviewSize,
                    PreviewSize,
                    PixelFormat.Format32bppArgb);

                using (var resizeGraphics = Graphics.FromImage(resizedTile))
                {
                    resizeGraphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    resizeGraphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                    resizeGraphics.DrawImage(
                        tile,
                        new Rectangle(0, 0, PreviewSize, PreviewSize));
                }

                using var attributes = new ImageAttributes();

                var colorMatrix = new ColorMatrix
                {
                    Matrix33 = opacity
                };

                attributes.SetColorMatrix(colorMatrix);

                graphics.DrawImage(
                    resizedTile,
                    new Rectangle(0, 0, PreviewSize, PreviewSize),
                    0,
                    0,
                    PreviewSize,
                    PreviewSize,
                    GraphicsUnit.Pixel,
                    attributes);
            }
        }

        var outputFileName = $"merged-{Path.GetFileName(fileName)}";
        canvas.Save(outputFileName, ImageFormat.Png);
        yield return new ConsoleLine($"Saved collision preview to {outputFileName}");
    }
}