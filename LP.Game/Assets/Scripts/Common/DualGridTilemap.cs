using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LP.Game.Bioms;
using UnityEngine;

namespace LP.Game.Common {
     /// <summary>
     /// The grids / tilemaps / gameobjects go from 0|0 in the bottom left to top right. 
     /// </summary>
    public class DualGridTilemap : MonoBehaviour {

        public interface ITileMatrix {
            int GetStartX();
            int GetEndX();

            int GetStartY();
            int GetEndY();

            object GetTileIdentifier(int x, int y);
        }

        public interface ITileVisualizer {
            bool HasTileFor(object tileIdentifier);
            Sprite GetTile(object tileIdentifier, int tileIndex);
        }

        /// <summary>
        /// These are the x|y offsets of the neighboring tiles from placement to display tile.
        /// </summary>
        private static Vector3Int NeighborTopRight = new(1, 0, 0);
        private static Vector3Int NeighborTopLeft = new(0, 0, 0);
        private static Vector3Int NeighborBottomLeft = new(0, -1, 0);
        private static Vector3Int NeighborBottomRight = new(1, -1, 0);

        /// <summary>
        /// Maps the neighbors to the index of the tile that shows the correct image. The tilemap looks like this:
        /// <code>
        /// ┌───────┬───────┬───────┬───────┐
        /// │  0 ▄░ │  1 ░█ │  2 █▄ │  3 ▄▄ │
        /// ├───────┼───────┼───────┼───────┤
        /// │  4 ▀▄ │  5 ▄█ │  6 ██ │  7 █▀ │
        /// ├───────┼───────┼───────┼───────┤
        /// │  8 ░▀ │  9 ▀▀ │ 10 ▀█ │ 11 █░ │
        /// ├───────┼───────┼───────┼───────┤
        /// │ 12 ░░ │ 13 ░▄ │ 14 ▄▀ │ 15 ▀░ │
        /// └───────┴───────┴───────┴───────┘
        /// </code>
        ///
        /// To access the bools, part the tile in 4 parts like this:
        /// +--------+                                               +-----+
        /// | TL TR  |    => e.g.  true true false false =>          | X X | 
        /// | BL BR  |                                               |     |
        /// +--------+                                               +-----+
        /// </summary>
        public static Dictionary<(bool TopLeft, bool TopRight, bool BottomRight, bool BottomLeft), int> neighborsToTile = new() {
            {(false, false, false, true), 0}, // bottom left only
            {(false, true, true, false), 1}, // right side
            {(true, false, true, true), 2}, // all except top right
            {(false, false, true, true), 3}, // bottom side
            {(true, false, true, false), 4}, // diagonal top left to bottom right 
            {(false, true, true, true), 5}, // all except top left
            {(true, true, true, true), 6}, // all
            {(true, true, false, true), 7}, // all except bottom right
            {(false, true, false, false), 8}, // top right only
            {(true, true, false, false), 9}, // top side
            {(true, true, true, false), 10}, // all except bottom left
            {(true, false, false, true), 11}, // left side
            {(false, false, false, false), 12}, // none
            {(false, false, true, false), 13}, // bottom right
            {(false, true, false, true), 14}, // diagonal top right to bottom left 
            {(true, false, false, false), 15}, // top left
        };

        [SerializeField] [RequireInterface(typeof(ITileMatrix))]
        private UnityEngine.Object matrixObject;
        private ITileMatrix Matrix => matrixObject as ITileMatrix;

        public BiomTileVisualizer[] visualizers;
        private IDictionary<Vector3Int, SpriteRenderer> spriteRenderers = new Dictionary<Vector3Int, SpriteRenderer>();

        void Start() {
            if (Matrix == null) return;
            RefreshTilemap();
        }

        // The tiles on the display tilemap will recalculate themselves based on the placeholder tilemap
        [ContextMenu("Refresh Tilemap")]
        public void RefreshTilemap() {
            if (Matrix == null) throw new Exception("Matrix is null");
            for (var x = Matrix.GetStartX(); x <= Matrix.GetEndX(); x++) {
                for (var y = Matrix.GetStartY(); y <= Matrix.GetEndY(); y++) {
                    RefreshTile(new Vector3Int(x, y, 0));
                }
            }
        }

        private void RefreshTile(Vector3Int position) {
            foreach (var visualizer in visualizers) {
                var tile = CalculateTile(visualizer, position);
                if (tile != null) {
                    GetOrCreateGameObject(position.x, position.y, visualizer.biomIndex).sprite = tile;
                }
            }
        }

        [CanBeNull]
        private Sprite CalculateTile(ITileVisualizer visualizer, Vector3Int position) {
            var tileObject = Matrix.GetTileIdentifier(position.x, position.y);
            
            var topLeft = HasTileFor(visualizer, position + NeighborTopLeft);
            var topRight = HasTileFor(visualizer, position + NeighborTopRight);
            var botRight = HasTileFor(visualizer, position + NeighborBottomRight);
            var botLeft = HasTileFor(visualizer, position + NeighborBottomLeft);

            if (!topRight && !topLeft && !botRight && !botLeft) {
                return null;
            }
            
            var neighbors = (topLeft, topRight, botRight, botLeft);
            print($"position={position}, topRight={topRight}, topLeft={topLeft}, botLeft={botLeft}, botRight={botRight}, tileIdentifier={tileObject}, tileIndex={neighborsToTile[neighbors]}");

            var sprite = visualizer.GetTile(tileObject, neighborsToTile[neighbors]);
            if (sprite == null) {
                return null;
            }

            return sprite;
        }
        
        private SpriteRenderer GetOrCreateGameObject(int x, int y, int biomIndex) {
            var position = new Vector3Int(x, y, biomIndex);
            if (spriteRenderers.TryGetValue(position, out var existing)) {
                return existing;
            }
            
            var objToSpawn = new GameObject {
                name = $"{position.x}|{position.y}|{position.z}",
                transform = {
                    parent = transform,
                    position = position,
                },
            };
            return objToSpawn.AddComponent<SpriteRenderer>();
        }

        private bool HasTileFor(ITileVisualizer visualizer, Vector3Int position) {
            var tileObject = Matrix.GetTileIdentifier(position.x, position.y);
            return tileObject != null && visualizer.HasTileFor(tileObject);
        }
    }
}