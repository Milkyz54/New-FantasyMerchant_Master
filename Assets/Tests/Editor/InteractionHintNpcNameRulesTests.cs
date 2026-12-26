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
