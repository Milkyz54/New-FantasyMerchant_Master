using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.NPC;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Since 2026-11-29 wild pickups go to the hero bag, which takes only what ItemDB knows. The wild mushrooms
    /// (SHR001-004), the winter mushroom and the ice fish were never items, so pressing E said "Bag is full" with
    /// the bag empty (real scene, day 41). Plan §24.5 counts on mushrooms as a way out when the gold is gone.
    /// </summary>
    public sealed class WildAndWinterPickupsV9Tests
    {
        private GameObject _host;

        [SetUp]
        public void SetUp()
        {
            HeroInventorySystem.ClearInstanceForTests();
            _host = new GameObject("WildPickupTestHost");
            _host.AddComponent<HeroInventorySystem>().RegisterInstanceForEditModeTests();
            ItemDatabase.EnsureLoaded();
        }

        [TearDown]
        public void TearDown()
        {
            HeroInventorySystem.ClearInstanceForTests();
            Object.DestroyImmediate(_host);
        }

        [Test]
        public void NightPickup_ConsumesOneForestEntryAndGivesOneGlowingMushroom()
        {
            var clock = _host.AddComponent<FantasyMerchant.Environment.GameClock>();
            clock.SetTime(21, 0);
            var cycle = _host.AddComponent<FantasyMerchant.Environment.DayNightSystem>();
            cycle.GetType().GetField("clock", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(cycle, clock);
            string id = new string('0', 31) + "1";
            var entry = new WildMushroomSpawnEntry { entryId = id, sceneName = "ForestZone",
                itemId = WildMushroomSpawnRules.BrownMushroomId, spawnedOnDay = 41, expiresOnDay = 44 };
            WildMushroomWorldState.AddBatch(new[] { entry });
            try
            {
                Assert.IsTrue(WildMushroomWorldState.TryCollect(id, out string reward));
                Assert.AreEqual("GlowingMushroom", reward);
                Assert.IsFalse(WildMushroomWorldState.TryCollect(id));
                string hero = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
                Assert.AreEqual(1, HeroInventorySystem.Instance.CountItem(hero, reward));
            }
            finally { WildMushroomWorldState.TryRemove(id); }
        }

        [Test]
        public void ForestBrownMushroom_NightRewardIsStableAndPoisonStaysPoison()
        {
            string id = new string('1', 32);
            string brown = WildMushroomSpawnRules.BrownMushroomId;
            Assert.AreEqual("GlowingMushroom", WildMushroomSpawnRules.ResolvePickup(brown, id, "ForestZone", true));
            Assert.AreEqual("CommonMushroom", WildMushroomSpawnRules.ResolvePickup(brown, id, "ForestZone", false));
            Assert.AreEqual("CommonMushroom", WildMushroomSpawnRules.ResolvePickup(brown, id, "Main", true));
            Assert.AreEqual("CommonMushroom", WildMushroomSpawnRules.ResolvePickup(brown, new string('a', 32), "ForestZone", true));
            Assert.AreEqual("PoisonousMushroom", WildMushroomSpawnRules.ResolvePickup(
                WildMushroomSpawnRules.PoisonMushroomId, id, "ForestZone", true));
            Assert.IsTrue(WorldItemPickupHeroBagBridge.TryCollectToActiveHeroBag("GlowingMushroom", 1));
        }

        [Test]
        public void EveryWildMushroom_IsAMushroomTheGameKnows()
        {
            Assert.AreEqual("CommonMushroom", WildMushroomSpawnRules.ResolveBagItemId(WildMushroomSpawnRules.BrownMushroomId));
            Assert.AreEqual("ForestMushroom", WildMushroomSpawnRules.ResolveBagItemId(WildMushroomSpawnRules.RedMushroomId));
            Assert.AreEqual("PoisonousMushroom", WildMushroomSpawnRules.ResolveBagItemId(WildMushroomSpawnRules.PoisonMushroomId));
            Assert.AreEqual("GoldenMushroom", WildMushroomSpawnRules.ResolveBagItemId(WildMushroomSpawnRules.GoldenMushroomId));
            foreach (string spawn in new[] { "SHR001", "SHR002", "SHR004" })
            {
                string id = WildMushroomSpawnRules.ResolveBagItemId(spawn);
                Assert.IsTrue(ItemDatabase.TryGetItem(id, out ItemDbEntry e) && e.sellPrice > 0, id + " can be sold");
                Assert.IsTrue(ZincraeFriendshipRules.TryGetHeartsForMushroom(id, out int hearts) && hearts > 0, id + " is a gift Zincrae takes");
            }
        }

        [Test]
        public void EveryWinterFind_IsAnItemTheGameKnows()
        {
            foreach (string id in new[] { WinterForestSpawnRules.WinterMushroomId, WinterForestSpawnRules.IceFishId,
                         WinterForestSpawnRules.DeerMeatId, WinterForestSpawnRules.CommonFishId })
            {
                Assert.IsTrue(ItemDatabase.TryGetItem(id, out ItemDbEntry e) && e.sellPrice > 0, id + " is in ItemDB with a price");
            }
        }

        [Test]
        public void APickedMushroom_LandsInTheHeroBag()
        {
            string bagId = WildMushroomSpawnRules.ResolveBagItemId(WildMushroomSpawnRules.BrownMushroomId);
            Assert.IsTrue(WorldItemPickupHeroBagBridge.TryCollectToActiveHeroBag(bagId, 1));
            Assert.IsTrue(WorldItemPickupHeroBagBridge.TryCollectToActiveHeroBag(WinterForestSpawnRules.IceFishId, 1));
            string hero = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            Assert.AreEqual(1, HeroInventorySystem.Instance.CountItem(hero, "CommonMushroom"));
            Assert.AreEqual(1, HeroInventorySystem.Instance.CountItem(hero, "IceFish"));
        }
    }
}
