using System;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;

namespace FantasyMerchant.Fishing
{
    /// <summary>
    /// What raises the odds of a better fish on one cast. The silver and gold baits were used up with their effect
    /// thrown away (FishingAction kept only "a bait was used"); the rare rod and the fishing milestones did nothing.
    /// PHASE1_LakeZone §4.1: silver +5% rare, gold +3% legendary. FarmEnhancement TL-FR02: 30% rare, 5% legendary.
    /// Hero_System_Design_v1_7: fishing Lv.5 rare +5%, Lv.10 waiting -15%, Lv.20 legendary +10% (SkillProgressionData).
    /// </summary>
    public static class FishingCatchOddsBridge
    {
        public const float SilverBaitRare = 0.05f;
        public const float GoldBaitLegendary = 0.03f;
        public const float BaseRare = 0.18f;          // FishingSystem.RollFishItemId
        public const float BaseLegendary = 0.02f;
        public const float RareRodRare = 0.30f - BaseRare;
        public const float RareRodLegendary = 0.05f - BaseLegendary;

        public static string CastBaitId { get; private set; }
        public static string CastRodId { get; private set; }

        public static void BeginCast(string baitId, string rodId)
        {
            CastBaitId = baitId;
            CastRodId = rodId;
        }

        public static void EndCast()
        {
            CastBaitId = null;
            CastRodId = null;
        }

        public static float RareBonus(string baitId, string rodId, float skillRare)
        {
            return (Is(baitId, FishingBaitUseBridge.SilverBaitId) ? SilverBaitRare : 0f)
                + (Is(rodId, FarmFishingRodItemDbRules.RareRodId) ? RareRodRare : 0f)
                + Math.Max(0f, skillRare);
        }

        public static float LegendaryBonus(string baitId, string rodId, float skillLegendary)
        {
            return (Is(baitId, FishingBaitUseBridge.GoldBaitId) ? GoldBaitLegendary : 0f)
                + (Is(rodId, FarmFishingRodItemDbRules.RareRodId) ? RareRodLegendary : 0f)
                + Math.Max(0f, skillLegendary);
        }

        public static float RareBonusNow() =>
            RareBonus(CastBaitId, CastRodId, SkillMilestoneBonusRules.FishingBonusNow(SkillMilestoneBonusRules.RareFishChance)
                + HeroStatsAndRingsRules.RingsNow().RareFishPercent / 100f);

        public static float LegendaryBonusNow() =>
            LegendaryBonus(CastBaitId, CastRodId, SkillMilestoneBonusRules.FishingBonusNow(SkillMilestoneBonusRules.SpecialFishChance));

        /// <summary>The wait for a bite, shortened by the Lv.10 milestone.</summary>
        public static float WaitScaleNow() =>
            1f - Math.Min(0.9f, Math.Max(0f, SkillMilestoneBonusRules.FishingBonusNow(SkillMilestoneBonusRules.FishingTimeReduction)));

        private static bool Is(string itemId, string expected) =>
            !string.IsNullOrWhiteSpace(itemId) && string.Equals(itemId.Trim(), expected, StringComparison.OrdinalIgnoreCase);
    }
}
