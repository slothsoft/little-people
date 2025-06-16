# Learnings

<!-- TOC -->

* [Learnings](#learnings)
    * [C#](#c)
        * [Post Build Action to Copy DLL into folder](#post-build-action-to-copy-dll-into-folder)
    * [Unity](#unity)
    * [Others](#others)

<!-- TOC -->

## C#

### Post Build Action to Copy DLL into folder

```xml
<Target Name="PostBuild" AfterTargets="PostBuildEvent">
    <Copy SourceFiles="$(ProjectDir)$(OutDir)$(TargetFileName)" DestinationFolder="$(SolutionDir)LP.Game\Assets\CoreDLLs\"/>
</Target>
```

## Unity

- How to change Unity **Project Properties**: [Assembly definition](https://docs.unity3d.com/Manual/cus-asmdef.html)
- **Tilemaps**
    - [Unity Manual](https://learn.unity.com/tutorial/introduction-to-tilemaps#5f3597b2edbc2a1eb46e60a0)
    - [NotSlot's Unity Tilemap Guide](https://youtu.be/otQH2M-Lkd0?si=Xp4LCp8NLuGbyMGP)

## Others

- the English word "biome" is written with E