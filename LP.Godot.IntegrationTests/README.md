# LP.Godot.IntegrationTests

Experimental integration-test project for the Godot game, using GdUnit4Net.

This project is included in `LittlePeople.sln` and runs alongside the existing NUnit test projects in GitHub Actions. It uses GdUnit4Net for tests that need a real Godot runtime.

## Requirements

- .NET 10 SDK
- Godot 4.7.2 .NET/Mono build
- A `GODOT_BIN` environment variable pointing to the Godot .NET executable

GitHub Actions installs Godot 4.7.2 and configures `GODOT_BIN` automatically.

The GitHub Actions workflow collects coverage separately for the two test environments:
- Existing .NET/NUnit projects use Coverlet.
- GdUnit4 integration tests use Microsoft's Code Coverage collector with `CollectFromChildProcesses` enabled, so the Godot runtime process can contribute to the Cobertura report.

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
