using LP.GameModes;
using LP.GameModes.Tumble;
using UnityEngine;

public class BoardTileMatrix : MonoBehaviour, DualGridTilemap.ITileMatrix {

    private IBoard _board = new TumbleBoard();

    public int GetStartX() => -10;
    public int GetEndX() => 10;
    public int GetStartY() => 0;
    public int GetEndY() => 20;

    public object GetTileIdentifier(int x, int y) {
        return (_board.GetBiom(x, y), _board.GetTileKind(x, y));
    }
}