using LP.GameModes.Tumble;
using UnityEngine;

public class TumbleBoardScript : MonoBehaviour {

    private TumbleBoard _board = new();
    public Object rockyMiddleTexture;

    private void Start() {
        print(rockyMiddleTexture?.GetType()?.Namespace ?? "lol");

        for (var x = -10; x < 10; x++) {
            for (var y = -0; y < 10; y++) {
                Instantiate(rockyMiddleTexture, new Vector3(x, -y, 0), transform.rotation, transform);
            }
        }
    }

    private void Update() {
    }
}