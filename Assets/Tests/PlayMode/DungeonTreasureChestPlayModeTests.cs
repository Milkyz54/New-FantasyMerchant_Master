using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>The chests were a picture. Owner decision 2026-12-23: E opens each one once a day, for loot of its own floor.</summary>
    public sealed class DungeonTreasureChestPlayModeTests
    {
        private const string Merchant = HeroProgressionRules.MerchantHeroId;

        private readonly List<GameObject> made = new List<GameObject>();
        private string savedChests, savedBag;
        private GameObject hero;
        private Rigidbody2D body;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            savedChests = Read(DungeonChestSaveBridge.PlayerPrefsKey);
            savedBag = Read(HeroInventorySaveBridge.PlayerPrefsKey);
            DungeonChestSaveBridge.ClearSaved();
            FantasyMerchant.Map.ZoneWarpReturnLateApplyBridge.ClearPending();

            hero = Make("__ChestTest_Hero");
            hero.tag = "Player";
            hero.transform.position = new Vector3(500f, 500f, 0f);
            body = hero.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.sleepMode = RigidbodySleepMode2D.NeverSleep;
            hero.AddComponent<BoxCollider2D>().size = new Vector2(0.5f, 0.5f);
            if (HeroInventorySystem.Instance == null) Make("__ChestTest_Bag").AddComponent<HeroInventorySystem>();
            if (InteractionManager.Instance == null) Make("__ChestTest_E").AddComponent<InteractionManager>();
            if (DungeonSystem.Instance == null) Make("__ChestTest_Dungeon").AddComponent<DungeonSystem>().Initialize();
            HeroInventorySystem.Instance.ClearAllBags();
            yield return null;
        }

        [TearDown]
        public void TearDown()
        {
            HeroInventorySystem.Instance?.ClearAllBags();
            DungeonItemPickupFloorChangeCleanupBridge.ClearPickupsOnFloorTransition();
            foreach (GameObject go in made) if (go) Object.DestroyImmediate(go);
            made.Clear();
            GameObject root = GameObject.Find(DungeonFloorAsciiLayoutRules.LayoutRootName);
            if (root) Object.DestroyImmediate(root);
            Restore(DungeonChestSaveBridge.PlayerPrefsKey, savedChests);
            Restore(HeroInventorySaveBridge.PlayerPrefsKey, savedBag);
            PlayerPrefs.Save();
        }

        [UnityTest]
        public IEnumerator EveryChest_OpensOnce_AndHoldsWhatItsFloorDrops()
        {
            string[][] table = Resources.Load<TextAsset>("Data/DungeonItemDropTable").text.Split('\n').Skip(1)
                .Select(l => l.Trim().Split(',')).Where(c => c.Length > 5).ToArray();
            for (int floor = 1; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
            {
                yield return Enter(floor);
                DungeonTreasureChest[] chests = Chests();
                Assert.AreEqual(floor == 10 ? 2 : 1, chests.Length, "Chests on floor " + floor);
                foreach (DungeonTreasureChest chest in chests)
                {
                    Assert.IsFalse(chest.IsOpen);
                    Assert.IsTrue(chest.TryOpen(), "Floor " + floor);
                    Assert.IsTrue(chest.IsOpen);
                    DungeonItemPickup[] found = Loot();
                    Assert.That(found.Length, Is.InRange(1, 2), "Two finds, or one pile of the same thing");
                    foreach (DungeonItemPickup item in found)
                    {
                        Assert.IsTrue(table.Any(c => c[0] == floor.ToString() && c[1] == item.ItemId), $"{item.ItemId} is not floor {floor} loot");
                        Vector3 at = item.transform.position;
                        Assert.That(Vector2.Distance(at, chest.transform.position), Is.InRange(0.8f, 1.3f), "Hidden by the chest, or far from it");
                        Assert.IsTrue(DungeonFloorLayoutWalkableRules.IsWalkableWorld(floor, at), $"Out of reach on floor {floor}");
                        Assert.IsFalse(Object.FindObjectsByType<DungeonTrapSpike>(FindObjectsSortMode.None)
                            .Any(s => s.GetComponent<Collider2D>().OverlapPoint(at)), "On the spikes of floor " + floor);
                    }

                    Assert.IsFalse(chest.TryOpen(), "It opened twice on floor " + floor);
                    Assert.AreEqual(found.Length, Loot().Length);
                    yield return Clear();
                }
            }
        }

        [UnityTest]
        public IEnumerator PressingE_OpensIt_ThenPicksUpTheLoot()
        {
            yield return Enter(4);
            DungeonTreasureChest chest = Chests()[0];
            Assert.IsNull(Target(), "Out of reach");

            yield return StandAt(chest.transform.position + Vector3.down * 0.7f);
            Assert.AreSame(chest, Target(), "E does not reach the chest");
            PressE();
            Assert.IsTrue(chest.IsOpen);

            foreach (DungeonItemPickup item in Loot())
            {
                yield return StandAt(item.transform.position);
                Assert.AreSame(item, Target());
                PressE();
                yield return StandAt(chest.transform.position);
            }

            Assert.IsEmpty(Loot(), "Loot was left on the ground");
            Assert.GreaterOrEqual(Carried(), 2);
            Assert.IsNull(Target(), "An emptied chest still answers to E");
        }

        [UnityTest]
        public IEnumerator AnEmptiedChest_IsStillEmptyOnTheWayBack_AndFullTheNextDay()
        {
            yield return Enter(2);
            Assert.IsTrue(Chests()[0].TryOpen());
            yield return Enter(3);
            Assert.IsFalse(Chests()[0].IsOpen, "Another floor's chest");
            yield return Enter(2);
            Assert.IsTrue(Chests()[0].IsOpen);
            Assert.IsFalse(Chests()[0].TryOpen());

            // The same record seen from another day.
            PlayerPrefs.DeleteKey(DungeonChestSaveBridge.PlayerPrefsKey);
            DungeonChestSaveBridge.MarkOpened(DungeonChestSaveBridge.Today - 1, 2, 0);
            yield return Enter(2);
            Assert.IsFalse(Chests()[0].IsOpen);
            Assert.IsTrue(Chests()[0].TryOpen());
        }

        [UnityTest]
        public IEnumerator AFullBag_LeavesTheLootOnTheGround()
        {
            // One of everything the sixth floor does not drop, until no slot is left.
            foreach (ItemDbEntry item in ItemDatabase.GetAllItemEntriesSnapshot())
                if (item.id is not ("SilverOre" or "Crystal" or "SteelBar" or "IronOre" or "Coal")) HeroInventorySystem.Instance.TryAddItem(Merchant, item.id, 1);
            Assert.IsFalse(DungeonItemPickupHeroBagBridge.CanCollectToActiveHeroBag("Coal", 1), "The bag still has room");
            int before = Carried();
            yield return Enter(6);
            DungeonTreasureChest chest = Chests()[0];
            Assert.IsTrue(chest.TryOpen());
            int lying = Loot().Length;

            yield return StandAt(Loot()[0].transform.position);
            PressE();
            yield return null;

            Assert.AreEqual(before, Carried());
            Assert.AreEqual(lying, Loot().Length, "Loot that did not fit is gone");
        }

        private IEnumerator Enter(int floor)
        {
            yield return Clear();
            DungeonFloorLayoutBootstrap.EnsureFloorLayout(floor);
            yield return null;
            yield return null;
        }

        private static IEnumerator Clear()
        {
            DungeonItemPickupFloorChangeCleanupBridge.ClearPickupsOnFloorTransition();
            yield return null;
        }

        private IEnumerator StandAt(Vector3 place)
        {
            body.position = place;
            hero.transform.position = place;
            for (int step = 0; step < 4; step++) yield return new WaitForFixedUpdate();
            yield return null;
        }

        private static DungeonTreasureChest[] Chests() =>
            Object.FindObjectsByType<DungeonTreasureChest>(FindObjectsSortMode.None).OrderBy(c => c.name).ToArray();

        private static DungeonItemPickup[] Loot() => Object.FindObjectsByType<DungeonItemPickup>(FindObjectsSortMode.None);

        private static int Carried() => HeroInventorySystem.Instance.GetBagReadOnly(Merchant).Where(s => !s.IsEmpty).Sum(s => s.quantity);

        // What the E key would act on, chosen by the manager itself.
        private MonoBehaviour Target() => Candidate() is { } c ? (MonoBehaviour)c.GetType().GetField("owner").GetValue(c) : null;

        private void PressE() => ((System.Action)Candidate().GetType().GetField("onInteract").GetValue(Candidate()))();

        private object Candidate() => typeof(InteractionManager).GetMethod("PickClosest", BindingFlags.Instance | BindingFlags.NonPublic)
            .Invoke(InteractionManager.Instance, new object[] { hero.transform.position });

        private GameObject Make(string name)
        {
            var go = new GameObject(name);
            made.Add(go);
            return go;
        }

        private static string Read(string key) => PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : null;

        private static void Restore(string key, string value)
        {
            if (value == null) PlayerPrefs.DeleteKey(key);
            else PlayerPrefs.SetString(key, value);
        }
    }
}
