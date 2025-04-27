using Assets.Scripts;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using Button = UnityEngine.UI.Button;

namespace LP.Game
{
    public class ConstructorSlot : MonoBehaviour {
        private string _name { get; set; } = "?";
        private TextMeshProUGUI _nameText;
        public string Name {
            get => _name;
            set {
                _name = value;
                if (_nameText != null) {
                    _nameText.text = _name;
                }
            }
        }
        
        private UnityConstruction _construction;
        public UnityConstruction Construction {
            get => _construction;
            set {
                _construction = value;
                Name = _construction.Id.Split(".")[1];
                UpdateRandomSprite();
            }
        }

        public GameObject randomSpriteObject;
        [CanBeNull] private RandomSlicedSprite _randomSprite;
        [CanBeNull] private RandomSlicedSprite RandomSprite {
            get {
                if (_randomSprite is null) {
                    if (!randomSpriteObject.TryGetComponent(out _randomSprite)) {
                        _randomSprite = randomSpriteObject.AddComponent<RandomSlicedSprite>();
                    }
                }
                return _randomSprite!;
            }
        }

        void Start() {
            // update name component where-ever it is
            _nameText = GetComponentInChildren<TextMeshProUGUI>();
            _nameText.text = _name;

            // add action listener
            var button = GetComponent<Button>();
            button.onClick.AddListener(SetToConstructionMode);
        }

        void Update() {
            // nothing to do yet
        }
        
        private void UpdateRandomSprite() {
            // change our sprite to a random one
            if (_construction == null) {
                return;
            }
            print($"{_construction.TumblePrefab}.TryGetComponent<RandomSlicedSprite> = randomSprite");
            var prefabSprite = _construction.TumblePrefab.GetComponent<RandomSlicedSprite>();
            print($"prefabSprite = {prefabSprite}");
            if (RandomSprite != null) {
                RandomSprite.unslicedSprite = prefabSprite.unslicedSprite;
            }
        }

        private void SetToConstructionMode() {
            if (Construction is not null) {
                UnityGame.Instance.ClickAction = new ConstructorClickAction(Construction);
            }
        }
        
        private class ConstructorClickAction : IClickAction {
            private readonly UnityConstruction _construction;
            public ConstructorClickAction(UnityConstruction construction) {
                _construction = construction;
            }
            
            // ReSharper disable Unity.PerformanceAnalysis
            public void OnClick() {
                print("OnClick()");
                var position = Camera.main!.ScreenToWorldPoint(Input.mousePosition);
                var construction = Instantiate(_construction.TumblePrefab, new Vector3(position.x, position.y, -5), Quaternion.identity);
                print($"Construct {_construction.TumblePrefab.name} at {position}");
                
                if (construction.TryGetComponent<TumbleConstruction>(out var tumbleConstruction)) {
                    print($"Tumble construction {tumbleConstruction.Id} at {position}");
                    tumbleConstruction.Delegate = _construction.Descriptor.Factory();
                    UnityGame.Instance.Board.AddConstruction((int)position.x, (int)position.y, tumbleConstruction.Delegate);
                }
            }
        }
    }
}
