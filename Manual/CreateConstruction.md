# How to Create Constructions

- create class extending `AbstractConstruction` or at least `IConstruction`
    - create general unit tests for this construction
    - add test data to _**LIP.Constructions.Tests/ConstructionsUpdateTest.cs**_ to test the objects update method in
      isolation and / or with other objects
    - register in `BaseConstructionsComponent`
- draw one or many sprites for the component and put them in a horizontal line inside a PNG image, like this:<br/> ![example](../LP.Godot/Assets/Constructions/RockySource.png)
- register sprites for construction in `GodotComponent`
  - ID should be the same as for the backend side
  - the sprite should be in _Assets/Constructions/&lt;Class&gt;.png_ on default
  - and to find the right collision shape you can use [The Tool](./Tools.md)

