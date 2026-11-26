using System.Drawing;
using Godot;

namespace LP.GodotGame.Utils;

public static class Sprite2DExtensions
{
    extension(Sprite2D sprite)
    {
        public void SetScaledTextureRegion(Texture2D texture, Rectangle region, Vector2 targetSize)
        {
            sprite.RegionEnabled = true;
            sprite.RegionRect = new Rect2(region.X, region.Y, region.Width, region.Height);
            sprite.DoSetScaledTexture(texture, targetSize);
        }

        public void SetScaledTexture(Texture2D texture, Vector2 targetSize)
        {
            sprite.RegionEnabled = false;
            sprite.DoSetScaledTexture(texture, targetSize);
        }

        private void DoSetScaledTexture(Texture2D texture, Vector2 targetSize)
        {
            sprite.Texture = texture;
            sprite.SetScaleToTargetSize(targetSize);
        }
        
        public void SetScaleToTargetSize(Vector2 targetSize)
        {
            var actualWidth = sprite.RegionEnabled ? sprite.RegionRect.Size.X : sprite.Texture.GetSize().X;
            var actualHeight = sprite.RegionEnabled ? sprite.RegionRect.Size.Y :  sprite.Texture.GetSize().Y;

            sprite.Scale = new Vector2(
                targetSize.X / actualWidth,
                targetSize.Y / actualHeight
            );
        }
    }
}