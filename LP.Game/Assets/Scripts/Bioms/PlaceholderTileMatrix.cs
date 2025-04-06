using System;
using System.Linq;
using LP.Game.Common;
using LP.GameModes;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Tilemaps go from 0|0 in the bottom left to top right. 
/// </summary>
public class PlaceholderTileMatrix : MonoBehaviour, DualGridTilemap.ITileMatrix {

    public Tilemap tilemap = new();
    public Tile[] placeholders;

    void Start() {
        tilemap.gameObject.SetActive(false);
    }
    
    public int GetStartX() => tilemap.origin.x - 1;
    public int GetEndX() => tilemap.origin.x + tilemap.size.x + 1;
    public int GetStartY() => tilemap.origin.y - 2;
    public int GetEndY() => tilemap.origin.y + tilemap.size.y + 2;
    
    // we need to return (Biom, TileKind)
    public object GetTileIdentifier(int x, int y) {
        var tile = tilemap.GetTile(new Vector3Int(x, y + 1, 0));
        if (tile == null) return null;
        
        var placeholder = placeholders.SingleOrDefault(t => t == tile);
        if (placeholder == null) return null;

        var placeholderIndex = Array.IndexOf(placeholders, placeholder);
        var biom = Biom.All.SingleOrDefault(b => b.Ordinal == placeholderIndex);
        if (biom.Id == null) {
            print($"[{nameof(PlaceholderTileMatrix)}] Could not find biom of placeholder {placeholderIndex}: {string.Join(", ",Biom.All.Select(b => b.Id + ':' + b.Ordinal))} ");
            biom = Biom.All.First();
        }
        var kind = TileKind.Nothing;
        return (biom, kind);
    }
}
