using UnityEngine;

public class ZoomCameraScript : MonoBehaviour {
    public float ScrollSpeed = 10;
    private Camera _camera;

    void Start() {
        _camera = GetComponent<Camera>();
        if (_camera == null) {
            print($"[{nameof(ZoomCameraScript)}] No camera found on game object {name}; using main camera instead");
            _camera = Camera.main;
        }
    }
    
    void Update() {
        if (_camera.orthographic) {
            _camera.orthographicSize -= Input.GetAxis("Mouse ScrollWheel") * ScrollSpeed;
        } else {
            _camera.fieldOfView -= Input.GetAxis("Mouse ScrollWheel") * ScrollSpeed;
        }
    }
}
