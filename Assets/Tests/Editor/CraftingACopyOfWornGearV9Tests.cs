using System.Linq;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// The upgrade level is kept by item name. Crafting a second Merchant Staff while a +3 one was in the hand set the
    /// name back to +0, and the hand lost the 350 gold of upgrades (found in the real scene on 2026-12-20).
    /// </summary>
    public sealed class CraftingACopyOfWornGearV9Tests
    {
        private const string Staff = "WP-MC01", Recipe = "WC_WP_MC01";
        private GameObject _host;
        private string _hero;

        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.ResetForTests();
            EquipmentUpgradeTierStore.ClearForTests();
            EquipmentDurabilityStore.ClearForTests();
            WardrobeSystem.ClearInstanceForTests();
            HeroInventorySystem.ClearInstanceForTests();
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();

            _host = new GameObject("CraftCopyHost");
            EquipmentIntegrationTestHost.AddEquipmentSystem(_host);
            _host.AddComponent<HeroInventorySystem>().RegisterInstanceForEditModeTests();
            EquipmentIntegrationTestHost.AddMerchantInventory(_host);
            _host.AddComponent<WardrobeSystem>().RegisterInstanceForEditModeTests();
            ItemDatabase.EnsureLoaded();
            _hero = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
        }

        [TearDown]
        public void TearDown()
        {
            if (EquipmentSystem.Instance != null && !string.IsNullOrWhiteSpace(EquipmentSystem.Instance.EquippedWeaponId))
            {
                EquipmentHeroBagEquipBridge.TryUnequipToHeroBag(EquipmentSlot.Weapon, out _);
            }

            EquipmentUpgradeTierStore.ClearForTests();
            EquipmentDurabilityStore.ClearForTests();
            WardrobeSystem.ClearInstanceForTests();
            HeroInventorySystem.ClearInstanceForTests();
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();
            Object.DestroyImmediate(_host);
        }

        [Test]
        public void CraftingACopy_KeepsTheUpgradeOfThePieceInTheHand()
        {
            HeroInventorySystem bag = HeroInventorySystem.Instance;
            Assert.IsTrue(bag.TryAddItem(_hero, Staff, 1, 3));
            Assert.IsTrue(HeroFiveSlotEquipBridge.TryEquipFromHeroBag(Staff, 3, out string worn), worn);
            Assert.AreEqual(3, EquipmentUpgradeTierStore.GetTier(Staff));

            Assert.IsTrue(bag.TryAddItem(_hero, "WoodLog", 2));
            Assert.IsTrue(NpcCraftWeaponCraftByHeroCraftBridge.TryCraftRecipe(Recipe, out string crafted), crafted);

            Assert.AreEqual(3, EquipmentUpgradeTierStore.GetTier(Staff), "the staff in the hand is still +3");
            Assert.AreEqual(0, HeroInventoryGearTierStackRules.GetSlotTier(bag.GetBagReadOnly(_hero).First(s => s.itemId == Staff)),
                "the new one is +0");

            Assert.IsTrue(EquipmentHeroBagEquipBridge.TryUnequipToHeroBag(EquipmentSlot.Weapon, out _));
            int[] tiers = bag.GetBagReadOnly(_hero).Where(s => s.itemId == Staff)
                .Select(s => HeroInventoryGearTierStackRules.GetSlotTier(s)).OrderBy(t => t).ToArray();
            CollectionAssert.AreEqual(new[] { 0, 3 }, tiers, "taken off, the +3 goes back to the bag beside the new +0");
        }

        [Test]
        public void CraftingAPieceNobodyWears_StillStartsItAtPlusZero()
        {
            EquipmentUpgradeTierStore.SetTier(Staff, 2);
            Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(_hero, "WoodLog", 2));
            Assert.IsTrue(NpcCraftWeaponCraftByHeroCraftBridge.TryCraftRecipe(Recipe, out string crafted), crafted);
            Assert.AreEqual(0, EquipmentUpgradeTierStore.GetTier(Staff));
        }
    }
}
