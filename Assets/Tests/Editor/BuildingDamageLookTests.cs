using System.Linq;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class BuildingDamageLookTests
    {
        [TestCase(false, 100, 100, WorldDamage.Whole)]
        [TestCase(false, 90, 100, WorldDamage.Cracked)]
        [TestCase(false, 50, 100, WorldDamage.Broken)]
        [TestCase(false, 0, 100, WorldDamage.Ruined)]
        [TestCase(true, 100, 100, WorldDamage.Ruined)]
        [TestCase(false, 0, 0, WorldDamage.Whole)]
        public void Level_FollowsWhatIsLeft(bool ruined, int left, int full, int expected) =>
            Assert.AreEqual(expected, WorldDamage.LevelOf(ruined, left, full));

        [Test]
        public void EveryBuilding_HasItsThreeBrokenPictures_InTheSamePlace()
        {
            string[] houses = Resources.Load<TextAsset>("PixelArt/World").text.Split('\n').Select(line => line.Split(' ')[0])
                .Where(id => id.StartsWith("b_") && !id.EndsWith("_dmg1") && !id.EndsWith("_dmg2") && !id.EndsWith("_ruin")).Distinct().ToArray();
            Assert.Greater(houses.Length, 30);
            foreach (string id in houses)
            {
                Sprite whole = WorldArt.Get(id);
                foreach (string mark in new[] { "_dmg1", "_dmg2", "_ruin" })
                {
                    Assert.IsTrue(WorldArt.Has(id + mark), id + mark);
                    Sprite broken = WorldArt.Get(id + mark);
                    Assert.AreEqual(whole.rect.size, broken.rect.size, id + mark);
                    Assert.AreEqual(whole.pivot, broken.pivot, id + mark);
                }
                Assert.Greater(WorldArt.Lamps(id + "_ruin_vents").Count, 1, id);
                Assert.AreEqual(0, WorldArt.Lamps(id + "_ruin").Count, "no lamp burns in a ruin");
            }
        }

        [Test]
        public void TodaysTarget_StandsUntilTheBlowsLand()
        {
            var host = new GameObject("lots");
            try
            {
                var lots = host.AddComponent<BuildingSystem>();
                lots.RestorePlacementsFromSave(new[] { new Core.PlacedBuildingSnapshot { instanceGuid = "seen0001", buildingId = "SV001" } });
                LoanApeSabotageExecutor.Execute(null, lots, 5, -1, new System.Random(1));
                Assert.AreEqual("seen0001", LoanApeSabotageExecutor.Latest.damagedPlacedGuid);
                Assert.AreEqual(3, LoanSharkApeVisit.Seen(3, "seen0001", null), "nobody is coming: the damage is plain");
                LoanSharkApeVisit.Expect();
                Assert.AreEqual(0, LoanSharkApeVisit.Seen(3, "seen0001", null));
                Assert.AreEqual(3, LoanSharkApeVisit.Seen(3, "older001", null), "older damage stays in sight");
                LoanSharkApeVisit.Land();
                LoanSharkApeVisit.Land();
                Assert.AreEqual(2, LoanSharkApeVisit.Seen(3, "seen0001", null));
                Assert.AreEqual(BuildingDataCatalog.GetBuildingDisplayName("SV001"), LoanSharkApeVisit.BrokenName(lots));
            }
            finally
            {
                LoanSharkApeVisit.Over();
                Object.DestroyImmediate(host);
            }
        }

        [Test]
        public void TownRepair_CostsItsShare_AndNothingWhenWhole()
        {
            var host = new GameObject("town");
            try
            {
                var ledger = host.AddComponent<LedgerSystem>();
                var inventory = host.AddComponent<InventorySystem>();
                var town = host.AddComponent<CityBuildingSystem>();
                ledger.Initialize();
                inventory.Initialize();
                town.Initialize(ledger, inventory);
                const string id = CommercialPadApeSabotageBuildingIdBridge.RuntimeMarketHallId;
                Assert.IsFalse(town.TryGetTownRepairCost(id, out _));
                Assert.IsFalse(town.TryRepairInTown(id));

                town.GetRaidDurability(id, out int full);
                town.ApplyRaidDamage(id, full, out _);
                Assert.IsTrue(town.TryGetTownRepairCost(id, out int ruin));
                Assert.Greater(ruin, 0, "a ruin costs what the table says for the market hall");
                ledger.RecordIncome("test", ruin * 4);
                int gold = ledger.Gold;
                Assert.IsTrue(town.TryRepairInTown(id));
                Assert.AreEqual(gold - ruin, ledger.Gold);
                Assert.IsFalse(town.IsBuildingDamaged(id));
                Assert.AreEqual(full, town.GetRaidDurability(id, out _));

                town.ApplyRaidDamage(id, full / 2, out _);
                Assert.IsTrue(town.TryGetTownRepairCost(id, out int half));
                Assert.That(half, Is.InRange(1, ruin - 1));

                StringAssert.Contains("Click again", CityBuildingMouseDurabilityBridge.Clicked(town, id, "Hall", 10f));
                StringAssert.Contains("Click again", CityBuildingMouseDurabilityBridge.Clicked(town, id, "Hall", 30f), "the question lapses");
                StringAssert.Contains("repaired", CityBuildingMouseDurabilityBridge.Clicked(town, id, "Hall", 31f));
                StringAssert.Contains("durability", CityBuildingMouseDurabilityBridge.Clicked(town, id, "Hall", 32f));
            }
            finally { Object.DestroyImmediate(host); }
        }
    }
}
