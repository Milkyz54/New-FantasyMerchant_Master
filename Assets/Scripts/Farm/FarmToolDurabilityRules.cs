using FantasyMerchant.Equipment;

namespace FantasyMerchant.Farm
{
    /// <summary>§A-5: farm tool durability display thresholds (bar color · unusable at 0).</summary>
    public static class FarmToolDurabilityRules
    {
        public const float LowDurabilityRatio = 0.3f;

        public static float ComputeFillRatio(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return 0f;
            }

            int max = EquipmentDurabilityRules.GetMaxDurability(itemId);
            if (max <= 0)
            {
                return 0f;
            }

            int current = EquipmentDurabilityStore.GetCurrent(itemId);
            return UnityEngine.Mathf.Clamp01(current / (float)max);
        }

        public static bool IsUsable(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            return EquipmentDurabilityStore.GetCurrent(itemId) > 0;
        }

        public static bool IsLowDurability(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            int current = EquipmentDurabilityStore.GetCurrent(itemId);
            if (current <= 0)
            {
                return false;
            }

            return ComputeFillRatio(itemId) < LowDurabilityRatio;
        }

        public static UnityEngine.Color ResolveBarColor(float ratio)
        {
            if (ratio <= 0f)
            {
                return new UnityEngine.Color(0.45f, 0.22f, 0.22f, 1f);
            }

            if (ratio < LowDurabilityRatio)
            {
                return new UnityEngine.Color(0.92f, 0.55f, 0.18f, 1f);
            }

            return new UnityEngine.Color(0.28f, 0.72f, 0.38f, 1f);
        }

        public static string FormatDetailWarningLine(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return null;
            }

            int current = EquipmentDurabilityStore.GetCurrent(itemId);
            if (current <= 0)
            {
                return "Status: Broken — repair at craft NPC";
            }

            if (IsLowDurability(itemId))
            {
                return "Status: Low durability — repair soon";
            }

            return null;
        }
    }
}
