using System.Collections.Generic;
using System.Reflection;
using FantasyMerchant.Combat;
using FantasyMerchant.Combat.BossHeart;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Player;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// The hero of the next scene is another object that starts at 10 attack. Measured in the real scenes
    /// 2026-12-19: a worn +3 sword read "ATK 42" on the Q panel and did nothing in the dungeon, and taking
    /// it off there left the hero at 0.
    /// </summary>
    public sealed class PlayerPowerScenePersistV9Tests
    {
        private const string Sword = "WP-MC04";
        private const string Robe = "AR-MC03";
        private const float BareHands = 10f;
        private const float SwordPlusThree = 52f;
        private const float SwordPlusFour = 58f;

        private readonly List<GameObject> made = new List<GameObject>();
        private PlayerStats previousHero;
        private EquipmentSystem previousGear;
        private KappaBuffSystem previousKappa;
        private EquipmentSystem gear;

        [SetUp]
        public void SetUp()
        {
            previousHero = PlayerStats.Instance;
            previousGear = EquipmentSystem.Instance;
            previousKappa = KappaBuffSystem.Instance;
            EquipmentUpgradeTierStore.ClearForTests();
            EquipmentUpgradeCombatBonusBridge.ResetForTests();
            Publish(typeof(KappaBuffSystem), null);

            gear = Make("Gear").AddComponent<EquipmentSystem>();
            Publish(typeof(EquipmentSystem), gear);
            EquipmentUpgradeCombatBonusBridge.EnsureSubscribed();
            PlayerPowerScenePersistBridge.SetPoweredHeroForTests(ArriveIn("Main"));
        }

        [TearDown]
        public void TearDown()
        {
            EquipmentUpgradeCombatBonusBridge.ResetForTests();
            EquipmentUpgradeTierStore.ClearForTests();
            PlayerPowerScenePersistBridge.SetPoweredHeroForTests(null);
            foreach (GameObject go in made)
            {
                Object.DestroyImmediate(go);
            }

            made.Clear();
            Publish(typeof(PlayerStats), previousHero);
            Publish(typeof(EquipmentSystem), previousGear);
            Publish(typeof(KappaBuffSystem), previousKappa);
        }

        [Test]
        public void WornSwordAndRobe_WorkInTheNextScene()
        {
            WearUpgradedSwordAndRobe();
            Assert.AreEqual(SwordPlusThree, PlayerStats.Instance.Attack, 0.001f, "Test setup failed to wear the sword.");
            int defense = Defense(PlayerStats.Instance);

            PlayerStats next = ArriveIn("Dungeon");
            PlayerPowerScenePersistBridge.CarryOverToCurrentHero();

            Assert.AreEqual(SwordPlusThree, next.Attack, 0.001f, "The sword is worn but does nothing in the dungeon.");
            Assert.AreEqual(defense, Defense(next), "The robe is worn but does nothing in the dungeon.");
        }

        [Test]
        public void TakingTheSwordOffInTheNextScene_LeavesBareHands_NotZero()
        {
            WearUpgradedSwordAndRobe();
            PlayerStats next = ArriveIn("Dungeon");
            PlayerPowerScenePersistBridge.CarryOverToCurrentHero();

            gear.ReleaseEquippedSlot(EquipmentSlot.Weapon);
            gear.ReleaseEquippedSlot(EquipmentSlot.Armor);

            Assert.AreEqual(BareHands, next.Attack, 0.001f);
            Assert.AreEqual(0, Defense(next));
        }

        [Test]
        public void UpgradingInTheNextScene_AddsOnlyTheDifference()
        {
            WearUpgradedSwordAndRobe();
            PlayerStats next = ArriveIn("CityIndoor");
            PlayerPowerScenePersistBridge.CarryOverToCurrentHero();

            EquipmentUpgradeTierStore.SetTier(Sword, 4);
            EquipmentUpgradeCombatBonusBridge.SyncEquippedTierBonuses();

            Assert.AreEqual(SwordPlusFour, next.Attack, 0.001f);
        }

        [Test]
        public void TheSameHero_IsNeverGivenItTwice()
        {
            WearUpgradedSwordAndRobe();
            PlayerPowerScenePersistBridge.CarryOverToCurrentHero();
            Assert.AreEqual(SwordPlusThree, PlayerStats.Instance.Attack, 0.001f, "The hero that put the sword on got it again.");

            PlayerStats next = ArriveIn("Dungeon");
            PlayerPowerScenePersistBridge.CarryOverToCurrentHero();
            PlayerPowerScenePersistBridge.CarryOverToCurrentHero();

            Assert.AreEqual(SwordPlusThree, next.Attack, 0.001f);
        }

        [Test]
        public void NothingWorn_NothingAdded()
        {
            PlayerStats next = ArriveIn("Dungeon");
            PlayerPowerScenePersistBridge.CarryOverToCurrentHero();

            Assert.AreEqual(BareHands, next.Attack, 0.001f);
        }

        /// <summary>The upgrade's share was remembered by amount only and taken back from a hero that never had it.</summary>
        [Test]
        public void UpgradeBonus_IsNotTakenFromAHeroThatNeverHadIt()
        {
            WearUpgradedSwordAndRobe();
            PlayerStats next = ArriveIn("Dungeon");

            EquipmentUpgradeTierStore.ClearForTests();
            EquipmentUpgradeCombatBonusBridge.SyncEquippedTierBonuses();

            Assert.AreEqual(BareHands, next.Attack, 0.001f);
        }

        [Test]
        public void FirstBossHeart_StillGivesThirtyPercentInTheNextScene()
        {
            BossHeartManager hearts = Make("Hearts").AddComponent<BossHeartManager>();
            hearts.RestoreState(null, null, true, 30, PlayerStats.Instance);
            Assert.AreEqual(13f, PlayerStats.Instance.Attack, 0.001f, "Test setup failed to give the boost.");

            PlayerStats next = ArriveIn("Dungeon");
            PlayerPowerScenePersistBridge.CarryOverToCurrentHero();

            Assert.AreEqual(13f, next.Attack, 0.001f);
        }

        private void WearUpgradedSwordAndRobe()
        {
            EquipmentUpgradeTierStore.SetTier(Sword, 3);
            EquipmentUpgradeTierStore.SetTier(Robe, 2);
            gear.ApplyPersistenceEquippedState(Sword, Robe);
            EquipmentUpgradeCombatBonusBridge.SyncEquippedTierBonuses();
        }

        private PlayerStats ArriveIn(string scene)
        {
            PlayerStats hero = Make("Hero_" + scene).AddComponent<PlayerStats>();
            Publish(typeof(PlayerStats), hero);
            return hero;
        }

        private GameObject Make(string name)
        {
            GameObject go = new GameObject("__PowerPersistTest_" + name);
            made.Add(go);
            return go;
        }

        private static int Defense(PlayerStats hero)
        {
            return (int)typeof(PlayerStats)
                .GetField("_equipmentDefenseBonus", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(hero);
        }

        private static void SetField(object target, string name, object value)
        {
            FieldInfo field = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, "Missing field " + name);
            field.SetValue(target, value);
        }

        private static void Publish(System.Type type, object value)
        {
            type.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                .SetValue(null, value);
        }
    }
}
