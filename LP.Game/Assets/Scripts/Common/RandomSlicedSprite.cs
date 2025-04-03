using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Assets.Scripts;
using LP;
using LP.Services;
using UnityEngine;
using Random = UnityEngine.Random;

public class RandomSlicedSprite : MonoBehaviour {

    private static readonly IDictionary<string, Sprite> Sprites = new Dictionary<string, Sprite>();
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

        var asd = AppDomain.CurrentDomain
            .GetReferencedAssemblies(GetType().Assembly, namePredicate: (Func<AssemblyName, bool>) (name => name.FullName.StartsWith("LP")))
            .SelectMany<Assembly, Type>((Func<Assembly, IEnumerable<Type>>) (a => (IEnumerable<Type>) a.GetTypes()))
            .Where<Type>((Func<Type, bool>) (t => typeof(IGameExtension).IsAssignableFrom(t) && (object) t != null && !t.IsInterface && !t.IsAbstract))
            .Select<Type, IGameExtension>((Func<Type, IGameExtension>) (t => (IGameExtension) Activator.CreateInstance(t))).ToArray<IGameExtension>();
        foreach (var construction in new GameContext(GetType().Assembly).Constructions.FindAll()) {
         print("construction " + construction?.Id + $" ({construction})");   
        }
    }

    private Sprite GetSprite(int indexToTake, char suffix, Func<int, Sprite> createSprite) {
        var key = $"{unslicedSprite.name}-{indexToTake}{suffix}";
        if (Sprites.TryGetValue(key, out var sprite)) return sprite;

        var result = createSprite(indexToTake);
        Sprites.Add(key, result);
        return result;
    }

    private Sprite CreateRendererSprite(int indexToTake) => CreateSprite(unslicedSprite, indexToTake);

    private Sprite CreateCollisionSprite(int indexToTake) => CreateSprite(unslicedColliderSprite, indexToTake, true);

    private Sprite CreateSprite(Sprite sprite, int indexToTake, bool generatePhysicsShape = false) {
        return Sprite.Create(
            sprite.texture,
            new Rect(sprite.rect.x + indexToTake * tileWidth, sprite.rect.y, tileWidth, tileWidth),
            Vector2.one * 0.5f,
            sprite.pixelsPerUnit,
            1U,
            SpriteMeshType.Tight,
            Vector4.zero,
            generatePhysicsShape
        );
    }

    private void CreateColliderComponent(int indexToTake) {
        var collisionSprite = GetSprite(indexToTake, SuffixCollider, CreateCollisionSprite);
        var polygonCollider = gameObject.AddComponent<PolygonCollider2D>();
        polygonCollider.pathCount = collisionSprite.GetPhysicsShapeCount();

        var points = new List<Vector2>();
        var simplifiedPoints = new List<Vector2>();

        for (var i = 0; i < polygonCollider.pathCount; i++) {
            collisionSprite.GetPhysicsShape(i, points);
            NormalizePoints(points, simplifiedPoints);
            polygonCollider.SetPath(i, simplifiedPoints);
        }
    }
    
    private void NormalizePoints(List<Vector2> points, List<Vector2> simplifiedPoints) {
        LineUtility.Simplify(points, 0.2f, points);
        
        // it seems the polygon is about 2 pixels to big, so correct that for now
        var centerX = points.Select(p => p.x).Average();
        var centerY = points.Select(p => p.y).Average();
        var twoPixels = 2.0f / tileWidth;
        foreach (var point in points) {
            // if smaller than center, move to right, if bigger move to left
            var changeX = point.x < centerX ? twoPixels : -twoPixels;
            // if smaller than center, move down, if bigger move up
            var changeY = point.y < centerY ? twoPixels : -twoPixels;
            
            simplifiedPoints.Add(point + new Vector2(changeX, changeY));
        }
    }
}