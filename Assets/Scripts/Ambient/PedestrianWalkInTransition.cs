using FantasyMerchant.NPC;
using UnityEngine;

namespace FantasyMerchant.Ambient
{
    /// <summary>Walk from entry into shop lane, then start wandering.</summary>
    public sealed class PedestrianWalkInTransition : MonoBehaviour
    {
        private Vector3 destination;
        private Bounds patrolBounds;
        private float startAt;
        private SpriteRenderer spriteRenderer;
        private Color baseColor;
        private bool configured;
        public bool Started { get; private set; }

        public void Configure(Vector3 dest, Bounds patrol, float delaySeconds)
        {
            destination = dest;
            patrolBounds = patrol;
            startAt = Time.time + Mathf.Max(0f, delaySeconds);
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                baseColor = spriteRenderer.color;
                spriteRenderer.enabled = false;
                spriteRenderer.color = new Color(baseColor.r, baseColor.g, baseColor.b, 0f);
            }

            configured = true;
            PedestrianPopulationTransitionCoordinator.NotifyTransitionStarted();
        }

        private void OnDestroy()
        {
            if (configured) PedestrianPopulationTransitionCoordinator.NotifyTransitionEnded();
        }

        private void Update()
        {
            if (!configured || Time.time < startAt)
            {
                return;
            }

            Vector3 pos = transform.position;
            Vector3 corner = new Vector3(destination.x, pos.y, 0f);
            Vector3 next = Vector3.MoveTowards(pos, Mathf.Abs(pos.x - destination.x) < .001f ? destination : corner,
                PedestrianTransitionLayoutRules.WalkSpeed * Time.deltaTime);
            next = FantasyMerchant.World.WorldBodies.RoundHero(gameObject, pos, next, destination);
            if (!PedestrianTransitionLayoutRules.HasRoom(transform, next)) return;
            Started = true;
            next.z = 0f;
            transform.position = next;

            float entrance = CityIndoorSidewalkPathLayoutRules.GetShopLaneWorldBounds().min.x
                - PedestrianTransitionLayoutRules.ExitBeyondLaneX;
            float progress = Mathf.Clamp01((next.x - entrance) / 1.5f);
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = true;
                spriteRenderer.color = new Color(baseColor.r, baseColor.g, baseColor.b, progress);
            }

            if ((next - destination).sqrMagnitude <= 0.000001f)
            {
                if (spriteRenderer != null)
                {
                    spriteRenderer.color = baseColor;
                }

                ShopNpcWander wander = GetComponent<ShopNpcWander>();
                if (wander == null)
                {
                    wander = gameObject.AddComponent<ShopNpcWander>();
                }

                wander.enabled = true;
                wander.ConfigureMarket(patrolBounds);
                configured = false;
                PedestrianPopulationTransitionCoordinator.NotifyTransitionEnded();
                Destroy(this);
            }
        }
    }
}
