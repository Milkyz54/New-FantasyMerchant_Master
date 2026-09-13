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

        public void Configure(Vector3 dest, Bounds patrol, float delaySeconds)
        {
            destination = dest;
            patrolBounds = patrol;
            startAt = Time.time + Mathf.Max(0f, delaySeconds);
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                baseColor = spriteRenderer.color;
                spriteRenderer.color = new Color(baseColor.r, baseColor.g, baseColor.b, 0f);
            }

            configured = true;
            PedestrianPopulationTransitionCoordinator.NotifyTransitionStarted();
        }

        private void Update()
        {
            if (!configured || Time.time < startAt)
            {
                return;
            }

            Vector3 pos = transform.position;
            Vector3 next = Vector3.MoveTowards(
                pos,
                destination,
                PedestrianTransitionLayoutRules.WalkSpeed * Time.deltaTime);
            next.z = 0f;
            transform.position = next;

            float progress = 1f - Mathf.Clamp01(Vector3.Distance(next, destination) / 6f);
            if (spriteRenderer != null)
            {
                spriteRenderer.color = new Color(baseColor.r, baseColor.g, baseColor.b, progress);
            }

            if ((next - destination).sqrMagnitude <= 0.04f)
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
                wander.Configure(patrolBounds);
                PedestrianPopulationTransitionCoordinator.NotifyTransitionEnded();
                Destroy(this);
            }
        }
    }
}
