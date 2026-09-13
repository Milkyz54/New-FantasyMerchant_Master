using System;
using System.Collections.Generic;
using FantasyMerchant.UI;
using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Utilities
{
    /// <summary>
    /// Persists utility blueprint registry, service tiers, and placed markers (separate from frozen <see cref="FantasyMerchant.Core.SaveSystem"/>).
    /// </summary>
    public static class UtilityPlacedBuildingSaveBridge
    {
        public const string PlayerPrefsKey = "FantasyMerchant.UtilityPlacementSave.v1";

        [Serializable]
        public sealed class MarkerSnapshot
        {
            public string buildingCode;
            public string sceneName;
            public float worldX;
            public float worldY;
            public float worldZ;
        }

        [Serializable]
        public sealed class TierSnapshot
        {
            public string buildingCode;
            public int tier;
        }

        [Serializable]
        public sealed class SaveRootV1
        {
            public int schemaVersion = 1;
            public string[] unlockedBlueprints;
            public string[] builtBlueprints;
            public MarkerSnapshot[] markers;
            public TierSnapshot[] serviceTiers;
        }

        public static void CaptureAndSave()
        {
            UtilitiesManager manager = UtilitiesManager.Instance;
            if (manager == null)
            {
                manager = UtilitiesManager.GetOrCreateForTests();
            }

            SaveRootV1 root = new SaveRootV1
            {
                unlockedBlueprints = UtilityBlueprintRegistry.GetUnlockedSnapshot(),
                builtBlueprints = UtilityBlueprintRegistry.GetBuiltSnapshot(),
                markers = UtilityPlacedBuildingMarkerPersistFilterBridge.FilterForPersist(
                    UtilityPlacedBuildingMarkerCaptureMergeBridge.MergeWithPersistedMarkers(CaptureMarkers())),
                serviceTiers = CaptureServiceTiers(manager)
            };

            string json = JsonUtility.ToJson(root);
            PlayerPrefs.SetString(PlayerPrefsKey, json);
            PlayerPrefs.Save();
        }

        public static bool TryLoad(out SaveRootV1 root)
        {
            root = null;
            if (!PlayerPrefs.HasKey(PlayerPrefsKey))
            {
                return false;
            }

            string json = PlayerPrefs.GetString(PlayerPrefsKey, string.Empty);
            if (string.IsNullOrWhiteSpace(json))
            {
                return false;
            }

            try
            {
                root = JsonUtility.FromJson<SaveRootV1>(json);
            }
            catch
            {
                return false;
            }

            return root != null && root.schemaVersion == 1;
        }

        public static void ClearForTests()
        {
            PlayerPrefs.DeleteKey(PlayerPrefsKey);
        }

        public static void ApplyRestoreToScene(Scene scene)
        {
            if (!scene.IsValid() || !TryLoad(out SaveRootV1 root))
            {
                return;
            }

            PhaseUnlockPopupRestoreSuppressBridge.Enter();
            try
            {
                UtilityBlueprintRegistry.RestoreSnapshot(root.unlockedBlueprints, root.builtBlueprints);
            }
            finally
            {
                PhaseUnlockPopupRestoreSuppressBridge.Exit();
            }
            UtilitiesManager manager = UtilitiesManager.GetOrCreateForTests();
            RestoreServiceTiers(manager, root.serviceTiers);
            DestroyUtilityMarkersInScene(scene);

            if (root.markers == null)
            {
                UtilityPlacedBuildingClickRetrofitBridge.RetrofitScene(scene);
                UtilityMaintenanceSyncBridge.SyncFromRegistry(manager);
                UtilityHappinessDayAdvanceBridge.ApplyToCityScores(manager);
                return;
            }

            for (int i = 0; i < root.markers.Length; i++)
            {
                MarkerSnapshot marker = root.markers[i];
                if (marker == null
                    || string.IsNullOrWhiteSpace(marker.buildingCode)
                    || string.IsNullOrWhiteSpace(marker.sceneName)
                    || !string.Equals(marker.sceneName, scene.name, StringComparison.OrdinalIgnoreCase)
                    || !UtilityPlacedBuildingMarkerPersistFilterBridge.ShouldRestoreMarker(marker))
                {
                    continue;
                }

                Vector3 pos = new Vector3(marker.worldX, marker.worldY, marker.worldZ);
                UtilityBuildingPlacementVisualBridge.SpawnPlacedMarker(marker.buildingCode, pos);
            }

            UtilityPlacedBuildingClickRetrofitBridge.RetrofitScene(scene);
            UtilityMaintenanceSyncBridge.SyncFromRegistry(manager);
            UtilityHappinessDayAdvanceBridge.ApplyToCityScores(manager);
        }

        private static MarkerSnapshot[] CaptureMarkers()
        {
            UtilityPlacedBuildingMarkerTag[] tags = UnityEngine.Object.FindObjectsByType<UtilityPlacedBuildingMarkerTag>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            List<MarkerSnapshot> snapshots = new List<MarkerSnapshot>(tags.Length);
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < tags.Length; i++)
            {
                UtilityPlacedBuildingMarkerTag tag = tags[i];
                Transform t = tag != null ? tag.transform : null;
                if (t == null || string.IsNullOrWhiteSpace(tag.BuildingCode))
                {
                    continue;
                }

                string code = tag.BuildingCode.Trim();
                if (!UtilityBlueprintRegistry.IsUtilityBuildingCode(code))
                {
                    continue;
                }

                string sceneName = t.gameObject.scene.name ?? string.Empty;
                string key = sceneName + "|" + code;
                if (!seen.Add(key))
                {
                    continue;
                }

                Vector3 pos = t.position;
                pos.z = 0f;
                snapshots.Add(new MarkerSnapshot
                {
                    buildingCode = code,
                    sceneName = sceneName,
                    worldX = pos.x,
                    worldY = pos.y,
                    worldZ = pos.z
                });
            }

            return snapshots.ToArray();
        }

        private static TierSnapshot[] CaptureServiceTiers(UtilitiesManager manager)
        {
            if (manager == null)
            {
                return Array.Empty<TierSnapshot>();
            }

            return new[]
            {
                CreateTierSnapshot("UT001", manager.Electricity),
                CreateTierSnapshot("UT002", manager.Sanitation),
                CreateTierSnapshot("UT003", UtilityUbServicesRuntimeBridge.GetService("UT003")),
                CreateTierSnapshot("UT004", UtilityUbServicesRuntimeBridge.GetService("UT004"))
            };
        }

        private static TierSnapshot CreateTierSnapshot(string buildingCode, UtilityService service)
        {
            return new TierSnapshot
            {
                buildingCode = buildingCode,
                tier = service != null ? service.Tier : 0
            };
        }

        private static void RestoreServiceTiers(UtilitiesManager manager, TierSnapshot[] tiers)
        {
            if (manager == null || tiers == null)
            {
                return;
            }

            for (int i = 0; i < tiers.Length; i++)
            {
                TierSnapshot entry = tiers[i];
                if (entry == null || entry.tier < 1 || string.IsNullOrWhiteSpace(entry.buildingCode))
                {
                    continue;
                }

                UtilityService service = manager.GetServiceByBuildingCode(entry.buildingCode);
                service ??= UtilityUbServicesRuntimeBridge.GetService(entry.buildingCode);
                service?.SetTierForTesting(entry.tier);
            }
        }

        private static void DestroyUtilityMarkersInScene(Scene scene)
        {
            if (!scene.IsValid())
            {
                return;
            }

            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                DestroyUtilityMarkersRecursive(roots[r].transform);
            }
        }

        private static void DestroyUtilityMarkersRecursive(Transform root)
        {
            if (root == null)
            {
                return;
            }

            if (root.name.StartsWith("Placed_UT", StringComparison.OrdinalIgnoreCase))
            {
                UnityEngine.Object.Destroy(root.gameObject);
                return;
            }

            for (int i = root.childCount - 1; i >= 0; i--)
            {
                DestroyUtilityMarkersRecursive(root.GetChild(i));
            }
        }
    }
}
