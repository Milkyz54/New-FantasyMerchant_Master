using FantasyMerchant.City;
using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Tests.Editor
{
    public class CommercialPadApeSabotagePlacedMarkerBridgeTests
    {
        [Test]
        public void CollectPadMarkers_IncludesPlacedAmusementParkOnPad()
        {
            Scene scene = EditorSceneManager.GetActiveScene();
            GameObject placed = new GameObject("Placed_AMUSEMENT_PARK_abc12345");
            placed.transform.position = CityIndoorCommercialZoneLayoutRules.ZoneCenter
                + CityIndoorCommercialZoneLayoutRules.BuildingPadLocalOffset;

            try
            {
                var visuals = new System.Collections.Generic.List<GameObject>();
                CommercialPadApeSabotagePlacedMarkerBridge.CollectPadMarkers(scene, visuals);

                Assert.AreEqual(1, visuals.Count);
                Assert.AreEqual(placed, visuals[0]);
            }
            finally
            {
                Object.DestroyImmediate(placed);
            }
        }
    }
}
