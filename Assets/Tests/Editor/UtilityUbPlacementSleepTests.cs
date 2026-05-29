using FantasyMerchant.Utilities;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class UtilityUbPlacementSleepTests
    {
        [SetUp]
        public void SetUp()
        {
            UtilityBlueprintRegistry.ResetForTests();
            UtilityPlacedBuildingSaveBridge.ClearForTests();
        }

        [Test]
        public void TryBuildStructure_UT003_MarksBuiltWhenUnlocked()
        {
            UtilityBlueprintRegistry.UnlockBlueprint("UT003");
            Assert.IsTrue(UtilityUbServicesRuntimeBridge.TryBuildStructure("UT003"));
            Assert.IsTrue(UtilityBlueprintRegistry.IsBuilt("UT003"));
        }

        [Test]
        public void MergeWithPersistedMarkers_KeepsPriorWhenLiveCaptureEmpty()
        {
            UtilityPlacedBuildingSaveBridge.SaveRootV1 prior = new UtilityPlacedBuildingSaveBridge.SaveRootV1
            {
                markers = new[]
                {
                    new UtilityPlacedBuildingSaveBridge.MarkerSnapshot
                    {
                        buildingCode = "UT002",
                        sceneName = "CityIndoor",
                        worldX = 3f,
                        worldY = 4f
                    }
                }
            };
            UnityEngine.PlayerPrefs.SetString(
                UtilityPlacedBuildingSaveBridge.PlayerPrefsKey,
                UnityEngine.JsonUtility.ToJson(prior));

            UtilityPlacedBuildingSaveBridge.MarkerSnapshot[] merged =
                UtilityPlacedBuildingMarkerCaptureMergeBridge.MergeWithPersistedMarkers(
                    System.Array.Empty<UtilityPlacedBuildingSaveBridge.MarkerSnapshot>());

            Assert.AreEqual(1, merged.Length);
            Assert.AreEqual("UT002", merged[0].buildingCode);
        }

        [Test]
        public void NotifyPlaced_PersistsMarkerSnapshot()
        {
            UtilityBlueprintRegistry.UnlockBlueprint("UT001");
            UtilityBlueprintRegistry.MarkBuilt("UT001");
            UtilityBuildingPlacementVisualBridge.SpawnPlacedMarker("UT001", new UnityEngine.Vector3(12f, -3f, 0f));

            UtilityPlacedBuildingPlacementPersistBridge.NotifyPlaced("UT001");

            Assert.IsTrue(UtilityPlacedBuildingSaveBridge.TryLoad(out UtilityPlacedBuildingSaveBridge.SaveRootV1 root));
            Assert.IsNotNull(root.markers);
            Assert.GreaterOrEqual(root.markers.Length, 1);
            Assert.AreEqual("UT001", root.markers[0].buildingCode);
            Assert.IsTrue(System.Array.Exists(root.builtBlueprints, c => c == "UT001"));
        }

        [Test]
        public void MergeWithPersistedMarkers_KeepsCityIndoorWhenSceneNotLoaded()
        {
            UtilityPlacedBuildingSaveBridge.SaveRootV1 prior = new UtilityPlacedBuildingSaveBridge.SaveRootV1
            {
                markers = new[]
                {
                    new UtilityPlacedBuildingSaveBridge.MarkerSnapshot
                    {
                        buildingCode = "UT001",
                        sceneName = "CityIndoor",
                        worldX = 10f,
                        worldY = 5f
                    }
                }
            };
            string json = UnityEngine.JsonUtility.ToJson(prior);
            UnityEngine.PlayerPrefs.SetString(UtilityPlacedBuildingSaveBridge.PlayerPrefsKey, json);

            UtilityPlacedBuildingSaveBridge.MarkerSnapshot[] merged =
                UtilityPlacedBuildingMarkerCaptureMergeBridge.MergeWithPersistedMarkers(
                    System.Array.Empty<UtilityPlacedBuildingSaveBridge.MarkerSnapshot>());

            Assert.AreEqual(1, merged.Length);
            Assert.AreEqual("UT001", merged[0].buildingCode);
            Assert.AreEqual("CityIndoor", merged[0].sceneName);
        }
    }
}
