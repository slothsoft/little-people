using Assets.Scripts;
using UnityEngine;

public class GameObject : MonoBehaviour {
    public Sprite unslicedSprite;
    public int tileWidth = SpriteConstants.TileWidth;

    private void Start() {
        var singleSpriteCount = unslicedSprite.texture.width / tileWidth;
        var indexToTake = Random.Range(0, singleSpriteCount);
        var newSprite = GetSlicedSprite(unslicedSprite, indexToTake);
        GetComponent<SpriteRenderer>().sprite = newSprite;
    }

    private Sprite GetSlicedSprite(Sprite sprite, int index) {
        var texture = GetSlicedTexture(sprite, index);
        return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero, sprite.pixelsPerUnit);
    }

    private Texture2D GetSlicedTexture(Sprite sprite, int index) {
        var rect = new Rect(index * tileWidth, 0, tileWidth, sprite.rect.height);
        var result = new Texture2D((int) rect.width, (int) rect.height) {
            filterMode = sprite.texture.filterMode,
        };

        result.SetPixels(0,
            0,
            (int) rect.width,
            (int) rect.height,
            sprite.texture.GetPixels((int) rect.x, (int) rect.y, (int) rect.width, (int) rect.height));

        result.Apply();
        return result;
    }
}