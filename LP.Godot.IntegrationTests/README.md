# LP.Godot.IntegrationTests

Experimental integration-test project for the Godot game, using GdUnit4Net.

This project is intentionally separate from `LittlePeople.sln` and the existing NUnit test projects. It is a proof of concept and does not change the current CI test run.

## Requirements

- .NET 10 SDK
- Godot 4.7.2 .NET/Mono build
- A `GODOT_BIN` environment variable pointing to the Godot .NET executable

## Run locally

PowerShell example:

```powershell
$env:GODOT_BIN = "C:\Tools\Godot_v4.7.2_mono_win64.exe"
dotnet test .\LP.Godot.IntegrationTests\LP.Godot.IntegrationTests.csproj
```

The test project references `LP.Godot`. GdUnit4Net 5.1.0-rc7 mounts the referenced Godot project at test runtime, so tests can load its scenes and resources via `res://` without copying them.

The initial smoke test loads `ResourceView.tscn`, verifies its C# script and `Sprite2D` child, and checks that its `_Ready` initialization enabled input picking.

## Scope

Add Godot-dependent tests here (scenes, Nodes, signals, input and frame-driven behavior). Keep logic-only tests for the other DLLs in their existing NUnit projects.
