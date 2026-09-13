using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>[5a] §FE-8: TL001 deprecated · recipe removed · save migration.</summary>
    public sealed class FarmEquipmentFe8DeprecatedTl001Tests
    {
        [SetUp]
        public void SetUp()
        {
            FoodCraftRecipeSystem.ClearInstanceForTests();
            ItemDatabase.EnsureLoaded();
            PlayerPrefs.DeleteKey(HeroInventorySaveBridge.PlayerPrefsKey);
        }

        [TearDown]
        public void TearDown()
        {
            FoodCraftRecipeSystem.ClearInstanceForTests();
            HeroInventorySystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            PlayerPrefs.DeleteKey(HeroInventorySaveBridge.PlayerPrefsKey);
        }

        [Test]
        public void Fe8_ItemDb_MarksAutoWateringCanDeprecated()
        {
            Assert.IsTrue(ItemDatabase.TryGetItem("AutoWateringCan", out ItemDbEntry entry));
            Assert.AreEqual("TL001", entry.docId);
            StringAssert.Contains("[Deprecated]", entry.nameEn);
        }

        [Test]
        public void Fe8_AutoWateringCan_NotInMaterialShop()
        {
            var shop = new List<ItemDbEntry>();
            ItemDatabase.CollectNpcMerchantShopInventory(NpcMerchantShopKind.MaterialShop, shop);
            for (int i = 0; i < shop.Count; i++)
            {
                Assert.AreNotEqual("AutoWateringCan", shop[i].id);
            }
        }

        [Test]
        public void Fe8_T01_AutoWater_RecipeRemoved()
        {
            var host = new GameObject("FoodCraftHost");
            host.AddComponent<FoodCraftRecipeSystem>().RegisterInstanceForEditModeTests();
            Assert.IsFalse(FoodCraftRecipeLookupBridge.TryGetRecipe("T01_AutoWater", out _));
            Object.DestroyImmediate(host);
        }

        [Test]
        public void Fe8_SaveMigrate_ReplacesAutoWaterInHeroBagJson()
        {
            string json = "{\"schemaVersion\":2,\"heroBags\":[{\"heroId\":\"HERO_FALLBACK\",\"itemIds\":[\"AutoWateringCan\",\"Salt\"],\"quantities\":[2,1],\"upgradeTiers\":[0,0]}],\"wardrobeItemIds\":[],\"wardrobeQuantities\":[]}";
            PlayerPrefs.SetString(HeroInventorySaveBridge.PlayerPrefsKey, json);
            PlayerPrefs.Save();

            FarmEquipmentAutoWateringCanSaveMigrateBridge.RunBeforeLoad();

            string migrated = PlayerPrefs.GetString(HeroInventorySaveBridge.PlayerPrefsKey, string.Empty);
            StringAssert.Contains("WateringCan", migrated);
            StringAssert.DoesNotContain("AutoWateringCan", migrated);
        }

        [Test]
        public void Fe8_RuntimeMigrate_ReplacesAutoWaterInHeroBag()
        {
            var host = new GameObject("HeroInvHost");
            host.AddComponent<HeroInventorySystem>().RegisterInstanceForEditModeTests();
            HeroInventorySystem inv = HeroInventorySystem.Instance;
            inv.EnsureDefaultBagsForRoster();
            const string heroId = "HERO_FALLBACK";
            Assert.IsTrue(inv.TryAddItem(heroId, "AutoWateringCan", 1));

            FarmEquipmentAutoWateringCanSaveMigrateBridge.MigrateRuntimeIfNeeded();

            Assert.AreEqual(0, inv.CountItem(heroId, "AutoWateringCan"));
            Assert.AreEqual(1, inv.CountItem(heroId, "WateringCan"));
            Object.DestroyImmediate(host);
        }
    }
}
