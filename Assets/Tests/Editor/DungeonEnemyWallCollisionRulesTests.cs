using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DungeonEnemyWallCollisionRulesTests
    {
        private GameObject wall;

        /// <summary>
        /// This fixture asserts that a point away from its own wall is clear, so it has to own the scene
        /// it measures. Other suites leave Ground-layer colliders behind — the runtime bootstraps build
        /// them and nothing tears them down — and one of them sat close enough to (4, 0) to make the
        /// "nothing here" assertion fail when the whole suite ran, while passing on its own.
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            int ground = DungeonFloorLayoutPhysics.GroundLayer;
            Collider2D[] stray = Object.FindObjectsByType<Collider2D>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < stray.Length; i++)
            {
                if (stray[i] != null && stray[i].gameObject.layer == ground)
                {
                    Object.DestroyImmediate(stray[i].gameObject);
                }
            }
        }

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
