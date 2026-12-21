using FantasyMerchant.Economy;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>Consumes recovery food from inventory and applies bonuses (HS4).</summary>
    public static class HeroFoodRecoveryBridge
    {
        public enum ConsumeResult
        {
            MissingInventory,
            UnknownItem,
            NoRecoveryEffect,
            NotOwned,
            NoPlayer,
            Consumed
        }

        public static ConsumeResult TryConsumeFromInventory(string itemId)
        {
            if (InventorySystem.Instance == null)
            {
                return ConsumeResult.MissingInventory;
            }

            if (!ItemDatabase.TryGetItem(itemId, out ItemDbEntry entry) || entry == null)
            {
                return ConsumeResult.UnknownItem;
            }

            if (!HeroFoodRecoveryRules.HasRecoveryBonus(entry))
            {
                return ConsumeResult.NoRecoveryEffect;
            }

            if (InventorySystem.Instance.GetCount(itemId) < 1)
            {
                return ConsumeResult.NotOwned;
            }

            PlayerStats stats = PlayerStats.Instance;
            if (stats == null)
            {
                return ConsumeResult.NoPlayer;
            }

            if (!InventorySystem.Instance.RemoveItem(itemId, 1))
            {
                return ConsumeResult.NotOwned;
            }

            int hpBonus = Mathf.Max(0, entry.hpBonus);
            int stBonus = Mathf.Max(0, entry.staminaBonus);
            int appliedHp = HeroFoodRecoveryRules.ComputeAppliedHp(stats.CurrentHp, stats.MaxHp, HeroStatsAndRingsRules.ScaleFoodHeal(hpBonus));
            int appliedSt = HeroFoodRecoveryRules.ComputeAppliedStamina(stats.CurrentStamina, stats.MaxStamina, stBonus);
            if (appliedHp > 0)
            {
                stats.Heal(appliedHp);
            }

            if (appliedSt > 0)
            {
                stats.RestoreStamina(appliedSt);
            }

            return ConsumeResult.Consumed;
        }
    }
}
