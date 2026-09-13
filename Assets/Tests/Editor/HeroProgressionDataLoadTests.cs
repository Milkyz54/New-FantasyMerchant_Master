using FantasyMerchant.Hero;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class HeroProgressionDataLoadTests
    {
        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.ResetForTests();
        }

        [TearDown]
        public void TearDown()
        {
            HeroProgressionDataCatalog.ResetForTests();
        }

        [Test]
        public void HeroProgressionData_Loads_WithTwentyThresholds()
        {
            HeroProgressionRootJson root = HeroProgressionDataCatalog.HeroProgression;
            Assert.NotNull(root);
            Assert.AreEqual(3, root.schemaVersion);
            Assert.AreEqual(20, root.maxLevel);
            Assert.NotNull(root.levelThresholds);
            Assert.AreEqual(20, root.levelThresholds.Length);
            Assert.AreEqual(36500, root.levelThresholds[19]);
            Assert.NotNull(root.dungeonKillExp);
            Assert.GreaterOrEqual(root.dungeonKillExp.Length, 7);
        }

        [Test]
        public void HeroRosterData_GachaWeights_SumToOneHundred()
        {
            HeroRosterRootJson root = HeroProgressionDataCatalog.HeroRoster;
            Assert.NotNull(root);
            Assert.NotNull(root.heroes);
            int gachaSum = 0;
            for (int i = 0; i < root.heroes.Length; i++)
            {
                HeroRosterEntryJson h = root.heroes[i];
                if (h == null || h.id == "HR000")
                {
                    continue;
                }

                gachaSum += h.gacha_weight;
            }

            Assert.AreEqual(100, gachaSum);
        }

        [Test]
        public void SkillProgressionData_HasFarmingAndFishing()
        {
            SkillProgressionRootJson root = HeroProgressionDataCatalog.SkillProgression;
            Assert.NotNull(root);
            Assert.AreEqual(1, root.schemaVersion);
            Assert.NotNull(root.farming);
            Assert.NotNull(root.fishing);
            Assert.AreEqual(20, root.farming.levelThresholds.Length);
            Assert.AreEqual(20, root.fishing.levelThresholds.Length);
            Assert.NotNull(root.farming.plantExpByGrowDays);
            Assert.NotNull(root.fishing.catchExpByFishType);
        }

        [Test]
        public void ZincraeSpawnData_Loads_ExpectedRates()
        {
            ZincraeSpawnRootJson root = HeroProgressionDataCatalog.ZincraeSpawn;
            Assert.NotNull(root);
            Assert.AreEqual(0.3f, root.spawnChancePerNightMarket, 0.001f);
            Assert.AreEqual(0.3f, root.bossHeartDropChance, 0.001f);
            Assert.AreEqual(1, root.bossHeartDropAmount);
        }

        [Test]
        public void ZincraeFriendshipData_HasTiersAndMushrooms()
        {
            ZincraeFriendshipRootJson root = HeroProgressionDataCatalog.ZincraeFriendship;
            Assert.NotNull(root);
            Assert.AreEqual(10, root.maxHearts);
            Assert.NotNull(root.mushroomHearts);
            Assert.GreaterOrEqual(root.mushroomHearts.Length, 4);
            Assert.NotNull(root.friendshipTiers);
            Assert.GreaterOrEqual(root.friendshipTiers.Length, 4);
        }

        [Test]
        public void DurabilityRepairData_HasFiveTiers()
        {
            DurabilityRepairRootJson root = HeroProgressionDataCatalog.DurabilityRepair;
            Assert.NotNull(root);
            Assert.GreaterOrEqual(root.schemaVersion, 2);
            Assert.NotNull(root.repairCostByUpgradeLevel);
            Assert.AreEqual(11, root.repairCostByUpgradeLevel.Length);
            Assert.AreEqual(50, root.repairCostByUpgradeLevel[0]);
            Assert.AreEqual(1550, root.repairCostByUpgradeLevel[10]);
        }

        [Test]
        public void EquipmentUpgradeData_HasFiveGoldSteps()
        {
            EquipmentUpgradeRootJson root = HeroProgressionDataCatalog.EquipmentUpgrade;
            Assert.NotNull(root);
            Assert.GreaterOrEqual(root.schemaVersion, 3);
            Assert.AreEqual(10, root.maxTier);
            Assert.NotNull(root.upgradeCostGold);
            Assert.AreEqual(10, root.upgradeCostGold.Length);
            Assert.AreEqual(800, root.upgradeCostGold[4]);
            Assert.AreEqual(5000, root.upgradeCostGold[9]);
        }
    }
}
