using FantasyMerchant.Core;
using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class PlayerPositionBarnNavPersistBridgeTests
    {
        [TearDown]
        public void TearDown()
        {
            PlayerPrefs.DeleteKey(PlayerPositionBarnNavPersistBridge.PlayerPrefsKey);
            BarnNavContext.Clear();
        }

        [Test]
        public void TryLoad_WithValidJson_ReturnsPenAndMainReturn()
        {
            PlayerPrefs.SetString(
                PlayerPositionBarnNavPersistBridge.PlayerPrefsKey,
                "{\"schemaVersion\":1,\"penInstanceGuid\":\"pen-guid-001\",\"mainReturnX\":4,\"mainReturnY\":-2,\"mainReturnZ\":0}");
            PlayerPrefs.Save();

            Assert.IsTrue(PlayerPositionBarnNavPersistBridge.TryLoad(
                out string penGuid,
                out Vector3 mainReturn));
            Assert.AreEqual("pen-guid-001", penGuid);
            Assert.AreEqual(4f, mainReturn.x, 0.001f);
            Assert.AreEqual(-2f, mainReturn.y, 0.001f);
        }

        [Test]
        public void TryApplyBeforeSceneRestore_Barn_RestoresNavContext()
        {
            BarnNavContext.Clear();
            PlayerPrefs.SetString(
                PlayerPositionBarnNavPersistBridge.PlayerPrefsKey,
                "{\"schemaVersion\":1,\"penInstanceGuid\":\"pen-abc\",\"mainReturnX\":1.5,\"mainReturnY\":2.5,\"mainReturnZ\":0}");
            PlayerPrefs.Save();

            PlayerPositionBarnNavPersistBridge.TryApplyBeforeSceneRestore(BarnNavContext.BarnSceneName);

            Assert.AreEqual("pen-abc", BarnNavContext.ActivePenInstanceGuid);
            Assert.AreEqual(1.5f, BarnNavContext.MainReturnWorldPosition.x, 0.001f);
            Assert.AreEqual(2.5f, BarnNavContext.MainReturnWorldPosition.y, 0.001f);
        }

        [Test]
        public void CaptureFromActiveNavContext_WhenNotInBarn_ClearsSaved()
        {
            PlayerPrefs.SetString(
                PlayerPositionBarnNavPersistBridge.PlayerPrefsKey,
                "{\"schemaVersion\":1,\"penInstanceGuid\":\"pen-old\",\"mainReturnX\":0,\"mainReturnY\":0,\"mainReturnZ\":0}");
            PlayerPrefs.Save();

            BarnNavContext.Clear();
            PlayerPositionBarnNavPersistBridge.CaptureFromActiveNavContext();

            Assert.IsFalse(PlayerPositionBarnNavPersistBridge.TryLoad(out _, out _));
        }
    }
}
