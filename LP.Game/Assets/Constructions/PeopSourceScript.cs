using UnityEngine;
using UnityEngine.UI;
using LP;
using LP.Constructions;

public class PeopSourceScript : MonoBehaviour {

    private readonly PeopleSource _construction = new();
    public Text text;

    private void Start() {
    }

    private void Update() {
        _construction.UpdateAsync((long) (Time.deltaTime * 1000));
        text.text = _construction.People.CountElements() + " people";
    }
}