using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Display rules for <see cref="HeroActiveSwapPanel"/> (HS3 UI polish).</summary>
    public static class HeroActiveSwapUiRules
    {
        public static string FormatHeader(int totalHeroes, int unlockedCount)
        {
            int total = Mathf.Max(totalHeroes, 0);
            int unlocked = Mathf.Clamp(unlockedCount, 0, total);
            return $"Heroes {total} · Unlocked {unlocked}/{total}";
        }

        public static string FormatHeroNameLine(HeroRosterEntryJson entry, bool isUnlocked)
        {
            if (entry == null)
            {
                return "Unknown";
            }

            string name = string.IsNullOrWhiteSpace(entry.name) ? entry.id : entry.name.Trim();
            if (!isUnlocked)
            {
                return $"{name}  (Locked)";
            }

            return name;
        }

        public static string FormatHeroSubLine(HeroRosterEntryJson entry)
        {
            if (entry == null || string.IsNullOrWhiteSpace(entry.id))
            {
                return string.Empty;
            }

            string grade = string.IsNullOrWhiteSpace(entry.grade) ? "—" : entry.grade;
            return $"{entry.id.Trim()} · {grade}";
        }
    }
}
