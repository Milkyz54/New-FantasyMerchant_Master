using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.City;
using FantasyMerchant.Hero;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>The achievements page shows what the game's own tables give, nothing of its own, and has a picture for all of it.</summary>
    public sealed class HonourRulesTests
    {
        private static readonly HeroDetailBarKind[] Roads = { HeroDetailBarKind.MerchantLevel, HeroDetailBarKind.FarmingSkill, HeroDetailBarKind.FishingSkill };

        [TestCase(1, 20, 0)]
        [TestCase(4, 20, 0)]
        [TestCase(5, 20, 1)]
        [TestCase(10, 20, 2)]
        [TestCase(15, 20, 3)]
        [TestCase(19, 20, 3)]
        [TestCase(20, 20, 4)]
        [TestCase(2, 10, 0)]
        [TestCase(3, 10, 1)]
        [TestCase(9, 10, 3)]
        [TestCase(10, 10, 4)]
        public void Medal_GrowsWithEveryQuarter_AndIsCrownedOnlyAtTheEnd(int level, int max, int medal) => Assert.AreEqual(medal, HonourRules.Medal(level, max));

        [Test]
        public void Way_CountsLevelsAndTheExperienceInThem()
        {
            Assert.AreEqual(0f, HonourRules.Way(HeroDetailPanelUiRules.GetSkillProgress(SkillTrack.Farming, 0)));
            Assert.AreEqual(1.5f, HonourRules.Way(HeroDetailPanelUiRules.GetSkillProgress(SkillTrack.Farming, 175)), .001f);
            Assert.AreEqual(19f, HonourRules.Way(HeroDetailPanelUiRules.GetSkillProgress(SkillTrack.Farming, 99999)));
        }

        [Test]
        public void Skills_ShowEveryMilestoneOfTheData_AtItsLevel()
        {
            SkillProgressionRootJson data = HeroProgressionDataCatalog.SkillProgression;
            CollectionAssert.AreEqual(data.farming.milestoneBonuses.Select(b => b.level), HonourRules.Gifts(HeroDetailBarKind.FarmingSkill).Select(g => g.Level));
            CollectionAssert.AreEqual(data.fishing.milestoneBonuses.Select(b => b.level), HonourRules.Gifts(HeroDetailBarKind.FishingSkill).Select(g => g.Level));
            IReadOnlyList<HonourRules.Gift> farming = HonourRules.Gifts(HeroDetailBarKind.FarmingSkill), fishing = HonourRules.Gifts(HeroDetailBarKind.FishingSkill);
            CollectionAssert.AreEqual(new[] { "5% chance of a double harvest", "crops need 10% less time to grow", "15% more Farming EXP", "Golden Harvest, every harvest x2" }, farming.Select(g => g.Words));
            CollectionAssert.AreEqual(new[] { "+5% chance of a rare fish", "fish bite after 15% less time", "15% more Fishing EXP", "+10% chance of a legendary fish" }, fishing.Select(g => g.Words));
        }

        [Test]
        public void ShopLevel_NamesEveryBuildingItOpens_WithTheHeroLevelItAsks()
        {
            BuildingDataCatalog.EnsureLoaded();
            IReadOnlyList<HonourRules.Gift> gifts = HonourRules.Gifts(HeroDetailBarKind.MerchantLevel);
            foreach (BuildingEntryJson b in BuildingDataCatalog.Database.buildings.Where(b => b.unlockLevel > 1))
            {
                string words = gifts.Single(g => g.Level == b.unlockLevel).Words;
                StringAssert.Contains(BuildingDataCatalog.GetBuildingDisplayName(b), words);
                if (b.heroUnlockLevel > 1) StringAssert.Contains($"(with Hero Lv.{b.heroUnlockLevel})", words);
            }
        }

        [Test]
        public void Next_IsTheFirstRewardNotYetReached()
        {
            IReadOnlyList<HonourRules.Gift> gifts = HonourRules.Gifts(HeroDetailBarKind.FarmingSkill);
            Assert.AreEqual("Next, Lv.5: 5% chance of a double harvest", HonourRules.Next(gifts, 1));
            Assert.AreEqual("Next, Lv.10: crops need 10% less time to grow", HonourRules.Next(gifts, 5));
            Assert.AreEqual("Every reward of this road is yours.", HonourRules.Next(gifts, 20));
            StringAssert.StartsWith("Lv.5, yours: ", HonourRules.Told(gifts[0], 5));
            StringAssert.StartsWith("Lv.5: ", HonourRules.Told(gifts[0], 4));
        }

        [Test]
        public void Pictures_AreAllOnTheSheet()
        {
            var wanted = new List<string> { "hall", "pedestal", "curtain", "ring", "gleam", "lock", "badge-on", "badge-off", "seal-hero", "seal-trade", "seal-farm", "seal-fish", "flow-hero", "flow-trade", "flow-farm", "flow-fish" };
            for (int i = 0; i < HonourRules.Medals; i++) wanted.Add("medal-" + i);
            for (int i = 0; i < 6; i++) wanted.Add("burst-" + i);
            for (int i = 0; i < 4; i++) wanted.Add("twinkle-" + i);
            wanted.AddRange(Roads.SelectMany(HonourRules.Gifts).Select(g => g.Picture));
            foreach (string name in wanted) Assert.IsTrue(HonourPictures.Has(name), name + " is not on the sheet");
            Assert.AreEqual(736f, HonourPictures.Get("hall").rect.width, "the sheet was scaled on its way in");
            Assert.AreEqual(440f, HonourPictures.Get("hall").rect.height);
            Assert.AreEqual(1072, HonourPictures.Get("hall").texture.height, "the sheet was scaled on its way in");
        }
    }
}
