# How to Create Biom

- [ ] create instance of `Biom` with new ordinal (currently all instances are constants in the very same class)
- [ ] **rebuild** pure C# code so the DLLs in Unity are updated 
- [ ] create at least one tileset (see [pink-path.png](../LP.Game/Assets/Sprites/Bioms/pink-path.png)) and move it to _Sprites/Biom_
- [ ] create another empty game object in `BiomVisualizerGrid` to hook the `BiomTileVisualizer` into, then add it to the `DualGridTilemap` of the variants