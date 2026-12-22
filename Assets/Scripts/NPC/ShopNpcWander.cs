using FantasyMerchant.UI;
using FantasyMerchant.Ambient;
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

        private bool market;
        private bool approachingShop;
        private Vector3 shopStop;
        private int walksBeforeStop;
        private static readonly System.Random BrowseRandom = new System.Random();
        public bool Browsing { get; private set; }

        public void ConfigureMarket(Bounds bounds)
        {
            market = true;
            walksBeforeStop = BrowseRandom.Next(1, 6);
            Configure(bounds);
        }

        public void Configure(Bounds bounds)
        {
            patrolBounds = bounds;
            patrolBounds.extents = new Vector3(
                Mathf.Max(0.25f, patrolBounds.extents.x),
                market ? bounds.extents.y : Mathf.Max(0.25f, patrolBounds.extents.y),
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

            Browsing = false;
            Vector3 pos = transform.position;
            Vector3 next = Vector3.MoveTowards(pos, target, moveSpeed * Time.deltaTime);
            next.z = 0f;
            Vector3 resolved = NpcMovementBlockingBridge.ClampPosition(transform, pos, next);
            transform.position = market ? patrolBounds.ClosestPoint(resolved) : resolved;

            if (((market ? transform.position : next) - target).sqrMagnitude <= arriveDistance * arriveDistance)
            {
                Browsing = approachingShop;
                if (Browsing) transform.position = shopStop;
                waitUntil = Time.time + (Browsing ? BrowseRandom.Next(3, 7) : Random.Range(waitMinSeconds, waitMaxSeconds));
                PickNextTarget();
            }
        }

        private void PickNextTarget()
        {
            approachingShop = false;
            if (market && --walksBeforeStop <= 0)
            {
                walksBeforeStop = BrowseRandom.Next(4, 9);
                if (CityIndoorSidewalkPathLayoutRules.TryShopStop(patrolBounds, out shopStop))
                {
                    approachingShop = true;
                    target = shopStop;
                    return;
                }
            }
            Vector3 min = patrolBounds.min;
            Vector3 max = patrolBounds.max;
            target = new Vector3(
                Random.Range(min.x, max.x),
                Random.Range(min.y, max.y),
                0f);
        }
    }
}
