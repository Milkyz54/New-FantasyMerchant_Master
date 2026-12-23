using System.Collections;
using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// Taking the stairs to floors 2, 4, 6 and 8 left an empty hall: no walls, boss door, chest or burning
    /// tiles. The old layout is destroyed at the end of the frame and took the new one with it. EditMode
    /// destroys at once and cannot see this.
    /// </summary>
    public sealed class DungeonFloorLayoutChangePlayModeTests
    {
        [TearDown]
        public void TearDown()
        {
            GameObject root = GameObject.Find(DungeonFloorAsciiLayoutRules.LayoutRootName);
            if (root != null)
            {
                Object.DestroyImmediate(root);
            }
        }

        [UnityTest]
        public IEnumerator EveryFloorReachedByTheStairs_KeepsItsLayout()
        {
            for (int floor = 1; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
            {
                DungeonFloorLayoutBootstrap.EnsureFloorLayout(floor);
                yield return null;
                yield return null;

                Assert.AreEqual(
                    DungeonFloorAsciiLayoutRules.CountCells(floor, DungeonFloorLayoutCell.Wall),
                    Count("Wall"),
                    "Walls on floor " + floor);
                Assert.AreEqual(
                    DungeonFloorAsciiLayoutRules.CountCells(floor, DungeonFloorLayoutCell.Hazard),
                    Count("HazardTile"),
                    "Burning tiles on floor " + floor);
                Assert.AreEqual(DungeonFloorAsciiLayoutRules.CountCells(floor, DungeonFloorLayoutCell.BossDoor), Object.FindObjectsByType<DungeonBossDoorGate>(FindObjectsSortMode.None).Length,
                    "Boss doors on floor " + floor);
            }
        }

        [UnityTest]
        public IEnumerator ATree_FillsOneCell_SoTheForestCanBeWalked()
        {
            DungeonFloorLayoutBootstrap.EnsureFloorLayout(8);
            yield return null;

            Assert.IsTrue(DungeonFloorAsciiLayoutRules.TryGetGrid(8, out string[] rows));
            float cell = DungeonFloorAsciiLayoutRules.ResolveCellSize(rows);
            Bounds tree = GameObject.Find("TreeObstacle").GetComponent<Collider2D>().bounds;
            Assert.LessOrEqual(tree.size.x, cell + 0.001f);
            Assert.Greater(tree.size.x, cell * 0.8f);
        }

        private static int Count(string name)
        {
            int count = 0;
            foreach (Transform part in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
            {
                count += part.name == name ? 1 : 0;
            }

            return count;
        }
    }
}
