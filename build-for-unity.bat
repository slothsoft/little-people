Rem Use this command in powershell to execute this file:
Rem cmd.exe /c build-for-unity.bat

dotnet restore
dotnet build --no-restore
dotnet test --no-build --verbosity severe

rmdir /s /q ".\LP.Game\Assets\CoreDLLs\"

xcopy /y .\LP.Api\bin\Debug\net481\LP.Api.dll .\LP.Game\Assets\CoreDLLs\
xcopy /y .\LP.Constructions\bin\Debug\net481\LP.Constructions.dll .\LP.Game\Assets\CoreDLLs\
xcopy /y .\LP.Savegame\bin\Debug\net481\LP.Savegame.dll .\LP.Game\Assets\CoreDLLs\
xcopy /y .\LP.Services\bin\Debug\net481\LP.Services.dll .\LP.Game\Assets\CoreDLLs\
xcopy /y .\LP.GameModes\bin\Debug\net481\LP.GameModes.dll .\LP.Game\Assets\CoreDLLs\
