using System.Reflection;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Inventory;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>A sword at durability 0 went on hitting as hard as a new one, so nothing ever needed repair.</summary>
    public sealed class BrokenWeaponV9Tests
    {
        private const string Sword = "WP-MC04";
        private const float BareHands = 10f;
        private const float SwordPlusThree = 52f;

        private GameObject host;
        private PlayerStats hero;
        private PlayerStats previousHero;
        private EquipmentSystem gear;

        [SetUp]
        public void SetUp()
        {
            previousHero = PlayerStats.Instance;
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();
            HeroInventorySystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            EquipmentUpgradeTierStore.ClearForTests();
            EquipmentDurabilityStore.ClearForTests();
            EquipmentUpgradeCombatBonusBridge.ResetForTests();
            EquipmentDefenseDamageBridge.IgnoreWornGearForTests = true;

            host = new GameObject("__BrokenWeaponTest");
            EquipmentIntegrationTestHost.AddEquipmentSystem(host);
            gear = EquipmentSystem.Instance;
            hero = host.AddComponent<PlayerStats>();
            PlayerStats.SetRuntimeInstance(hero);
            EquipmentUpgradeTierStore.SetTier(Sword, 3);
            gear.ApplyPersistenceEquippedState(Sword, null);
            EquipmentUpgradeCombatBonusBridge.SyncEquippedTierBonuses();
            Assert.AreEqual(SwordPlusThree, hero.Attack, 0.001f, "Test setup failed to wear the sword.");
        }

        [TearDown]
        public void TearDown()
        {
            EquipmentDefenseDamageBridge.ResetForTests();
            EquipmentUpgradeCombatBonusBridge.ResetForTests();
            EquipmentUpgradeTierStore.ClearForTests();
            EquipmentDurabilityStore.ClearForTests();
            HeroInventorySystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            FoodCraftRecipeSystem.ClearInstanceForTests();
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();
            Object.DestroyImmediate(host);
            typeof(PlayerStats).GetProperty("Instance", BindingFlags.Static | BindingFlags.Public)
                .SetValue(null, previousHero);
        }

        [Test]
        public void TheLastHitBreaksIt_AndItIsBareHandsFromThere()
        {
            EquipmentDurabilityStore.SetCurrent(Sword, 1);
            Assert.AreEqual(SwordPlusThree, hero.Attack, 0.001f, "One point left is not broken.");

            EquipmentDurabilityCombatWearBridge.ApplyWeaponAttackWear();

            Assert.AreEqual(BareHands, hero.Attack, 0.001f);
            Assert.That(EquipmentCharacterPanelStatsBridge.BuildSummaryBlock(), Does.Contain("ATK 0"));
        }

        [Test]
        public void Repairing_GivesAllOfItBack()
        {
            EquipmentDurabilityStore.SetCurrent(Sword, 0);
            EquipmentDurabilityStore.RestoreToMax(Sword);

            Assert.AreEqual(SwordPlusThree, hero.Attack, 0.001f);
            Assert.That(EquipmentCharacterPanelStatsBridge.BuildSummaryBlock(), Does.Contain("ATK 42"));
        }

        [Test]
        public void TakingABrokenSwordOff_LeavesBareHands_AndPuttingItOnStaysBroken()
        {
            EquipmentDurabilityStore.SetCurrent(Sword, 0);
            gear.ReleaseEquippedSlot(EquipmentSlot.Weapon);
            EquipmentUpgradeCombatBonusBridge.SyncEquippedTierBonuses();
            Assert.AreEqual(BareHands, hero.Attack, 0.001f);

            gear.ApplyPersistenceEquippedState(Sword, null);
            EquipmentUpgradeCombatBonusBridge.SyncEquippedTierBonuses();
            Assert.AreEqual(BareHands, hero.Attack, 0.001f);
        }

        [Test]
        public void ABrokenSwordInTheBag_DoesNotWeakenTheOneInHand()
        {
            EquipmentDurabilityStore.SetCurrent("SteelSword", 0);
            Assert.AreEqual(SwordPlusThree, hero.Attack, 0.001f);
        }

        /// <summary>Wear is kept per kind of item, so a new one came off the bench as broken as the last.</summary>
        [Test]
        public void ANewlyCraftedSteelSword_IsNotBroken()
        {
            FoodCraftRecipeSystem.ClearInstanceForTests();
            host.AddComponent<FoodCraftRecipeSystem>().RegisterInstanceForEditModeTests();
            host.AddComponent<HeroInventorySystem>().RegisterInstanceForEditModeTests();
            host.AddComponent<WardrobeSystem>().RegisterInstanceForEditModeTests();
            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            HeroInventorySystem.Instance.TryAddItem(heroId, "SteelBar", 2);
            HeroInventorySystem.Instance.TryAddItem(heroId, "WoodLog", 1);
            EquipmentDurabilityStore.SetCurrent("SteelSword", 0);

            Assert.IsTrue(NpcCraftUnifiedPanelCraftBridge.TryCraftRecipe("W01_SteelSword", out string message), message);

            Assert.AreEqual(100, EquipmentDurabilityStore.GetCurrent("SteelSword"));
        }

        [Test]
        public void TheQPanel_SaysItIsBroken()
        {
            RectTransform rows = new GameObject("Rows", typeof(RectTransform)).GetComponent<RectTransform>();
            rows.SetParent(host.transform, false);
            EquipmentDurabilityStore.SetCurrent(Sword, 0);

            EquipmentCharacterPanelEquippedDurabilityBridge.Rebuild(rows, null);

            string title = rows.Find("DurabilityRow_Weapon/Title").GetComponent<Text>().text;
            Assert.That(title, Does.Contain("BROKEN"));
        }
    }
}
