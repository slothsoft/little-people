dotnet restore
dotnet build --no-restore
dotnet test --no-build --verbosity normal

xcopy /y .\LP.Api\bin\Debug\net8.0\LP.Api.dll .\LP.Game\Packages\LP\
xcopy /y .\LP.Constructions\bin\Debug\net8.0\LP.Constructions.dll .\LP.Game\Packages\LP\
xcopy /y .\LP.Savegame\bin\Debug\net8.0\LP.Savegame.dll .\LP.Game\Packages\LP\
xcopy /y .\LP.Services\bin\Debug\net8.0\LP.Services.dll .\LP.Game\Packages\LP\
