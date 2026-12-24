using FantasyMerchant.Player;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>
    /// Standalone movement-only chase AI. Does not perform combat; pair with e.g. SimpleEnemy for attacks.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyChaseAI : MonoBehaviour
    {
        [SerializeField] private float detectionRadius = 15f;
        [SerializeField] private float attackRadius = 1f;
        [SerializeField] private float moveSpeed = 2f;
        [SerializeField] private string playerTag = "Player";

        [SerializeField, Min(0.01f)] private float arriveThreshold = 0.08f;

        private Rigidbody2D rb;
        private Vector2 startPosition;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            CaptureStartPosition();
        }

        private void OnEnable()
        {
            CaptureStartPosition();
        }

        private void CaptureStartPosition()
        {
            if (rb != null)
            {
                startPosition = rb.position;
            }
        }

        /// <summary>
        /// Used by <see cref="MonsterSpawner"/> so enemies spawned on a wide ring still detect the player at the center.
        /// </summary>
        public void SetDetectionRadiusFromSpawner(float radius)
        {
            detectionRadius = Mathf.Max(0.5f, radius);
        }

        /// <summary>Units a second, for a monster that is quicker or slower than its prefab.</summary>
        public void SetMoveSpeed(float speed) => moveSpeed = Mathf.Max(0f, speed);

        private void Update()
        {
            GameObject playerGo = ResolvePlayerGameObject();
            Vector2 pos = rb.position;

            if (playerGo == null)
            {
                // RETURN / IDLE: no tagged player — walk home if away from spawn.
                MoveTowardsPoint(startPosition, ref pos);
                rb.MovePosition(EnemyMovementBlockingBridge.ClampPosition(rb, pos));
                return;
            }

            Vector2 playerPos = playerGo.transform.position;
            float dist = Vector2.Distance(pos, playerPos);

            if (dist <= attackRadius)
            {
                // ATTACK: hold position; combat scripts handle hits.
                return;
            }

            if (dist <= detectionRadius)
            {
                // CHASE
                Vector2 dir = (playerPos - pos).normalized;
                pos += dir * (moveSpeed * Time.deltaTime);
                rb.MovePosition(EnemyMovementBlockingBridge.ClampPosition(rb, pos));
                return;
            }

            // RETURN: player left detection radius
            MoveTowardsPoint(startPosition, ref pos);
            rb.MovePosition(EnemyMovementBlockingBridge.ClampPosition(rb, pos));
        }

        private GameObject ResolvePlayerGameObject()
        {
            if (PlayerStats.Instance != null)
            {
                return PlayerStats.Instance.gameObject;
            }

            return GameObject.FindWithTag(playerTag);
        }

        /// <summary>
        /// Moves <paramref name="current"/> toward <paramref name="target"/> by up to one step. Returns true if still en route.
        /// </summary>
        private bool MoveTowardsPoint(Vector2 target, ref Vector2 current)
        {
            float dist = Vector2.Distance(current, target);
            if (dist <= arriveThreshold)
            {
                current = target;
                return false;
            }

            Vector2 dir = (target - current).normalized;
            float step = moveSpeed * Time.deltaTime;
            current += dir * Mathf.Min(step, dist);
            return true;
        }
    }
}
