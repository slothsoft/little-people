using System.Collections.Generic;
using Assets.Scripts;
using LP.GameModes;
using UnityEngine;
using Random = UnityEngine.Random;

public class BiomTileVisualizer : MonoBehaviour, DualGridTilemap.ITileVisualizer {

    public int biomIndex;
    public Sprite[] unslicedSprites;
    public int tileWidth = SpriteConstants.TileWidth;
    public int tileHeight = SpriteConstants.TileHeight;

    private readonly IDictionary<(int UnslicedIndex, int TileIndex), Sprite> _cache = new Dictionary<(int UnslicedIndex,  int TileIndex), Sprite>();
    
    public bool HasTileFor(object tileIdentifier) {
        // the identifier is created by BoardTileMatrix.GetTileIdentifier
        return (((Biom, TileKind)) tileIdentifier).Item1.Ordinal == biomIndex;
    }
    
    public Sprite GetTile(object tileIdentifier, int tileIndex) {
        var unslicedIndex = Random.Range(0, unslicedSprites.Length);
        if (_cache.TryGetValue((unslicedIndex, tileIndex), out var sprite)) return sprite;
        
        var spriteWidthInTiles = unslicedSprites[unslicedIndex].texture.width / tileWidth;
        var textureHeight = unslicedSprites[unslicedIndex].texture.height;
        var spriteHeightInTiles = textureHeight / tileHeight;

        var targetRect = new Rect((tileIndex % spriteWidthInTiles) * tileWidth,
            textureHeight - (1 + tileIndex / spriteHeightInTiles) * tileHeight,
            tileWidth,
            tileHeight);
         var newSprite = Sprite.Create(
            unslicedSprites[unslicedIndex].texture,
            targetRect,
            Vector2.zero,
            unslicedSprites[unslicedIndex].pixelsPerUnit);

         _cache.Add((unslicedIndex, tileIndex), newSprite);
         return newSprite;
    }
}