using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>AF001 / Barn animal proxy visual vs interact hitbox (decoupled).</summary>
    public static class LivestockPenAnimalProxyLayoutRules
    {
        /// <summary>Visual footprint = hero × this (manual 2026-05-30: 50% of hero-matched size).</summary>
        public const float VisualScaleFactor = 0.5f;

        /// <summary>Extra reach on invisible interact trigger (manual tune 2026-05-30).</summary>
        public const float InteractEaseFactor = 1.35f;

        public static float ResolveAnimalVisualWorldUnits()
        {
            return LivestockPenHeroFootprintRules.ResolveWorldFootprintUnits() * VisualScaleFactor;
        }

        /// <summary>Interact trigger stays hero-sized while sprite is smaller — local box multiplier.</summary>
        public static float ResolveInteractColliderLocalMultiplier()
        {
            float visual = ResolveAnimalVisualWorldUnits();
            if (visual <= 0.001f)
            {
                return 1f;
            }

            float hero = LivestockPenHeroFootprintRules.ResolveWorldFootprintUnits();
            return Mathf.Max(hero / visual, 1f) * InteractEaseFactor;
        }
    }
}
