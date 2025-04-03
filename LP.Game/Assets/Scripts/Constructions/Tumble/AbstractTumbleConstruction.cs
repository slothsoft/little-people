using System.Linq;
using UnityEngine;
using LP;
using LP.Game.Constructions;
using LP.Game.Tumble;

public abstract class AbstractTumbleConstruction<TConstruction> : MonoBehaviour where TConstruction : IConstruction {

    private readonly TConstruction _construction;
    private readonly bool _dropPeople;
    private readonly bool _dropInventory;
    public GameObject createdPeop;
    public GameObject createdResource;

    public AbstractTumbleConstruction(TConstruction construction, bool dropPeople, bool dropInventory) {
        _construction = construction;
        _dropPeople = dropPeople;
        _dropInventory = dropInventory;
    }

    private void Start() {
        if (ConstructionConstants.NameIsId) {
            name = _construction.Id;
        }
    }

    private void Update() {
        _construction.UpdateAsync((long) (Time.deltaTime * 1000));

        if (_dropPeople) DropPeople();
        if (_dropInventory) DropInventory();
    }

    private void DropPeople() {
        var peopleCount = _construction.People.CountElements();
        if (peopleCount > 0) {
            // there can only really be one peop with the count of one in the source
            // but let's be defensive about it
            foreach (var peop in _construction.People.ToArray()) {
                var newPeopObject = Instantiate(createdPeop, new Vector3(transform.position.x, transform.position.y, -5), transform.rotation, new InstantiateParameters());
                var script = newPeopObject.GetComponent<TumblerPeop>();
                script.Peop = peop;
                _construction.People.Remove(peop);
            }
        }
    }

    private void DropInventory() {
        var inventoryCount = _construction.Inventory.Count;
        if (inventoryCount > 0) {
            // there can only really be one resource with the count of one here
            // but let's be defensive about it
            foreach (var resource in _construction.Inventory.ToArray()) {
                var newResourceObject = Instantiate(createdResource, new Vector3(transform.position.x, transform.position.y, -5), transform.rotation);
                var script = newResourceObject.GetComponent<TumbleResource>();
                script.Resource = resource;
                _construction.Inventory.Remove(resource);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D other) {
        if (_construction.People.CountElements() > 0) {
            return;
        }

        if (AllowPeopDropin()) {
            var peop = other.gameObject.GetComponent<TumblerPeop>();
            if (peop != null) {
                _construction.People.Add(peop.Peop);
                Destroy(other.gameObject);
            }
        }
    }

    protected virtual bool AllowPeopDropin() {
        return true;
    }

    public TConstruction Delegate => _construction;
}