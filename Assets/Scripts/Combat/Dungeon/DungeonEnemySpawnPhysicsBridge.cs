using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Attaches solid physics + wall clamp to spawned dungeon enemies (no prefab edits).</summary>
    public static class DungeonEnemySpawnPhysicsBridge
    {
        public const string PhysicsColliderChildName = "DungeonEnemyPhysicsCollider";

        public static void EnsureWallCollisionReady(GameObject enemyRoot)
        {
            if (enemyRoot == null)
            {
                return;
            }

            EnsureSolidCollider(enemyRoot);
            EnsureRigidbodyContacts(enemyRoot);
            EnsureClamp(enemyRoot);
        }

        private static void EnsureSolidCollider(GameObject enemyRoot)
        {
            Transform existing = enemyRoot.transform.Find(PhysicsColliderChildName);
            GameObject shell = existing != null ? existing.gameObject : new GameObject(PhysicsColliderChildName);
            if (existing == null)
            {
                shell.transform.SetParent(enemyRoot.transform, false);
            }

            if (!shell.TryGetComponent(out CircleCollider2D circle))
            {
                circle = shell.AddComponent<CircleCollider2D>();
            }

            circle.isTrigger = false;
            circle.radius = DungeonEnemyWallCollisionRules.DefaultBodyRadius;
        }

        private static void EnsureRigidbodyContacts(GameObject enemyRoot)
        {
            if (!enemyRoot.TryGetComponent(out Rigidbody2D rb))
            {
                return;
            }

            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.useFullKinematicContacts = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        private static void EnsureClamp(GameObject enemyRoot)
        {
            if (!enemyRoot.TryGetComponent(out DungeonEnemyWallCollisionClamp _))
            {
                enemyRoot.AddComponent<DungeonEnemyWallCollisionClamp>();
            }
        }
    }
}
