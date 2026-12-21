using System;
using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// What a rare hand tool adds to one press (FarmEnhancement_Design_v1_3 §1.2, gates B-2b/4b/5b/6b):
    /// more of the common material, and now and then something of its own. Common tools give exactly what
    /// they gave before.
    /// </summary>
    public static class FarmGatherRareDropRules
    {
        /// <summary>Rare shovel "หิน 2×", rare hoe "ดินเหนียว 2 ชิ้น" (a common hoe gives one).</summary>
        public const int DoubleYield = 2;

        /// <summary>Rare axe "ไม้ 2–4 ชิ้น", rare sickle "หญ้า 2–4 ชิ้น".</summary>
        public const int RangeMin = 2;
        public const int RangeMax = 4;

        public const string IronOreId = "IronOre";
        public const string RareWoodId = "RareWood";
        public const string SpecialFiberId = "SpecialFiber";
        public const float IronOreChance = 0.20f;
        public const float RareWoodChance = 0.15f;
        public const float SpecialFiberChance = 0.10f;

        /// <param name="roll01">A roll from 0 up to (not including) 1; only the axe and the sickle use it.</param>
        public static int ResolveQuantity(string toolId, int commonQuantity, float roll01)
        {
            if (IsTool(toolId, FarmToolItemDbRules.ShovelRareId) || IsTool(toolId, FarmToolItemDbRules.HoeRareId))
            {
                return commonQuantity * DoubleYield;
            }

            if (IsTool(toolId, FarmToolItemDbRules.AxeRareId) || IsTool(toolId, FarmToolItemDbRules.SickleRareId))
            {
                int span = RangeMax - RangeMin + 1;
                return RangeMin + Mathf.Min(span - 1, Mathf.FloorToInt(Mathf.Clamp01(roll01) * span));
            }

            return commonQuantity;
        }

        /// <param name="roll01">A roll from 0 up to (not including) 1.</param>
        public static bool TryRollBonus(string toolId, float roll01, out string itemId)
        {
            itemId = null;
            if (IsTool(toolId, FarmToolItemDbRules.ShovelRareId) && roll01 < IronOreChance)
            {
                itemId = IronOreId;
            }
            else if (IsTool(toolId, FarmToolItemDbRules.AxeRareId) && roll01 < RareWoodChance)
            {
                itemId = RareWoodId;
            }
            else if (IsTool(toolId, FarmToolItemDbRules.SickleRareId) && roll01 < SpecialFiberChance)
            {
                itemId = SpecialFiberId;
            }

            return itemId != null;
        }

        private static bool IsTool(string toolId, string rareId) =>
            !string.IsNullOrWhiteSpace(toolId) && string.Equals(toolId.Trim(), rareId, StringComparison.OrdinalIgnoreCase);
    }
}
