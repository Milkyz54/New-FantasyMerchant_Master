using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FarmEnhancementD5RulesTests
    {
        [Test]
        public void ShouldTurnOnAtHour_20_ReturnsTrue()
        {
            Assert.IsTrue(FarmLightControllerRules.ShouldTurnOnAtHour(20));
        }

        [Test]
        public void ShouldTurnOffAtHour_6_ReturnsTrue()
        {
            Assert.IsTrue(FarmLightControllerRules.ShouldTurnOffAtHour(6));
        }

        [Test]
        public void ShouldTurnOnAtHour_OtherHours_ReturnsFalse()
        {
            Assert.IsFalse(FarmLightControllerRules.ShouldTurnOnAtHour(19));
            Assert.IsFalse(FarmLightControllerRules.ShouldTurnOnAtHour(6));
            Assert.IsFalse(FarmLightControllerRules.ShouldTurnOnAtHour(12));
        }

        [Test]
        public void ShouldLightsBeOnAtHour_NightWindow()
        {
            Assert.IsTrue(FarmLightControllerRules.ShouldLightsBeOnAtHour(20));
            Assert.IsTrue(FarmLightControllerRules.ShouldLightsBeOnAtHour(23));
            Assert.IsTrue(FarmLightControllerRules.ShouldLightsBeOnAtHour(0));
            Assert.IsTrue(FarmLightControllerRules.ShouldLightsBeOnAtHour(5));
            Assert.IsFalse(FarmLightControllerRules.ShouldLightsBeOnAtHour(6));
            Assert.IsFalse(FarmLightControllerRules.ShouldLightsBeOnAtHour(19));
        }

        [Test]
        public void IsPathLightItemId_OnlyFarmDecoLt()
        {
            Assert.IsTrue(FarmLightControllerRules.IsPathLightItemId("FarmDecoLt01"));
            Assert.IsTrue(FarmLightControllerRules.IsPathLightItemId("FarmDecoLt03"));
            Assert.IsFalse(FarmLightControllerRules.IsPathLightItemId("FarmDecoSp01"));
            Assert.IsFalse(FarmLightControllerRules.IsPathLightItemId("BED_01"));
        }

        [Test]
        public void TryParseItemId_FromVisualObjectName()
        {
            Assert.IsTrue(
                FarmPathLightVisualSyncBridge.TryParseItemId("FarmDeco_FarmDecoLt01_ab12cd34", out string itemId));
            Assert.AreEqual("FarmDecoLt01", itemId);
            Assert.IsFalse(FarmPathLightVisualSyncBridge.TryParseItemId("FarmDecoSp01", out _));
        }

        [Test]
        public void ShouldTurnOffAtHour_6_IsExclusiveFromNightWindow()
        {
            Assert.IsTrue(FarmLightControllerRules.ShouldLightsBeOnAtHour(5));
            Assert.IsFalse(FarmLightControllerRules.ShouldLightsBeOnAtHour(6));
            Assert.IsTrue(FarmLightControllerRules.ShouldTurnOffAtHour(6));
        }

        [Test]
        public void FarmPathLightVisual_SetLit_TogglesSpriteTint()
        {
            GameObject go = new GameObject("FarmDeco_FarmDecoLt01_test");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            FarmPathLightVisual visual = go.AddComponent<FarmPathLightVisual>();
            visual.Configure("FarmDecoLt01");

            visual.SetLit(false);
            Color offColor = sr.color;
            visual.SetLit(true);
            Color onColor = sr.color;

            Assert.AreNotEqual(offColor, onColor);
            Assert.IsTrue(visual.IsLit);
            UnityEngine.Object.DestroyImmediate(go);
        }
    }
}
