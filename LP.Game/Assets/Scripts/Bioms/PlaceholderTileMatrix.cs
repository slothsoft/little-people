using System;
using System.Linq;
using LP.GameModes;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PlaceholderTileMatrix : MonoBehaviour, DualGridTilemap.ITileMatrix {

    public Tilemap tilemap = new();
    public Tile[] placeholders;

    public int GetStartX() => -10;
    public int GetEndX() => 10;
    public int GetStartY() => 0;
    public int GetEndY() => 20;

    // we need to return (Biom, TileKind)
    public object GetTileIdentifier(int x, int y) {
        var tile = tilemap.GetTile(new Vector3Int(x, y, 0));
        if (tile == null) return null;
        
        var placeholder = placeholders.SingleOrDefault(t => t == tile);
        if (placeholder == null) return null;

        var placeholderIndex = Array.IndexOf(placeholders, placeholder);
        var biom = Biom.All.Single(b => b.Ordinal == placeholderIndex);
        var kind = TileKind.Nothing;
        return (biom, kind);
    }
}
