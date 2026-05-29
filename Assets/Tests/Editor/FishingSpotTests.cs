using FantasyMerchant.Fishing;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FishingSpotTests
    {
        [Test]
        public void FishingSpot_Common_DefinesRarityCommon()
        {
            var go = new GameObject("FishingSpot_Common");
            try
            {
                go.AddComponent<BoxCollider2D>();
                FishingSpot spot = go.AddComponent<FishingSpot>();
                spot.ConfigureZone(FishRarity.Common);
                Assert.AreEqual(FishRarity.Common, spot.ZoneRarity);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void FishingSpot_Rare_DefinesRarityRare()
        {
            var go = new GameObject("FishingSpot_Rare");
            try
            {
                go.AddComponent<BoxCollider2D>();
                FishingSpot spot = go.AddComponent<FishingSpot>();
                spot.ConfigureZone(FishRarity.Rare);
                Assert.AreEqual(FishRarity.Rare, spot.ZoneRarity);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void FishingSpot_Legendary_DefinesRarityLegendary()
        {
            var go = new GameObject("FishingSpot_Legendary");
            try
            {
                go.AddComponent<BoxCollider2D>();
                FishingSpot spot = go.AddComponent<FishingSpot>();
                spot.ConfigureZone(FishRarity.Legendary);
                Assert.AreEqual(FishRarity.Legendary, spot.ZoneRarity);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }
    }
}
