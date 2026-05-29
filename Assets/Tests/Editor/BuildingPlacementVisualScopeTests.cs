using FantasyMerchant.City;
using FantasyMerchant.Map;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class BuildingPlacementVisualScopeTests
    {
        [Test]
        public void CaptureActiveSceneName_ReturnsNonEmptyInEditMode()
        {
            string name = BuildingPlacementVisualScope.CaptureActiveSceneName();
            Assert.IsFalse(string.IsNullOrWhiteSpace(name));
        }

        [Test]
        public void BelongsToActiveScene_LegacyEmpty_DefaultsToMainSceneName()
        {
            bool ok = BuildingPlacementVisualScope.BelongsToActiveScene(string.Empty);
            string active = BuildingPlacementVisualScope.CaptureActiveSceneName();
            bool expectMain = string.Equals(active, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase);
            Assert.AreEqual(expectMain, ok);
        }
    }
}
