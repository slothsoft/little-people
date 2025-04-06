# Learnings

## C#

### Post Build Action to Copy DLL into folder

```xml
<Target Name="PostBuild" AfterTargets="PostBuildEvent">
    <Copy SourceFiles="$(ProjectDir)$(OutDir)$(TargetFileName)" DestinationFolder="$(SolutionDir)LP.Game\Assets\CoreDLLs\"/>
</Target>
```

## Unity

- How to change unity project properties: [Assembly definition](https://docs.unity3d.com/Manual/cus-asmdef.html)
- **Tilemaps**
    - [Unity Manual](https://learn.unity.com/tutorial/introduction-to-tilemaps#5f3597b2edbc2a1eb46e60a0)
    - [NotSlot's Unity Tilemap Guide](https://youtu.be/otQH2M-Lkd0?si=Xp4LCp8NLuGbyMGP)
