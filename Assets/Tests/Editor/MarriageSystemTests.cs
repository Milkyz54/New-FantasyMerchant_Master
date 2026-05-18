using FantasyMerchant.Economy;
using FantasyMerchant.NPC;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Integration checkpoint for <see cref="MarriageSystem"/> (proposal gates, TryPropose,
    /// spouse resolution from relationship state, daily gift hook).
    /// </summary>
    public class MarriageSystemTests
    {
        private static readonly string[] SpouseGiftPool =
        {
            "Apple", "Bread", "ChickenEgg", "Milk",
            "Tomato", "Cucumber", "ChiliPepper", "Fish"
        };

        private GameObject relGo;
        private GameObject invGo;
        private GameObject marriageGo;
        private NPCRelationshipSystem rel;
        private InventorySystem inv;
        private MarriageSystem marriage;

        [SetUp]
        public void SetUp()
        {
            PurgeMarriageHosts();
            DestroyAllRootsWithComponent<MarriageSystem>();
            DestroyAllRootsWithComponent<NPCRelationshipSystem>();
            DestroyAllRootsWithComponent<InventorySystem>();
            ResetStaticSingletonProperty(typeof(MarriageSystem), "Instance");
            ResetStaticSingletonProperty(typeof(NPCRelationshipSystem), "Instance");
            ResetStaticSingletonProperty(typeof(InventorySystem), "Instance");

            relGo = new GameObject("MarriageTests_NPCRel");
            invGo = new GameObject("MarriageTests_Inventory");
            marriageGo = new GameObject("MarriageTests_Marriage");

            rel = relGo.AddComponent<NPCRelationshipSystem>();
            inv = invGo.AddComponent<InventorySystem>();
            marriage = marriageGo.AddComponent<MarriageSystem>();

            inv.Initialize();
        }

        [TearDown]
        public void TearDown()
        {
            if (relGo != null)
            {
                Object.DestroyImmediate(relGo);
            }

            if (invGo != null)
            {
                Object.DestroyImmediate(invGo);
            }

            if (marriageGo != null)
            {
                Object.DestroyImmediate(marriageGo);
            }

            PurgeMarriageHosts();
            DestroyAllRootsWithComponent<MarriageSystem>();
            DestroyAllRootsWithComponent<NPCRelationshipSystem>();
            DestroyAllRootsWithComponent<InventorySystem>();
            ResetStaticSingletonProperty(typeof(MarriageSystem), "Instance");
            ResetStaticSingletonProperty(typeof(NPCRelationshipSystem), "Instance");
            ResetStaticSingletonProperty(typeof(InventorySystem), "Instance");
        }

        [Test]
        public void CanProposeTo_False_WhenNpcNotDateable()
        {
            PrimePuriRomanceReady(includeRing: true);
            Assert.IsFalse(marriage.CanProposeTo("niko"), "niko is not dateable in NPCData.");
        }

        [Test]
        public void CanProposeTo_False_WhenPinkHeartsBelowTen()
        {
            PrimePuriRomanceReady(includeRing: true, pinkHearts: 9);
            Assert.IsFalse(marriage.CanProposeTo("puri"));
        }

        [Test]
        public void CanProposeTo_False_WhenNoWeddingRing()
        {
            PrimePuriRomanceReady(includeRing: false);
            Assert.IsFalse(marriage.CanProposeTo("puri"));
        }

        [Test]
        public void CanProposeTo_True_WhenAllGatesMet()
        {
            PrimePuriRomanceReady(includeRing: true, pinkHearts: 10);
            Assert.IsTrue(marriage.CanProposeTo("puri"));
        }

        [Test]
        public void TryPropose_ConsumesRing_SetsSpouse_AndFiresOnProposalAccepted()
        {
            PrimePuriRomanceReady(includeRing: true, pinkHearts: 10);
            int ringsBefore = inv.GetCount(MarriageSystem.WeddingRingItemId);
            string acceptedId = null;
            marriage.OnProposalAccepted += id => { acceptedId = id; };

            Assert.IsTrue(marriage.TryPropose("puri"));
            Assert.AreEqual("puri", marriage.GetMarriedNpcId());
            Assert.AreEqual(ringsBefore - 1, inv.GetCount(MarriageSystem.WeddingRingItemId));
            Assert.AreEqual("puri", acceptedId);
            Assert.IsTrue(rel.TryGetRelationshipState("puri", out NPCRelationshipState st) && st.married);
        }

        [Test]
        public void TryPropose_WhenInvalid_DoesNotConsumeRing()
        {
            PrimePuriRomanceReady(includeRing: true, pinkHearts: 9);
            int ringsBefore = inv.GetCount(MarriageSystem.WeddingRingItemId);

            Assert.IsFalse(marriage.TryPropose("puri"));
            Assert.AreEqual(ringsBefore, inv.GetCount(MarriageSystem.WeddingRingItemId));
            Assert.IsTrue(string.IsNullOrEmpty(marriage.GetMarriedNpcId()));
        }

        [Test]
        public void CanProposeTo_False_AlreadyMarried_ToSomeoneElse()
        {
            PrimePuriRomanceReady(includeRing: true, pinkHearts: 10);
            Assert.IsTrue(marriage.TryPropose("puri"));

            Assert.IsTrue(rel.TryGetRelationshipState("marisa", out NPCRelationshipState marisa));
            marisa.redHearts = 10;
            marisa.pinkHearts = 10;
            marisa.married = false;
            inv.AddItem(MarriageSystem.WeddingRingItemId, 1);

            Assert.IsFalse(marriage.CanProposeTo("marisa"));
        }

        [Test]
        public void GetMarriedNpcId_ResolvesFromRelationship_WhenCacheEmpty()
        {
            Object.DestroyImmediate(marriageGo);
            ResetStaticSingletonProperty(typeof(MarriageSystem), "Instance");

            Assert.IsTrue(rel.MarkMarried("puri"));
            marriageGo = new GameObject("MarriageTests_Marriage_Rehydrate");
            marriage = marriageGo.AddComponent<MarriageSystem>();

            Assert.AreEqual("puri", marriage.GetMarriedNpcId());
        }

        [Test]
        public void TryGrantDailyGiftFromSpouse_AddsPoolItem_AndInvokesEvent()
        {
            Assert.IsTrue(rel.MarkMarried("puri"));
            int totalBefore = inv.GetTotalItemCount();
            string giftArg = null;
            marriage.OnDailyGiftFromSpouse += id => { giftArg = id; };

            Assert.IsTrue(marriage.TryGrantDailyGiftFromSpouse());
            Assert.AreEqual(totalBefore + 1, inv.GetTotalItemCount());
            Assert.IsFalse(string.IsNullOrEmpty(giftArg));
            Assert.Contains(giftArg, SpouseGiftPool);
            Assert.GreaterOrEqual(inv.GetCount(giftArg), 1);
        }

        [Test]
        public void TryGrantDailyGiftFromSpouse_False_WhenNotMarried()
        {
            int totalBefore = inv.GetTotalItemCount();
            Assert.IsFalse(marriage.TryGrantDailyGiftFromSpouse());
            Assert.AreEqual(totalBefore, inv.GetTotalItemCount());
        }

        private void PrimePuriRomanceReady(bool includeRing, int pinkHearts = 10)
        {
            Assert.IsTrue(rel.TryGetRelationshipState("puri", out NPCRelationshipState s));
            s.redHearts = 10;
            s.pinkHearts = pinkHearts;
            s.married = false;

            if (includeRing)
            {
                inv.AddItem(MarriageSystem.WeddingRingItemId, 1);
            }
        }

        private static void PurgeMarriageHosts()
        {
            GameObject host = GameObject.Find("__MarriageSystemHost");
            if (host != null)
            {
                Object.DestroyImmediate(host);
            }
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
