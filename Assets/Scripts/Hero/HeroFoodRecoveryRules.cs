using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>Food HP/stamina recovery from <see cref="ItemDatabase"/> (HS4).</summary>
    public static class HeroFoodRecoveryRules
    {
        public static bool HasRecoveryBonus(ItemDbEntry entry)
        {
            if (entry == null)
            {
                return false;
            }

            return entry.hpBonus > 0 || entry.staminaBonus > 0;
        }

        public static bool IsRecoveryFoodItemId(string itemId)
        {
            if (!ItemDatabase.TryGetItem(itemId, out ItemDbEntry entry))
            {
                return false;
            }

            return HasRecoveryBonus(entry);
        }

        public static int ComputeAppliedHp(float currentHp, float maxHp, int hpBonus)
        {
            if (hpBonus <= 0 || maxHp <= 0f)
            {
                return 0;
            }

            float room = Mathf.Max(0f, maxHp - currentHp);
            return Mathf.Min(hpBonus, Mathf.FloorToInt(room));
        }

        public static int ComputeAppliedStamina(float currentStamina, float maxStamina, int staminaBonus)
        {
            if (staminaBonus <= 0 || maxStamina <= 0f)
            {
                return 0;
            }

            float room = Mathf.Max(0f, maxStamina - currentStamina);
            return Mathf.Min(staminaBonus, Mathf.FloorToInt(room));
        }
    }
}
