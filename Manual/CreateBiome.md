# How to Create Biome

- [ ] create instance of `Biome` with new ordinal (currently all instances are constants in the very same `Biome` class)
- [ ] create at least one tileset and move it to _Assets/Tilesets_
- [ ] in the `BiomeView`, register the new tileset with the string ID<br/>![register](images/biome-register.png); there can be more than one tileset for each ID

## Biome Map
![pink path](images/biome-colors.png) ![pink path](images/biome-pink-path.png)

- biomes are 4 x 6 tiles right now
- the top 4 x 4 are all variations necessary for the dual grid (bottom left **[C]** of that is "no biome" and not in use)
- the bottom two rows are coming soon (probably resource nodes)
