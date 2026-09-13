using FantasyMerchant.Core;
using FantasyMerchant.Map;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class LakeZoneBuildSettingsTests
    {
        [Test]
        public void IsSceneInBuildSettings_LakeZone_IsTrue()
        {
            Assert.IsTrue(PlayerPositionSaveBridge.IsSceneInBuildSettings(LakeNavContext.LakeSceneName));
        }
    }
}
