using System;
using UnityEngine;

namespace LP.Game.Tumble {
    public class TumbleResource : MonoBehaviour {
        private IResource _resource;

        public IResource Resource {
            get => _resource;
            set {
                if (_resource != null) throw new ArgumentException("Cannot re-set resource!");
                _resource = value;
            }
        }

        private void Start() {
        }

        private void Update() {
            if (IsOutOfBounds()) {
                print("trashed resource");
                Destroy(gameObject);
            }
        }

        private bool IsOutOfBounds() {
            return transform.position.y < -10;
        }
    }
}