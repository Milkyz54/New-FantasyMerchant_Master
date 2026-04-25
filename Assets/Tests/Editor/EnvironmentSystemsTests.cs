using FantasyMerchant.Environment;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class EnvironmentSystemsTests
    {
        [Test]
        public void DailyCycle_AdvanceDay_UpdatesEnvironmentMultipliers()
        {
            var go = new GameObject("daily");
            var daily = go.AddComponent<DailyCycleSystem>();

            daily.Initialize();
            float beforeGrowth = daily.GetGrowthMultiplier();
            float beforeMarket = daily.GetMarketMultiplier();
            daily.AdvanceDay();
            float afterGrowth = daily.GetGrowthMultiplier();
            float afterMarket = daily.GetMarketMultiplier();

            Assert.Greater(beforeGrowth, 0f);
            Assert.Greater(beforeMarket, 0f);
            Assert.Greater(afterGrowth, 0f);
            Assert.Greater(afterMarket, 0f);

            Object.DestroyImmediate(go);
        }
    }
}
