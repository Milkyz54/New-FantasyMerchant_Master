using System;
using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>Fishing skill EXP from caught item id / rarity (§HS8b).</summary>
    public static class FishingSkillExpRules
    {
        public static string ResolveFishTypeId(string fishItemId)
        {
            if (string.IsNullOrWhiteSpace(fishItemId))
            {
                return string.Empty;
            }

            string id = fishItemId.Trim();
            if (string.Equals(id, "shell", StringComparison.OrdinalIgnoreCase)
                || string.Equals(id, "starfish", StringComparison.OrdinalIgnoreCase))
            {
                return "SpecialFish";
            }

            ItemDatabase.EnsureLoaded();
            if (!ItemDatabase.TryGetItem(id, out ItemDbEntry entry) || entry == null)
            {
                return "CommonFish";
            }

            string rarity = entry.rarity?.Trim() ?? string.Empty;
            if (string.Equals(rarity, "Legendary", StringComparison.OrdinalIgnoreCase))
            {
                return "LegendaryFish";
            }

            if (string.Equals(rarity, "Rare", StringComparison.OrdinalIgnoreCase))
            {
                return "RareFish";
            }

            if (string.Equals(rarity, "Uncommon", StringComparison.OrdinalIgnoreCase))
            {
                return "UncommonFish";
            }

            return "CommonFish";
        }

        public static int ResolveCatchExp(string fishItemId, int fishingLevelBeforeGrant)
        {
            FishingSkillConfigJson config = HeroProgressionDataCatalog.SkillProgression?.fishing;
            if (config == null)
            {
                return 0;
            }

            string fishTypeId = ResolveFishTypeId(fishItemId);
            int baseExp = 0;
            if (config.catchExpByFishType != null)
            {
                for (int i = 0; i < config.catchExpByFishType.Length; i++)
                {
                    FishTypeExpRowJson row = config.catchExpByFishType[i];
                    if (row != null && string.Equals(row.fishTypeId, fishTypeId, StringComparison.OrdinalIgnoreCase))
                    {
                        baseExp = Mathf.Max(0, row.exp);
                        break;
                    }
                }
            }

            float mult = FarmingSkillExpRules.GetExpMultiplier(config.milestoneBonuses, fishingLevelBeforeGrant);
            return Mathf.Max(0, Mathf.RoundToInt(baseExp * mult));
        }
    }
}
