using System.Collections.Generic;
using Assets.Scripts;
using LP.Game.Common;
using LP.GameModes;
using UnityEngine;
using Random = UnityEngine.Random;

namespace LP.Game.Bioms {
    public class BiomTileVisualizer : MonoBehaviour, DualGridTilemap.ITileVisualizer {

        public int biomIndex;
        public Sprite[] unslicedSprites;
        public int tileWidth = SpriteConstants.TileWidth;
        public int tileHeight = SpriteConstants.TileHeight;

        private readonly IDictionary<(int UnslicedIndex, int TileIndex), Sprite> _cache = new Dictionary<(int UnslicedIndex, int TileIndex), Sprite>();

        public bool HasTileFor(object tileIdentifier) {
            // the identifier is created by BoardTileMatrix.GetTileIdentifier
            return (((Biom, TileKind)) tileIdentifier).Item1.Ordinal == biomIndex;
        }

        public Sprite GetTile(object tileIdentifier, int tileIndex) {
            var unslicedIndex = Random.Range(0, unslicedSprites.Length);
            if (_cache.TryGetValue((unslicedIndex, tileIndex), out var sprite)) return sprite;

            var targetRect = CreateTileRect(unslicedIndex, tileIndex);

            var newSprite = Sprite.Create(
                unslicedSprites[unslicedIndex].texture,
                targetRect,
                Vector2.zero,
                unslicedSprites[unslicedIndex].pixelsPerUnit);

            _cache.Add((unslicedIndex, tileIndex), newSprite);
            return newSprite;
        }

        private Rect CreateTileRect(int unslicedIndex, int tileIndex) => CreateTileRect(
            tileIndex, 
            unslicedSprites[unslicedIndex].texture.width, 
            unslicedSprites[unslicedIndex].texture.height);

        public Rect CreateTileRect(int tileIndex, int textureWidth, int textureHeight) {
            var spriteWidthInTiles = textureWidth / tileWidth;

            return new Rect((tileIndex % spriteWidthInTiles) * tileWidth,
                textureHeight - ((int)(tileIndex / spriteWidthInTiles + 1)) * tileHeight,
                tileWidth,
                tileHeight);
        }
    }
}