using System.Linq;
using UnityEngine;
using LP;
using LP.Constructions;

public class PeopSourceScript : MonoBehaviour {

    private readonly PeopleSource _construction = new();
    public UnityEngine.GameObject createdObject;

    private void Start() {
        // this makes it hard to debug in unity
        // name = _construction.Id;
    }

    private void Update() {
        _construction.UpdateAsync((long) (Time.deltaTime * 1000));
        var nextPeople = _construction.People.Count;
        if (nextPeople > 0) {
            // there can only really be one peop with the count of one in the source
            // but let's be defensive about it
            foreach (var peop in _construction.People.ToArray()) {
                var newPeopObject = Instantiate(createdObject, new Vector3(transform.position.x, transform.position.y, -5), transform.rotation);
                var script = newPeopObject.GetComponent<TumblerPeop>();
                script.Peop = peop;
                _construction.People.Remove(peop);
            }
        }
    }

    public PeopleSource Delegate => _construction;
}