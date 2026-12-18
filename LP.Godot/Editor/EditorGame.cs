using LP.Constructions;
using LP.GameModes;
using LP.GodotGame.GameVisuals;
using LP.Ui.DevConsole;

namespace LP.GodotGame.Editor;

/// <summary>
/// A dummy game für usage in Godot editor.
/// </summary>
internal class EditorGame : AbstractGame<EditorBoard> {
    
    public EditorGame() : base(CreateGameContext(), CreateBoard(), new GameSettings())
    {
    }
    
    internal static IGameContext CreateGameContext()
    {
        var result = new GodotGameContext(new BaseConstructionsComponent(), new GodotComponent());
        result.RegisterSingleton(new CommandManager());
        return result;
    }

    private static EditorBoard CreateBoard()
    {
        var landscaper = LandScapers.CreateNewest();
        return landscaper.CreateBoard<EditorBoard>(new LandScaperConfig
        {
            WidthInTiles = 100,
            HeightInTiles = 100,
        });
    }

    protected override IPosition ToLocalPosition(IPosition position) => position;
}

internal class EditorBoard : AbstractBoard;