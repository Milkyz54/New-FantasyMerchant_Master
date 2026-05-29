using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class TrashPanelHeroBagBridgeTests
    {
        private const string TestItemId = "IronOre";

        private GameObject heroInvGo;

        [SetUp]
        public void SetUp()
        {
            ItemDatabase.EnsureLoaded();
            HeroInventorySystem.ClearInstanceForTests();
            heroInvGo = new GameObject("HeroInventorySystem");
            HeroInventorySystem heroInv = heroInvGo.AddComponent<HeroInventorySystem>();
            heroInv.RegisterInstanceForEditModeTests();
        }

        [TearDown]
        public void TearDown()
        {
            HeroInventorySystem.ClearInstanceForTests();
            if (heroInvGo != null)
            {
                Object.DestroyImmediate(heroInvGo);
            }
        }

        [Test]
        public void TryDiscard_RemovesFromActiveHeroBag()
        {
            string heroId = HeroProgressionRules.MerchantHeroId;
            Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(heroId, TestItemId, 4));

            bool ok = TrashPanelHeroBagBridge.TryDiscard(TestItemId, 2);

            Assert.IsTrue(ok);
            Assert.AreEqual(2, HeroInventorySystem.Instance.CountItem(heroId, TestItemId));
        }

        [Test]
        public void CaptureAggregatedRows_SumsDuplicateStacks()
        {
            string heroId = HeroProgressionRules.MerchantHeroId;
            Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(heroId, TestItemId, 2));
            Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(heroId, TestItemId, 3));

            TrashPanelHeroBagBridge.TrashBagRow[] rows = TrashPanelHeroBagBridge.CaptureAggregatedRows();

            Assert.AreEqual(1, rows.Length);
            Assert.AreEqual(5, rows[0].Quantity);
        }
    }
}
