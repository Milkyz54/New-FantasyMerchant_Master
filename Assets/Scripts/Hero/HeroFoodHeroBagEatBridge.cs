using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>Double-click eat from hero bag — instant recovery + timed buffs (§FC-C/D).</summary>
    public static class HeroFoodHeroBagEatBridge
    {
        public static bool IsEdibleFood(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId) || !ItemDatabase.TryGetItem(itemId, out ItemDbEntry entry) || entry == null)
            {
                return false;
            }

            string cat = entry.category ?? string.Empty;
            return cat.StartsWith("food", System.StringComparison.OrdinalIgnoreCase);
        }

        public static bool TryEatFromHeroBag(string heroId, string itemId)
        {
            if (!IsEdibleFood(itemId))
            {
                return false;
            }

            HeroInventorySystem inv = HeroInventorySystem.Instance;
            if (inv == null || inv.CountItem(heroId, itemId) < 1)
            {
                return false;
            }

            bool hasRecovery = ItemDatabase.TryGetItem(itemId, out ItemDbEntry entry) &&
                               entry != null && HeroFoodRecoveryRules.HasRecoveryBonus(entry);
            bool hasBuff = FoodBuffRuntimeBridge.HasBuffData(itemId);
            if (!hasRecovery && !hasBuff)
            {
                UIManager.Instance?.ShowPrompt("This food has no effect.");
                return false;
            }

            if (!inv.TryRemoveItem(heroId, itemId, 1))
            {
                return false;
            }

            Sounds.SoundDeeds.Eats(itemId);
            PlayerStats stats = PlayerStats.Instance;
            if (stats != null && hasRecovery)
            {
                int hp = HeroFoodRecoveryRules.ComputeAppliedHp(stats.CurrentHp, stats.MaxHp, HeroStatsAndRingsRules.ScaleFoodHeal(entry.hpBonus));
                int st = HeroFoodRecoveryRules.ComputeAppliedStamina(stats.CurrentStamina, stats.MaxStamina,
                    entry.staminaBonus);
                if (hp > 0)
                {
                    stats.Heal(hp);
                }

                if (st > 0)
                {
                    stats.RestoreStamina(st);
                }
            }

            if (hasBuff)
            {
                FoodBuffRuntimeBridge.ApplyFoodBuffs(itemId);
            }

            string msg = hasBuff ? "Food eaten — buff active." : "Food eaten.";
            UIManager.Instance?.ShowPrompt(msg);
            CraftStationResultToastNotifyBridge.Notify(true, msg);
            return true;
        }
    }
}
