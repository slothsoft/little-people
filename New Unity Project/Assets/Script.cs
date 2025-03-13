using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Script : MonoBehaviour {
    public GameObject pipe;
    public float spawnRate = 2;
    private float timer = 0;
    public Text text;
    private int counter;

    // Start is called before the first frame update
    private void Start() {
        Instantiate(pipe, transform);
    }

    // Update is called once per frame
    private void Update() {
        if (timer < spawnRate) {
            timer = timer + Time.deltaTime;
        } else {
            Instantiate(pipe, new Vector3(transform.position.x, transform.position.y, -10), transform.rotation);
            DoMagic();
            timer = 0;
        }
    }

    [ContextMenu("Hi :)")]
    private void DoMagic() {
        counter++;
        text.text = counter.ToString();
    }
}