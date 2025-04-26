using System;
using System.Linq;
using Assets.Scripts;
using UnityEngine;
using UnityEngine.UI;

namespace LP.Game {
    public class ConstructorPlacements : MonoBehaviour {
        public GameObject prefabToUse;
        private ConstructorSlot _prefabSlot;
        
        public GameObject[] PagesToFill;
        private GridLayoutGroup[] _pageLayouts;

        void Start() {
            _prefabSlot = prefabToUse.GetComponent<ConstructorSlot>();
            var prefabSize = ((RectTransform) _prefabSlot.transform).rect.size;
            print($"Prefab size: {prefabSize} ");

            var constructions = UnityGame.Instance.Constructions.Values.ToArray();
            var constructionsIndex = 0;
            _pageLayouts = new GridLayoutGroup[PagesToFill.Length];

            for (var i = 0; i < PagesToFill.Length; i++) {
                var page = PagesToFill[i];
                _pageLayouts[i] = page.GetComponent<GridLayoutGroup>();
                var layout = _pageLayouts[i];
                
                // prepare the layout for the prefab
                // TODO: calculate somehow (((RectTransform) page.transform).rect.size and ((RectTransform) page.transform).sizeDelta are not working)
                var pageSize = new Vector2(6.0f, 8.3f);

                var horizontalCount = Math.Max(1, (int) Math.Floor(pageSize.x / prefabSize.x));
                var horizontalSpacing = horizontalCount <= 1 ? 0 : (pageSize.x - prefabSize.x * horizontalCount) / (horizontalCount - 1);

                var verticalCount = Math.Max(1, (int) Math.Floor(pageSize.y / prefabSize.y));
                var verticalSpacing = verticalCount <= 1 ? 0 : (pageSize.y - prefabSize.y * verticalCount) / (verticalCount - 1);
                
                layout.cellSize = prefabSize;
                layout.spacing = new Vector2(horizontalSpacing, verticalSpacing);
                
                // add the constructor slots

                for (var x = 0; x < horizontalCount; x++) {
                    for (var y = 0; y < horizontalCount; y++) {
                        var instance = Instantiate(prefabToUse, page.transform);
                        var slot = instance.GetComponent<ConstructorSlot>();
                        slot.Construction = constructionsIndex < constructions.Length ? constructions[constructionsIndex] : null;
                        constructionsIndex++;
                    }
                }
            }
        }
    }
}