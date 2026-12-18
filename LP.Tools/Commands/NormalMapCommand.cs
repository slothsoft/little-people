using System.Drawing;
using System.Drawing.Imaging;
using LP.Ui.DevConsole;

namespace LP.Tools.Commands;

public class NormalMapCommand : IConsoleCommand
{
    private const float NormalStrength = 6.4f;

    public string Id => "normalmap";
    public string Name => "Generates a normal map from a height map";
    public string Description =>
        "Generates a normal map from a grayscale height map. " +
        "Usage: normalmap <file>";

    public ConsoleResult Execute(IReadOnlyList<string> args)
    {
        if (args.Count != 1)
            return Error($"Usage: {Id} <file>");

        var inputFile = args[0];

        if (!File.Exists(inputFile))
            return Error($"File not found: {inputFile}");

        try
        {
            using var source = new Bitmap(inputFile);
            using var result = GenerateNormalMap(source);

            var directory = Path.GetDirectoryName(Path.GetFullPath(inputFile))!;
            var outputFile = Path.Combine(
                directory,
                $"{Path.GetFileNameWithoutExtension(inputFile)}-normal.png");

            result.Save(outputFile, ImageFormat.Png);

            return new ConsoleResult(
                new ConsoleLine($"Saved normal map: {outputFile}"));
        }
        catch (Exception ex)
        {
            return new ConsoleResult(
                new ConsoleLine(
                    $"Could not generate normal map: {ex.Message}",
                    ConsoleStyle.Exception));
        }
    }

    private static Bitmap GenerateNormalMap(Bitmap heightMap)
    {
        var result = new Bitmap(
            heightMap.Width,
            heightMap.Height,
            PixelFormat.Format32bppArgb);

        for (var y = 0; y < heightMap.Height; y++)
        {
            for (var x = 0; x < heightMap.Width; x++)
            {
                var pixel = heightMap.GetPixel(x, y);

                if (pixel.A == 0)
                {
                    result.SetPixel(x, y, Color.FromArgb(0, 128, 128, 255));
                    continue;
                }

                var left = GetHeight(heightMap, x - 1, y);
                var right = GetHeight(heightMap, x + 1, y);
                var top = GetHeight(heightMap, x, y - 1);
                var bottom = GetHeight(heightMap, x, y + 1);

                var dx = (right - left) * 0.5f;
                var dy = (bottom - top) * 0.5f;

                var nx = -dx * NormalStrength;
                var ny = -dy * NormalStrength;
                var nz = 1.0f;

                var length = MathF.Sqrt(
                    nx * nx + ny * ny + nz * nz);

                nx /= length;
                ny /= length;
                nz /= length;

                var red = ToByte(nx * 0.5f + 0.5f);
                var green = ToByte(ny * 0.5f + 0.5f);
                var blue = ToByte(nz * 0.5f + 0.5f);

                result.SetPixel(
                    x,
                    y,
                    Color.FromArgb(pixel.A, red, green, blue));
            }
        }

        return result;
    }

    private static float GetHeight(Bitmap image, int x, int y)
    {
        x = Math.Clamp(x, 0, image.Width - 1);
        y = Math.Clamp(y, 0, image.Height - 1);

        var pixel = image.GetPixel(x, y);

        return (
            pixel.R * 0.299f +
            pixel.G * 0.587f +
            pixel.B * 0.114f) / 255.0f;
    }

    private static byte ToByte(float value)
    {
        return (byte)Math.Clamp(
            (int)(value * 255.0f),
            0,
            255);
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
}
