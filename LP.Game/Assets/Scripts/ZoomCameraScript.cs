using System;
using UnityEngine;

public class ZoomCameraScript : MonoBehaviour {
    public float scrollSpeed = 10;
    public float minValue = 0.1f;
    public float maxValue = 10;

    private Camera _camera;

    private void Start() {
        _camera = GetComponent<Camera>();
        if (_camera == null) {
            print($"[{nameof(ZoomCameraScript)}] No camera found on game object {name}; using main camera instead");
            _camera = Camera.main;
        }

        _camera!.orthographic = true;
    }

    private void Update() {
        var scrollWheel = Input.GetAxis("Mouse ScrollWheel");
        if (scrollWheel != 0) {
            var newOrthographicSize = _camera.orthographicSize - scrollWheel * scrollSpeed;
            _camera.orthographicSize = Math.Max(Math.Min(newOrthographicSize, maxValue), minValue);
        }
    }
}