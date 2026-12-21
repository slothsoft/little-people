# Tools


I created some eally small tools for image manipulation.


## Help

Since I'm reusing the `CommandParser` from the dev console, help is available.


## Merge

This command overlays all tiles of a construction or resource to make it easier to 
find the collision shapes necessary:

```
cd .\LP.Tools\ 
dotnet run -- merge "C:\Development\workspaces\slothsoft\little-people\LP.Godot\Assets\Constructions\RockySource.png"
```

The resulting file is named "merged-RockySource.png" and lives in the _LP.Tools/_ folder:

![collision preview](images/collision-preview.png)


## Clean

This command "cleans up" tileset and constructions to work better with each other, e.g. it removes the white lines around their
outsides

```
cd .\LP.Tools\ 
dotnet run -- clean "C:\Development\workspaces\slothsoft\little-people\LP.Godot\Assets\Constructions\RockySource.png"
```

The resulting file is named "cleaned-RockySource.png" and lives in the _LP.Tools/_ folder.

| Before                      | After                               |
|-----------------------------|-------------------------------------|
| ![](./images/Warehouse.png) | ![](./images/cleaned-Warehouse.png) |


## Flatten Color

Flattens the color of an entire tileset (or similar sprites)

```
cd .\LP.Tools\ 
dotnet run -- flatcolor "C:\Development\workspaces\slothsoft\little-people\LP.Godot\Assets\Tilesets\grassy.png"
```

_flatcolor.json_ is the config file for defining which colors to look for. Some manual fixes will have to be done
for this, but they should be minimal.


| Before                   | After                         |
|--------------------------|-------------------------------|
| ![](./images/grassy.png) | ![](./images/flat-grassy.png) |

The companion command to that is `palette`, which creates a PNG out of all the colors used in the config files 

```
cd .\LP.Tools\ 
dotnet run -- palette
```

The result looks something like this:

![](./images/palette.png) 


## Normal Map


```
cd .\LP.Tools\ 
dotnet run -- normalmap "C:\Development\workspaces\slothsoft\little-people\LP.Godot\Assets\Peops\birb-height.png"
```

| Before                        | After                         |
|-------------------------------|-------------------------------|
| ![](./images/birb-height.png) | ![](./images/birb-normal.png) |