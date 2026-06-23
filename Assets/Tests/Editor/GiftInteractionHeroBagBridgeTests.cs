using System.Collections.Generic;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.NPC;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class GiftInteractionHeroBagBridgeTests
    {
        [TearDown]
        public void TearDown()
        {
            HeroInventorySystem.ClearInstanceForTests();
            Object.DestroyImmediate(GameObject.Find("HeroInvHost"));
        }

        [Test]
        public void CollectGiftableItems_ReadsActiveHeroBag()
        {
            HeroInventorySystem heroInv = CreateHeroInventory();
            heroInv.TryAddItem(HeroProgressionRules.MerchantHeroId, "AM001", 3);

            var rows = new List<GiftInteractionHeroBagBridge.ItemRow>();
            GiftInteractionHeroBagBridge.CollectGiftableItems(rows);

            Assert.AreEqual(1, rows.Count);
            Assert.AreEqual("AM001", rows[0].ItemId);
            Assert.AreEqual(3, rows[0].Quantity);
        }

        [Test]
        public void TryRemoveItem_DecrementsHeroBag()
        {
            HeroInventorySystem heroInv = CreateHeroInventory();
            heroInv.TryAddItem(HeroProgressionRules.MerchantHeroId, "AM001", 5);

            Assert.IsTrue(GiftInteractionHeroBagBridge.TryRemoveItem("AM001", 2));
            Assert.AreEqual(3, GiftInteractionHeroBagBridge.CountItem("AM001"));
        }

        [Test]
        public void TryRestoreItem_RollsBackRemoval()
        {
            HeroInventorySystem heroInv = CreateHeroInventory();
            heroInv.TryAddItem(HeroProgressionRules.MerchantHeroId, "AM001", 1);

            Assert.IsTrue(GiftInteractionHeroBagBridge.TryRemoveItem("AM001", 1));
            Assert.IsTrue(GiftInteractionHeroBagBridge.TryRestoreItem("AM001", 1));
            Assert.AreEqual(1, GiftInteractionHeroBagBridge.CountItem("AM001"));
        }

        private static HeroInventorySystem CreateHeroInventory()
        {
            GameObject go = new GameObject("HeroInvHost");
            HeroInventorySystem heroInv = go.AddComponent<HeroInventorySystem>();
            heroInv.RegisterInstanceForEditModeTests();
            return heroInv;
        }
    }
}
