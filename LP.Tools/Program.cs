using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

const int previewSize = 100;
const float opacity = 1f / 3f;

if (args.Length != 1)
{
    Console.WriteLine("Usage: CollisionPreview <tileset.png>");
    return;
}

using var source = Image.Load<Rgba32>(args[0]);

int tileSize = Math.Min(source.Width, source.Height);
int tileCount = Math.Max(source.Width, source.Height) / tileSize;

using var canvas = new Image<Rgba32>(
    previewSize,
    previewSize,
    new Rgba32(255, 255, 255, 255));

for (int i = 0; i < tileCount; i++)
{
    var rectangle = source.Width >= source.Height
        ? new Rectangle(i * tileSize, 0, tileSize, tileSize)
        : new Rectangle(0, i * tileSize, tileSize, tileSize);

    using var tile = source.Clone(x => x.Crop(rectangle));

    tile.Mutate(x => x.Resize(previewSize, previewSize));
    canvas.Mutate(x => x.DrawImage(tile, new Point(0, 0), opacity));
}

canvas.Save("collision-preview.png");

Console.WriteLine($"Tile size: {tileSize}");
Console.WriteLine($"Tiles: {tileCount}");
Console.WriteLine("Saved collision-preview.png");