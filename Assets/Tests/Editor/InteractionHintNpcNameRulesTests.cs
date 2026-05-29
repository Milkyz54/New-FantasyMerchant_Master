using FantasyMerchant.NPC;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class InteractionHintNpcNameRulesTests
    {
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

        private sealed class HintTitleProbe : MonoBehaviour, IInteractionHintNpcTitleProvider
        {
            public string HintNpcTitle => "Forge Master";
        }
    }
}
