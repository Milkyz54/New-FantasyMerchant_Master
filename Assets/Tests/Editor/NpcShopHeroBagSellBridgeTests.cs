using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class NpcShopHeroBagSellBridgeTests
    {
        [Test]
        public void TrySellOneFromHeroBag_RemovesStackAndCreditsLedger()
        {
            ItemDatabase.EnsureLoaded();
            var heroGo = new GameObject("hero_inv");
            var ledGo = new GameObject("led");
            HeroInventorySystem heroInv = heroGo.AddComponent<HeroInventorySystem>();
            heroInv.RegisterInstanceForEditModeTests();
            LedgerSystem led = ledGo.AddComponent<LedgerSystem>();
            led.Initialize();
            string heroId = HeroProgressionRules.MerchantHeroId;

            Assert.IsTrue(heroInv.TryAddItem(heroId, "FlowerFeed", 2));
            Assert.IsTrue(NpcShopHeroBagSellBridge.TrySellOneFromHeroBag("FlowerFeed"));
            Assert.AreEqual(1, heroInv.CountItem(heroId, "FlowerFeed"));
            Assert.AreEqual(8, led.Gold);

            Object.DestroyImmediate(heroGo);
            Object.DestroyImmediate(ledGo);
            HeroInventorySystem.ClearInstanceForTests();
        }
    }
}
