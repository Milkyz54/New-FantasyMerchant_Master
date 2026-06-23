using System.Reflection;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.NPC;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Verifies the Wedding Ring resolves across the active hero bag (new visible
    /// storage) and the legacy merchant inventory (older saves / debug setup), so
    /// proposing keeps working regardless of where the ring is stored.
    /// </summary>
    public sealed class MarriageWeddingRingInventoryBridgeTests
    {
        private const string RingId = MarriageSystem.WeddingRingItemId;

        [TearDown]
        public void TearDown()
        {
            DestroyAllInventorySystems();
            HeroInventorySystem.ClearInstanceForTests();
            Object.DestroyImmediate(GameObject.Find("HeroInvHost"));
        }

        [Test]
        public void HasWeddingRing_FalseWhenNoneAnywhere()
        {
            CreateHeroInventory();
            CreateMerchantInventory();

            Assert.IsFalse(MarriageWeddingRingInventoryBridge.HasWeddingRing(RingId));
        }

        [Test]
        public void HeroBagRing_IsFoundAndConsumedFromHeroBag()
        {
            HeroInventorySystem heroInv = CreateHeroInventory();
            CreateMerchantInventory();
            string heroId = HeroProgressionRules.MerchantHeroId;
            Assert.IsTrue(HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero(RingId, 1));

            Assert.IsTrue(MarriageWeddingRingInventoryBridge.HasWeddingRing(RingId));
            Assert.IsTrue(MarriageWeddingRingInventoryBridge.TryConsumeWeddingRing(RingId, out bool fromHeroBag));
            Assert.IsTrue(fromHeroBag);
            Assert.AreEqual(0, heroInv.CountItem(heroId, RingId));
        }

        [Test]
        public void MerchantRing_IsFoundAndConsumedAsFallback()
        {
            CreateHeroInventory();
            InventorySystem merchant = CreateMerchantInventory();
            merchant.AddItem(RingId, 1);

            Assert.IsTrue(MarriageWeddingRingInventoryBridge.HasWeddingRing(RingId));
            Assert.IsTrue(MarriageWeddingRingInventoryBridge.TryConsumeWeddingRing(RingId, out bool fromHeroBag));
            Assert.IsFalse(fromHeroBag);
            Assert.AreEqual(0, merchant.GetCount(RingId));
        }

        [Test]
        public void Refund_ReturnsRingToReportedSource()
        {
            HeroInventorySystem heroInv = CreateHeroInventory();
            InventorySystem merchant = CreateMerchantInventory();
            string heroId = HeroProgressionRules.MerchantHeroId;

            MarriageWeddingRingInventoryBridge.RefundWeddingRing(RingId, true);
            Assert.AreEqual(1, heroInv.CountItem(heroId, RingId));

            MarriageWeddingRingInventoryBridge.RefundWeddingRing(RingId, false);
            Assert.AreEqual(1, merchant.GetCount(RingId));
        }

        private static HeroInventorySystem CreateHeroInventory()
        {
            HeroInventorySystem.ClearInstanceForTests();
            GameObject go = new GameObject("HeroInvHost");
            HeroInventorySystem heroInv = go.AddComponent<HeroInventorySystem>();
            heroInv.RegisterInstanceForEditModeTests();
            return heroInv;
        }

        private static InventorySystem CreateMerchantInventory()
        {
            DestroyAllInventorySystems();
            GameObject go = new GameObject("MerchantInventory_Test");
            InventorySystem inv = go.AddComponent<InventorySystem>();
            inv.Initialize();
            return inv;
        }

        private static void DestroyAllInventorySystems()
        {
            InventorySystem[] existing = Object.FindObjectsByType<InventorySystem>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < existing.Length; i++)
            {
                if (existing[i] != null)
                {
                    Object.DestroyImmediate(existing[i].gameObject);
                }
            }

            PropertyInfo property = typeof(InventorySystem).GetProperty(
                "Instance",
                BindingFlags.Public | BindingFlags.Static);
            MethodInfo setter = property?.GetSetMethod(true);
            setter?.Invoke(null, new object[] { null });
        }
    }
}
