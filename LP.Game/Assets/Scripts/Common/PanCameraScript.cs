using UnityEngine;

public class PanCameraScript : MonoBehaviour {

    public int mouseButton = 1;

    private Camera _camera;
    private Vector3 _initialCameraPosition;
    private Vector3 _initialMousePosition;

    private void Start() {
        _camera = GetComponent<Camera>();
        if (_camera == null) {
            print($"[{nameof(ZoomCameraScript)}] No camera found on game object {name}; using main camera instead");
            _camera = Camera.main;
        }
    }

    private void Update() {
        if (Input.GetMouseButtonDown(mouseButton)) {
            _initialCameraPosition = transform.position;
            _initialMousePosition = _camera.ScreenToViewportPoint(Input.mousePosition);
        }

        if (Input.GetMouseButton(mouseButton)) {
            var currentMousePosition = _camera.ScreenToViewportPoint(Input.mousePosition);
            var delta = currentMousePosition - _initialMousePosition;
            delta.x *= _camera.aspect * _camera.orthographicSize / 0.5f;
            delta.y *= _camera.orthographicSize / 0.5f;
            transform.position = _initialCameraPosition - delta;
        }
    }
}