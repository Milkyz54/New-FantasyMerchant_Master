using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.Tests.Editor.Simulation;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Only the Lv.15 EXP row of the farming milestones was read, and the R&D buildings did nothing their card says
    /// (BuildingData §8). Owner 2026-12-21: RD002 doubles the chance of an Epic or Legendary hero from Zincrae.
    /// </summary>
    public sealed class FarmLevelsAndResearchBuildingsV9Tests
    {
        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.ResetForTests();
            HeroProgressionDataCatalog.EnsureLoaded();
            BuildingDataCatalog.EnsureLoaded();
        }

        [Test]
        public void FarmingMilestones_ComeFromTheData()
        {
            SkillMilestoneBonusJson[] rows = HeroProgressionDataCatalog.SkillProgression.farming.milestoneBonuses;
            Assert.AreEqual(0.05f, SkillMilestoneBonusRules.GetValue(rows, 5, SkillMilestoneBonusRules.DoubleCropChance), 1e-6);
            Assert.AreEqual(0.10f, SkillMilestoneBonusRules.GetValue(rows, 10, SkillMilestoneBonusRules.GrowTimeReduction), 1e-6);
            Assert.AreEqual(0f, SkillMilestoneBonusRules.GetValue(rows, 19, SkillMilestoneBonusRules.GoldenHarvest), 1e-6);
            Assert.AreEqual(2f, SkillMilestoneBonusRules.GetValue(rows, 20, SkillMilestoneBonusRules.GoldenHarvest), 1e-6);
        }

        [Test]
        public void GrowthAndYield_FollowTheMilestonesAndTheFertilizer()
        {
            Assert.AreEqual(1f, FarmGrowthAndHarvestBonusRules.GrowthSpeed(0f, 1f), 1e-5f);
            Assert.AreEqual(1f / 0.9f, FarmGrowthAndHarvestBonusRules.GrowthSpeed(0.10f, 1f), 1e-5f, "time -10%");
            Assert.AreEqual(1.5f, FarmGrowthAndHarvestBonusRules.GrowthSpeed(0f, ResearchBuildingRules.FertilizerGrowthSpeed), 1e-5f, "RD001 +50%");
            Assert.AreEqual(2, FarmGrowthAndHarvestBonusRules.ResolveYield(2, 0f, 0f, 0.5f));
            Assert.AreEqual(4, FarmGrowthAndHarvestBonusRules.ResolveYield(2, 0.05f, 0f, 0.01f), "double crop");
            Assert.AreEqual(2, FarmGrowthAndHarvestBonusRules.ResolveYield(2, 0.05f, 0f, 0.05f));
            Assert.AreEqual(4, FarmGrowthAndHarvestBonusRules.ResolveYield(2, 0f, 2f, 0.9f), "Golden Harvest x2");
        }

        [Test]
        public void TheFertilizer_LastsThirtyDays_TheOthersStay()
        {
            Assert.IsTrue(BuildingDataCatalog.TryGetBuilding("RD001", out BuildingEntryJson fertilizer));
            Assert.IsTrue(ResearchBuildingRules.TryGetDurationDays(fertilizer, out int days));
            Assert.AreEqual(30, days);
            Assert.IsTrue(ResearchBuildingRules.IsActive(fertilizer, 10, 39));
            Assert.IsFalse(ResearchBuildingRules.IsActive(fertilizer, 10, 40));
            Assert.IsTrue(BuildingDataCatalog.TryGetBuilding("RD003", out BuildingEntryJson steel));
            Assert.IsFalse(ResearchBuildingRules.TryGetDurationDays(steel, out _));
            Assert.IsTrue(ResearchBuildingRules.IsActive(steel, 0, 500));
        }

        [Test]
        public void SmokelessSteel_TakesFortyOffTheCitysCarbon()
        {
            MethodInfo carbon = typeof(CityScoreManager).GetMethod("ComputeNetCarbonInternal", BindingFlags.NonPublic | BindingFlags.Static);
            Assert.IsNotNull(carbon);
            using (var sim = new EconomySimulator(new Persona { Name = "Nobody", IdleDayChance = 1f }, Pace.Normal, 1))
            {
                sim.PlaceForFree("PR002");
                Assert.AreEqual(55, (int)carbon.Invoke(null, new object[] { sim.Buildings }), "an iron foundry alone");
                sim.PlaceForFree("RD003");
                Assert.AreEqual(15, (int)carbon.Invoke(null, new object[] { sim.Buildings }), "RD003 -40");
            }
        }

        [Test]
        public void HeroCrm_DoublesTheChanceOfAnEpicOrLegendaryHero()
        {
            HeroRosterEntryJson[] roster = HeroProgressionDataCatalog.HeroRoster.heroes;
            var locked = new HashSet<string> { HeroProgressionRules.MerchantHeroId };
            Assert.AreEqual(0.20f, RareShare(roster, locked, 1), 0.015f, "Epic 15 + Legendary 5 of 100");
            Assert.AreEqual(40f / 120f, RareShare(roster, locked, 2), 0.015f, "with RD002: 40 of 120");
        }

        private static float RareShare(HeroRosterEntryJson[] roster, HashSet<string> unlocked, int weight)
        {
            var rng = new System.Random(7);
            int rare = 0;
            for (int i = 0; i < 20000; i++)
            {
                string grade = HeroGachaRules.GradeForHeroId(HeroGachaRules.RollLockedHeroId(rng, roster, unlocked, weight), roster);
                rare += grade == "Epic" || grade == "Legendary" ? 1 : 0;
            }

            return rare / 20000f;
        }
    }
}
