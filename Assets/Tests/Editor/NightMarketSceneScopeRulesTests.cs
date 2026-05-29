using FantasyMerchant.Environment;
using FantasyMerchant.Map;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class NightMarketSceneScopeRulesTests
    {
        [Test]
        public void IsNightMarketGameplayScene_OnlyCityIndoor()
        {
            Assert.IsTrue(NightMarketSceneScopeRules.IsNightMarketGameplayScene(CityNavContext.CityIndoorSceneName));
            Assert.IsFalse(NightMarketSceneScopeRules.IsNightMarketGameplayScene(CityNavContext.MainSceneName));
            Assert.IsFalse(NightMarketSceneScopeRules.IsNightMarketGameplayScene("Dungeon"));
        }
    }
}
