using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LP.Game.Tumble {
    public class TumblerPeop : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler {
        private IPeop _peop;
        private DragHandler _dragHandler;

        public IPeop Peop {
            get => _peop;
            set {
                if (_peop != null) throw new ArgumentException("Cannot re-set peop!");
                _peop = value;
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
                print("killed birb");
                Destroy(gameObject);
            }
        }

        private bool IsOutOfBounds() {
            return transform.position.y < -10;
        }
    }
}