# Little People (Working Title)

## To Dos

- [ ] ...

## Project Manual

**[Biome Overview Miro Board](https://miro.com/app/board/uXjVIGFIdIE=/)**
  ![Image](https://github.com/user-attachments/assets/922835ce-8126-49f7-b1e4-a313e303fa45)


### How Tos
- [How to Create Biome](../Manual/CreateBiome.md)
- [How to Create Constructions](../Manual/CreateConstruction.md)


## Developer Guide

- [Learnings](../Manual/Learnings.md)

- how to make scene drag-and-dropable
    - camera should have "Physics 2D Raycaster"
    - the scene should have an "EventSystem"
    - the game object script should have `IBeginDragHandler`, `IDragHandler`,
      `IEndDragHandler` => https://docs.unity3d.com/2018.3/Documentation/ScriptReference/EventSystems.IDragHandler.html
