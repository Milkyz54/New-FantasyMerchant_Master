using FantasyMerchant.NPC;
using UnityEngine;

namespace FantasyMerchant.Ambient
{
    /// <summary>Walk off-screen then destroy (heading home).</summary>
    public sealed class PedestrianWalkAwayTransition : MonoBehaviour
    {
        private Vector3 exitWorld;
        private float startAt;
        private SpriteRenderer spriteRenderer;
        private Color baseColor;
        private bool configured;
        private bool finished;
        public bool Started { get; private set; }

        public void Configure(Vector3 exit, float delaySeconds)
        {
            exitWorld = exit;
            startAt = Time.time + Mathf.Max(0f, delaySeconds);
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                baseColor = spriteRenderer.color;
            }

            ShopNpcWander wander = GetComponent<ShopNpcWander>();
            if (wander != null)
            {
                wander.enabled = false;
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
            Vector3 corner = new Vector3(pos.x, exitWorld.y, 0f);
            if (!Started && !PedestrianTransitionLayoutRules.HasRoom(transform, corner)) return;
            Started = true;
            Vector3 next = Vector3.MoveTowards(pos, Mathf.Abs(pos.y - exitWorld.y) < .001f ? exitWorld : corner,
                PedestrianTransitionLayoutRules.WalkSpeed * Time.deltaTime);
            next = FantasyMerchant.World.WorldBodies.RoundHero(gameObject, pos, next, exitWorld);
            if (!PedestrianTransitionLayoutRules.HasRoom(transform, new Vector3(next.x, exitWorld.y, 0f))) return;
            next.z = 0f;
            transform.position = next;

            float dist = Vector3.Distance(pos, exitWorld);
            float fade = Mathf.Clamp01(dist / 4f);
            if (spriteRenderer != null)
            {
                spriteRenderer.color = new Color(baseColor.r, baseColor.g, baseColor.b, fade);
            }

            if ((next - exitWorld).sqrMagnitude <= 0.04f)
            {
                FinishAndDestroy();
            }
        }

        private void FinishAndDestroy()
        {
            if (finished)
            {
                return;
            }

            finished = true;
            PedestrianPopulationTransitionCoordinator.NotifyTransitionEnded();
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            if (configured && !finished)
            {
                PedestrianPopulationTransitionCoordinator.NotifyTransitionEnded();
            }
        }
    }
}
