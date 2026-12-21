using FantasyMerchant.Environment;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.NPC;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class ZincraeFriendshipSystemTests
    {
        private GameObject _host;
        private GameObject _heroHost;
        private ZincraeFriendshipSystem _system;
        private HeroInventorySystem _heroInv;

        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.EnsureLoaded();
            ItemDatabase.EnsureLoaded();
            ZincraeFriendshipSaveBridge.ClearSaved();

            _host = new GameObject("ZincraeSystemTest");
            _system = _host.AddComponent<ZincraeFriendshipSystem>();
            _system.RegisterInstanceForEditModeTests();
            _system.ResetForTests();

            _heroHost = new GameObject("HeroInvTest");
            _heroInv = _heroHost.AddComponent<HeroInventorySystem>();
            _heroInv.RegisterInstanceForEditModeTests();
        }

        [TearDown]
        public void TearDown()
        {
            ZincraeFriendshipSaveBridge.ClearSaved();
            ZincraeFriendshipSystem.ClearInstanceForTests();
            HeroInventorySystem.ClearInstanceForTests();
            if (_host != null)
            {
                Object.DestroyImmediate(_host);
            }

            if (_heroHost != null)
            {
                Object.DestroyImmediate(_heroHost);
            }
        }

        [Test]
        public void Social_BossHeartUnlockChecksActualHeartsEvenForInconsistentLegacyFlags()
        {
            _system.ApplySavedState(7, true, false);
            Assert.IsFalse(_system.CanOfferBossHeart);
            _system.ApplySavedState(10, false, false);
            Assert.IsTrue(_system.CanOfferBossHeart);
        }

        // Integration 2026-12-21 (owner): a picked SHR001/002/004 lands in the bag as Common/Forest/Golden Mushroom
        // (WildMushroomSpawnRules.ResolveBagItemId), so those are the forest gifts Zincrae is given.
        [TestCase("CommonMushroom", 1)]
        [TestCase("ForestMushroom", 2)]
        [TestCase("PoisonousMushroom", 0)]
        [TestCase("GoldenMushroom", 5)]
        [TestCase("WinterMushroom", 2)]
        public void Social_RealForestGiftUsesOneItemOnlyWhenAccepted(string id, int hearts)
        {
            string hero = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            Assert.IsTrue(_heroInv.TryAddItem(hero, id, 1));
            var rows = new System.Collections.Generic.List<string>();
            ZincraeGiftMushroomListBridge.CollectMushroomsInHeroBag(rows);
            CollectionAssert.Contains(rows, id);
            Assert.AreEqual(hearts > 0, _system.TryGiveMushroomGift(id, out _));
            Assert.AreEqual(hearts, _system.CurrentHearts);
            Assert.AreEqual(hearts > 0 ? 0 : 1, _heroInv.CountItem(hero, id));
        }

        [Test]
        public void Social_GiftLimitSurvivesReloadAndMaxDoesNotConsume()
        {
            var prop = typeof(DailyCycleSystem).GetProperty("Instance");
            var previous = DailyCycleSystem.Instance;
            var cycle = _host.AddComponent<DailyCycleSystem>();
            prop.SetValue(null, cycle);
            try
            {
                string hero = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
                Assert.IsTrue(_heroInv.TryAddItem(hero, "GoldenMushroom", 3));
                cycle.ApplyLoadedTotalDaysElapsed(40);
                Assert.IsTrue(_system.TryGiveMushroomGift("GoldenMushroom", out _));
                _system.ResetForTests();
                Assert.IsTrue(ZincraeFriendshipSaveBridge.TryApplySaved(_system));
                Assert.IsFalse(_system.TryGiveMushroomGift("GoldenMushroom", out _));
                cycle.ApplyLoadedTotalDaysElapsed(41);
                Assert.IsTrue(_system.TryGiveMushroomGift("GoldenMushroom", out _));
                Assert.IsTrue(_system.ZincraeFriendshipFull);
                cycle.ApplyLoadedTotalDaysElapsed(42);
                Assert.IsFalse(_system.TryGiveMushroomGift("GoldenMushroom", out _));
                Assert.AreEqual(1, _heroInv.CountItem(hero, "GoldenMushroom"));
            }
            finally { prop.SetValue(null, previous); }
        }

        [Test]
        public void TryGiveMushroomGift_CommonAddsOneHeart()
        {
            string heroId = HeroProgressionRules.MerchantHeroId;
            Assert.IsTrue(_heroInv.TryAddItem(heroId, "CommonMushroom", 1));
            Assert.IsTrue(_system.TryGiveMushroomGift("CommonMushroom", out string msg));
            Assert.AreEqual(1, _system.CurrentHearts);
            Assert.IsTrue(_system.HasGiftedThisVisit);
            Assert.IsFalse(string.IsNullOrEmpty(msg));
        }

        [Test]
        public void TryGiveMushroomGift_SecondGiftSameVisitBlocked()
        {
            string heroId = HeroProgressionRules.MerchantHeroId;
            _heroInv.TryAddItem(heroId, "CommonMushroom", 2);
            Assert.IsTrue(_system.TryGiveMushroomGift("CommonMushroom", out _));
            Assert.IsFalse(_system.TryGiveMushroomGift("CommonMushroom", out _));
        }

        [Test]
        public void TryGiveMushroomGift_GoldenClampsAtTen()
        {
            _system.ApplySavedState(8, false, false);
            string heroId = HeroProgressionRules.MerchantHeroId;
            _heroInv.TryAddItem(heroId, "GoldenMushroom", 1);
            Assert.IsTrue(_system.TryGiveMushroomGift("GoldenMushroom", out _));
            Assert.AreEqual(10, _system.CurrentHearts);
            Assert.IsTrue(_system.ZincraeFriendshipFull);
        }

        [Test]
        public void TryGiveMushroomGift_PoisonousRejectedWithoutConsume()
        {
            string heroId = HeroProgressionRules.MerchantHeroId;
            _heroInv.TryAddItem(heroId, "PoisonousMushroom", 1);
            Assert.IsFalse(_system.TryGiveMushroomGift("PoisonousMushroom", out _));
            Assert.AreEqual(0, _system.CurrentHearts);
            Assert.AreEqual(1, CountInBag(heroId, "PoisonousMushroom"));
        }

        [Test]
        public void OnVisitEnd_ResetsGiftFlag()
        {
            string heroId = HeroProgressionRules.MerchantHeroId;
            _heroInv.TryAddItem(heroId, "CommonMushroom", 1);
            _system.TryGiveMushroomGift("CommonMushroom", out _);
            _system.OnVisitEnd();
            Assert.IsFalse(_system.HasGiftedThisVisit);
        }

        private static int CountInBag(string heroId, string itemId)
        {
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            if (hero == null)
            {
                return 0;
            }

            int total = 0;
            var bag = hero.GetBagReadOnly(heroId);
            for (int i = 0; i < bag.Count; i++)
            {
                if (!bag[i].IsEmpty && bag[i].itemId == itemId)
                {
                    total += bag[i].quantity;
                }
            }

            return total;
        }
    }
}
