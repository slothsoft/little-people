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

This command "cleans up" tileset and constructions to work better with each other

```
cd .\LP.Tools\ 
dotnet run -- clean "C:\Development\workspaces\slothsoft\little-people\LP.Godot\Assets\Constructions\RockySource.png"
```

The resulting file is named "cleaned-RockySource.png" and lives in the _LP.Tools/_ folder.