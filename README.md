# Little People (Working Title)

<hr/>

<!-- TOC -->

* [Little People (Working Title)](#little-people-working-title)
    * [Game Concept](#game-concept)
    * [Project Manual](#project-manual)
    * [Developer Guide](#developer-guide)

<!-- TOC -->
<hr/>

## Game Concept

- [Concept](./Manual/GameConceptConcept.md)
- [Product Design](./Manual/GameConceptProductDesign.md)
- [Game System](./Manual/GameConceptGameSystem.md)

## Project Manual

- **[Biome Overview Miro Board](https://miro.com/app/board/uXjVIGFIdIE=/)** <br/>
  ![Image](https://github.com/user-attachments/assets/922835ce-8126-49f7-b1e4-a313e303fa45)

- [How to Create Constructions](./Manual/CreateConstruction.md)
- [How to Create Biome](./Manual/CreateBiom.md)

## Developer Guide

- **[Learnings](./Manual/Learnings.md)**
- **How to make scene drag-and-dropable?**
    - camera should have "Physics 2D Raycaster"
    - the scene should have an "EventSystem"
    - the game object script should have `IBeginDragHandler`, `IDragHandler`,
      `IEndDragHandler` => [IDragHandler](https://docs.unity3d.com/2018.3/Documentation/ScriptReference/EventSystems.IDragHandler.html)
- **Game Design Documents**
    - [Denny's](https://purrfect-bucket-080.notion.site/Game-Design-Document-f5dc38b6f2dd420299a85eea8540d3b2)
    - [Basic Template](https://drive.google.com/file/d/1-yiF2Pq-OgJaTXsMAQbIckoDzGINz26O/view)
    - [Reddit Thread](https://www.reddit.com/r/gamedesign/comments/7ze7xq/finished_game_design_document_examples/)