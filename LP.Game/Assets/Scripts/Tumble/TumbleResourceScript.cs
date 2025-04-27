using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LP.Game.Tumble {
    public class TumbleResource : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler {
        private IResource _resource;
        private DragHandler _dragHandler;

        public IResource Resource {
            get => _resource;
            set {
                if (_resource != null) throw new ArgumentException("Cannot re-set resource!");
                _resource = value;
            }
        }

        private void Start() {
            _dragHandler = new DragHandler(this);
            _dragHandler.AddMouseVelocity = true;
        }
        
        public void OnBeginDrag(PointerEventData eventData) => _dragHandler.OnBeginDrag(eventData);
        public void OnDrag(PointerEventData eventData) => _dragHandler.OnDrag(eventData);
        public void OnEndDrag(PointerEventData eventData) => _dragHandler.OnEndDrag(eventData);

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