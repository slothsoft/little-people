using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HelloWorld : MonoBehaviour {
    public Rigidbody2D Rigidbody;
    public float FlapStrength = 10;

    // Start is called before the first frame update
    private void Start() {
    }

    // Update is called once per frame
    private void Update() {
        if (Input.GetKeyDown(KeyCode.Space)) {
            Rigidbody.linearVelocity = Vector2.up * FlapStrength;
        }

        if (transform.position.y < -10) {
            print("killed birb");
            Destroy(gameObject);
        }
    }
}