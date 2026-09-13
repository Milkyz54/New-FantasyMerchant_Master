using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class AnimalAffectionRulesTests
    {
        [Test]
        public void ResolveLevel_MatchesDesignThresholds()
        {
            Assert.AreEqual(1, AnimalAffectionRules.ResolveLevel(0));
            Assert.AreEqual(1, AnimalAffectionRules.ResolveLevel(10));
            Assert.AreEqual(2, AnimalAffectionRules.ResolveLevel(11));
            Assert.AreEqual(3, AnimalAffectionRules.ResolveLevel(31));
            Assert.AreEqual(4, AnimalAffectionRules.ResolveLevel(61));
            Assert.AreEqual(4, AnimalAffectionRules.ResolveLevel(100));
        }

        [Test]
        public void ClampAffection_CapsAt100()
        {
            Assert.AreEqual(100, AnimalAffectionRules.ClampAffection(150));
            Assert.AreEqual(0, AnimalAffectionRules.ClampAffection(-3));
        }

        [Test]
        public void FormatHearts_Level2_ShowsOneFilledHeart()
        {
            StringAssert.Contains("♥", AnimalAffectionRules.FormatHearts(15));
            StringAssert.Contains("♡", AnimalAffectionRules.FormatHearts(15));
        }
    }

    public sealed class AnimalAffectionSystemTests
    {
        private GameObject invGo;
        private GameObject farmGo;

        [SetUp]
        public void SetUp()
        {
            ItemDatabase.EnsureLoaded();
            BuildingDataCatalog.EnsureLoaded();
            ClearSingletons();

            invGo = new GameObject("inventory");
            farmGo = new GameObject("animalFarm");
            invGo.AddComponent<InventorySystem>().Initialize();
            AnimalFarmSystem farm = farmGo.AddComponent<AnimalFarmSystem>();
            typeof(AnimalFarmSystem).GetProperty("Instance", BindingFlags.Static | BindingFlags.Public)
                ?.SetValue(null, farm);
        }

        [TearDown]
        public void TearDown()
        {
            ClearSingletons();
            if (invGo != null)
            {
                Object.DestroyImmediate(invGo);
            }

            if (farmGo != null)
            {
                Object.DestroyImmediate(farmGo);
            }
        }

        [Test]
        public void TryPetSlot_IncrementsAndClamps()
        {
            AnimalFarmSystem farm = AnimalFarmSystem.Instance;
            const string penGuid = "affpet001";
            Assert.IsTrue(farm.TryRegisterPen(penGuid, AnimalFarmSystem.LivestockPenBuildingId));
            InventorySystem.Instance.AddItem("AN002", 1);
            Assert.IsTrue(farm.TryAssignAnimalToSlot(penGuid, 0, "AN002"));

            for (int i = 0; i < 105; i++)
            {
                Assert.IsTrue(AnimalAffectionSystem.TryPetSlot(penGuid, 0));
            }

            Assert.IsTrue(farm.TryGetPen(penGuid, out AnimalPenState pen));
            Assert.AreEqual(100, pen.slots[0].affection);
        }

        [Test]
        public void ApplyMorningTick_ThirdUnfedDay_DecaysAffection()
        {
            var slot = new AnimalFarmSlotState
            {
                animalDefId = "AN002",
                phase = AnimalFarmSlotPhase.IdleNeedsFeed,
                affection = 20,
                lastFedDayIndex = -1,
                consecutiveUnfedDays = 2
            };

            AnimalAffectionSystem.ApplyMorningTickForSlot(slot, 5);
            Assert.AreEqual(3, slot.consecutiveUnfedDays);
            Assert.AreEqual(15, slot.affection);
        }

        [Test]
        public void NotifyFed_ResetsUnfedStreak()
        {
            var slot = new AnimalFarmSlotState { consecutiveUnfedDays = 4 };
            AnimalAffectionSystem.NotifyFed(slot);
            Assert.AreEqual(0, slot.consecutiveUnfedDays);
        }

        [Test]
        public void SaveBridge_RoundTripFlatSnapshots()
        {
            AnimalFarmSystem farm = AnimalFarmSystem.Instance;
            const string penGuid = "affsave001";
            Assert.IsTrue(farm.TryRegisterPen(penGuid, AnimalFarmSystem.LivestockPenBuildingId));
            InventorySystem.Instance.AddItem("AN002", 1);
            Assert.IsTrue(farm.TryAssignAnimalToSlot(penGuid, 0, "AN002"));
            Assert.IsTrue(farm.TryGetPen(penGuid, out AnimalPenState pen));
            pen.slots[0].affection = 42;

            AnimalAffectionSnapshot[] flat = AnimalAffectionSaveBridge.BuildFlatSnapshots(farm);
            Assert.AreEqual(1, flat.Length);
            Assert.AreEqual(42, flat[0].affection);

            pen.slots[0].affection = 0;
            AnimalAffectionSaveBridge.MergeFlatSnapshotsIntoRuntime(farm, flat);
            Assert.AreEqual(42, pen.slots[0].affection);
        }

        private static void ClearSingletons()
        {
            typeof(AnimalFarmSystem).GetProperty("Instance", BindingFlags.Static | BindingFlags.Public)
                ?.SetValue(null, null);
            typeof(InventorySystem).GetProperty("Instance", BindingFlags.Static | BindingFlags.Public)
                ?.SetValue(null, null);
        }
    }

    public sealed class AnimalAffectionUiFormatRulesTests
    {
        [Test]
        public void FormatWarehouseBond_UsesAsciiLevelAndPoints()
        {
            string line = AnimalAffectionUiFormatRules.FormatWarehouseBond(14);
            StringAssert.Contains("Bond Lv.2", line);
            StringAssert.Contains("14/100", line);
            Assert.IsFalse(line.Contains("♥"));
        }
    }

    public sealed class DailySummaryFormatRulesTests
    {
        [Test]
        public void GroupsNeedsFeed()
        {
            string block = DailySummaryFormatRules.FormatLivestockSection(new[]
            {
                "Pig needs feed",
                "Pig needs feed",
                "Cow: bond -5 (now 10/100) [unfed 3 days]"
            });
            StringAssert.Contains("2× Pig", block);
            StringAssert.Contains("bond -5", block);
        }
    }
}
