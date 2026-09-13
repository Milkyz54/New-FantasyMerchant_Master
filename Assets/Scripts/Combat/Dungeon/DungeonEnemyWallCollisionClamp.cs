using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Prevents dungeon enemies from ending inside wall/tree colliders after kinematic moves.</summary>
    [DefaultExecutionOrder(350)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class DungeonEnemyWallCollisionClamp : MonoBehaviour
    {
        private const string DungeonSceneName = "Dungeon";

        private Rigidbody2D body;
        private Vector2 lastSafePosition;
        private float bodyRadius = DungeonEnemyWallCollisionRules.DefaultBodyRadius;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            bodyRadius = ResolveBodyRadius();
            lastSafePosition = body.position;
        }

        private void LateUpdate()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!string.Equals(scene.name, DungeonSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (body == null)
            {
                return;
            }

            Vector2 current = body.position;
            if (DungeonEnemyWallCollisionRules.OverlapsBlockingTerrain(current, bodyRadius))
            {
                Vector2 resolved = DungeonEnemyWallCollisionRules.ResolveSafePosition(
                    current,
                    lastSafePosition,
                    bodyRadius);
                body.MovePosition(resolved);
                transform.position = resolved;
                current = resolved;
            }

            if (!DungeonEnemyWallCollisionRules.OverlapsBlockingTerrain(current, bodyRadius))
            {
                lastSafePosition = current;
            }
        }

        private float ResolveBodyRadius()
        {
            CircleCollider2D[] circles = GetComponentsInChildren<CircleCollider2D>(true);
            float best = DungeonEnemyWallCollisionRules.DefaultBodyRadius;
            for (int i = 0; i < circles.Length; i++)
            {
                CircleCollider2D circle = circles[i];
                if (circle == null || circle.isTrigger)
                {
                    continue;
                }

                float scale = Mathf.Max(transform.lossyScale.x, transform.lossyScale.y);
                best = Mathf.Max(best, circle.radius * scale);
            }

            return best;
        }
    }
}
