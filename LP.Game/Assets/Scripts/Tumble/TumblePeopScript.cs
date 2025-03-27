using System;
using UnityEngine;

namespace LP.Game.Tumble {
    public class TumblerPeop : MonoBehaviour {
        private IPeop _peop;

        public IPeop Peop {
            get => _peop;
            set {
                if (_peop != null) throw new ArgumentException("Cannot re-set peop!");
                _peop = value;
            }
        }

        private void Start() {
        }

        private void Update() {
            if (IsOutOfBounds()) {
                print("killed birb");
                Destroy(gameObject);
            }
        }

        private bool IsOutOfBounds() {
            return transform.position.y < -10;
        }
    }
}