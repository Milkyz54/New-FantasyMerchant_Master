using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DungeonItemPickupHeroBagBridgeTests
    {
        private const string PickupItemWhenFull = "Water";

        private GameObject _host;

        [SetUp]
        public void SetUp()
        {
            ItemDatabase.EnsureLoaded();
            HeroInventorySystem.ClearInstanceForTests();
            _host = new GameObject("DungeonPickupBagHost");
            _host.AddComponent<HeroInventorySystem>().RegisterInstanceForEditModeTests();
        }

        [TearDown]
        public void TearDown()
        {
            HeroInventorySystem.ClearInstanceForTests();
            Object.DestroyImmediate(_host);
        }

        [Test]
        public void CanCollect_ReturnsFalse_WhenBagHasNoRoom()
        {
            string heroId = HeroProgressionRules.MerchantHeroId;
            FillBag(heroId);

            Assert.IsFalse(DungeonItemPickupHeroBagBridge.CanCollectToActiveHeroBag(PickupItemWhenFull, 1));
        }

        [Test]
        public void TryCollect_ReturnsFalse_WhenBagFull()
        {
            string heroId = HeroProgressionRules.MerchantHeroId;
            FillBag(heroId);

            Assert.IsFalse(DungeonItemPickupHeroBagBridge.TryCollectToActiveHeroBag(PickupItemWhenFull, 1));
        }

        private static void FillBag(string heroId)
        {
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            string[] fillers =
            {
                "Salt", "Tomato", "Cucumber", "RedBean", "Grape", "Lettuce", "Apple", "Chili",
                "BellPepper", "Milk", "ChickenMeat", "Pork", "FishMeat", "Honey", "WoodLog", "IronOre",
                "SteelBar", "Crystal", "BrassGear", "SilverOre", "StoneOre", "MT009"
            };

            for (int i = 0; i < fillers.Length; i++)
            {
                hero.TryAddItem(heroId, fillers[i], 1);
            }
        }
    }
}
