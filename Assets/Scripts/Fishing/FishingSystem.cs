using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Fishing
{
    /// <summary>Lake Zone fishing — weighted roll over ItemDB fish ids (§L1). Day/night legendary bonus wired in §L5.</summary>
    public class FishingSystem : MonoBehaviour
    {
        private const string IdFishRed = "fish_red";
        private const string IdFishCarp = "fish_carp";
        private const string IdFishGold = "fish_gold";
        private const string IdFishMarlin = "fish_marlin";
        private const string IdFishDragon = "fish_dragon";
        private const string IdFishSword = "fish_sword";

        [SerializeField] private DayNightSystem dayNight;

        /// <summary>Extra legendary tier mass at night — tuned so <c>fish_dragon</c> marginal ≈ 6.5% (§L5).</summary>
        private float GetLegendaryRateBonus()
        {
            if (dayNight == null || !dayNight.IsNight)
            {
                return 0f;
            }

            // legTotal = 0.02 + bonus; dragon share = legTotal * 1.5/2 → bonus = 2/30 gives dragon = 6.5%.
            float nightBonus = 2f / 30f;
            return nightBonus + FishingUtilityWaterLegendaryBridge.GetLegendaryRateBonus();
        }

        /// <summary>Roll one fish item id using Common 80% / Rare 18% / Legendary 2%+bonus, then split within tier per design.</summary>
        public string RollFishItemId() => RollFishWithBait(FishingCatchOddsBridge.CastBaitId);

        public string RollFishWithBait(string baitId)
        {
            // Bait from the cast (Mac 2026-12-21: silver 38% rare, gold 12% legendary, owner's pick at integration);
            // the rare rod, fishing levels and rings on top (home 2026-12-21), all through FishingCatchOddsBridge.
            float legExtra = Mathf.Max(0f, GetLegendaryRateBonus()) + FishingCatchOddsBridge.LegendaryBonusFor(baitId);
            float rareTotal = Mathf.Min(1f, FishingCatchOddsBridge.BaseRare + FishingCatchOddsBridge.RareBonusFor(baitId));
            float legTotal = Mathf.Min(1f - rareTotal, FishingCatchOddsBridge.BaseLegendary + legExtra);
            float commonTotal = Mathf.Max(0f, 1f - rareTotal - legTotal);

            float u = Random.value;
            float endRed = commonTotal * (55f / 80f);
            if (u < endRed)
            {
                return IdFishRed;
            }

            if (u < commonTotal)
            {
                return IdFishCarp;
            }

            float endGold = commonTotal + rareTotal * (12f / 18f);
            if (u < endGold)
            {
                return IdFishGold;
            }

            if (u < commonTotal + rareTotal)
            {
                return IdFishMarlin;
            }

            float endDragon = commonTotal + rareTotal + legTotal * (1.5f / 2f);
            if (u < endDragon)
            {
                return IdFishDragon;
            }

            return IdFishSword;
        }

        public void GrantFishToInventory(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            InventorySystem inv = InventorySystem.Instance;
            if (inv == null)
            {
                return;
            }

            inv.AddItem(itemId.Trim(), 1);
        }
    }
}
