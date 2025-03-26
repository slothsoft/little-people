using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts;
using UnityEngine;
using Random = UnityEngine.Random;

public class RandomSlicedSprite : MonoBehaviour {

    private static readonly IDictionary<string, Sprite> Sprites = new Dictionary<string, Sprite>();
    private static readonly IDictionary<string, Vector2[]> Polygons = new Dictionary<string, Vector2[]>();
    private const char SuffixSprite = 's';
    private const char SuffixCollider = 'c';
    
    public Sprite unslicedSprite;
    public Sprite unslicedColliderSprite;
    public int tileWidth = SpriteConstants.TileWidth;

    private void Start() {
        var singleSpriteCount = unslicedSprite.texture.width / tileWidth;
        var indexToTake = Random.Range(0, singleSpriteCount);
        GetComponent<SpriteRenderer>().sprite = GetSprite(indexToTake, SuffixSprite, CreateRendererSprite);

        if (unslicedColliderSprite != null) {
            CreateColliderComponent(indexToTake);
        }
    }

    private Sprite GetSprite(int indexToTake, char suffix, Func<int, Sprite> createSprite) {
        var key = $"{unslicedSprite.name}-{indexToTake}{suffix}";
        if (Sprites.TryGetValue(key, out var sprite)) return sprite;

        var result = createSprite(indexToTake);
        Sprites.Add(key, result);
        return result;
    }

    private Sprite CreateRendererSprite(int indexToTake) {
        return Sprite.Create(
            unslicedSprite.texture,
            new Rect(unslicedSprite.rect.x + indexToTake * tileWidth, unslicedSprite.rect.y, tileWidth, tileWidth),
            Vector2.one * 0.5f,
            unslicedSprite.pixelsPerUnit);
    }
    
    private Sprite CreateCollisionSprite(int indexToTake) {
        return Sprite.Create(
            unslicedColliderSprite.texture,
            new Rect(unslicedColliderSprite.rect.x + indexToTake * tileWidth, unslicedColliderSprite.rect.y, tileWidth, tileWidth),
            Vector2.one * 0.5f,
            unslicedColliderSprite.pixelsPerUnit);
    }
    
    private void CreateColliderComponent(int indexToTake) {
        var key = $"{unslicedSprite.name}-{indexToTake}";
        if (Polygons.TryGetValue(key, out var polygon)) {
            var polygonCollider = gameObject.AddComponent<PolygonCollider2D>();
            polygonCollider.SetPath(0, polygon);
            return;
        }
        
        var collisionSprite = GetSprite(indexToTake, SuffixCollider, CreateCollisionSprite);
        var allPixels = FetchAllOpaquePixels(collisionSprite)
            .ToArray();
        
        print("polygon1: " + string.Join(", ", allPixels));
        
        allPixels = allPixels.Select(p => p - collisionSprite.rect.position).ToArray();
        
        
        print("polygon2: " + string.Join(", ", allPixels));
        
        // first find the top row and last row
        var maxY = allPixels.Select(p => p.y).Max();
        var minY = allPixels.Select(p => p.y).Min();

        var topRight = allPixels.Where(v => Mathf.Approximately(v.y, maxY)).Select(v => v.x).Min();
        var topLeft = allPixels.Where(v => Mathf.Approximately(v.y, maxY)).Select(v => v.x).Max();
        var bottomLeft = allPixels.Where(v => Mathf.Approximately(v.y, minY)).Select(v => v.x).Max();
        var bottomRight = allPixels.Where(v => Mathf.Approximately(v.y, minY)).Select(v => v.x).Min();
        
        print("polygon3: " + string.Join(", ", new[] {topRight, topLeft, bottomLeft, bottomRight}));
        
        // stash polygon
        var stashedPolygon = new Vector2[] {
            new(topRight / collisionSprite.rect.width, minY / collisionSprite.rect.height), // top left
            new(topLeft / collisionSprite.rect.width, minY / collisionSprite.rect.height), // top right
            new(bottomLeft / collisionSprite.rect.width, maxY / collisionSprite.rect.height), // bottom right
            new(bottomRight / collisionSprite.rect.width, maxY / collisionSprite.rect.height), // bottom left
        };
        
        Polygons.Add(key, stashedPolygon);
        print("polygon3: " + string.Join(", ", stashedPolygon));
        
        var stashedCollider = gameObject.AddComponent<PolygonCollider2D>();
        stashedCollider.SetPath(0, stashedPolygon);
    }

    private static IEnumerable<Vector2> FetchAllOpaquePixels(Sprite sprite) {
        var startX = sprite.rect.x;
        var endX = sprite.rect.x + sprite.rect.width;
        var startY = sprite.rect.y;
        var endY = sprite.rect.y + sprite.rect.height;

        for (var y = startY; y <= endY; y++) {
            for (var x = startX; x <= endX; x++) {
                var pixel = sprite.texture.GetPixel((int)x, (int)y);
                if (pixel.a >= 1) {
                    yield return new Vector2(x, y);
                }
            }
        }
    }
}