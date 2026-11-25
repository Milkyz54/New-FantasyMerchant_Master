using System.Collections.Generic;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 §21.2 / §21.6 (C02) — overdue &gt; 3 days: every owned building damaged at once, no tier loss first time,
    /// tier −1 from overdue ≥ 7, already damaged not hit again, at most once per day.
    /// </summary>
    public class LoanApeSabotageV9Tests
    {
        private static readonly string[] PlaceableIds =
        {
            "RS001", "RS002", "EC001", "SV001", "SV002", "SE001", "SE002", "AM001", "AM002", "PR001", "RD001"
        };

        private GameObject ledgerGo, invGo, buildingGo, cityGo;
        private InventorySystem inventory;
        private BuildingSystem building;
        private CityBuildingSystem city;

        [SetUp]
        public void SetUp()
        {
            DestroyAll<BuildingSystem>();
            ResetSingleton(typeof(BuildingSystem));
            ResetSingleton(typeof(InventorySystem));
            ResetSingleton(typeof(LedgerSystem));

            ledgerGo = new GameObject("ledger");
            invGo = new GameObject("inventory");
            buildingGo = new GameObject("building");
            cityGo = new GameObject("city");
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            inventory = invGo.AddComponent<InventorySystem>();
            building = buildingGo.AddComponent<BuildingSystem>();
            city = cityGo.AddComponent<CityBuildingSystem>();
            ledger.Initialize();
            inventory.Initialize();
            city.Initialize(ledger, inventory);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in new[] { ledgerGo, invGo, buildingGo, cityGo })
            {
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }

            DestroyAll<BuildingSystem>();
        }

        [Test]
        public void Overdue3_DamagesNothing()
        {
            PlaceBuildings(5);
            LoanApeSabotageExecutor.Result r = LoanApeSabotageExecutor.Execute(city, building, overdueDays: 3, dayIndex: 3);
            Assert.IsFalse(r.ran);
            Assert.AreEqual(0, building.GetDamagedPlacedGuids().Count);
        }

        [TestCase(1)]
        [TestCase(5)]
        [TestCase(20)]
        public void Overdue4_DamagesEveryPlacedBuilding_WithoutTierLoss(int count)
        {
            PlaceBuildings(count);
            List<string> idsBefore = SnapshotIds();

            LoanApeSabotageExecutor.Result r = LoanApeSabotageExecutor.Execute(city, building, overdueDays: 4, dayIndex: 4);

            Assert.IsTrue(r.ran);
            Assert.AreEqual(count, r.newlyDamagedPlaced);
            Assert.AreEqual(count, building.GetDamagedPlacedGuids().Count, "no building may be skipped");
            Assert.AreEqual(0, r.tierDrops);
            CollectionAssert.AreEqual(idsBefore, SnapshotIds(), "first damage must not lose a tier");
        }

        [Test]
        public void Overdue4_AlsoDamagesHeartUnlockedCityBuildings_WithoutTierLoss()
        {
            inventory.AddItem("HEART_T1", 2);
            Assert.IsTrue(city.Unlock("AMUSEMENT_PARK", "HEART_T1"));
            Assert.IsTrue(city.Unlock("WATCH_TOWER", "HEART_T1"));
            Assert.IsTrue(city.SetBuildingTier("WATCH_TOWER", 2));

            LoanApeSabotageExecutor.Result r = LoanApeSabotageExecutor.Execute(city, building, 4, 4);

            Assert.AreEqual(2, r.newlyDamagedCity);
            Assert.IsTrue(city.IsBuildingDamaged("AMUSEMENT_PARK"));
            Assert.IsTrue(city.IsBuildingDamaged("WATCH_TOWER"));
            Assert.AreEqual(2, city.GetBuildingTier("WATCH_TOWER"));
        }

        [Test]
        public void SameDay_SecondRun_DoesNothing()
        {
            PlaceBuildings(5);
            LoanApeSabotageExecutor.Execute(city, building, 4, 4);
            building.SetPlacedDamaged(building.GetPlacedBuildings()[0].instanceGuid, false); // repaired same day

            LoanApeSabotageExecutor.Result again = LoanApeSabotageExecutor.Execute(city, building, 4, 4);

            Assert.IsFalse(again.ran);
            Assert.AreEqual(4, building.GetDamagedPlacedGuids().Count);
        }

        [Test]
        public void AlreadyDamaged_IsNotHitAgain_NextDay()
        {
            PlaceBuildings(3);
            LoanApeSabotageExecutor.Execute(city, building, 4, 4);

            LoanApeSabotageExecutor.Result day5 = LoanApeSabotageExecutor.Execute(city, building, 5, 5);

            Assert.IsTrue(day5.ran);
            Assert.AreEqual(0, day5.NewlyDamagedTotal);
            Assert.AreEqual(0, day5.tierDrops);
        }

        [Test]
        public void Overdue7_DropsOneTier_OnlyForBuildingsDamagedBeforeToday()
        {
            inventory.AddItem("RS002", 1);
            Assert.IsTrue(building.TryPlaceFromInventory("RS002", new Vector3(0f, 0f, 0f)));
            string oldGuid = building.GetPlacedBuildings()[0].instanceGuid;
            LoanApeSabotageExecutor.Execute(city, building, 4, 4);

            inventory.AddItem("SV002", 1);
            Assert.IsTrue(building.TryPlaceFromInventory("SV002", new Vector3(5f, 0f, 0f)));
            string newGuid = building.GetPlacedBuildings()[1].instanceGuid;

            LoanApeSabotageExecutor.Result day7 = LoanApeSabotageExecutor.Execute(city, building, 7, 7);

            Assert.AreEqual(1, day7.newlyDamagedPlaced);
            Assert.AreEqual(1, day7.tierDrops);
            Assert.AreEqual("RS001", FindId(oldGuid), "damaged since day 4 → tier −1");
            Assert.AreEqual("SV002", FindId(newGuid), "damaged today → no tier loss today");

            LoanApeSabotageExecutor.Result day8 = LoanApeSabotageExecutor.Execute(city, building, 8, 8);
            Assert.AreEqual("RS001", FindId(oldGuid), "tier 1 is the minimum");
            Assert.AreEqual("SV001", FindId(newGuid));
            Assert.AreEqual(1, day8.tierDrops);
        }

        [Test]
        public void PaidBeforeDay4_OverdueBackToZero_NoEvent()
        {
            PlaceBuildings(5);
            LoanApeSabotageExecutor.Result r = LoanApeSabotageExecutor.Execute(city, building, overdueDays: 0, dayIndex: 4);
            Assert.IsFalse(r.ran);
            Assert.AreEqual(0, building.GetDamagedPlacedGuids().Count);
        }

        [Test]
        public void SabotageThreshold_IsMoreThanThreeDays()
        {
            Assert.IsFalse(LoanApeSabotageExecutor.ShouldSabotage(3));
            Assert.IsTrue(LoanApeSabotageExecutor.ShouldSabotage(4));
        }

        private void PlaceBuildings(int count)
        {
            for (int i = 0; i < count; i++)
            {
                string id = PlaceableIds[i % PlaceableIds.Length];
                inventory.AddItem(id, 1);
                Assert.IsTrue(building.TryPlaceFromInventory(id, new Vector3(i * 6f, 0f, 0f)), "place " + id);
            }

            Assert.AreEqual(count, building.GetPlacedBuildings().Count);
        }

        private List<string> SnapshotIds()
        {
            var ids = new List<string>();
            foreach (BuildingSystem.PlacedBuilding p in building.GetPlacedBuildings())
            {
                ids.Add(p.buildingId);
            }

            return ids;
        }

        private string FindId(string guid)
        {
            foreach (BuildingSystem.PlacedBuilding p in building.GetPlacedBuildings())
            {
                if (p.instanceGuid == guid)
                {
                    return p.buildingId;
                }
            }

            return null;
        }

        private static void DestroyAll<T>() where T : Component
        {
            T[] found = Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < found.Length; i++)
            {
                if (found[i] != null)
                {
                    Object.DestroyImmediate(found[i].gameObject);
                }
            }
        }

        private static void ResetSingleton(System.Type type)
        {
            PropertyInfo property = type.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
            property?.GetSetMethod(true)?.Invoke(null, new object[] { null });
        }
    }
}
