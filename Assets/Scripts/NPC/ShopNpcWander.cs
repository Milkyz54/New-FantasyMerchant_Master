using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.NPC
{
    /// <summary>Idle wander inside a shop patrol zone (axis-aligned bounds).</summary>
    [DisallowMultipleComponent]
    public sealed class ShopNpcWander : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 1.25f;
        [SerializeField] private float arriveDistance = 0.15f;
        [SerializeField] private float waitMinSeconds = 0.6f;
        [SerializeField] private float waitMaxSeconds = 2.2f;

        private Bounds patrolBounds;
        private bool hasBounds;
        private Vector3 target;
        private float waitUntil;

        public void Configure(Bounds bounds)
        {
            patrolBounds = bounds;
            patrolBounds.extents = new Vector3(
                Mathf.Max(0.25f, patrolBounds.extents.x),
                Mathf.Max(0.25f, patrolBounds.extents.y),
                0f);
            hasBounds = true;
            PickNextTarget();
        }

        private void Update()
        {
            if (!hasBounds || NpcShopWanderPauseRules.IsPaused(this)
                || NpcSocialInteractWanderPauseRules.IsPaused(this))
            {
                return;
            }

            if (Time.time < waitUntil)
            {
                return;
            }

            Vector3 pos = transform.position;
            Vector3 next = Vector3.MoveTowards(pos, target, moveSpeed * Time.deltaTime);
            next.z = 0f;
            transform.position = NpcMovementBlockingBridge.ClampPosition(transform, pos, next);

            if ((next - target).sqrMagnitude <= arriveDistance * arriveDistance)
            {
                waitUntil = Time.time + Random.Range(waitMinSeconds, waitMaxSeconds);
                PickNextTarget();
            }
        }

        private void PickNextTarget()
        {
            Vector3 min = patrolBounds.min;
            Vector3 max = patrolBounds.max;
            target = new Vector3(
                Random.Range(min.x, max.x),
                Random.Range(min.y, max.y),
                0f);
        }
    }
}
