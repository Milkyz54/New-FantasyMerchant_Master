using FantasyMerchant.Economy;
using FantasyMerchant.Fishing;
using FantasyMerchant.Hero;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// PHASE1_LakeZone §3.1 "-5G bait, Net avg ~+20G": a cast cost 30 and paid about 2 gold back. The silver and gold
    /// baits were used up with their effect thrown away (20,000 rolls in the real scene: rare 17.6%, the same).
    /// Owner 2026-12-21: food sells for no more than 1.5 times what goes into it. At the home/Mac integration the same
    /// day the owner took the Mac's baits: 15/23/34 G, silver 38% rare, gold 12% legendary (was 5/7/12 and +5%/+3%).
    /// </summary>
    public sealed class FishingOddsV9Tests
    {
        [SetUp]
        public void SetUp()
        {
            ItemDatabase.EnsureLoaded();
            HeroProgressionDataCatalog.ResetForTests();
            HeroProgressionDataCatalog.EnsureLoaded();
            FishingCatchOddsBridge.EndCast();
        }

        [TearDown]
        public void TearDown()
        {
            FishingCatchOddsBridge.EndCast();
        }

        [Test]
        public void Baits_Cost15_23_34_AndNoneSellsBackForMore()
        {
            Assert.AreEqual(15, ItemDatabase.GetNpcBuyPrice(FishingBaitUseBridge.BasicBaitId));
            Assert.AreEqual(23, ItemDatabase.GetNpcBuyPrice(FishingBaitUseBridge.SilverBaitId));
            Assert.AreEqual(34, ItemDatabase.GetNpcBuyPrice(FishingBaitUseBridge.GoldBaitId));
            foreach (string id in new[] { FishingBaitUseBridge.BasicBaitId, FishingBaitUseBridge.SilverBaitId, FishingBaitUseBridge.GoldBaitId })
            {
                Assert.IsTrue(ItemDatabase.TryGetItem(id, out ItemDbEntry e));
                Assert.Less(e.sellPrice * 0.95f * 1.30f, e.npcBuyPrice, id + ": buying it to sell back must not pay");
            }
        }

        [Test]
        public void SilverAndGold_RaiseTheOddsToTheOwnersPick()
        {
            Assert.AreEqual(0f, FishingCatchOddsBridge.RareBonus(FishingBaitUseBridge.BasicBaitId, "FishingRod", 0f), 1e-6);
            Assert.AreEqual(0.38f, FishingCatchOddsBridge.BaseRare + FishingCatchOddsBridge.RareBonus(FishingBaitUseBridge.SilverBaitId, "FishingRod", 0f), 1e-6);
            Assert.AreEqual(0.12f, FishingCatchOddsBridge.BaseLegendary + FishingCatchOddsBridge.LegendaryBonus(FishingBaitUseBridge.GoldBaitId, "FishingRod", 0f), 1e-6);
            Assert.AreEqual(0.30f, FishingCatchOddsBridge.BaseRare + FishingCatchOddsBridge.RareBonus(null, "RareFishingRod", 0f), 1e-6, "TL-FR02 30% rare");
            Assert.AreEqual(0.05f, FishingCatchOddsBridge.BaseLegendary + FishingCatchOddsBridge.LegendaryBonus(null, "RareFishingRod", 0f), 1e-6, "TL-FR02 5% legendary");
        }

        [Test]
        public void TheGoldBait_ShowsInTheRoll()
        {
            var go = new GameObject("RollHost");
            try
            {
                FishingSystem fishing = go.AddComponent<FishingSystem>();
                int legendary = Count(fishing, 20000);
                FishingCatchOddsBridge.BeginCast(FishingBaitUseBridge.GoldBaitId, "FishingRod");
                int withGold = Count(fishing, 20000);
                Assert.AreEqual(0.02f, legendary / 20000f, 0.006f);
                Assert.AreEqual(0.12f, withGold / 20000f, 0.01f);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void FishingMilestones_ComeFromTheData()
        {
            SkillMilestoneBonusJson[] rows = HeroProgressionDataCatalog.SkillProgression.fishing.milestoneBonuses;
            Assert.AreEqual(0f, SkillMilestoneBonusRules.GetValue(rows, 4, SkillMilestoneBonusRules.RareFishChance), 1e-6);
            Assert.AreEqual(0.05f, SkillMilestoneBonusRules.GetValue(rows, 5, SkillMilestoneBonusRules.RareFishChance), 1e-6);
            Assert.AreEqual(0.15f, SkillMilestoneBonusRules.GetValue(rows, 12, SkillMilestoneBonusRules.FishingTimeReduction), 1e-6);
            Assert.AreEqual(0.10f, SkillMilestoneBonusRules.GetValue(rows, 20, SkillMilestoneBonusRules.SpecialFishChance), 1e-6);
            Assert.AreEqual(0.10f, FishingCatchOddsBridge.LegendaryBonus(null, null, 0.10f), 1e-6);
        }

        [Test]
        public void TheRarerRareRoll_IsSalmon_ForTheFourSalmonFoods()
        {
            Assert.AreEqual("SalmonMeat", FishingLakeCatchIdRules.MapLakeRollToFarmCatchId("fish_marlin"));
            Assert.AreEqual(FarmCatchFishItemRules.RareFishId, FishingLakeCatchIdRules.MapLakeRollToFarmCatchId("fish_gold"));
            Assert.AreEqual("RareFish", FishingSkillExpRules.ResolveFishTypeId("SalmonMeat"), "salmon counts as a rare fish for EXP");
        }

        private static int Count(FishingSystem fishing, int casts)
        {
            Random.InitState(4242);
            int n = 0;
            for (int i = 0; i < casts; i++)
            {
                string id = fishing.RollFishItemId();
                n += id == "fish_dragon" || id == "fish_sword" ? 1 : 0;
            }

            return n;
        }
    }
}
