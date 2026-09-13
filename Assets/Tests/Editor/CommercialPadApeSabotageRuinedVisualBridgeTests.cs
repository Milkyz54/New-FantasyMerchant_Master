using FantasyMerchant.City;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class CommercialPadApeSabotageRuinedVisualBridgeTests
    {
        [Test]
        public void ApplyRuinedVisual_TintsSpriteRed()
        {
            GameObject target = new GameObject("Placed_AMUSEMENT_PARK_test");
            SpriteRenderer sr = target.AddComponent<SpriteRenderer>();
            sr.color = Color.white;

            CommercialPadApeSabotageRuinedVisualBridge.ApplyRuinedVisual(target);

            Assert.AreEqual(CommercialPadApeSabotageRuinedVisualBridge.RuinedTint, sr.color);
            Object.DestroyImmediate(target);
        }
    }
}
