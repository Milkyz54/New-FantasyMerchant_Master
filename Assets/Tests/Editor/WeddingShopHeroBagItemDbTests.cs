using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Guards the Wedding Shop purchase fix: the four wedding items must exist in
    /// ItemDB (so the hero bag accepts them) and must route into the active hero
    /// bag — previously they only landed in the invisible merchant inventory.
    /// </summary>
    public sealed class WeddingShopHeroBagItemDbTests
    {
        private static readonly string[] WeddingItemIds =
        {
            "BridalDress", "GroomSuit", "WeddingRing", "Flowers"
        };

        [TearDown]
        public void TearDown()
        {
            HeroInventorySystem.ClearInstanceForTests();
            Object.DestroyImmediate(GameObject.Find("HeroInvHost"));
        }

        [Test]
        public void WeddingItems_ExistInItemDb_AndHeroBagAccepts()
        {
            foreach (string id in WeddingItemIds)
            {
                Assert.IsTrue(ItemDatabase.TryGetItem(id, out _), $"{id} missing from ItemDB.json");
                Assert.IsTrue(HeroInventoryRules.CanAcceptInHeroBag(id), $"{id} not accepted by hero bag");
            }
        }

        [Test]
        public void WeddingItems_AreNotEquipmentCategory()
        {
            foreach (string id in WeddingItemIds)
            {
                ItemDatabase.TryGetItem(id, out ItemDbEntry entry);
                Assert.IsNotNull(entry);
                Assert.IsFalse(HeroInventoryRules.IsEquipmentCategory(entry.category),
                    $"{id} should not be an equippable category");
            }
        }

        [Test]
        public void Purchase_RoutesWeddingItemsIntoHeroBag()
        {
            HeroInventorySystem heroInv = CreateHeroInventory();
            string heroId = HeroProgressionRules.MerchantHeroId;

            foreach (string id in WeddingItemIds)
            {
                Assert.IsTrue(HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero(id, 1),
                    $"grant failed for {id}");
                Assert.AreEqual(1, heroInv.CountItem(heroId, id), $"{id} not in hero bag");
            }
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
