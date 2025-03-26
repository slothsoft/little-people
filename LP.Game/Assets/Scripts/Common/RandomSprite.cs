using Assets.Scripts;
using UnityEngine;

public class RandomSprite : MonoBehaviour {
    public Sprite unslicedSprite;
    public int tileWidth = SpriteConstants.TileWidth;

    private void Start() {
        var singleSpriteCount = unslicedSprite.texture.width / tileWidth;
        var indexToTake = Random.Range(0, singleSpriteCount);
        GetComponent<SpriteRenderer>().sprite = Sprite.Create(
            unslicedSprite.texture,
            new Rect(indexToTake * tileWidth, 0, tileWidth, tileWidth),
            Vector2.zero,
            unslicedSprite.pixelsPerUnit);
    }
}