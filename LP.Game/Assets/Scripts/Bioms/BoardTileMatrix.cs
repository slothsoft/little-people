using Assets.Scripts;
using LP.Game.Common;
using LP.GameModes;
using LP.GameModes.Tumble;
using UnityEngine;

/// <summary>
/// Our own board goes from 0|0 in the top left to bottom right. 
/// </summary>
public class BoardTileMatrix : MonoBehaviour, DualGridTilemap.ITileMatrix {
    private IBoard _board = new TumbleBoard();

    void Start() {
        _board = UnityGame.Instance.Board;
    }

    public int GetStartX() => -10;
    public int GetEndX() => 10;
    public int GetStartY() => -20;
    public int GetEndY() => 0;

    public object GetTileIdentifier(int x, int y) {
        return (_board.GetBiom(x, -y), _board.GetTileKind(x, -y));
    }
}