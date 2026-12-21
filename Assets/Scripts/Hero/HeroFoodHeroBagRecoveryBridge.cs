using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>Eat recovery food from <see cref="HeroInventorySystem"/> bag (HS6).</summary>
    public static class HeroFoodHeroBagRecoveryBridge
    {
        public static bool TryConsumeFromHeroBag(string heroId, string itemId)
        {
            HeroInventorySystem inv = HeroInventorySystem.Instance;
            if (inv == null || string.IsNullOrWhiteSpace(heroId) || string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            if (!ItemDatabase.TryGetItem(itemId, out ItemDbEntry entry) || entry == null)
            {
                return false;
            }

            if (!HeroFoodRecoveryRules.HasRecoveryBonus(entry))
            {
                UIManager.Instance?.ShowPrompt("This food has no recovery effect.");
                return false;
            }

            if (inv.CountItem(heroId, itemId) < 1)
            {
                return false;
            }

            PlayerStats stats = PlayerStats.Instance;
            if (stats == null)
            {
                return false;
            }

            if (!inv.TryRemoveItem(heroId, itemId, 1))
            {
                return false;
            }

            int appliedHp = HeroFoodRecoveryRules.ComputeAppliedHp(stats.CurrentHp, stats.MaxHp, HeroStatsAndRingsRules.ScaleFoodHeal(entry.hpBonus));
            int appliedSt = HeroFoodRecoveryRules.ComputeAppliedStamina(stats.CurrentStamina, stats.MaxStamina,
                entry.staminaBonus);
            if (appliedHp > 0)
            {
                stats.Heal(appliedHp);
            }

            if (appliedSt > 0)
            {
                stats.RestoreStamina(appliedSt);
            }

            UIManager.Instance?.ShowPrompt("Food consumed.");
            return true;
        }
    }
}
