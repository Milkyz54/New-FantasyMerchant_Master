using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>The Sawmill, the Iron Foundry and the Research Laboratory make what their cards say, and it arrives (owner, 2026-12-27).</summary>
    public sealed class BuildingProductionTests
    {
        private const string Merchant = "HR000";
        private GameObject host;
        private BuildingSystem town;
        private InventorySystem warehouse;
        private HeroInventorySystem bag;

        [SetUp]
        public void SetUp()
        {
            foreach (CityScoreManager stray in Object.FindObjectsByType<CityScoreManager>(FindObjectsInactive.Include, FindObjectsSortMode.None)) Object.DestroyImmediate(stray.gameObject);
            Set(typeof(CityScoreManager), null);
            BuildingProduction.Forget();
            BuildingSynergyRuntimeStore.ClearForTests();
            HeroInventorySaveBridge.ClearSaved();
            HeroInventorySystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            host = new GameObject("Workshops");
            warehouse = host.AddComponent<InventorySystem>();
            warehouse.Initialize();
            bag = host.AddComponent<HeroInventorySystem>();
            bag.RegisterInstanceForEditModeTests();
            host.AddComponent<WardrobeSystem>().RegisterInstanceForEditModeTests();
            town = host.AddComponent<BuildingSystem>();
        }

        [TearDown]
        public void TearDown()
        {
            BuildingProduction.Forget();
            BuildingSynergyRuntimeStore.ClearForTests();
            HeroInventorySaveBridge.ClearSaved();
            HeroInventorySystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            Object.DestroyImmediate(host);
            Set(typeof(CityScoreManager), null);
        }

        private static void Set(System.Type kind, object to) => kind.GetField("<Instance>k__BackingField", BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, to);

        private BuildingSystem.PlacedBuilding Stands(string id, float x = 0f)
        {
            warehouse.AddItem(id, 1);
            Assert.IsTrue(town.TryPlaceFromInventory(id, new Vector3(x, 0f, 0f)), id);
            return town.GetPlacedBuildings().Last(p => p.buildingId == id);
        }

        private int InBag(string item) => bag.CountItem(Merchant, item);

        private void FillTheBag()
        {
            // Repeated swords can stack. Occupy every slot explicitly.
            var full = new HeroItemSlot[HeroInventoryRules.SlotsPerHero];
            for (int i = 0; i < full.Length; i++) full[i] = new HeroItemSlot { itemId = "Apple", quantity = 1 };
            bag.ApplyBagSnapshot(Merchant, full);
            Assert.IsFalse(bag.TryAddItem(Merchant, "WoodLog", 1), "the bag is not full");
        }

        [Test]
        public void EveryRound_NamesARealBuilding_AndRealGoods()
        {
            Assert.That(BuildingProduction.All.Select(r => r.BuildingId), Is.EquivalentTo(new[] { "PR001", "PR002", "PR003" }));
            foreach (BuildingProduction.Round round in BuildingProduction.All)
            {
                Assert.IsTrue(BuildingDataCatalog.TryGetBuilding(round.BuildingId, out BuildingEntryJson one), round.BuildingId);
                Assert.IsTrue(ItemDatabase.TryGetItem(round.ItemId, out ItemDbEntry item), round.ItemId);
                Assert.Greater(item.sellPrice, 0, round.ItemId);
                Assert.AreEqual(InventoryOwner.HeroBag, InventoryGateway.ResolveOwner(round.ItemId), round.ItemId);
                Assert.AreEqual(0, one.incomePerDay, $"{one.id} is paid twice, in goods and in gold");
                Assert.Greater(round.WorthPerDay, one.opexPerDay, one.id);
            }
        }

        [Test]
        public void ASawmill_BringsItsWood_EveryNight()
        {
            Stands("PR001");
            Assert.AreEqual(3, BuildingProduction.WorkADay(town, 1));
            Assert.AreEqual(3, InBag("WoodLog"));
            Assert.AreEqual("\nMade in your workshops: Wood Log x3", BuildingProduction.LineForDay(1));
            Assert.AreEqual(string.Empty, BuildingProduction.LineForDay(2), "it is told only on its own day");
            BuildingProduction.WorkADay(town, 2);
            Assert.AreEqual(6, InBag("WoodLog"));
        }

        [Test]
        public void AnIronFoundry_NeedsThreeDays_AndSaysHowManyAreLeft()
        {
            BuildingSystem.PlacedBuilding foundry = Stands("PR002");
            Assert.AreEqual("Ready in 3 days: Steel Bar x2", BuildingProduction.Next(foundry));
            Assert.AreEqual(0, BuildingProduction.WorkADay(town, 1));
            Assert.AreEqual(string.Empty, BuildingProduction.LineForDay(1));
            Assert.AreEqual(0, BuildingProduction.WorkADay(town, 2));
            Assert.AreEqual("Ready tonight: Steel Bar x2", BuildingProduction.Next(foundry));
            Assert.AreEqual(2, BuildingProduction.WorkADay(town, 3));
            Assert.AreEqual(2, InBag("SteelBar"));
            Assert.AreEqual("Ready in 3 days: Steel Bar x2", BuildingProduction.Next(foundry));
        }

        [Test]
        public void ARecoveryCenterNextDoor_MakesTheLaboratoryAFifthFaster()
        {
            BuildingSystem.PlacedBuilding lab = Stands("PR003");
            int alone = 0;
            for (int day = 1; day <= 10; day++) alone += BuildingProduction.WorkADay(town, day);
            Assert.AreEqual(5, alone);
            lab.workDays = 0f;
            Stands("SE003", 4f);
            var synergy = host.AddComponent<BuildingSynergySystem>();
            synergy.Rescan(town.GetPlacedBuildings().Select(p => new BuildingSynergyPlacementSnapshot(p.instanceGuid, p.buildingId, p.worldX, p.worldY)).ToList());
            int helped = 0;
            for (int day = 11; day <= 20; day++) helped += BuildingProduction.WorkADay(town, day);
            Assert.AreEqual(6, helped, "ten days with a fifth more are twelve");
        }

        [Test]
        public void WhatDoesNotFitIntoTheBag_GoesIntoTheWarehouse()
        {
            FillTheBag();
            Stands("PR001");
            Assert.AreEqual(3, BuildingProduction.WorkADay(town, 1));
            Assert.AreEqual(0, InBag("WoodLog"));
            Assert.AreEqual(3, warehouse.GetCount("WoodLog"));
            Assert.AreEqual("\nMade in your workshops: Wood Log x3", BuildingProduction.LineForDay(1));
        }

        [Test]
        public void WithNoRoomAnywhere_TheGoodsWaitInTheWorkshop()
        {
            Stands("PR001");
            Object.DestroyImmediate(warehouse);
            Set(typeof(InventorySystem), null);
            FillTheBag();
            Assert.AreEqual(0, BuildingProduction.WorkADay(town, 1));
            Assert.AreEqual(0, BuildingProduction.WorkADay(town, 2));
            bag.ClearAllBags();
            Assert.AreEqual(9, BuildingProduction.WorkADay(town, 3), "three days of wood");
            Assert.AreEqual(9, InBag("WoodLog"));
        }

        [Test]
        public void NobodyWorks_InRuins_OrOnADayWithoutWork()
        {
            BuildingSystem.PlacedBuilding mill = Stands("PR001");
            Assert.IsTrue(town.SetPlacedDamaged(mill.instanceGuid, true));
            Assert.AreEqual(0, BuildingProduction.WorkADay(town, 1));
            Assert.AreEqual(string.Empty, BuildingProduction.Next(mill));
            Assert.IsTrue(town.SetPlacedDamaged(mill.instanceGuid, false));
            Assert.AreEqual(3, BuildingProduction.WorkADay(town, 2));
            Assert.AreEqual(0, BuildingProduction.WorkADay(null, 3), "a day on which nobody played");
            Assert.AreEqual(string.Empty, BuildingProduction.LineForDay(2), "and yesterday's goods are not told again");
            Assert.AreEqual(3, InBag("WoodLog"));
        }

        [Test]
        public void NobodyWorks_WhileTheTownRiots()
        {
            BuildingSystem.PlacedBuilding mill = Stands("PR001");
            Set(typeof(BuildingSystem), town);
            var mood = host.AddComponent<CityScoreManager>();
            Set(typeof(CityScoreManager), mood);
            typeof(CityScoreManager).GetMethod("RecomputeCache", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(mood, null);
            Assert.IsTrue(mood.BlocksProduction(), "a lone sawmill makes nobody happy");
            Assert.AreEqual(0, BuildingProduction.WorkADay(town, 1));
            Assert.AreEqual(0, InBag("WoodLog"));
            Assert.AreEqual("Nobody works while the town riots.", BuildingProduction.Next(mill));
        }

        [Test]
        public void HalfARound_IsStillThereAfterLoading()
        {
            BuildingSystem.PlacedBuilding foundry = Stands("PR002");
            BuildingProduction.WorkADay(town, 1);
            BuildingProduction.WorkADay(town, 2);
            PlacedBuildingSnapshot[] kept = town.CapturePlacementsForSave().ToArray();
            kept = JsonUtility.FromJson<Box>(JsonUtility.ToJson(new Box { all = kept })).all;
            Assert.AreEqual(2f, kept.Single().workDays, .001f);
            town.RestorePlacementsFromSave(kept);
            Assert.AreEqual("Ready tonight: Steel Bar x2", BuildingProduction.Next(town.GetPlacedBuildings().Single()));
            Assert.AreEqual(2, BuildingProduction.WorkADay(town, 3));
        }

        [System.Serializable]
        private sealed class Box
        {
            public PlacedBuildingSnapshot[] all;
        }

        [Test]
        public void TheShop_TellsWhatADayOfWorkIsWorth()
        {
            foreach (BuildingProduction.Round round in BuildingProduction.All)
            {
                BuildingDataCatalog.TryGetBuilding(round.BuildingId, out BuildingEntryJson one);
                string line = BuildingDailyEconomicsDisplayRules.FormatLine(one);
                StringAssert.StartsWith($"Goods/day {round.WorthPerDay} G · Opex/day {one.opexPerDay} G · Payback ", line);
                StringAssert.DoesNotContain("Income", line);
                StringAssert.DoesNotContain("no payback", line);
            }
            BuildingDataCatalog.TryGetBuilding("SV001", out BuildingEntryJson tavern);
            StringAssert.StartsWith("Income/day 15 G", BuildingDailyEconomicsDisplayRules.FormatLine(tavern));
        }
    }
}
