using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

const int previewSize = 100;

if (args.Length != 1)
{
    Console.WriteLine("Missing argument: <tileset.png>");
    return;
}

using var source = Image.Load<Rgba32>(args[0]);

var tileSize = Math.Min(source.Width, source.Height);
var tileCount = Math.Max(source.Width, source.Height) / tileSize;
var opacity = 1f / tileCount;

Console.WriteLine($"Tiles found: {tileCount}");
Console.WriteLine($"Tile size: {tileSize} x {tileSize}");

using var canvas = new Image<Rgba32>(
    previewSize,
    previewSize,
    new Rgba32(255, 255, 255, 255));

for (var i = 0; i < tileCount; i++)
{
    var rectangle = source.Width >= source.Height
        ? new Rectangle(i * tileSize, 0, tileSize, tileSize)
        : new Rectangle(0, i * tileSize, tileSize, tileSize);

    using var tile = source.Clone(x => x.Crop(rectangle));
    tile.Mutate(x => x.Resize(previewSize, previewSize));
    canvas.Mutate(x => x.DrawImage(tile, new Point(0, 0), opacity));
}

var newFileName = $"collision-{Path.GetFileName(args[0])}";
canvas.Save(newFileName);
Console.WriteLine($"Saved {newFileName}.");