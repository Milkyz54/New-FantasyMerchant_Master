using System.Collections;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// The floor is set to burn 4 HP a second and took 50: each physics step was rounded up to a whole
    /// point. A full hero died in under three seconds. Needs running physics, so PlayMode.
    /// </summary>
    public sealed class HazardFloorRatePlayModeTests
    {
        private const string Robe = "AR-MC03";

        private GameObject hero;
        private GameObject leftTile;
        private GameObject rightTile;

        [SetUp]
        public void SetUp()
        {
            EquipmentDefenseDamageBridge.IgnoreWornGearForTests = true;
            hero = new GameObject("__HazardTest_Hero") { tag = "Player" };
            hero.transform.position = new Vector3(500f, 500f, 0f);
            Rigidbody2D body = hero.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.sleepMode = RigidbodySleepMode2D.NeverSleep;
            hero.AddComponent<BoxCollider2D>();
            PlayerStats stats = hero.AddComponent<PlayerStats>();
            stats.ApplyBaseVitals(1000f, 125f);
            PlayerStats.SetRuntimeInstance(stats);
        }

        [TearDown]
        public void TearDown()
        {
            EquipmentDefenseDamageBridge.IgnoreWornGearForTests = false;
            EquipmentSystem.Instance?.ApplyPersistenceEquippedState(null, null);
            EquipmentDurabilityStore.ClearForTests();
            Object.DestroyImmediate(hero);
            Object.DestroyImmediate(leftTile);
            Object.DestroyImmediate(rightTile);
        }

        [UnityTest]
        public IEnumerator StandingAcrossTwoTiles_BurnsFourASecond_AndDoesNotWearArmor()
        {
            PlayerStats stats = hero.GetComponent<PlayerStats>();
            EquipmentSystem.Instance.ApplyPersistenceEquippedState(null, Robe);
            EquipmentDurabilityStore.RestoreToMax(Robe);
            leftTile = Tile(-0.4f);
            rightTile = Tile(0.4f);
            yield return new WaitForFixedUpdate();

            int before = stats.CurrentHp;
            for (int step = 0; step < 100; step++)
            {
                yield return new WaitForFixedUpdate();
            }

            Assert.That(before - stats.CurrentHp, Is.InRange(7, 9), "Two seconds at 4 a second.");
            Assert.AreEqual(100, EquipmentDurabilityStore.GetCurrent(Robe), "A burning floor is not an attack.");
        }

        private GameObject Tile(float offset)
        {
            GameObject tile = new GameObject("__HazardTest_Tile");
            tile.transform.position = hero.transform.position + new Vector3(offset, 0f, 0f);
            tile.AddComponent<BoxCollider2D>().isTrigger = true;
            tile.AddComponent<DungeonFloorHazardTile>();
            return tile;
        }
    }
}
