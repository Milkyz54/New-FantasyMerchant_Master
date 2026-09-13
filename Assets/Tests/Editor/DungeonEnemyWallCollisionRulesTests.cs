using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DungeonEnemyWallCollisionRulesTests
    {
        private GameObject wall;

        [TearDown]
        public void TearDown()
        {
            if (wall != null)
            {
                Object.DestroyImmediate(wall);
            }
        }

        [Test]
        public void OverlapsBlockingTerrain_DetectsGroundWallCollider()
        {
            wall = new GameObject("TestWall");
            BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
            col.size = new Vector2(2f, 2f);
            col.isTrigger = false;
            DungeonFloorLayoutPhysics.ApplyGroundLayer(wall);
            wall.transform.position = Vector3.zero;

            Assert.IsTrue(DungeonEnemyWallCollisionRules.OverlapsBlockingTerrain(Vector2.zero, 0.4f));
            Assert.IsFalse(DungeonEnemyWallCollisionRules.OverlapsBlockingTerrain(new Vector2(4f, 0f), 0.4f));
        }

        [Test]
        public void ResolveSafePosition_PushesAwayFromWall()
        {
            wall = new GameObject("TestWall");
            BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
            col.size = new Vector2(2f, 2f);
            col.isTrigger = false;
            DungeonFloorLayoutPhysics.ApplyGroundLayer(wall);
            wall.transform.position = Vector3.zero;

            Vector2 resolved = DungeonEnemyWallCollisionRules.ResolveSafePosition(
                Vector2.zero,
                new Vector2(-3f, 0f),
                0.4f);
            Assert.IsFalse(DungeonEnemyWallCollisionRules.OverlapsBlockingTerrain(resolved, 0.4f));
        }
    }
}
