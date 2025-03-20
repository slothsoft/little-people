using UnityEngine;

public class PanCameraScript : MonoBehaviour {
    
    public int mouseButton = 1;
    public float mouseSensitivity = 0.05f;
    public bool invert = true;
    private Camera _camera;
    private Vector3 _lastPosition;

    void Start() {
        _camera = GetComponent<Camera>();
        if (_camera == null) {
            print($"[{nameof(ZoomCameraScript)}] No camera found on game object {name}; using main camera instead");
            _camera = Camera.main;
        }
    }
    
    void Update() {
        if (Input.GetMouseButtonDown(mouseButton))
        {
            _lastPosition = Input.mousePosition;
        }

        if (Input.GetMouseButton(mouseButton)) {
            var inverter = invert ? -1 : 1;
            var drag = Input.mousePosition - _lastPosition;
            transform.Translate(inverter * drag.x * mouseSensitivity, inverter * drag.y * mouseSensitivity, 0);
            _lastPosition = Input.mousePosition;
        }
    }
}
