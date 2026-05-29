using FantasyMerchant.NPC;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class RelationshipPanelZincraeBridgeTests
    {
        [TearDown]
        public void TearDown()
        {
            ZincraeFriendshipSaveBridge.ClearSaved();
            ZincraeFriendshipSystem.ClearInstanceForTests();
        }

        [Test]
        public void TryGetCardSnapshot_UsesZincraeFriendshipSystem()
        {
            var go = new GameObject("ZincraeRelPanelTest");
            var sys = go.AddComponent<ZincraeFriendshipSystem>();
            sys.RegisterInstanceForEditModeTests();
            sys.ApplySavedState(7, false, false);

            Assert.IsTrue(RelationshipPanelZincraeBridge.TryGetCardSnapshot(
                out int hearts,
                out int max,
                out string tier,
                out string stage));
            Assert.AreEqual(7, hearts);
            Assert.AreEqual(10, max);
            Assert.AreEqual("Close Friend", tier);
            StringAssert.Contains("Night Market", stage);

            Object.DestroyImmediate(go);
        }

        [Test]
        public void TryGetCardSnapshot_ReturnsFalseWithoutSystem()
        {
            ZincraeFriendshipSystem.ClearInstanceForTests();
            Assert.IsFalse(RelationshipPanelZincraeBridge.TryGetCardSnapshot(
                out _,
                out _,
                out _,
                out _));
        }
    }
}
