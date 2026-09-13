using FantasyMerchant.City;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>Dual Gate: Merchant Lv. + Active Hero Lv. for AM buildings (§HS12).</summary>
    public static class HeroBuildingUnlockBridge
    {
        public static int ResolveActiveHeroLevel()
        {
            string heroId = HeroUnlockStateSystem.Instance?.ActiveHeroId;
            if (string.IsNullOrWhiteSpace(heroId))
            {
                return 1;
            }

            HeroProgressionSystem progression = HeroProgressionSystem.Instance;
            return progression != null ? progression.GetLevel(heroId.Trim()) : 1;
        }

        public static bool MeetsMerchantLevel(BuildingEntryJson def, int merchantLevel)
        {
            return def != null && merchantLevel >= Mathf.Max(0, def.unlockLevel);
        }

        public static bool MeetsHeroLevel(BuildingEntryJson def, int heroLevel)
        {
            if (def == null)
            {
                return false;
            }

            int req = Mathf.Max(0, def.heroUnlockLevel);
            return req <= 0 || heroLevel >= req;
        }

        public static bool MeetsDualGate(BuildingEntryJson def, int merchantLevel, int heroLevel)
        {
            return MeetsMerchantLevel(def, merchantLevel) && MeetsHeroLevel(def, heroLevel);
        }

        public static bool MeetsDualGate(string buildingId, int merchantLevel, int heroLevel)
        {
            BuildingDataCatalog.EnsureLoaded();
            if (!BuildingDataCatalog.TryGetBuilding(buildingId, out BuildingEntryJson def))
            {
                return false;
            }

            return MeetsDualGate(def, merchantLevel, heroLevel);
        }

        public static string BuildGateHintEnglish(BuildingEntryJson def, int merchantLevel, int heroLevel)
        {
            if (def == null)
            {
                return "Requirements not met.";
            }

            bool merchantOk = MeetsMerchantLevel(def, merchantLevel);
            bool heroOk = MeetsHeroLevel(def, heroLevel);
            if (merchantOk && heroOk)
            {
                return string.Empty;
            }

            if (!merchantOk && !heroOk)
            {
                return $"Need Merchant Lv.{def.unlockLevel} · Hero Lv.{def.heroUnlockLevel}";
            }

            if (!merchantOk)
            {
                return $"Need Merchant Lv.{def.unlockLevel}";
            }

            return $"Need Hero Lv.{def.heroUnlockLevel}";
        }
    }
}
