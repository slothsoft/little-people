using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using LP.Ui.DevConsole;

namespace LP.Tools.Commands;

public class CleanCommand : IConsoleCommand
{
    private const float ScaleFactor = 0.25f;
    private const float MergeOpacity = 0.5f;
    private const int EdgeWidth = 3; // the width of the entire edge in pixels is about 7

    public string Id => "clean";
    public string Name => "Cleans tileset";
    public string Description => "Downscales each tile to 64x64 and back, merges it with the original and neutralizes the RGB values near transparent edges. Usage: mergetileset <file>";

    public ConsoleResult Execute(IReadOnlyList<string> args)
    {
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
            result.AddRange(ProcessTileset2(fileName));
            return new  ConsoleResult(result.ToArray());
        }
        catch (Exception ex)
        {
            result.Add(new ConsoleLine($"Could not process file: {ex.Message}", ConsoleStyle.Exception));
            return new  ConsoleResult(result.ToArray());
        }
    }

    private static IEnumerable<ConsoleLine> ProcessTileset2(string fileName)
    {
        using var source = new Bitmap(fileName);
        var smallWidth = Math.Max(1, (int)(source.Width * ScaleFactor));
        var smallHeight = Math.Max(1, (int)(source.Height * ScaleFactor));

        using var small = Resize(source, smallWidth, smallHeight, InterpolationMode.HighQualityBicubic);
        using var enlarged = Resize(small, source.Width, source.Height, InterpolationMode.NearestNeighbor);

        var processed = Merge(source, enlarged);
        NeutralizeEdges(processed);


        var outputFileName = $"cleaned-{Path.GetFileName(fileName)}";
        processed.Save(outputFileName, ImageFormat.Png);
        yield return new ConsoleLine($"Saved cleaned tileset: {outputFileName}");
    }
    
    private static Bitmap Resize(Bitmap source, int width, int height, InterpolationMode interpolationMode)
    {
        var result = new Bitmap(width, height, PixelFormat.Format32bppArgb);

        using var graphics = Graphics.FromImage(result);

        graphics.CompositingMode = CompositingMode.SourceCopy;
        graphics.CompositingQuality = CompositingQuality.HighQuality;
        graphics.InterpolationMode = interpolationMode;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        graphics.SmoothingMode = SmoothingMode.HighQuality;

        graphics.DrawImage(
            source,
            new Rectangle(0, 0, width, height),
            new Rectangle(0, 0, source.Width, source.Height),
            GraphicsUnit.Pixel);

        return result;
    }

    private static Bitmap Merge(Bitmap original, Bitmap processed)
    {
        var result = new Bitmap(
            original.Width,
            original.Height,
            PixelFormat.Format32bppArgb);

        for (var y = 0; y < original.Height; y++)
        {
            for (var x = 0; x < original.Width; x++)
            {
                var originalPixel = original.GetPixel(x, y);
                var processedPixel = processed.GetPixel(x, y);

                var mergedPixel = Color.FromArgb(
                    originalPixel.A,
                    BlendChannel(originalPixel.R, processedPixel.R),
                    BlendChannel(originalPixel.G, processedPixel.G),
                    BlendChannel(originalPixel.B, processedPixel.B));

                result.SetPixel(x, y, mergedPixel);
            }
        }

        return result;
    }

    private static int BlendChannel(int original, int processed)
    {
        return (int)(original * (1f - MergeOpacity) + processed * MergeOpacity);
    }

    private static void NeutralizeEdges(Bitmap image)
    {
        var pixels = new Color[image.Width, image.Height];

        for (var y = 0; y < image.Height; y++)
        {
            for (var x = 0; x < image.Width; x++)
            {
                pixels[x, y] = image.GetPixel(x, y);
            }
        }

        for (var y = 0; y < image.Height; y++)
        {
            for (var x = 0; x < image.Width; x++)
            {
                var pixel = pixels[x, y];

                // Fully transparent pixels are left untouched.
                if (pixel.A == 0)
                    continue;

                if (!IsNearTransparentPixel(pixels, x, y))
                    continue;

                // we see red green and blue as being of a different brightness, so we can't just 
                // create the average and be done with it
                // https://docs.opencv.org/4.13.0/de/d25/imgproc_color_conversions.html
                var grayscale = (int)(
                    0.299 * pixel.R +
                    0.587 * pixel.G +
                    0.114 * pixel.B);

                
                // this sets the pixel to a grayscale variant
                // image.SetPixel(x, y, Color.FromArgb(pixel.A, grayscale, grayscale, grayscale));
                
                // this sets the pixel to a transparent variant
                image.SetPixel(x, y, Color.FromArgb(255 - grayscale, 0, 0, 0));
            }
        }
    }

    private static bool IsNearTransparentPixel(
        Color[,] pixels,
        int x,
        int y)
    {
        var width = pixels.GetLength(0);
        var height = pixels.GetLength(1);

        for (var offsetY = -EdgeWidth; offsetY <= EdgeWidth; offsetY++)
        {
            for (var offsetX = -EdgeWidth; offsetX <= EdgeWidth; offsetX++)
            {
                if (offsetX == 0 && offsetY == 0)
                    continue;

                var neighborX = x + offsetX;
                var neighborY = y + offsetY;

                if (neighborX < 0 || neighborX >= width ||
                    neighborY < 0 || neighborY >= height)
                {
                    continue;
                }

                if (pixels[neighborX, neighborY].A == 0)
                    return true;
            }
        }

        return false;
    }

    public bool IsSameAs(IHasId<string> other)
    {
        if (GetType() != other.GetType())
            return false;

        return Id == other.Id;
    }
}
