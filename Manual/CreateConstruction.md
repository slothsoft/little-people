# How to Create Constructions

- [ ] create class extending `AbstractConstruction` or at least `IGameObject`
    - [ ] create general unit tests for this construction
    - [ ] add test data to _**LIP.Constructions.Tests/ConstructionsUpdateTest.cs**_ to test the objects update method in
      isolation and / or with other objects
- [ ] create GameObject in Unity
    - [ ] add `RandomSlicedSprite` if the construction should be represented by more than one sprite
    - [ ] add the collider sprite to the new class to add a collider as well
    - [ ] add instance of `TumbleConstructionScript` for general functionality

