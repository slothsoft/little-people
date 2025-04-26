using LP;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets.Scripts {
    /// <summary>
    /// This class might hold this info in the future:
    /// - Display Name
    /// - Group (e.g. Material, Food, Juwelery, ...)
    /// - Where to place
    /// - Costs
    /// - if they were researched / enabled / ... ?
    /// </summary>
    /// <param name="Descriptor"></param>
    public record UnityConstruction(ConstructionDescriptor Descriptor, string TumblePrefabId) {
        public string Id => Descriptor.Id;
        public ConstructionDescriptor Descriptor { get; } = Descriptor;

        public string TumblePrefabId { get; } = TumblePrefabId;
        private GameObject _tumblePrefab;
        public GameObject TumblePrefab {
            get {
                if (_tumblePrefab == null) {
                    _tumblePrefab = Addressables.LoadAssetAsync<GameObject>(TumblePrefabId).WaitForCompletion();
                    if (_tumblePrefab == null) {
                        Debug.LogError($"[{nameof(UnityConstruction)}] Could not find dynamic assets: <{TumblePrefabId}>");
                    }
                }

                return _tumblePrefab;
            }
        }
    }
}