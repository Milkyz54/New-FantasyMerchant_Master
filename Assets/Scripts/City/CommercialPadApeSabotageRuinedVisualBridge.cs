using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>Persistent red tint on commercial-pad buildings after loan Ape sabotage.</summary>
    public static class CommercialPadApeSabotageRuinedVisualBridge
    {
        public static readonly Color RuinedTint = new Color(0.88f, 0.18f, 0.18f, 1f);

        public static void ApplyRuinedVisual(GameObject target)
        {
            if (target == null)
            {
                return;
            }

            SpriteRenderer[] renderers = target.GetComponentsInChildren<SpriteRenderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null)
                {
                    continue;
                }

                renderers[i].color = RuinedTint;
            }
        }
    }
}
