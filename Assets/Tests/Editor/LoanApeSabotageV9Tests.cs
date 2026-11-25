using System.Collections.Generic;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 §21.2 / §21.6 (C02, rev 63) — overdue &gt; 3 days: ONE random undamaged building per day, no tier loss,
    /// never hit twice, nothing more once all are damaged, at most once per day. FP001/AF001 never targeted (Q3).
    /// </summary>
    public class LoanApeSabotageV9Tests
    {
        private static readonly string[] PlaceableIds =
        {
            "RS001", "RS002", "EC001", "SV001", "SV002", "SE001", "SE002", "AM001", "AM002", "PR001", "WT001"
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
            LoanApeSabotageExecutor.Result r = LoanApeSabotageExecutor.Execute(city, building, overdueDays: 3, dayIndex: 3, new System.Random(1));
            Assert.IsFalse(r.ran);
            Assert.AreEqual(0, DamagedCount());
        }

        [TestCase(1)]
        [TestCase(5)]
        [TestCase(20)]
        public void Overdue4_DamagesExactlyOneBuilding_NoTierLoss(int count)
        {
            PlaceBuildings(count);
            List<string> idsBefore = SnapshotIds();

            LoanApeSabotageExecutor.Result r = LoanApeSabotageExecutor.Execute(city, building, 4, 4, new System.Random(7));

            Assert.IsTrue(r.ran);
            Assert.AreEqual(1, r.NewlyDamagedTotal);
            Assert.AreEqual(1, DamagedCount(), "only one building per day");
            CollectionAssert.AreEqual(idsBefore, SnapshotIds(), "damage never changes tier / building id");
        }

        [TestCase(1)]
        [TestCase(5)]
        [TestCase(20)]
        public void Overdue5_TotalTwo_DifferentBuildings_ThenStopsWhenAllDamaged(int count)
        {
            PlaceBuildings(count);
            var rng = new System.Random(11);
            var hit = new HashSet<string>();
            for (int day = 4; day < 4 + count + 3; day++)
            {
                LoanApeSabotageExecutor.Result r = LoanApeSabotageExecutor.Execute(city, building, day, day, rng);
                int expectedDamaged = Mathf.Min(count, day - 3);
                Assert.AreEqual(expectedDamaged, DamagedCount(), "day " + day);
                if (!string.IsNullOrEmpty(r.damagedPlacedGuid))
                {
                    Assert.IsTrue(hit.Add(r.damagedPlacedGuid), "already damaged building hit again");
                }
                else
                {
                    Assert.IsTrue(day - 3 > count, "no hit only after everything is damaged");
                }
            }
        }

        [Test]
        public void SameDay_SecondRun_DoesNothing_EvenAfterRepair()
        {
            PlaceBuildings(5);
            LoanApeSabotageExecutor.Result first = LoanApeSabotageExecutor.Execute(city, building, 4, 4, new System.Random(3));
            Assert.IsTrue(building.SetPlacedDamaged(first.damagedPlacedGuid, false)); // repaired same day

            LoanApeSabotageExecutor.Result again = LoanApeSabotageExecutor.Execute(city, building, 4, 4, new System.Random(3));

            Assert.IsFalse(again.ran);
            Assert.AreEqual(0, DamagedCount());
        }

        [Test]
        public void HeartUnlockedCityBuilding_CanBeHit_WithoutTierLoss()
        {
            inventory.AddItem("HEART_T1", 1);
            Assert.IsTrue(city.Unlock("WATCH_TOWER", "HEART_T1"));
            Assert.IsTrue(city.SetBuildingTier("WATCH_TOWER", 2));

            LoanApeSabotageExecutor.Result r = LoanApeSabotageExecutor.Execute(city, building, 4, 4, new System.Random(1));

            Assert.AreEqual("WATCH_TOWER", r.damagedCityBuildingId);
            Assert.IsTrue(city.IsBuildingDamaged("WATCH_TOWER"));
            Assert.AreEqual(2, city.GetBuildingTier("WATCH_TOWER"));
        }

        [Test]
        public void FarmPlotAndLivestockPen_AreNeverTargeted()
        {
            Assert.IsFalse(LoanApeSabotageTargetRules.IsEligibleBuildingDbTarget("FP001"));
            Assert.IsFalse(LoanApeSabotageTargetRules.IsEligibleBuildingDbTarget("AF001"));
            Assert.IsTrue(LoanApeSabotageTargetRules.IsEligibleBuildingDbTarget("RS001"));

            building.RestorePlacementsFromSave(new[]
            {
                new PlacedBuildingSnapshot { instanceGuid = "farm01", buildingId = "FP001" }
            });
            LoanApeSabotageExecutor.Result r = LoanApeSabotageExecutor.Execute(city, building, 10, 10, new System.Random(1));

            Assert.IsTrue(r.ran);
            Assert.IsFalse(r.HasEffect);
            Assert.IsFalse(building.IsPlacedDamaged("farm01"));
        }

        [Test]
        public void PaidBeforeDay4_OverdueBackToZero_NoEvent()
        {
            PlaceBuildings(5);
            LoanApeSabotageExecutor.Result r = LoanApeSabotageExecutor.Execute(city, building, overdueDays: 0, dayIndex: 4, new System.Random(1));
            Assert.IsFalse(r.ran);
            Assert.AreEqual(0, DamagedCount());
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

        private int DamagedCount()
        {
            return building.GetDamagedPlacedGuids().Count;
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
