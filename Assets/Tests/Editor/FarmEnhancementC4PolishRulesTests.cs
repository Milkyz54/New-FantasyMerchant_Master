using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FarmEnhancementC4PolishRulesTests
    {
        private GameObject merchantGo;
        private GameObject heroGo;

        [SetUp]
        public void SetUp()
        {
            ItemDatabase.EnsureLoaded();
            HeroInventorySystem.ClearInstanceForTests();

            merchantGo = new GameObject("MerchantInv");
            merchantGo.AddComponent<InventorySystem>().Initialize();

            heroGo = new GameObject("HeroInv");
            heroGo.AddComponent<HeroInventorySystem>().RegisterInstanceForEditModeTests();
        }

        [TearDown]
        public void TearDown()
        {
            HeroInventorySystem.ClearInstanceForTests();
            if (merchantGo != null)
            {
                Object.DestroyImmediate(merchantGo);
            }

            if (heroGo != null)
            {
                Object.DestroyImmediate(heroGo);
            }
        }

        [Test]
        public void WarehouseStorageTransfer_MovesOneStackToHeroBag()
        {
            InventorySystem merchant = InventorySystem.Instance;
            merchant.AddItem("Honey", 4);

            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            bool ok = WarehouseStorageTransferBridge.TryWithdrawOneToHeroBag("Honey", out string msg);

            Assert.IsTrue(ok);
            StringAssert.Contains("Honey", msg);
            Assert.AreEqual(3, merchant.GetCount("Honey"));
            Assert.AreEqual(1, heroInv.CountItem(HeroProgressionRules.MerchantHeroId, "Honey"));
        }

        [Test]
        public void NpcShopLivestockSanitize_ClearsMerchantLivestockCopy()
        {
            InventorySystem merchant = InventorySystem.Instance;
            merchant.AddItem("AN002", 2);

            NpcShopLivestockMerchantSanitizeRules.ClearMerchantLivestockCopy("AN002");

            Assert.AreEqual(0, merchant.GetCount("AN002"));
        }

        [Test]
        public void AnimalFarmRemoveToHeroBag_ReturnsLivestockToHero()
        {
            Assert.IsTrue(AnimalFarmRemoveToHeroBagBridge.TryReturnRemovedAnimal("AN002"));
            Assert.AreEqual(1, HeroInventorySystem.Instance.CountItem(HeroProgressionRules.MerchantHeroId, "AN002"));
        }
        [Test]
        public void DailySummaryVisibilityBridge_TracksOpenState()
        {
            DailySummaryPanelVisibilityBridge.SetOpen(true);
            Assert.IsTrue(DailySummaryPanelVisibilityBridge.IsOpen);
            DailySummaryPanelVisibilityBridge.SetOpen(false);
            Assert.IsFalse(DailySummaryPanelVisibilityBridge.IsOpen);
        }
    }
}
