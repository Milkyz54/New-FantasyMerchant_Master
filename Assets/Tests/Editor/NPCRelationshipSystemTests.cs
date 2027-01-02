using FantasyMerchant.Environment;
using FantasyMerchant.Inventory;
using FantasyMerchant.NPC;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Integration checkpoint for <see cref="NPCRelationshipSystem"/>.
    /// Verifies: singleton Awake, NPCData.json load, lazy state creation,
    /// daily-gift / daily-talk gating, heart progression (5 gifts = +1 heart,
    /// 10 talks = +1 heart), stage derivation, marriage flag + event.
    /// </summary>
    public class NPCRelationshipSystemTests
    {
        private GameObject sysGo;
        private NPCRelationshipSystem sys;

        [SetUp]
        public void SetUp()
        {
            DestroyAllRootsWithComponent<NPCRelationshipSystem>();
            ResetStaticSingletonProperty(typeof(NPCRelationshipSystem), "Instance");
            sysGo = new GameObject("NPCRelationshipSystemHost");
            sys = sysGo.AddComponent<NPCRelationshipSystem>();
        }

        [TearDown]
        public void TearDown()
        {
            if (sysGo != null)
            {
                Object.DestroyImmediate(sysGo);
            }

            DestroyAllRootsWithComponent<NPCRelationshipSystem>();
            ResetStaticSingletonProperty(typeof(NPCRelationshipSystem), "Instance");
        }

        [Test]
        public void Social_NonDateableStopsAtFriendshipAndCannotMarry()
        {
            Assert.IsFalse(sys.RegisterGiftGiven("niko", " "));
            for (int day = 0; day < 70; day++)
            {
                Assert.IsTrue(sys.RegisterGiftGiven("niko", "Apple"));
                Assert.IsTrue(sys.RegisterDailyTalk("niko"));
                sys.ResetDailyFlags();
            }
            Assert.AreEqual(10, sys.GetRedHearts("niko"));
            Assert.Zero(sys.GetPinkHearts("niko"));
            Assert.AreEqual(NPCRelationshipStage.CloseFriend, sys.GetStage("niko"));
            Assert.IsFalse(sys.MarkMarried("niko"));
        }

        [Test]
        public void Social_ProposalDayGiftReloadAndNewGame()
        {
            var property = typeof(DailyCycleSystem).GetProperty("Instance");
            var previous = DailyCycleSystem.Instance;
            NPCRelationshipSaveBridge.ClearSavedAndLiveState();
            var cycle = sysGo.AddComponent<DailyCycleSystem>();
            property.SetValue(null, cycle);
            var bridge = sysGo.AddComponent<NPCRelationshipSaveBridge>();
            void Invoke(string name) => typeof(NPCRelationshipSaveBridge)
                .GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(bridge, null);
            try
            {
                Invoke("Update");
                var marriage = sysGo.AddComponent<MarriageSystem>();
                var bag = sysGo.AddComponent<HeroInventorySystem>();
                bag.RegisterInstanceForEditModeTests();
                string hero = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
                Assert.IsTrue(bag.TryAddItem(hero, "WeddingRing", 2));
                for (int i = 0; i < 66; i++)
                {
                    sys.RegisterDailyTalk("puri");
                    sys.RegisterGiftGiven("puri", "Apple");
                    sys.ResetDailyFlags();
                }
                Assert.IsFalse(marriage.TryPropose("puri"));
                Assert.AreEqual(2, bag.CountItem(hero, "WeddingRing"));
                sys.RegisterGiftGiven("puri", "Apple");
                Assert.IsTrue(marriage.TryPropose("puri"));
                Assert.IsFalse(marriage.TryPropose("puri"));
                Assert.IsFalse(sys.MarkMarried("marisa"));
                Assert.AreEqual(1, bag.CountItem(hero, "WeddingRing"));
                int gifts = 0;
                marriage.OnDailyGiftFromSpouse += id =>
                {
                    Assert.IsTrue(FantasyMerchant.Economy.ItemDatabase.TryGetItem(id, out _));
                    Assert.Greater(bag.CountItem(hero, id), 0);
                    gifts++;
                };
                cycle.ApplyLoadedTotalDaysElapsed(67);
                sys.ResetDailyFlags();
                Assert.IsTrue(marriage.TryGrantDailyGiftFromSpouse());
                Assert.IsTrue(sys.TryGetRelationshipState("puri", out var state));
                state.married = false;
                state.giftGivenToday = true;
                state.spouseGiftDay = 0;
                Invoke("TryLoad");
                Assert.IsFalse(state.giftGivenToday);
                Assert.AreEqual("puri", marriage.GetMarriedNpcId());
                Assert.IsFalse(marriage.TryGrantDailyGiftFromSpouse());
                cycle.ApplyLoadedTotalDaysElapsed(68);
                var fill = FantasyMerchant.Economy.ItemDatabase.GetAllItemEntriesSnapshot()
                    .FindAll(e => e.category == "seed" || e.category == "food");
                var snapshot = bag.CaptureBagSnapshot(hero);
                var full = bag.CaptureBagSnapshot(hero);
                for (int i = 0; i < full.Length; i++)
                    full[i] = new HeroItemSlot { itemId = fill[i % fill.Count].id, quantity = 1 };
                bag.ApplyBagSnapshot(hero, full);
                Assert.IsFalse(marriage.TryGrantDailyGiftFromSpouse());
                Assert.AreEqual(1, gifts);
                bag.ApplyBagSnapshot(hero, snapshot);
                Assert.IsTrue(marriage.TryGrantDailyGiftFromSpouse());
                Assert.AreEqual(2, gifts);
                NPCRelationshipSaveBridge.ClearSavedAndLiveState();
                Assert.IsTrue(string.IsNullOrEmpty(marriage.GetMarriedNpcId()));
                Assert.IsFalse(marriage.TryGrantDailyGiftFromSpouse());
            }
            finally
            {
                property.SetValue(null, previous);
                HeroInventorySystem.ClearInstanceForTests();
                NPCRelationshipSaveBridge.ClearSavedAndLiveState();
            }
        }

        [Test]
        public void Awake_ClaimsInstance_AndLoadsNpcData()
        {
            Assert.IsNotNull(NPCRelationshipSystem.Instance, "Instance should be non-null after Awake.");
            Assert.AreSame(sys, NPCRelationshipSystem.Instance);

            Assert.IsTrue(sys.TryGetNPCData("puri", out NPCData puri));
            Assert.AreEqual("Lavender", puri.nameEn);
            Assert.AreEqual("Apple", puri.lovedGiftId);
            Assert.IsTrue(puri.dateable);

            Assert.IsTrue(sys.TryGetNPCData("niko", out NPCData niko));
            Assert.AreEqual("Niko", niko.nameEn);
            Assert.IsFalse(niko.dateable);
        }

        [Test]
        public void TryGetRelationshipState_LazyCreatesForKnownNpc_AndRejectsUnknown()
        {
            Assert.IsTrue(sys.TryGetRelationshipState("puri", out NPCRelationshipState s));
            Assert.IsNotNull(s);
            Assert.AreEqual("puri", s.npcId);
            Assert.AreEqual(0, s.redHearts);
            Assert.AreEqual(0, s.pinkHearts);
            Assert.IsFalse(s.giftGivenToday);
            Assert.IsFalse(s.married);

            Assert.IsFalse(sys.TryGetRelationshipState("NOT_A_REAL_NPC", out NPCRelationshipState s2));
            Assert.IsNull(s2);
        }

        [Test]
        public void RegisterGiftGiven_GatesOncePerDay_AndUnlockedAfterReset()
        {
            Assert.IsTrue(sys.RegisterGiftGiven("puri", "Apple"));
            Assert.IsFalse(sys.RegisterGiftGiven("puri", "Apple"));

            sys.ResetDailyFlags();

            Assert.IsTrue(sys.RegisterGiftGiven("puri", "Apple"));
        }

        [Test]
        public void RegisterGiftGiven_FiveGiftsEqualOneRedHeart_NoPinkYet()
        {
            for (int i = 0; i < 5; i++)
            {
                Assert.IsTrue(sys.RegisterGiftGiven("puri", "Apple"));
                sys.ResetDailyFlags();
            }

            Assert.AreEqual(1, sys.GetRedHearts("puri"));
            Assert.AreEqual(0, sys.GetPinkHearts("puri"));
        }

        [Test]
        public void RegisterGiftGiven_FiftyGifts_FillsRedHeartsToTen()
        {
            for (int i = 0; i < 50; i++)
            {
                Assert.IsTrue(sys.RegisterGiftGiven("puri", "Apple"));
                sys.ResetDailyFlags();
            }

            Assert.AreEqual(10, sys.GetRedHearts("puri"));
            Assert.AreEqual(0, sys.GetPinkHearts("puri"));
        }

        [Test]
        public void RegisterGiftGiven_BeyondTenRed_StartsFillingPink()
        {
            for (int i = 0; i < 55; i++)
            {
                Assert.IsTrue(sys.RegisterGiftGiven("puri", "Apple"));
                sys.ResetDailyFlags();
            }

            Assert.AreEqual(10, sys.GetRedHearts("puri"));
            Assert.AreEqual(1, sys.GetPinkHearts("puri"));
        }

        [Test]
        public void RegisterDailyTalk_GatesOncePerDay()
        {
            Assert.IsTrue(sys.RegisterDailyTalk("puri"));
            Assert.IsFalse(sys.RegisterDailyTalk("puri"));

            sys.ResetDailyFlags();

            Assert.IsTrue(sys.RegisterDailyTalk("puri"));
        }

        [Test]
        public void RegisterDailyTalk_TenTalks_EqualOneRedHeart()
        {
            for (int i = 0; i < 10; i++)
            {
                Assert.IsTrue(sys.RegisterDailyTalk("puri"));
                sys.ResetDailyFlags();
            }

            Assert.AreEqual(1, sys.GetRedHearts("puri"));
            Assert.AreEqual(0, sys.GetPinkHearts("puri"));
        }

        [Test]
        public void GetStage_TransitionsFriend_CloseFriend_Romantic_Married()
        {
            Assert.AreEqual(NPCRelationshipStage.Friend, sys.GetStage("puri"));

            Assert.IsTrue(sys.TryGetRelationshipState("puri", out NPCRelationshipState s));
            s.redHearts = 7;
            Assert.AreEqual(NPCRelationshipStage.Friend, sys.GetStage("puri"));

            s.redHearts = 8;
            Assert.AreEqual(NPCRelationshipStage.CloseFriend, sys.GetStage("puri"));

            s.pinkHearts = 1;
            Assert.AreEqual(NPCRelationshipStage.Romantic, sys.GetStage("puri"));

            Assert.IsTrue(sys.MarkMarried("puri"));
            Assert.AreEqual(NPCRelationshipStage.Married, sys.GetStage("puri"));
        }

        [Test]
        public void MarkMarried_IsIdempotent_AndRaisesEventOnce()
        {
            string raisedFor = null;
            int callCount = 0;
            sys.OnMarriageOccurred += id =>
            {
                raisedFor = id;
                callCount++;
            };

            Assert.IsTrue(sys.MarkMarried("puri"));
            Assert.AreEqual("puri", raisedFor);
            Assert.AreEqual(1, callCount);

            Assert.IsFalse(sys.MarkMarried("puri"));
            Assert.AreEqual(1, callCount);
        }

        [Test]
        public void ResetDailyFlags_ClearsGiftGivenAndTalkedFlags()
        {
            Assert.IsTrue(sys.RegisterGiftGiven("puri", "Apple"));
            Assert.IsTrue(sys.RegisterDailyTalk("marisa"));

            sys.TryGetRelationshipState("puri", out NPCRelationshipState p);
            sys.TryGetRelationshipState("marisa", out NPCRelationshipState m);
            Assert.IsTrue(p.giftGivenToday);
            Assert.IsTrue(m.talkedToday);

            sys.ResetDailyFlags();

            Assert.IsFalse(p.giftGivenToday);
            Assert.IsFalse(m.talkedToday);
        }

        [Test]
        public void RegisterGiftGiven_RaisesOnRelationshipChanged()
        {
            string changedFor = null;
            sys.OnRelationshipChanged += id => changedFor = id;

            Assert.IsTrue(sys.RegisterGiftGiven("puri", "Apple"));
            Assert.AreEqual("puri", changedFor);
        }

        private static void DestroyAllRootsWithComponent<T>() where T : Component
        {
            T[] found = Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < found.Length; i++)
            {
                T c = found[i];
                if (c != null && c.gameObject != null)
                {
                    Object.DestroyImmediate(c.gameObject);
                }
            }
        }

        private static void ResetStaticSingletonProperty(System.Type type, string propertyName)
        {
            PropertyInfo property = type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Static);
            MethodInfo setter = property?.GetSetMethod(true);
            setter?.Invoke(null, new object[] { null });
        }
    }
}
