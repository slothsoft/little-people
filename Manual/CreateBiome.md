# How to Create Biome

- [ ] create instance of `Biome` with new ordinal (currently all instances are constants in the very same class)
- [ ] **rebuild** pure C# code so the DLLs in Unity are updated
- [ ] create at least one tileset (see [pink-path.png](../LP.Game/Assets/Sprites/Bioms/pink-path.png)) and move it to
  _Sprites/Biom_
- [ ] the tileset sprite needs to be readable and a single image
- [ ] create another empty game object in `BiomeVisualizerGrid` to hook the `BiomeTileVisualizer` into, then add it to the
  `DualGridTilemap` of the variants

## Troubleshoot

### Tiles are not displayed, but no error message

This could be due to:

- the tileset sprite needs to have the checkbox "Read/Write" selected
- the `BiomTileVisualizer` has the wrong ID

### Tiles are displayed, but tiny

The sprite's "pixels per unit" should be 16 (or whatever their size is).