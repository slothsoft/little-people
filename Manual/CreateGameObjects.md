# How to Create Game Objects

<!-- TOC -->
* [Constructions](#constructions)
* [Resources](#resources)
* [Peop Needs](#peop-needs)
* [Peop Types](#peop-types)
<!-- TOC -->

# Constructions

- create class extending `AbstractConstruction` or at least `IConstruction`
    - create general unit tests for this construction
    - add test data to _**LIP.Constructions.Tests/ConstructionsUpdateTest.cs**_ to test the objects update method in
      isolation and / or with other objects
    - register `ConstructionDescriptor` in `BaseConstructionsComponent`
- draw one or many sprites for the construction and put them in a horizontal line inside a PNG image, like this:<br/> ![example](../LP.Godot/Assets/Constructions/RockySource.png)
- register sprites for constructions in `GodotComponent`
  - ID should be the same as for the backend side
  - the sprite should be in _Assets/Constructions/&lt;Class&gt;.png_ on default
  - to find the right collision shape you can use [The Tool](./Tools.md)


# Resources

- on backend side resources only have the string ID, which should be defined in `ResourceIds` for basic resources
- draw one or many sprites for the resource and put them in a horizontal line inside a PNG image, like this:<br/> ![example](../LP.Godot/Assets/Resources/log.png)
- register sprites for resources in `GodotComponent`
  - ID should be the same as for the backend
  - the sprite should be in _Assets/Resources/&lt;id&gt;.png_ on default
  - to find the right collision shape you can use [The Tool](./Tools.md)


# Peop Needs

- create an interface like `ICanEat`, `ICanSleep`, ...  and let your peop implementation implement it
- the general `PeopDescriptor` should now get a `NeedDescriptor` for it, probably empty on default
- add the interface and the descriptor to `PeopSimulator_needSimulators` so that it gets simulated
- create test cases in `PeopSimulatorUpdateTest` and as partial class `PeopSimulator<Need>Test`


# Peop Types

- on backend side peops have the string type ID, which should be defined in `PeopIds` for basic peops
- create class implementing `IPeop` or use default `Peop`
  - if you use a custom implementation,  implement `ICanEat`, `ICanSleep`, ... for each need you need
- register `PeopDescriptor` in `PeopComponent`
- draw one or many sprites for the resource and put them in a horizontal line inside a PNG image, like this:<br/> ![example](../LP.Godot/Assets/Peops/birb.png)
- register sprites for peops in `GodotComponent`
  - ID should be the same as for the backend's type ID
  - the sprite should be in _Assets/Resources/&lt;typeId&gt;.png_ on default
  - to find the right collision shape you can use [The Tool](./Tools.md)
 

