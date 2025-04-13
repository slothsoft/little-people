using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LP.Game.Tumble {
    public class DragHandler : IDragHandler, IBeginDragHandler, IEndDragHandler {

        public bool AddMouseVelocity = false;
        
        private readonly MonoBehaviour _behaviour;
        private readonly Camera _camera;
        [CanBeNull] private readonly Rigidbody2D _rigidbody;
        
        private Vector3 _offsetFromMouse;
        private float _lastDragTime;

        public DragHandler(MonoBehaviour behaviour) {
            _behaviour = behaviour;
            
            _rigidbody = behaviour.GetComponent<Rigidbody2D>();
            _camera = Camera.main;
        }

        public void OnBeginDrag(PointerEventData eventData) {
            if (_rigidbody != null) {
                // disable the physics simulation
                _rigidbody.simulated = false;
            }
            
            _offsetFromMouse = _behaviour.gameObject.transform.position - Camera.main!.ScreenToWorldPoint(Input.mousePosition);
        }

        public void OnDrag(PointerEventData eventData) {
            // move the object with the mouse
            _behaviour.transform.position = _camera.ScreenToWorldPoint(Input.mousePosition) + _offsetFromMouse;
            _lastDragTime = Time.time;
        }

        public void OnEndDrag(PointerEventData eventData) {
            if (AddMouseVelocity && _rigidbody != null) {
                var deltaTime = (Time.time - _lastDragTime) * 1000;
                var mouseVelocity = (1000.0f / deltaTime) * (_camera.ScreenToWorldPoint(Input.mousePosition) + _offsetFromMouse - _behaviour.transform.position);
                _rigidbody.linearVelocity = mouseVelocity;
            }
            
            if (_rigidbody != null) {
                // enable the physics simulation again
                _rigidbody.simulated = true;
            }
        }
    }
}