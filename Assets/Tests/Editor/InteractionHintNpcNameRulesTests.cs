using FantasyMerchant.House;
using FantasyMerchant.Map;
using FantasyMerchant.NPC;
using FantasyMerchant.UI;
using FantasyMerchant.Utilities;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class InteractionHintNpcNameRulesTests
    {
        [Test]
        public void Kappa_IsCalledKappa_NotByItsObjectsName()
        {
            var go = new GameObject("KappaNpcPlaceholder", typeof(BoxCollider2D));
            try
            {
                var kappa = go.AddComponent<FantasyMerchant.NPC.KappaNpc>();
                Assert.IsTrue(InteractionHintNpcNameRules.TryResolveNpcTitle(kappa, out string title));
                Assert.AreEqual("Kappa", title);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void TryResolveNpcTitle_MerchantNpc_UsesObjectName()
        {
            var go = new GameObject("Tina");
            go.AddComponent<BoxCollider2D>();
            var merchant = go.AddComponent<NpcShopMerchantNpc>();

            bool ok = InteractionHintNpcNameRules.TryResolveNpcTitle(merchant, out string title);

            Assert.IsTrue(ok);
            Assert.AreEqual("Tina", title);
            Object.DestroyImmediate(go);
        }

        /// <summary>People have objects called "marisa_npc" or "Zincrae_NPC_HS11". The hint beside them calls them by their name.</summary>
        [TestCase(typeof(GiftInteraction), "marisa_npc", "Marisa")]
        [TestCase(typeof(GiftInteraction), "marin_npc", "Marin")]
        [TestCase(typeof(GiftInteraction), "astra_npc", "Astra")]
        [TestCase(typeof(GiftInteraction), "mawinie_npc", "Mawinie")]
        [TestCase(typeof(GiftInteraction), "rawin_npc", "Rawin")]
        [TestCase(typeof(GiftInteraction), "set_npc", "Set")]
        [TestCase(typeof(GiftInteraction), "Niko", "Niko")]
        [TestCase(typeof(FantasyMerchant.Fishing.NolandLakeMerchantNpc), "NolandNpc", "Noland")]
        [TestCase(typeof(ZincraeNightMarketInteractable), "Zincrae_NPC_HS10", "Zincrae")]
        [TestCase(typeof(ZincraeNightMarketInteractable), "Zincrae_NPC_HS11", "Zincrae")]
        [TestCase(typeof(LoanSharkApeCityInteractable), "LoanSharkApeNpc", "Ape")]
        public void Neighbours_AreCalledByTheirNames(System.Type kind, string objectName, string name)
        {
            var go = new GameObject(objectName, typeof(BoxCollider2D));
            try
            {
                Assert.IsTrue(InteractionHintNpcNameRules.TryResolveNpcTitle((MonoBehaviour)go.AddComponent(kind), out string title));
                Assert.AreEqual(name, title);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void TryResolveNpcTitle_TitleProvider_ReturnsForgeMaster()
        {
            var go = new GameObject("Probe");
            var probe = go.AddComponent<HintTitleProbe>();

            bool ok = InteractionHintNpcNameRules.TryResolveNpcTitle(probe, out string title);

            Assert.IsTrue(ok);
            Assert.AreEqual("Forge Master", title);
            Object.DestroyImmediate(go);
        }

        /// <summary>Owner, 2026-12-26: beside a shop the hint says what the key does, not whose shop it is or what it sells. The bed says Sleep.</summary>
        [TestCase(typeof(ShopInteriorDoor), "Door_Livestock", "Enter shop")]
        [TestCase(typeof(LoanSharkShopEntrance), "ApeNpc_Door", "Enter shop")]
        [TestCase(typeof(LakeNolandShopEntryDoor), "NolandNpc_EntryDoor", "Enter shop")]
        [TestCase(typeof(ShopInteriorExitPortal), "ShopExit", "Leave shop")]
        [TestCase(typeof(LoanSharkShopExitPortal), "ShopExit", "Leave shop")]
        [TestCase(typeof(LakeNolandShopExitPortal), "ShopExit", "Leave shop")]
        [TestCase(typeof(MikChangShopInteractable), "MikChang_NPC", "Open shop")]
        [TestCase(typeof(WeddingShopNpc), "WeddingShopNpc", null)]
        [TestCase(typeof(BedInteraction), "Bed", "Sleep")]
        public void ShopsAndTheBed_NameNobody_AndSayWhatTheKeyDoes(System.Type kind, string objectName, string label)
        {
            var go = new GameObject(objectName, typeof(BoxCollider2D));
            try
            {
                var owner = (MonoBehaviour)go.AddComponent(kind);
                Assert.IsFalse(InteractionHintNpcNameRules.TryResolveNpcTitle(owner, out string title), "it still says " + title);
                if (label == null) return;                      // the wedding shop has a key and words of its own (InteractionHintGiftNpcBridge)
                Assert.AreEqual(label, InteractionHintLabelRules.ResolveLabel(owner));
                Assert.AreEqual("E", InteractionHintLabelRules.ResolveInteractKey(owner));
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        private sealed class HintTitleProbe : MonoBehaviour, IInteractionHintNpcTitleProvider
        {
            public string HintNpcTitle => "Forge Master";
        }
    }
}
