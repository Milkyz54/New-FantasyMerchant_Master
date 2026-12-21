namespace FantasyMerchant.Hero
{
    /// <summary>Grants fishing skill EXP to the active hero on catch (§HS8b).</summary>
    public static class FishingSkillExpBridge
    {
        public static void NotifyFishCaught(string fishItemId)
        {
            SkillProgressionSystem skills = SkillProgressionSystem.Instance;
            if (skills == null || string.IsNullOrWhiteSpace(fishItemId))
            {
                return;
            }

            string heroId = HeroUnlockStateSystem.Instance?.ActiveHeroId ?? HeroProgressionRules.MerchantHeroId;
            int levelBefore = skills.GetFishingLevel(heroId);
            int amount = FishingSkillExpRules.ResolveCatchExp(fishItemId, levelBefore);
            amount = HeroStatsAndRingsRules.ScaleUp(amount, HeroStatsAndRingsRules.RingsNow().FishExpPercent);
            if (amount > 0)
            {
                skills.AddFishingExp(heroId, amount);
            }
        }
    }
}
