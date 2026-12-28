using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>Pure sit-rest rules (HS4) from <see cref="HeroProgressionDataCatalog"/>.</summary>
    public static class HeroSitRestRules
    {
        public const int DefaultStaminaPerTick = 15;
        public const float DefaultTickIntervalSeconds = 5f;

        public static int GetStaminaPerTick()
        {
            HeroProgressionRootJson data = HeroProgressionDataCatalog.HeroProgression;
            return data != null && data.sitRestStaminaPerTick > 0
                ? data.sitRestStaminaPerTick
                : DefaultStaminaPerTick;
        }

        public static float GetTickIntervalSeconds()
        {
            HeroProgressionRootJson data = HeroProgressionDataCatalog.HeroProgression;
            return data != null && data.sitRestTickIntervalSeconds > 0f
                ? data.sitRestTickIntervalSeconds
                : DefaultTickIntervalSeconds;
        }

        public static bool CanStartSitRest()
        {
            if (HeroSwapContextRules.IsInCombat())
            {
                return false;
            }

            if (HeroSwapContextRules.IsInDungeonScene())
            {
                return false;
            }

            if (FantasyMerchant.Fishing.FishingLakePlaySession.IsActive)
            {
                return false;           // whoever casts a line gets up for it
            }

            if (FantasyMerchant.Sea.SeaHands.Busy)
            {
                return false;           // and for the wheel of a boat
            }

            return true;
        }

        public static bool ShouldInterruptFromHpChange(float hpBefore, float hpAfter)
        {
            return hpAfter < hpBefore - 0.01f;
        }

        public static bool TryAdvanceTickTimer(float deltaSeconds, ref float accumulator, out bool applyTick)
        {
            applyTick = false;
            float interval = GetTickIntervalSeconds();
            if (interval <= 0f)
            {
                return false;
            }

            accumulator += Mathf.Max(0f, deltaSeconds);
            if (accumulator < interval)
            {
                return true;
            }

            accumulator -= interval;
            applyTick = true;
            return true;
        }
    }
}
