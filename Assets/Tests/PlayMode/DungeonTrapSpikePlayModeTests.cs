using System.Collections;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Equipment;
using FantasyMerchant.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>The spikes were a picture on the floor. Owner decision 2026-12-19: floor number × 3 HP a step.</summary>
    public sealed class DungeonTrapSpikePlayModeTests
    {
        private static readonly Vector3 FarAway = new Vector3(500f, 500f, 0f);

        private GameObject hero;
        private Rigidbody2D body;
        private PlayerStats stats;

        [SetUp]
        public void SetUp()
        {
            EquipmentDefenseDamageBridge.IgnoreWornGearForTests = true;

            // The death tests leave a hold on the bed that waits for the next hero and pulls this one to it.
            FantasyMerchant.Map.ZoneWarpReturnLateApplyBridge.ClearPending();
            hero = new GameObject("__TrapTest_Hero") { tag = "Player" };
            hero.transform.position = FarAway;
            body = hero.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.sleepMode = RigidbodySleepMode2D.NeverSleep;
            hero.AddComponent<BoxCollider2D>().size = new Vector2(0.5f, 0.5f);
            stats = hero.AddComponent<PlayerStats>();
            stats.ApplyBaseVitals(1000f, 125f);
            PlayerStats.SetRuntimeInstance(stats);
        }

        [TearDown]
        public void TearDown()
        {
            EquipmentDefenseDamageBridge.IgnoreWornGearForTests = false;
            Object.DestroyImmediate(hero);
            GameObject root = GameObject.Find(DungeonFloorAsciiLayoutRules.LayoutRootName);
            if (root != null)
            {
                Object.DestroyImmediate(root);
            }
        }

        [UnityTest]
        public IEnumerator EveryFloorsSpikes_HurtByThreeTimesTheFloor()
        {
            for (int floor = 2; floor <= 10; floor++)
            {
                DungeonFloorLayoutBootstrap.EnsureFloorLayout(floor);
                yield return null;
                DungeonTrapSpike spike = Object.FindFirstObjectByType<DungeonTrapSpike>();
                Assert.IsNotNull(spike, "No spikes on floor " + floor);

                int before = stats.CurrentHp;
                yield return StandAt(spike.transform.position);
                Assert.AreEqual(floor * 3, before - stats.CurrentHp, "Floor " + floor);
                yield return StandAt(FarAway);
            }
        }

        [UnityTest]
        public IEnumerator StayingOnThem_HurtsAgainAfterTwoSeconds_NotEveryStep()
        {
            DungeonFloorLayoutBootstrap.EnsureFloorLayout(6);
            yield return null;
            Vector3 spike = Object.FindFirstObjectByType<DungeonTrapSpike>().transform.position;

            int before = stats.CurrentHp;
            yield return StandAt(spike);
            yield return new WaitForSeconds(1.5f);
            Assert.AreEqual(18, before - stats.CurrentHp, "Still within two seconds of the first hit.");
            yield return new WaitForSeconds(0.8f);
            Assert.AreEqual(36, before - stats.CurrentHp, "Two seconds later.");
        }

        private IEnumerator StandAt(Vector3 place)
        {
            body.position = place;
            hero.transform.position = place;
            for (int step = 0; step < 4; step++)
            {
                yield return new WaitForFixedUpdate();
            }
        }
    }
}
