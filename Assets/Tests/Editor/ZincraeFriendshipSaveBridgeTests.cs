using FantasyMerchant.NPC;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class ZincraeFriendshipSaveBridgeTests
    {
        [TearDown]
        public void TearDown()
        {
            ZincraeFriendshipSaveBridge.ClearSaved();
            ZincraeFriendshipSystem.ClearInstanceForTests();
        }

        [Test]
        public void CaptureAndSave_RoundTripsThroughSystem()
        {
            ZincraeFriendshipSaveBridge.ClearSaved();
            var go = new GameObject("ZincraeFriendshipTest");
            var sys = go.AddComponent<ZincraeFriendshipSystem>();
            sys.RegisterInstanceForEditModeTests();
            sys.ResetForTests();

            ZincraeFriendshipSaveBridge.CaptureAndSave(7, true, false);
            Object.DestroyImmediate(go);

            var go2 = new GameObject("ZincraeFriendshipTest2");
            var sys2 = go2.AddComponent<ZincraeFriendshipSystem>();
            Assert.IsTrue(ZincraeFriendshipSaveBridge.TryApplySaved(sys2));
            Assert.AreEqual(7, sys2.CurrentHearts);
            Assert.IsTrue(sys2.ZincraeFriendshipFull);
            Assert.IsFalse(sys2.FriendshipMaxCutscenePlayed);

            Object.DestroyImmediate(go2);
        }

        [Test]
        public void TryApplySaved_ReturnsFalseWhenEmpty()
        {
            ZincraeFriendshipSaveBridge.ClearSaved();
            var go = new GameObject("ZincraeFriendshipTest3");
            var sys = go.AddComponent<ZincraeFriendshipSystem>();
            Assert.IsFalse(ZincraeFriendshipSaveBridge.TryApplySaved(sys));
            Object.DestroyImmediate(go);
        }
    }
}
