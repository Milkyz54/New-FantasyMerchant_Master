using FantasyMerchant.Hero;

namespace FantasyMerchant.UI
{
    /// <summary>UI-only rules for <see cref="HeroSwapPanel"/>; keeps frozen <see cref="HeroRosterSystem"/> untouched.</summary>
    public static class HeroSwapUiRules
    {
        public static string FormatCooldownMessage(HeroRosterSystem roster)
        {
            if (roster == null)
            {
                return "Hero roster unavailable.";
            }

            int days = roster.GetRemainingSwitchCooldownDays();
            return days <= 0 ? "Ready to switch hero." : $"Switch cooldown: {days} day(s) remaining.";
        }

        public static bool IsActiveDungeonHero(HeroRosterSystem roster, string heroId)
        {
            if (roster == null || string.IsNullOrWhiteSpace(heroId))
            {
                return false;
            }

            return string.Equals(roster.ActiveDungeonHeroId, heroId.Trim(), System.StringComparison.Ordinal);
        }

        public static bool CanAttemptSwitch(HeroRosterSystem roster, string heroId)
        {
            if (roster == null || string.IsNullOrWhiteSpace(heroId))
            {
                return false;
            }

            if (IsActiveDungeonHero(roster, heroId))
            {
                return false;
            }

            return roster.GetRemainingSwitchCooldownDays() <= 0;
        }

        public static string FormatHeroDisplayName(string heroId)
        {
            if (string.IsNullOrWhiteSpace(heroId))
            {
                return "Unknown";
            }

            string id = heroId.Trim();
            if (string.Equals(id, "HERO_FALLBACK", System.StringComparison.OrdinalIgnoreCase))
            {
                return "Default Hero";
            }

            return id.Replace('_', ' ');
        }
    }
}
