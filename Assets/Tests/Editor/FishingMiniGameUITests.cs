using FantasyMerchant.Fishing;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FishingMiniGameUITests
    {
        [Test]
        public void GreenZoneWidth_Common_Is35Percent()
        {
            var go = new GameObject("FishingMiniGameUI_test");
            try
            {
                FishingMiniGameUI ui = go.AddComponent<FishingMiniGameUI>();
                Assert.AreEqual(0.35f, ui.GetGreenZoneWidth(FishRarity.Common), 1e-6f);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void GreenZoneWidth_Rare_Is20Percent()
        {
            var go = new GameObject("FishingMiniGameUI_test");
            try
            {
                FishingMiniGameUI ui = go.AddComponent<FishingMiniGameUI>();
                Assert.AreEqual(0.20f, ui.GetGreenZoneWidth(FishRarity.Rare), 1e-6f);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void GreenZoneWidth_Legendary_Is10Percent()
        {
            var go = new GameObject("FishingMiniGameUI_test");
            try
            {
                FishingMiniGameUI ui = go.AddComponent<FishingMiniGameUI>();
                Assert.AreEqual(0.10f, ui.GetGreenZoneWidth(FishRarity.Legendary), 1e-6f);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void IsHit_IndicatorInsideGreenZone_ReturnsTrue()
        {
            var go = new GameObject("FishingMiniGameUI_test");
            try
            {
                FishingMiniGameUI ui = go.AddComponent<FishingMiniGameUI>();
                Assert.IsTrue(ui.IsHit(0.5f, 0.4f, 0.35f));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void IsHit_IndicatorOutsideGreenZone_ReturnsFalse()
        {
            var go = new GameObject("FishingMiniGameUI_test");
            try
            {
                FishingMiniGameUI ui = go.AddComponent<FishingMiniGameUI>();
                Assert.IsFalse(ui.IsHit(0.1f, 0.4f, 0.35f));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void RegisterMiss_ThreeTimes_SetsHintFlag()
        {
            var go = new GameObject("FishingMiniGameUI_test");
            try
            {
                FishingMiniGameUI ui = go.AddComponent<FishingMiniGameUI>();
                ui.ResetMissCount();
                Assert.IsFalse(ui.HintShouldShow);
                ui.RegisterMiss();
                ui.RegisterMiss();
                Assert.IsFalse(ui.HintShouldShow);
                ui.RegisterMiss();
                Assert.IsTrue(ui.HintShouldShow);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }
    }
}
