using UnityEngine;

namespace Assets.Scripts.Constructions {
    public class RandomSprite : MonoBehaviour {
        public Sprite[] AvailableSprites;
        private void Start() {
            var newSprite = AvailableSprites[Random.Range(0, AvailableSprites.Length)];
            GetComponent<SpriteRenderer>().sprite = newSprite;
        }
    }
}