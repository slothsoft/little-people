using System;
using System.Collections.Generic;
using Assets.Scripts;
using JetBrains.Annotations;
using LP.Game.Common;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class RandomSlicedSprite : MonoBehaviour {

    public enum Target {
        Image, SpriteRenderer
    }
    
    private static readonly IDictionary<string, Sprite> Sprites = new Dictionary<string, Sprite>();
    private const char SuffixSprite = 's';
    private const char SuffixCollider = 'c';

    public int tileWidth = SpriteConstants.TileWidth;
    public Target target = Target.SpriteRenderer;
    
    private bool _started;
    private int _indexToTake;
    private Action<Sprite> _spriteSetter;
    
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
        _spriteSetter = InitSpriteSetter(target);
        UpdateSlicedSprite();
        UpdateSlicedCollider();
    }
    
    private Action<Sprite> InitSpriteSetter(Target target) {
        switch (target) {
            case Target.Image:
                var image = new Image[1];
                return sprite => {
                    image[0] ??= GetComponent<Image>();
                    if (image[0] == null) {
                        throw new Exception("Image is null");
                    }

                    image[0].sprite = sprite;
                };

            case Target.SpriteRenderer: {
                var spriteRenderer = new SpriteRenderer[1];
                return sprite => {
                    spriteRenderer[0] ??= GetComponent<SpriteRenderer>();
                    if (spriteRenderer[0] == null) {
                        throw new Exception("SpriteRenderer is null");
                    }

                    spriteRenderer[0].sprite = sprite;
                };
            }
        }
        throw new Exception($"Target {target} is not implemented");
    }

    private void UpdateSlicedSprite() {
        if (unslicedSprite == null) {
            _spriteSetter(null);
            return;
        }
        var singleSpriteCount = unslicedSprite.texture.width / tileWidth;
        _indexToTake = Random.Range(0, singleSpriteCount);
        _spriteSetter(GetSprite(_indexToTake, SuffixSprite, CreateRendererSprite));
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