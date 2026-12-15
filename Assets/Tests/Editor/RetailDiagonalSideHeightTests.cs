using System;
using System.Reflection;
using AzureDreamsReimagined;
using NUnit.Framework;

namespace AzureDreams.Reimagined.EditorTests
{
    // check_diagonal_side_height (tile.c:357): the two cardinal side neighbours of a diagonal; a
    // nonempty side whose centre surface exceeds 0x200 blocks the diagonal, a low obstacle (<= 0x200)
    // does not, and cardinal moves are never blocked. The surface seam isolates the rule from geometry.
    public class RetailDiagonalSideHeightTests
    {
        private static RetailTowerFloor NewFloor()
        {
            var ctor = typeof(RetailTowerFloor).GetConstructor(
                BindingFlags.NonPublic | BindingFlags.Instance, null, new[] { typeof(int) }, null)!;
            return (RetailTowerFloor)ctor.Invoke(new[] { ctor.GetParameters()[0].DefaultValue });
        }

        [Test]
        public void CardinalMoveIsNeverBlockedAndNeverSamples()
        {
            var floor = NewFloor();
            int calls = 0;
            Assert.IsFalse(floor.DiagonalSideHeightBlocks(1, 0, 5, 5, 0x100, (cx, cy, m) => { calls++; return 0x400; }));
            Assert.IsFalse(floor.DiagonalSideHeightBlocks(0, -1, 5, 5, 0x100, (cx, cy, m) => { calls++; return 0x400; }));
            Assert.AreEqual(0, calls, "cardinal moves must not sample the side surface");
        }

        [Test]
        public void DiagonalWithEmptySidesIsClearAndNeverSamples()
        {
            var floor = NewFloor();
            int calls = 0;
            Assert.IsFalse(floor.DiagonalSideHeightBlocks(1, 1, 5, 5, 0x100, (cx, cy, m) => { calls++; return 0x400; }));
            Assert.AreEqual(0, calls, "empty side tiles are not sampled");
        }

        [Test]
        public void WallOnFirstSideBlocksTheDiagonal()
        {
            var floor = NewFloor();
            floor.Kind[floor.Index(6, 5)] = 3; // side (stepX,0) is a wall
            Assert.IsTrue(floor.DiagonalSideHeightBlocks(1, 1, 5, 5, 0x100, (cx, cy, m) => 0x201));
        }

        [Test]
        public void WallOnSecondSideBlocksTheDiagonal()
        {
            var floor = NewFloor();
            floor.Kind[floor.Index(5, 6)] = 3; // side (0,stepY) is a wall
            Assert.IsTrue(floor.DiagonalSideHeightBlocks(1, 1, 5, 5, 0x100, (cx, cy, m) => 0x201));
        }

        [Test]
        public void RaisedTerrainOnEitherSideBlocksTheDiagonal()
        {
            var floor = NewFloor();
            floor.Kind[floor.Index(6, 5)] = 12;
            floor.Kind[floor.Index(5, 6)] = 12;
            Assert.IsTrue(floor.DiagonalSideHeightBlocks(1, 1, 5, 5, 0x100, (cx, cy, m) => 0x400));
        }

        [Test]
        public void LowObstacleOnBothSidesDoesNotBlock()
        {
            var floor = NewFloor();
            floor.Kind[floor.Index(6, 5)] = 12;
            floor.Kind[floor.Index(5, 6)] = 12;
            // 0x200 is not strictly greater than 0x200, so a surface at the threshold is passable.
            Assert.IsFalse(floor.DiagonalSideHeightBlocks(1, 1, 5, 5, 0x100, (cx, cy, m) => 0x200));
        }

        [Test]
        public void NegativeDiagonalChecksBothCardinalSides()
        {
            var floor = NewFloor();
            floor.Kind[floor.Index(4, 5)] = 3; // side (stepX,0) for a (-1,-1) step
            Assert.IsTrue(floor.DiagonalSideHeightBlocks(-1, -1, 5, 5, 0x100, (cx, cy, m) => 0x201));
            var clear = NewFloor();
            Assert.IsFalse(clear.DiagonalSideHeightBlocks(-1, -1, 5, 5, 0x100, (cx, cy, m) => 0x201));
        }

        [Test]
        public void SideSurfaceIsSampledAtTheSideTileCentre()
        {
            var floor = NewFloor();
            floor.Kind[floor.Index(6, 5)] = 3;
            var seen = new System.Collections.Generic.List<(int, int)>();
            floor.DiagonalSideHeightBlocks(1, 1, 5, 5, 0x100, (cx, cy, m) => { seen.Add((cx, cy)); return 0x201; });
            // side (6,5) centre = (6<<6)+0x20, (5<<6)+0x20; sampling stops after the first blocking side.
            CollectionAssert.Contains(seen, ((6 << 6) + 0x20, (5 << 6) + 0x20));
        }

        [Test]
        public void SamplerMinimumIsActorHeightMinus0x20()
        {
            var floor = NewFloor();
            floor.Kind[floor.Index(6, 5)] = 3;
            int minimum = int.MinValue;
            floor.DiagonalSideHeightBlocks(1, 1, 5, 5, 0x300, (cx, cy, m) => { minimum = m; return 0x400; });
            Assert.AreEqual(0x300 - 0x20, minimum, "minimum must match the retail probe (height - 0x20)");
        }
    }
}
