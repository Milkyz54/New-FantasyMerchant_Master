using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class HeroSitRestSystemTests
    {
        [TearDown]
        public void TearDown()
        {
            HeroSitRestSystem.ClearInstanceForTests();
            HeroSwapContextRules.OverrideIsInCombatForTests = null;
            Object.DestroyImmediate(_host);
        }

        private GameObject _host;

        [Test]
        public void SitRest_AppliesStaminaOnTick()
        {
            _host = new GameObject("SitRestTest");
            PlayerStats stats = _host.AddComponent<PlayerStats>();
            PlayerStats.SetRuntimeInstance(stats);
            stats.ApplyBaseVitals(100f, 100f, topUpToNewMax: true);
            stats.SpendStamina(50f);

            HeroSitRestSystem sit = _host.AddComponent<HeroSitRestSystem>();
            sit.ForceStartSitForTests(stats);
            sit.ForceTickForTests(HeroSitRestRules.GetTickIntervalSeconds());

            Assert.Greater(stats.CurrentStamina, 50f);
        }
    }
}
