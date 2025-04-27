using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LP.Game.Tumble {
    public enum MouseInputType {
        World,
        Hud
    }

    public class DragHandler : IDragHandler, IBeginDragHandler, IEndDragHandler {

        public bool AddMouseVelocity = false;
        private MouseInputType _mouseInputType;

        public MouseInputType mouseInputType {
            get => _mouseInputType;
            set {
                _mouseInputType = value;
                _mousePositionInput = mouseInputType switch {
                    MouseInputType.World => () => _camera.ScreenToWorldPoint(Input.mousePosition),
                    MouseInputType.Hud => () => Input.mousePosition,
                    _ => throw new ArgumentOutOfRangeException("Do not know MouseInputType " + mouseInputType)
                };
            }
        }

        private Func<Vector3> _mousePositionInput;

        private readonly MonoBehaviour _behaviour;
        private readonly Camera _camera;
        [CanBeNull] private readonly Rigidbody2D _rigidbody;

        private Vector3 _offsetFromMouse;
        private float _lastDragTime;

        public DragHandler(MonoBehaviour behaviour) {
            _behaviour = behaviour;

            _rigidbody = behaviour.GetComponent<Rigidbody2D>();
            _camera = Camera.main;
            mouseInputType = MouseInputType.World;
        }

        public void OnBeginDrag(PointerEventData eventData) {
            if (_rigidbody != null) {
                // disable the physics simulation
                _rigidbody.simulated = false;
            }

            _offsetFromMouse = _behaviour.gameObject.transform.position - _mousePositionInput();
        }

        public void OnDrag(PointerEventData eventData) {
            // move the object with the mouse
            _behaviour.transform.position = _mousePositionInput() + _offsetFromMouse;
            _lastDragTime = Time.time;
        }

        public void OnEndDrag(PointerEventData eventData) {
            if (AddMouseVelocity && _rigidbody != null) {
                var deltaTime = (Time.time - _lastDragTime) * 1000;
                var mouseVelocity = (1000.0f / deltaTime) * _mousePositionInput() + _offsetFromMouse - _behaviour.transform.position;
                _rigidbody.linearVelocity = mouseVelocity;
            }

            if (_rigidbody != null) {
                // enable the physics simulation again
                _rigidbody.simulated = true;
            }
        }
    }
}