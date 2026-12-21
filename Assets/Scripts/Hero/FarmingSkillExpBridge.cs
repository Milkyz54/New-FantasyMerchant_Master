namespace FantasyMerchant.Hero
{
    /// <summary>Grants farming skill EXP to the active hero on plant/harvest (§HS8b).</summary>
    public static class FarmingSkillExpBridge
    {
        public static void NotifyPlanted(string cropId, int growDays)
        {
            FantasyMerchant.Farm.MagicFruitDailyPlantLimit.RecordPlanted(cropId); // V9 §26.4 #2
            TryGrant(cropId, growDays, isHarvest: false);
        }

        public static void NotifyHarvested(string cropId, int growDays)
        {
            TryGrant(cropId, growDays, isHarvest: true);
        }

        private static void TryGrant(string cropId, int growDays, bool isHarvest)
        {
            SkillProgressionSystem skills = SkillProgressionSystem.Instance;
            if (skills == null)
            {
                return;
            }

            string heroId = HeroUnlockStateSystem.Instance?.ActiveHeroId ?? HeroProgressionRules.MerchantHeroId;
            int levelBefore = skills.GetFarmingLevel(heroId);
            int amount = isHarvest
                ? FarmingSkillExpRules.ResolveHarvestExp(cropId, growDays, levelBefore)
                : FarmingSkillExpRules.ResolvePlantExp(cropId, growDays, levelBefore);
            amount = HeroStatsAndRingsRules.ScaleUp(amount, HeroStatsAndRingsRules.RingsNow().FarmExpPercent);
            if (amount > 0)
            {
                skills.AddFarmingExp(heroId, amount);
            }
        }
    }
}
