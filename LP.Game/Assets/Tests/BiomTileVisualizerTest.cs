using LP.Game.Tests.Tests;
using NUnit.Framework;
using UnityEngine;

namespace LP.Game.Bioms.Tests {
    [TestFixture]
    public class BiomTileVisualizerTest {
       private const int TileWidth = 10; 
       private const int TileHeight = 100;
       
       private const int TilesPerWidth = 4; 
       private const int TilesPerHeight = 6;
       
       [Test]
       public void TestTileRect0() => TestTileRect(0, new Rect(0 * TileWidth, 5 * TileHeight, TileWidth, TileHeight));
       [Test]
       public void TestTileRect1() => TestTileRect(1, new Rect(1 * TileWidth, 5 * TileHeight, TileWidth, TileHeight));
       [Test]
       public void TestTileRect2() => TestTileRect(2, new Rect(2 * TileWidth, 5 * TileHeight, TileWidth, TileHeight));
       [Test]
       public void TestTileRect3() => TestTileRect(3, new Rect(3 * TileWidth, 5 * TileHeight, TileWidth, TileHeight));
       [Test]
       public void TestTileRect4() => TestTileRect(4, new Rect(0 * TileWidth, 4 * TileHeight, TileWidth, TileHeight));
       [Test]
       public void TestTileRect5() => TestTileRect(5, new Rect(1 * TileWidth, 4 * TileHeight, TileWidth, TileHeight));
       [Test]
       public void TestTileRect6() => TestTileRect(6, new Rect(2 * TileWidth, 4 * TileHeight, TileWidth, TileHeight));
       [Test]
       public void TestTileRect7() => TestTileRect(7, new Rect(3 * TileWidth, 4 * TileHeight, TileWidth, TileHeight));
       [Test]
       public void TestTileRect8() => TestTileRect(8, new Rect(0 * TileWidth, 3 * TileHeight, TileWidth, TileHeight));
       [Test]
       public void TestTileRect9() => TestTileRect(9, new Rect(1 * TileWidth, 3 * TileHeight, TileWidth, TileHeight));
       [Test]
       public void TestTileRect10() => TestTileRect(10, new Rect(2 * TileWidth, 3 * TileHeight, TileWidth, TileHeight));
       [Test]
       public void TestTileRect11() => TestTileRect(11, new Rect(3 * TileWidth, 3 * TileHeight, TileWidth, TileHeight));
       [Test]
       public void TestTileRect12() => TestTileRect(12, new Rect(0 * TileWidth, 2 * TileHeight, TileWidth, TileHeight));
       [Test]
       public void TestTileRect13() => TestTileRect(13, new Rect(1 * TileWidth, 2 * TileHeight, TileWidth, TileHeight));
       [Test]
       public void TestTileRect14() => TestTileRect(14, new Rect(2 * TileWidth, 2 * TileHeight, TileWidth, TileHeight));
       [Test]
       public void TestTileRect15() => TestTileRect(15, new Rect(3 * TileWidth, 2 * TileHeight, TileWidth, TileHeight));
        
        // Overview of index => coordinates 
        // ┌────────┬────────┬────────┬────────┐
        // │  0 0|3 │  1 1|3 │  2 2|3 │  3 3|3 │
        // ├────────┼────────┼────────┼────────┤
        // │  4 0|2 │  5 1|2 │  6 2|2 │  7 3|2 │
        // ├────────┼────────┼────────┼────────┤
        // │  8 0|1 │  9 1|1 │ 10 2|1 │ 11 3|1 │
        // ├────────┼────────┼────────┼────────┤
        // │ 12 0|0 │ 13 1|0 │ 14 2|0 │ 15 3|0 │
        // └────────┴────────┴────────┴────────┘
        private static void TestTileRect(int tileIndex, Rect expectedRect) {
            var visualizer = MonoBehaviorFactory.Create<BiomTileVisualizer>();
            visualizer.tileWidth = TileWidth;
            visualizer.tileHeight = TileHeight;

            var actualRect = visualizer.CreateTileRect(tileIndex, TileWidth * TilesPerWidth, TileHeight * TilesPerHeight);
            Assert.AreEqual(expectedRect, actualRect);
        }
    }
}