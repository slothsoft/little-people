using System;
using System.Collections.Generic;
using Assets.Scripts;
using JetBrains.Annotations;
using LP.Game.Common;
using UnityEngine;
using Random = UnityEngine.Random;

public class RandomSlicedSprite : MonoBehaviour {

    private static readonly IDictionary<string, Sprite> Sprites = new Dictionary<string, Sprite>();
    private const char SuffixSprite = 's';
    private const char SuffixCollider = 'c';

    public int tileWidth = SpriteConstants.TileWidth;
    
    private bool _started;
    private int _indexToTake;
    
    // setting this sprite will directly reset the component's sprite
    [SerializeField] private Sprite _unslicedSprite;
    public Sprite unslicedSprite {
        get => _unslicedSprite; 
        set {
            _unslicedSprite = value;
            if (_started) {
                UpdateSlicedSprite();
            }
        }
    }
    
    // the place where the sliced sprite is stored
    private SpriteRenderer _spriteRenderer;
    private SpriteRenderer SpriteRenderer {
        get {
            _spriteRenderer ??= GetComponent<SpriteRenderer>();
            if (_spriteRenderer == null) {
                throw new Exception("SpriteRenderer is null");
            }
            return _spriteRenderer;
        }
    }

    // setting this sprite will directly reset the component's collider
    [SerializeField] [CanBeNull] private Sprite _unslicedColliderSprite;
    [CanBeNull] public Sprite unslicedColliderSprite {
        get => _unslicedColliderSprite; 
        set {
            _unslicedColliderSprite = value;
            if (_started) {
                UpdateSlicedCollider();
            }
        }
    }

    // the place where the sliced collider is stored
    private PolygonCollider2D _polygonCollider;
    private PolygonCollider2D PolygonCollider {
        get {
            if (!TryGetComponent(out _polygonCollider)) {
                _polygonCollider ??= gameObject.AddComponent<PolygonCollider2D>();
            }
            if (_polygonCollider is null) {
                throw new Exception("PolygonCollider is null");
            }

            return _polygonCollider!;
        }
    }
    
    private void Start() {
        _started = true;
        UpdateSlicedSprite();
        UpdateSlicedCollider();
    }
    
    private void UpdateSlicedSprite() {
        if (unslicedSprite == null) {
            SpriteRenderer.sprite = null;
            return;
        }
        var singleSpriteCount = unslicedSprite.texture.width / tileWidth;
        _indexToTake = Random.Range(0, singleSpriteCount);
        SpriteRenderer.sprite = GetSprite(_indexToTake, SuffixSprite, CreateRendererSprite);
    }

    private Sprite GetSprite(int indexToTake, char suffix, Func<int, Sprite> createSprite) {
        var key = $"{unslicedSprite?.name}-{indexToTake}{suffix}";
        if (Sprites.TryGetValue(key, out var sprite)) return sprite;

        var result = createSprite(indexToTake);
        Sprites.Add(key, result);
        return result;
    }
    
    private Sprite CreateRendererSprite(int indexToTake) => CreateSprite(unslicedSprite, indexToTake);
    
    private Sprite CreateSprite(Sprite sprite, int indexToTake, bool generatePhysicsShape = false) {
        if (sprite == null) return null;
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

    private void UpdateSlicedCollider() {
        if (_polygonCollider is not null) {
            _polygonCollider.pathCount = 0;
        }

        if (unslicedColliderSprite is not null) {
            var collisionSprite = GetSprite(_indexToTake, SuffixCollider, CreateCollisionSprite);
            if (collisionSprite is not null) {
                // dunno what has to happen for the collisionSprite to be null, but it seems to happen
                PolygonCollider.SetPhysicsShape(collisionSprite, tileWidth);
            }
        } else {
            // can we unset the physics shape? do we need to?
        }
    }
    
    private Sprite CreateCollisionSprite(int indexToTake) => CreateSprite(unslicedColliderSprite, indexToTake, true);
}