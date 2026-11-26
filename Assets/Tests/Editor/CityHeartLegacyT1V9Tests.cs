using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 round 6 Q22 — HEART_T1 consumers accept legacy BossHeart as T1 (legacy spent first, all-or-nothing).</summary>
    public class CityHeartLegacyT1V9Tests
    {
        private GameObject cityGo, ledgerGo, invGo;
        private CityBuildingSystem city;
        private LedgerSystem ledger;
        private InventorySystem inventory;

        [SetUp]
        public void SetUp()
        {
            ResetInstance(typeof(LedgerSystem));
            ResetInstance(typeof(InventorySystem));
            cityGo = new GameObject("city");
            ledgerGo = new GameObject("ledger");
            invGo = new GameObject("inventory");
            city = cityGo.AddComponent<CityBuildingSystem>();
            ledger = ledgerGo.AddComponent<LedgerSystem>();
            inventory = invGo.AddComponent<InventorySystem>();
            ledger.Initialize();
            inventory.Initialize();
            city.Initialize(ledger, inventory);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
            ResetInstance(typeof(LedgerSystem));
            ResetInstance(typeof(InventorySystem));
        }

        [Test]
        public void Unlock_HeartT1_PaidWithLegacyBossHeart()
        {
            inventory.AddItem("BossHeart", 1);

            Assert.IsTrue(city.Unlock("BUILDING_A", "HEART_T1"));
            Assert.AreEqual(0, inventory.GetCount("BossHeart"));
        }

        [Test]
        public void Unlock_HeartT1_SpendsLegacyBeforeRealT1()
        {
            inventory.AddItem("BossHeart", 1);
            inventory.AddItem("HEART_T1", 1);

            Assert.IsTrue(city.Unlock("BUILDING_A", "HEART_T1"));
            Assert.AreEqual(0, inventory.GetCount("BossHeart"));
            Assert.AreEqual(1, inventory.GetCount("HEART_T1"));
        }

        [Test]
        public void Unlock_HeartT2_DoesNotAcceptLegacy()
        {
            inventory.AddItem("BossHeart", 1);

            Assert.IsFalse(city.Unlock("BUILDING_A", "HEART_T2"));
            Assert.AreEqual(1, inventory.GetCount("BossHeart"), "nothing taken on failure");
        }

        [Test]
        public void Unlock_NoHeart_Fails_KeepsInventory()
        {
            Assert.IsFalse(city.Unlock("BUILDING_A", "HEART_T1"));
        }

        [Test]
        public void HeroSpendId_MapsT1ToLegacy_OnlyWhenLegacyOwned()
        {
            Assert.AreEqual("HEART_T1", HeroHeartSpendIdRules.Resolve(inventory, "HEART_T1"));
            inventory.AddItem("BossHeart", 1);
            Assert.AreEqual("BossHeart", HeroHeartSpendIdRules.Resolve(inventory, "HEART_T1"));
            Assert.AreEqual("HEART_T2", HeroHeartSpendIdRules.Resolve(inventory, "HEART_T2"));
            Assert.AreEqual("HEART_T1", HeroHeartSpendIdRules.Resolve(null, "HEART_T1"));
        }

        private static void ResetInstance(System.Type t)
        {
            PropertyInfo p = t.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            MethodInfo setter = p?.GetSetMethod(true);
            if (setter != null)
            {
                setter.Invoke(null, new object[] { null });
                return;
            }

            FieldInfo f = t.GetField("<Instance>k__BackingField", BindingFlags.Static | BindingFlags.NonPublic);
            f?.SetValue(null, null);
        }
    }
}
