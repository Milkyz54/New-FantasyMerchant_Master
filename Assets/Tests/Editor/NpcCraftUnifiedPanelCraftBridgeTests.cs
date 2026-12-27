using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.Tests.Editor;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class NpcCraftUnifiedPanelCraftBridgeTests
    {
        private GameObject _host;

        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.ResetForTests();
            HeroInventorySystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            FoodCraftRecipeSystem.ClearInstanceForTests();
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();

            _host = new GameObject("CraftBridgeHost");
            _host.AddComponent<FoodCraftRecipeSystem>().RegisterInstanceForEditModeTests();
            _host.AddComponent<HeroInventorySystem>().RegisterInstanceForEditModeTests();
            _host.AddComponent<WardrobeSystem>().RegisterInstanceForEditModeTests();
            InventorySystem inv = _host.AddComponent<InventorySystem>();
            inv.Initialize();
        }

        [TearDown]
        public void TearDown()
        {
            HeroInventorySystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            FoodCraftRecipeSystem.ClearInstanceForTests();
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();
            Object.DestroyImmediate(_host);
        }

        [Test]
        public void TryCraftRecipe_SteelSword_FromHeroBagMaterials_DepositsHeroBag()
        {
            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            Assert.IsTrue(hero.TryAddItem(heroId, "SteelBar", 2));
            Assert.IsTrue(hero.TryAddItem(heroId, "WoodLog", 1));

            Assert.IsTrue(
                NpcCraftUnifiedPanelCraftBridge.TryCraftRecipe("W01_SteelSword", out string message),
                message);
            Assert.IsTrue(message.Contains("hero bag", System.StringComparison.OrdinalIgnoreCase));
            Assert.AreEqual(1, hero.CountItem(heroId, "SteelSword"));
        }

        [Test]
        public void CraftCannotWrapAnExistingStackInEitherStore()
        {
            string id = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            var hero = HeroInventorySystem.Instance;
            Assert.IsTrue(hero.TryAddItem(id, "SteelSword", int.MaxValue));
            Assert.IsTrue(WardrobeSystem.Instance.TryDeposit("SteelSword", int.MaxValue));
            Assert.IsTrue(hero.TryAddItem(id, "SteelBar", 2));
            Assert.IsTrue(hero.TryAddItem(id, "WoodLog", 1));
            Assert.IsFalse(NpcCraftUnifiedPanelCraftBridge.TryCraftRecipe("W01_SteelSword", out _));
            Assert.AreEqual(2, hero.CountItem(id, "SteelBar"));
            Assert.AreEqual(1, hero.CountItem(id, "WoodLog"));
            Assert.AreEqual(int.MaxValue, hero.CountItem(id, "SteelSword"));
            Assert.AreEqual(int.MaxValue, WardrobeSystem.Instance.GetSlotsReadOnly()[0].quantity);
        }

        [Test]
        public void FailedDeliveryRestoresMaterialsInBothStores()
        {
            string id = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            var hero = HeroInventorySystem.Instance;
            var bag = new HeroItemSlot[HeroInventoryRules.SlotsPerHero];
            for (int i = 0; i < bag.Length; i++) bag[i] = new HeroItemSlot { itemId = "Apple", quantity = 1 };
            bag[0] = new HeroItemSlot { itemId = "SteelBar", quantity = 3 };
            hero.ApplyBagSnapshot(id, bag);
            var stock = _host.GetComponent<InventorySystem>();
            stock.AddItem("WoodLog", 1);
            Object.DestroyImmediate(_host.GetComponent<WardrobeSystem>());
            WardrobeSystem.ClearInstanceForTests();
            Assert.IsTrue(NpcCraftUnifiedPanelCraftBridge.CanCraftRecipe("W01_SteelSword"));
            Assert.IsFalse(NpcCraftUnifiedPanelCraftBridge.TryCraftRecipe("W01_SteelSword", out _));
            Assert.AreEqual(3, hero.CountItem(id, "SteelBar"));
            Assert.AreEqual(1, stock.GetCount("WoodLog"));
            Assert.AreEqual(0, hero.CountItem(id, "SteelSword"));
        }

        private const string Scissors = "CRAFT_GoldenScissors";

        private static string GiveOres()
        {
            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(heroId, "IronOre", 2));
            Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(heroId, "SilverOre", 3));
            Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(heroId, "Crystal", 1));
            return heroId;
        }

        // Bosses give HEART_T1-3 and nothing gives the old "BossHeart" any more, which is the name the recipe still uses.
        [TestCase("HEART_T1")]
        [TestCase("HEART_T2")]
        [TestCase("HEART_T3")]
        [TestCase("BossHeart")]
        public void GoldenScissors_AreMadeWithAnyHeart_AndLandInTheBag(string heart)
        {
            string heroId = GiveOres();
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            Assert.IsFalse(NpcCraftUnifiedPanelCraftBridge.CanCraftRecipe(Scissors), "not without a heart");
            Assert.IsFalse(NpcCraftUnifiedPanelCraftBridge.TryCraftRecipe(Scissors, out _));
            Assert.AreEqual(3, hero.CountItem(heroId, "SilverOre"), "a refusal costs nothing");

            Assert.IsTrue(hero.TryAddItem(heroId, heart, 1));
            Assert.IsTrue(NpcCraftUnifiedPanelCraftBridge.TryCraftRecipe(Scissors, out string message), message);
            Assert.AreEqual(1, hero.CountItem(heroId, "GoldenScissors"));
            foreach (string spent in new[] { heart, "IronOre", "SilverOre", "Crystal" }) Assert.AreEqual(0, hero.CountItem(heroId, spent), spent);
        }

        [Test]
        public void GoldenScissors_SpendTheLowestHeart_WhereverItLies()
        {
            string heroId = GiveOres();
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            InventorySystem stash = _host.GetComponent<InventorySystem>();
            Assert.IsTrue(hero.TryAddItem(heroId, "HEART_T3", 1));
            stash.AddItem("HEART_T1", 1);
            Assert.AreEqual(2, NpcCraftUnifiedPanelCraftBridge.CountItemForExternalCraft("BossHeart"));

            Assert.IsTrue(NpcCraftUnifiedPanelCraftBridge.TryCraftRecipe(Scissors, out string message), message);
            Assert.AreEqual(1, hero.CountItem(heroId, "HEART_T3"), "the rare heart was spent");
            Assert.AreEqual(0, stash.GetCount("HEART_T1"));
        }

        /// <summary>Scissors in the merchant's stash cut nothing, so a full bag is said before anything is spent.</summary>
        [Test]
        public void GoldenScissors_NeedRoomInTheBag()
        {
            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            InventorySystem stash = _host.GetComponent<InventorySystem>();
            stash.AddItem("HEART_T1", 1);
            stash.AddItem("IronOre", 2);
            stash.AddItem("SilverOre", 3);
            stash.AddItem("Crystal", 1);
            ItemDatabase.EnsureLoaded();
            foreach (string filler in new[] { "Tomato", "Salt", "WoodLog", "Pork", "Milk", "Honey", "ChickenEgg", "SteelBar", "StoneOre", "Clay", "Grass", "Carrot", "Corn", "Cabbage", "Potato", "Pumpkin", "Strawberry", "Chili", "Garlic", "Onion", "Rice", "Wheat", "CommonFish", "SalmonMeat", "TomatoSeed", "CarrotSeed", "CornSeed", "CabbageSeed", "RareAxe", "RareHoe", "RareShovel", "RareSickle", "RareWood", "Bone", "Leather", "SlimeGel", "Wool", "GrilledPork", "GrilledFish", "GrilledChicken", "BoneSoup", "GardenSalad", "FishSalad", "ChickenSalad", "HoneyToast", "DeerMeat", "WinterMushroom" })
                if (HeroInventoryBagSpaceRules.CanFit(heroId, "GoldenScissors", 1)) hero.TryAddItem(heroId, filler, 1);
            Assert.IsFalse(HeroInventoryBagSpaceRules.CanFit(heroId, "GoldenScissors", 1), "the bag should be full for this test");

            Assert.IsFalse(NpcCraftUnifiedPanelCraftBridge.TryCraftRecipe(Scissors, out string message));
            StringAssert.Contains("full", message);
            Assert.AreEqual(1, stash.GetCount("HEART_T1"));
            Assert.AreEqual(0, stash.GetCount("GoldenScissors"));
        }
    }
}
