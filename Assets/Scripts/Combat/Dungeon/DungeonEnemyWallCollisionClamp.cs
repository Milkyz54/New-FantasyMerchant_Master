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

        private static readonly float[] Bends = { 25f, 50f, 75f, 95f };

        /// <summary>Only who stands in a wall this far, of the way to their middle, is put back. The rest walk out by themselves.</summary>
        private const float Deep = .5f;

        private Rigidbody2D body;
        private int side = 1;
        private Vector2 lastSafePosition;
        private float bodyRadius = DungeonEnemyWallCollisionRules.DefaultBodyRadius;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            bodyRadius = ResolveBodyRadius();
            lastSafePosition = body.position;
        }

        /// <summary>
        /// Where a step from here to there ends up beside a wall or a tree: along it instead of into it, so nothing has to be put
        /// back afterwards. It keeps to one side until that side is shut.
        /// </summary>
        public Vector2 Around(Vector2 from, Vector2 to)
        {
            Vector2 step = Along(from, to);
            if (step == from || !DungeonWallBesideRules.Here) return step;
            Vector2 beside = DungeonWallBesideRules.Keep(from, step, DungeonWallBesideRules.HalfOf(gameObject));
            return Blocked(beside) ? step : beside;
        }

        private Vector2 Along(Vector2 from, Vector2 to)
        {
            if (from == to) return to;
            // Many come out in a nook narrower than themselves. They walk out of it: nowhere with less room than where they are.
            float room = DungeonEnemyWallCollisionRules.Clearance(from, bodyRadius, out Vector2 wall);
            if (Fits(to)) return to;
            for (int turn = 0; turn < 2; turn++, side = -side)
                foreach (float angle in Bends)
                {
                    Vector2 step = from + (Vector2)(Quaternion.Euler(0f, 0f, angle * side) * (to - from));
                    if (Fits(step)) return step;
                }
            return room < bodyRadius ? from + (from - wall).normalized * (to - from).magnitude : from;

            bool Fits(Vector2 at) => DungeonEnemyWallCollisionRules.Clearance(at, bodyRadius, out _) >= room;
        }

        private bool Blocked(Vector2 at) => DungeonEnemyWallCollisionRules.OverlapsBlockingTerrain(at, bodyRadius);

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
            if (DungeonEnemyWallCollisionRules.OverlapsBlockingTerrain(current, bodyRadius * Deep))
            {
                Vector2 resolved = DungeonEnemyWallCollisionRules.ResolveSafePosition(
                    current,
                    lastSafePosition,
                    bodyRadius);
                body.MovePosition(resolved);
                transform.position = resolved;
                current = resolved;
            }

            if (!DungeonEnemyWallCollisionRules.OverlapsBlockingTerrain(current, bodyRadius * Deep))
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
