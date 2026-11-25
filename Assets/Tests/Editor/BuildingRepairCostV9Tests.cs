using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Player;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 §21.4 (C03) — BuildingDB buildings: repairCost = floor(0.40 × (purchase + upgrade gold)), paid once,
    /// per building, no opex while damaged. CityBuildingSystem (heart-unlocked) keeps its CSV repair cost
    /// (covered by the existing CityBuildingSystemTests, unchanged).
    /// </summary>
    public class BuildingRepairCostV9Tests
    {
        private GameObject ledgerGo, invGo, buildingGo;
        private LedgerSystem ledger;
        private InventorySystem inventory;
        private BuildingSystem building;

        [SetUp]
        public void SetUp()
        {
            DestroyAll<BuildingSystem>();
            DestroyAll<LedgerSystem>();
            ResetSingleton(typeof(BuildingSystem));
            ResetSingleton(typeof(InventorySystem));
            ResetSingleton(typeof(LedgerSystem));
            ResetSingleton(typeof(PlayerStats));
            SetStaticField(typeof(BuildingOpexLoadGuard), "suppressUntilUnscaledTime", 0f);

            ledgerGo = new GameObject("ledger");
            invGo = new GameObject("inventory");
            buildingGo = new GameObject("building");
            ledger = ledgerGo.AddComponent<LedgerSystem>();
            inventory = invGo.AddComponent<InventorySystem>();
            building = buildingGo.AddComponent<BuildingSystem>();
            ledger.SetStartingGold(0);
            ledger.Initialize();
            inventory.Initialize();
        }

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in new[] { ledgerGo, invGo, buildingGo })
            {
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }

            DestroyAll<BuildingSystem>();
        }

        [TestCase(10000, 4000)]
        [TestCase(3000, 1200)]
        [TestCase(50000, 20000)]
        [TestCase(12345, 4938)]
        [TestCase(0, 0)]
        [TestCase(200000, 80000)]
        [TestCase(1, 0)]
        [TestCase(3, 1)]
        public void ComputeRepairCost_IsFloorFortyPercent(int invest, int expected)
        {
            Assert.AreEqual(expected, BuildingSystem.ComputeRepairCost(invest));
        }

        [Test]
        public void C3_RepairCost_IsFortyPercentOfBuildPlusUpgrades_NotBuildOnly()
        {
            // floor(0.40 × (900 + 600)) = 600  (wrong grouping 0.40 × 900 + 600 would be 960)
            Assert.AreEqual(600, BuildingSystem.ComputeRepairCost(900 + 600));

            building.RestorePlacementsFromSave(new[]
            {
                new PlacedBuildingSnapshot
                {
                    instanceGuid = "c3case01",
                    buildingId = "AM007",
                    isDamaged = true,
                    cumulativeInvestGold = 900 + 600
                }
            });

            Assert.IsTrue(building.TryGetPlacedRepairCost("c3case01", out int cost));
            Assert.AreEqual(600, cost);
        }

        [Test]
        public void C3_PlaceThenUpgrade_UsesBuildPlusUpgradeSum()
        {
            inventory.AddItem("SV001", 1);
            Assert.IsTrue(building.TryPlaceFromInventory("SV001", Vector3.zero));
            string guid = building.GetPlacedBuildings()[0].instanceGuid;
            ledger.RecordIncome("seed", 10000);
            int build = NpcBuyPrice("SV001");
            int upgrade = UpgradeGold("SV001", "SV002");
            Assert.IsTrue(building.TryUpgradePlaced(guid));
            Assert.IsTrue(building.SetPlacedDamaged(guid, true));

            Assert.IsTrue(building.TryGetPlacedRepairCost(guid, out int cost));
            Assert.AreEqual((build + upgrade) * 40 / 100, cost);
        }

        [Test]
        public void Repair_ChargesFortyPercentOfPurchase_Once()
        {
            string guid = PlaceRs001();
            int buy = NpcBuyPrice("RS001");
            Assert.AreEqual(buy, building.GetPlacedBuildings()[0].cumulativeInvestGold);
            Assert.IsTrue(building.SetPlacedDamaged(guid, true));
            ledger.RecordIncome("seed", 100000);
            int before = ledger.Gold;

            Assert.IsTrue(building.TryGetPlacedRepairCost(guid, out int cost));
            Assert.AreEqual(Mathf.FloorToInt(0.40f * buy), cost);
            Assert.IsTrue(building.TryRepairPlaced(guid));
            Assert.AreEqual(before - cost, ledger.Gold);
            Assert.IsFalse(building.IsPlacedDamaged(guid));

            Assert.IsFalse(building.TryRepairPlaced(guid), "second repair must not charge again");
            Assert.AreEqual(before - cost, ledger.Gold);
        }

        [Test]
        public void Repair_IncludesUpgradeGold_InCumulativeInvest()
        {
            string guid = PlaceRs001();
            ledger.RecordIncome("seed", 100000);
            int upgradeCost = UpgradeGold("RS001", "RS002");
            Assert.IsTrue(building.TryUpgradePlaced(guid));
            int expectedInvest = NpcBuyPrice("RS001") + upgradeCost;
            Assert.AreEqual(expectedInvest, building.GetPlacedBuildings()[0].cumulativeInvestGold);

            Assert.IsTrue(building.SetPlacedDamaged(guid, true));
            Assert.IsTrue(building.TryGetPlacedRepairCost(guid, out int cost));
            Assert.AreEqual(Mathf.FloorToInt(0.40f * expectedInvest), cost);
        }

        [Test]
        public void Repair_WithoutEnoughGold_Fails_AndStaysDamaged()
        {
            string guid = PlaceRs001();
            Assert.IsTrue(building.SetPlacedDamaged(guid, true));
            int before = ledger.Gold;

            Assert.IsFalse(building.TryRepairPlaced(guid));
            Assert.IsTrue(building.IsPlacedDamaged(guid));
            Assert.AreEqual(before, ledger.Gold);
        }

        [Test]
        public void Repair_IsPerBuilding()
        {
            string a = PlaceRs001();
            string b = PlaceRs001();
            building.SetPlacedDamaged(a, true);
            building.SetPlacedDamaged(b, true);
            ledger.RecordIncome("seed", 100000);

            Assert.IsTrue(building.TryRepairPlaced(a));
            Assert.IsFalse(building.IsPlacedDamaged(a));
            Assert.IsTrue(building.IsPlacedDamaged(b));
        }

        [Test]
        public void LegacyPlacement_WithoutInvest_FallsBackToNpcBuyPrice()
        {
            building.RestorePlacementsFromSave(new[]
            {
                new PlacedBuildingSnapshot { instanceGuid = "legacy01", buildingId = "RS001", isDamaged = true }
            });

            Assert.IsTrue(building.TryGetPlacedRepairCost("legacy01", out int cost));
            Assert.AreEqual(Mathf.FloorToInt(0.40f * NpcBuyPrice("RS001")), cost);
        }

        [Test]
        public void DamagedBuilding_IsNotChargedOpex()
        {
            string guid = PlaceRs001();
            ledger.RecordIncome("seed", 100000);
            MethodInfo tick = typeof(BuildingSystem).GetMethod("HandleHourChanged", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(tick);

            int before = ledger.Gold;
            tick.Invoke(building, new object[] { 7 });
            int intactCharge = before - ledger.Gold;
            Assert.Greater(intactCharge, 0, "precondition: intact RS001 pays opex");

            building.SetPlacedDamaged(guid, true);
            int damagedBefore = ledger.Gold;
            tick.Invoke(building, new object[] { 8 });
            Assert.AreEqual(damagedBefore, ledger.Gold, "damaged building must not pay opex");
        }

        private string PlaceRs001()
        {
            inventory.AddItem("RS001", 1);
            int index = building.GetPlacedBuildings().Count;
            Assert.IsTrue(building.TryPlaceFromInventory("RS001", new Vector3(index * 6f, 0f, 0f)));
            return building.GetPlacedBuildings()[index].instanceGuid;
        }

        private static int NpcBuyPrice(string id)
        {
            BuildingDataCatalog.EnsureLoaded();
            Assert.IsTrue(BuildingDataCatalog.TryGetBuilding(id, out BuildingEntryJson def));
            return def.npcBuyPrice;
        }

        private static int UpgradeGold(string fromId, string toId)
        {
            BuildingDataCatalog.EnsureLoaded();
            foreach (BuildingUpgradeRowJson row in BuildingDataCatalog.Upgrades.rows)
            {
                if (row.fromId == fromId && row.toId == toId)
                {
                    return row.goldCost;
                }
            }

            Assert.Fail("upgrade row missing " + fromId + "->" + toId);
            return 0;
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

        private static void SetStaticField(System.Type type, string name, object value)
        {
            FieldInfo field = type.GetField(name, BindingFlags.Static | BindingFlags.NonPublic);
            field?.SetValue(null, value);
        }
    }
}
