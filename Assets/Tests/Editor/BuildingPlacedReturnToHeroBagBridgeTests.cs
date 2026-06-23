using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class BuildingPlacedReturnToHeroBagBridgeTests
    {
        private GameObject heroHost;

        [TearDown]
        public void TearDown()
        {
            HeroInventorySystem.ClearInstanceForTests();
            if (heroHost != null)
            {
                Object.DestroyImmediate(heroHost);
            }
        }

        [Test]
        public void TryGrantReturnedBuilding_AddsToActiveHeroBag()
        {
            heroHost = new GameObject("HeroInventoryReturnTest");
            HeroInventorySystem inv = heroHost.AddComponent<HeroInventorySystem>();
            inv.RegisterInstanceForEditModeTests();

            BuildingDataCatalog.EnsureLoaded();
            Assert.IsTrue(BuildingPlacedReturnToHeroBagBridge.TryGrantReturnedBuilding("AM003"));
            Assert.AreEqual(1, inv.CountItem(HeroProgressionRules.MerchantHeroId, "AM003"));
        }
    }
}
