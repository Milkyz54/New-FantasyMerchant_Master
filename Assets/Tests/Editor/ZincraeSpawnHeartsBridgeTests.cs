using FantasyMerchant.NPC;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class ZincraeSpawnHeartsBridgeTests
    {
        [TearDown]
        public void TearDown()
        {
            ZincraeFriendshipSystem.ClearInstanceForTests();
            ZincraeFriendshipSaveBridge.ClearSaved();
        }

        [Test]
        public void ResolveCurrentHearts_ReadsFromSaveWhenRuntimeMissing()
        {
            ZincraeFriendshipSaveBridge.CaptureAndSave(7, false, false);
            Assert.AreEqual(7, ZincraeSpawnHeartsBridge.ResolveCurrentHearts());
        }
    }
}
