using FantasyMerchant.Player;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class HeroVitalsBalanceRulesTests
    {
        [Test]
        public void ApplyRecommendedBaseVitals_RaisesHpAndStamina()
        {
            GameObject go = new GameObject("PlayerStats_Test");
            PlayerStats stats = go.AddComponent<PlayerStats>();
            stats.ApplyBaseVitals(100f, 100f, topUpToNewMax: true);

            PlayerStatsVitalsBoostBridge.ApplyRecommendedBaseVitals(stats, topUpToNewMax: true);

            Assert.AreEqual(HeroVitalsBalanceRules.RecommendedMaxHp, stats.MaxHp, 0.01f);
            Assert.AreEqual(HeroVitalsBalanceRules.RecommendedMaxStamina, stats.MaxStamina, 0.01f);
            Assert.AreEqual(HeroVitalsBalanceRules.RecommendedMaxHp, stats.CurrentHp);
            Assert.AreEqual(HeroVitalsBalanceRules.RecommendedMaxStamina, stats.CurrentStamina, 0.01f);

            Object.DestroyImmediate(go);
        }
    }
}
