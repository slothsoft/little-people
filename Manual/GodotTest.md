# Godot Tests

- **[gdUnit4Net](https://github.com/godot-gdunit-labs/gdUnit4Net)**
- **[Examples](https://github.com/godot-gdunit-labs/gdUnit4NetExamples)**

Run current tests with Powershell:

```
$env:GODOT_BIN = "C:\Development\Tools\Godot v4.7.2\Godot_v4.7.2-stable_mono_win64.exe"
dotnet test .\LP.Godot.IntegrationTests\LP.Godot.IntegrationTests.csproj
```

Since it works with `dotnet test` it seemlessly integrates into our current test setup.
