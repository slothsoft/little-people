using System;
using System.Linq;
using Assets.Scripts;
using JetBrains.Annotations;
using UnityEngine;
using LP;
using LP.Game.Constructions;
using LP.Game.Tumble;
using LP.Services;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;

public class TumbleConstruction : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler {

    [CanBeNull] private static GameObject _createdPeop;
    [CanBeNull] private static GameObject _createdResource;
    
    public string Id;
    public IConstruction Delegate;
    private ConstructionDescriptor _descriptor;

    private void Start() {
        _createdPeop ??= Addressables.LoadAssetAsync<GameObject>(AssetConstants.Tumble_Peop).WaitForCompletion();
        _createdResource ??= Addressables.LoadAssetAsync<GameObject>(AssetConstants.Tumble_Resource).WaitForCompletion();
        if (_createdPeop== null || _createdResource == null) {
            print($"[{nameof(TumbleConstruction)}] Could not find dynamic assets: <{AssetConstants.Tumble_Peop}> or <{AssetConstants.Tumble_Resource}>");
            return;
        }

        if (string.IsNullOrEmpty(Id)) {
            print($"[{nameof(TumbleConstruction)}] Could not find construction type ID <{Id}>");
        }
        _descriptor = new GameContext(GetType().Assembly).Constructions.Get(Id);
        if (_descriptor == null) {
            print($"[{nameof(TumbleConstruction)}] Could not find construction descriptor for ID <{Id}>");
        }
        Delegate = _descriptor.Factory();
        
        if (ConstructionConstants.NameIsId) {
            name = _descriptor.Id;
        }
    }

    private void Update() {
        if (Delegate == null) {
            return;
        }
        
        Delegate.UpdateAsync((long) (Time.deltaTime * 1000));

        if (_descriptor.ConstructionConfig.ProducesPeople) {
            DropPeople();
        }
        DropInventory(_descriptor.ConstructionConfig.ProducesInventory);
    }

    private void DropPeople() {
        var peopleCount = Delegate.People.CountElements();
        if (peopleCount > 0) {
            // there can only really be one peop with the count of one in the source
            // but let's be defensive about it
            foreach (var peop in Delegate.People.ToArray()) {
                var newPeopObject = Instantiate(_createdPeop, new Vector3(transform.position.x, transform.position.y, -5), transform.rotation, new InstantiateParameters());
                var script = newPeopObject.GetComponent<TumblerPeop>();
                script.Peop = peop;
                Delegate.People.Remove(peop);
            }
        }
    }

    private void DropInventory(string[] inventory) {
        var inventoryCount = Delegate.Inventory.CountElements();
        if (inventoryCount > 0) {
            // there can only really be one resource with the count of one here
            // but let's be defensive about it
            foreach (var resource in Delegate.Inventory.ToArray()) {
                var newResourceObject = Instantiate(_createdResource, new Vector3(transform.position.x, transform.position.y - 0.5f, -5), transform.rotation);
                var script = newResourceObject.GetComponent<TumbleResource>();
                script.Resource = resource;
                Delegate.Inventory.Remove(resource);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D other) {
        if (Delegate?.People == null) {
            Console.WriteLine($"Delegate [{Delegate}] with People [{Delegate?.People}] for ID <{Id}> is missing!");
            return;
        }
        
        if (Delegate.People.CountElements() < 5) {
            if (_descriptor.ConstructionConfig.ConsumesPeople) {
                var peop = other.gameObject.GetComponent<TumblerPeop>();
                if (peop != null) {
                    Delegate.People.Add(peop.Peop);
                    Destroy(other.gameObject);
                }
            }
        }

        if (_descriptor.ConstructionConfig.ConsumesInventory.Length > 0) {
            var resource = other.gameObject.GetComponent<TumbleResource>();
            if (resource != null) {
                Delegate.Inventory.Add(resource.Resource);
                Destroy(other.gameObject);
            }
        }
    }
    public void OnDrag(PointerEventData eventData) {
        print("OnDrag()");
    }
    public void OnBeginDrag(PointerEventData eventData) {
        print("OnBeginDrag()");
    }
    public void OnEndDrag(PointerEventData eventData) {
        print("OnEndDrag()");
    }
}