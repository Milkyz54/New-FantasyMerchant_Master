using FantasyMerchant.Hero;

namespace FantasyMerchant.UI
{
    /// <summary>§P5-B — maps active hero id to HeroSpeechPool heroClass string.</summary>
    public static class HeroSpeechBubbleHeroClassResolveRules
    {
        public static string ResolveActiveHeroClass()
        {
            string heroId = HeroUnlockStateSystem.Instance?.ActiveHeroId;
            if (string.IsNullOrWhiteSpace(heroId))
            {
                heroId = HeroProgressionRules.MerchantHeroId;
            }

            HeroRosterRootJson roster = HeroProgressionDataCatalog.HeroRoster;
            HeroRosterEntryJson[] heroes = roster?.heroes;
            if (heroes == null)
            {
                return string.Empty;
            }

            for (int i = 0; i < heroes.Length; i++)
            {
                HeroRosterEntryJson row = heroes[i];
                if (row == null || string.IsNullOrWhiteSpace(row.id))
                {
                    continue;
                }

                if (string.Equals(row.id.Trim(), heroId.Trim(), System.StringComparison.OrdinalIgnoreCase))
                {
                    return string.IsNullOrWhiteSpace(row.name) ? string.Empty : row.name.Trim();
                }
            }

            return string.Empty;
        }
    }
}
