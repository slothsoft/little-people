using NUnit.Framework;
using System;

namespace LP.Game.Common.Tests {
    public class DualGridTilemapTest {
        [Test]
        public void TestNeighborsToTileIndex0() => TestNeighborsToTileIndex("\u2584\u2591", 0);
        [Test]
        public void TestNeighborsToTileIndex1() => TestNeighborsToTileIndex("\u2591\u2588", 1);
        [Test]
        public void TestNeighborsToTileIndex2() => TestNeighborsToTileIndex("\u2588\u2584", 2);
        [Test]
        public void TestNeighborsToTileIndex3() => TestNeighborsToTileIndex("\u2584\u2584", 3);
        [Test]
        public void TestNeighborsToTileIndex4() => TestNeighborsToTileIndex("\u2580\u2584", 4);
        [Test]
        public void TestNeighborsToTileIndex5() => TestNeighborsToTileIndex("\u2584\u2588", 5);
        [Test]
        public void TestNeighborsToTileIndex6() => TestNeighborsToTileIndex("\u2588\u2588", 6);
        [Test]
        public void TestNeighborsToTileIndex7() => TestNeighborsToTileIndex("\u2588\u2580", 7);
        [Test]
        public void TestNeighborsToTileIndex8() => TestNeighborsToTileIndex("\u2591\u2580", 8);
        [Test]
        public void TestNeighborsToTileIndex9() => TestNeighborsToTileIndex("\u2580\u2580", 9);
        [Test]
        public void TestNeighborsToTileIndex10() => TestNeighborsToTileIndex("\u2580\u2588", 10);
        [Test]
        public void TestNeighborsToTileIndex11() => TestNeighborsToTileIndex("\u2588\u2591", 11);
        [Test]
        public void TestNeighborsToTileIndex12() => TestNeighborsToTileIndex("\u2591\u2591", 12);
        [Test]
        public void TestNeighborsToTileIndex13() => TestNeighborsToTileIndex("\u2591\u2584", 13);
        [Test]
        public void TestNeighborsToTileIndex14() => TestNeighborsToTileIndex("\u2584\u2580", 14);
        [Test]
        public void TestNeighborsToTileIndex15() => TestNeighborsToTileIndex("\u2580\u2591", 15);

        // Overview index => four parts of tile
        // ┌───────┬───────┬───────┬───────┐
        // │  0 ▄░ │  1 ░█ │  2 █▄ │  3 ▄▄ │
        // ├───────┼───────┼───────┼───────┤
        // │  4 ▀▄ │  5 ▄█ │  6 ██ │  7 █▀ │
        // ├───────┼───────┼───────┼───────┤
        // │  8 ░▀ │  9 ▀▀ │ 10 ▀█ │ 11 █░ │
        // ├───────┼───────┼───────┼───────┤
        // │ 12 ░░ │ 13 ░▄ │ 14 ▄▀ │ 15 ▀░ │
        // └───────┴───────┴───────┴───────┘
        private void TestNeighborsToTileIndex(string tile, int expectedIndex) {
            var firstLast = TileToBools(tile[0]);
            var secondThird = TileToBools(tile[1]);  
            var actualIndex = DualGridTilemap.neighborsToTile[(firstLast.Item1, secondThird.Item1, secondThird.Item2, firstLast.Item2)];
            Assert.AreEqual(expectedIndex, actualIndex);
        }

        private static (bool, bool) TileToBools(char tile) {
            switch (tile) {
                case '\u2588': // █ (complete block)
                    return (true, true);
                case '\u2580': // ▀ (half block top)
                    return (true, false);
                case '\u2584': // ▄ (half block bottom)
                    return (false, true);
                case '\u2591': // ░  (no block)
                    return (false, false);
                default: {
                    Assert.Fail("Invalid tile!");
                    throw new Exception("Invalid tile!");
                }
            }
        }
    }
}