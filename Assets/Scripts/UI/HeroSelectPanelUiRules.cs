using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>HS13 copy for progression hero picker (<see cref="HeroActiveSwapPanel"/>).</summary>
    public static class HeroSelectPanelUiRules
    {
        public const string UnlockButtonLabel = "Unlock";
        public const string ActiveBadgeLabel = "▶ Active";

        public const string LockedHeroHintEnglish =
            "Unlock at Zincrae with a Boss Heart (reach 10 hearts first).";

        public static string FormatHeader(int totalHeroes, int unlockedCount, float cooldownSeconds)
        {
            string baseHeader = HeroActiveSwapUiRules.FormatHeader(totalHeroes, unlockedCount);
            if (cooldownSeconds <= 0f)
            {
                return baseHeader;
            }

            return baseHeader + " · CD " + HeroSwapCooldownBridge.FormatRemainingMmSs(cooldownSeconds);
        }

        public static string FormatLockedNameLine(HeroRosterEntryJson entry)
        {
            if (entry == null)
            {
                return "🔒 Unknown";
            }

            string name = string.IsNullOrWhiteSpace(entry.name) ? entry.id : entry.name.Trim();
            return $"🔒 {name}";
        }

        public static string FormatUnlockedSubLine(HeroRosterEntryJson entry, int heroLevel)
        {
            if (entry == null || string.IsNullOrWhiteSpace(entry.id))
            {
                return string.Empty;
            }

            string grade = string.IsNullOrWhiteSpace(entry.grade) ? "—" : entry.grade;
            int lv = Mathf.Max(1, heroLevel);
            return $"{entry.id.Trim()} · {grade} · Lv.{lv}";
        }
    }
}
