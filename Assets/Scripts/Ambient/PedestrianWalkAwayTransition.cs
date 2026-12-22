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
        private float walkingSince;
        private float maxWalkSeconds;

        public void Configure(Vector3 exit, float delaySeconds)
        {
            exitWorld = exit;
            maxWalkSeconds = Vector3.Distance(transform.position, exit) / PedestrianTransitionLayoutRules.WalkSpeed + 2f;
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

            if (walkingSince <= 0f)
            {
                walkingSince = Time.time;
            }

            if (Time.time - walkingSince >= maxWalkSeconds)
            {
                FinishAndDestroy();
                return;
            }

            Vector3 pos = transform.position;
            Vector3 next = Vector3.MoveTowards(
                pos,
                exitWorld,
                PedestrianTransitionLayoutRules.WalkSpeed * Time.deltaTime);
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
