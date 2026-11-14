# Learnings

<!-- TOC -->
* [Learnings](#learnings)
  * [C#](#c)
    * [Post Build Action to Copy DLL into folder](#post-build-action-to-copy-dll-into-folder)
  * [Unity](#unity)
    * [How to change Unity project properties](#how-to-change-unity-project-properties)
    * [How to handle tilemaps](#how-to-handle-tilemaps)
    * [How to make scene drag-and-dropable](#how-to-make-scene-drag-and-dropable)
  * [Git](#git)
      * [How to set up Git for multiple users](#how-to-set-up-git-for-multiple-users-)
      * [How to see all available event parameters in GitHub Actions](#how-to-see-all-available-event-parameters-in-github-actions-)
  * [Others](#others)
<!-- TOC -->

## C#

### Post Build Action to Copy DLL into folder

```xml
<Target Name="PostBuild" AfterTargets="PostBuildEvent">
    <Copy SourceFiles="$(ProjectDir)$(OutDir)$(TargetFileName)" DestinationFolder="$(SolutionDir)LP.Game\Assets\CoreDLLs\"/>
</Target>
```

---

## Unity

### How to change Unity project properties

[Assembly definition](https://docs.unity3d.com/Manual/cus-asmdef.html)

### How to handle tilemaps

 - [Unity Manual](https://learn.unity.com/tutorial/introduction-to-tilemaps#5f3597b2edbc2a1eb46e60a0)
 - [NotSlot's Unity Tilemap Guide](https://youtu.be/otQH2M-Lkd0?si=Xp4LCp8NLuGbyMGP)

### How to make scene drag-and-dropable
  - camera should have "Physics 2D Raycaster"
  - the scene should have an "EventSystem"
  - the game object script should have `IBeginDragHandler`, `IDragHandler`,
    `IEndDragHandler` => https://docs.unity3d.com/2018.3/Documentation/ScriptReference/EventSystems.IDragHandler.html


---

## Git

### How to set up Git for multiple users
_(e.g. for private and professional accounts)_

Add the specific repository URL to the credentials using the pattern `git config --global credential.<URL>.username <USERNAME>`:

```ps
git config --global credential.https://github.com/.username Slothsoft
```

OR set the username in the remote URL directly:

```ps
git clone https://slothsoft@github.com/slothsoft/little-people
git remote set-url origin https://slothsoft@github.com/slothsoft/little-people
```
More info can be found [here](https://github.com/git-ecosystem/git-credential-manager/blob/main/docs/multiple-users.md).


### How to see all available event parameters in GitHub Actions

```yml
  jobs:
      steps:
        # This will show all variables inside the context that we can use to create actions
        - name: Dump GitHub Context
          env:
            GITHUB_CONTEXT: ${{ toJSON(github) }}
          run: echo "$GITHUB_CONTEXT"
```

## Others

- the English word "biome" is written with E