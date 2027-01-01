using System;
using FantasyMerchant.House;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Core
{
    /// <summary>
    /// Persists hero world position + active scene to <see cref="PlayerPrefs"/> (separate from frozen <see cref="SaveSystem"/>).
    /// </summary>
    public static class PlayerPositionSaveBridge
    {
        public const string PlayerPrefsKey = "FantasyMerchant.PlayerPositionSave.v1";

        [Serializable]
        private sealed class SaveRootV1
        {
            public int schemaVersion = 1;
            public string sceneName;
            public float worldX;
            public float worldY;
            public float worldZ;
            public bool isInsideProceduralHouse;
            public float mainReturnX;
            public float mainReturnY;
            public float mainReturnZ;
            /// <summary>For a save made inside a shop, the door one came in by: 1 the street of the city, 2 the shore of the lake, 0 not known.</summary>
            public int shopDoor;
            public float shopDoorX;
            public float shopDoorY;
        }

        public static void CaptureAndSave()
        {
            GameObject player = ResolvePlayerGameObject();
            if (player == null)
            {
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            if (!active.IsValid() || string.IsNullOrWhiteSpace(active.name))
            {
                return;
            }

            Vector3 pos = player.transform.position;
            pos.z = 0f;

            SaveRootV1 root = new SaveRootV1
            {
                sceneName = active.name,
                worldX = pos.x,
                worldY = pos.y,
                worldZ = pos.z
            };

            HouseInteriorManager interior = HouseInteriorManager.Instance;
            if (interior != null && interior.IsInsideHouse)
            {
                Vector3 mainReturn = interior.GetMainWorldReturnPosition();
                mainReturn.z = 0f;
                root.isInsideProceduralHouse = true;
                root.mainReturnX = mainReturn.x;
                root.mainReturnY = mainReturn.y;
                root.mainReturnZ = mainReturn.z;
            }

            if (ShopInteriorRegistry.IsShopInteriorScene(active.name) && (LakeShopNavContext.IsFromLake || ShopNavContext.HasReturn))
            {
                Vector3 door = LakeShopNavContext.IsFromLake ? LakeShopNavContext.LakeReturnWorldPosition : ShopNavContext.CityReturnWorldPosition;
                root.shopDoor = LakeShopNavContext.IsFromLake ? 2 : 1;
                root.shopDoorX = door.x;
                root.shopDoorY = door.y;
            }

            string json = JsonUtility.ToJson(root);
            PlayerPrefs.SetString(PlayerPrefsKey, json);
            PlayerPrefs.Save();
        }

        public static bool TryLoad(out string sceneName, out Vector3 worldPosition, out bool isInsideProceduralHouse, out Vector3 mainReturnPosition)
        {
            sceneName = string.Empty;
            worldPosition = Vector3.zero;
            isInsideProceduralHouse = false;
            mainReturnPosition = Vector3.zero;

            if (!PlayerPrefs.HasKey(PlayerPrefsKey))
            {
                return false;
            }

            string json = PlayerPrefs.GetString(PlayerPrefsKey, string.Empty);
            if (string.IsNullOrWhiteSpace(json))
            {
                return false;
            }

            SaveRootV1 root;
            try
            {
                root = JsonUtility.FromJson<SaveRootV1>(json);
            }
            catch
            {
                return false;
            }

            if (root == null || string.IsNullOrWhiteSpace(root.sceneName))
            {
                return false;
            }

            sceneName = root.sceneName.Trim();
            worldPosition = new Vector3(root.worldX, root.worldY, root.worldZ);
            worldPosition.z = 0f;
            isInsideProceduralHouse = root.isInsideProceduralHouse;
            mainReturnPosition = new Vector3(root.mainReturnX, root.mainReturnY, root.mainReturnZ);
            mainReturnPosition.z = 0f;
            return true;
        }

        /// <summary>A game closed inside a shop has forgotten the door; told of it before the shop loads, its way out leads there again.</summary>
        public static void RecallShopDoor(string sceneName)
        {
            if (!ShopInteriorRegistry.IsShopInteriorScene(sceneName) || LakeShopNavContext.IsFromLake || ShopNavContext.HasReturn
                || !TryLoad(out string savedIn, out _, out _, out _) || !string.Equals(savedIn, sceneName, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            SaveRootV1 root = JsonUtility.FromJson<SaveRootV1>(PlayerPrefs.GetString(PlayerPrefsKey));
            Vector3 door = new Vector3(root.shopDoorX, root.shopDoorY, 0f);
            if (root.shopDoor == 1)
            {
                ShopNavContext.SetEntering(door);
            }
            else if (root.shopDoor == 2)
            {
                LakeShopNavContext.SetEnteringFromLake(door);
            }
        }

        public static bool IsSceneInBuildSettings(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                return false;
            }

            for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
            {
                string path = SceneUtility.GetScenePathByBuildIndex(i);
                if (string.IsNullOrWhiteSpace(path))
                {
                    continue;
                }

                string name = System.IO.Path.GetFileNameWithoutExtension(path);
                if (string.Equals(name, sceneName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        public static void ApplyRestore(string sceneName, Vector3 worldPosition, bool isInsideProceduralHouse, Vector3 mainReturnPosition)
        {
            if (!IsSceneInBuildSettings(sceneName))
            {
                Debug.LogWarning("[PlayerPositionSaveBridge] Saved scene not in build settings: " + sceneName);
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            bool sameScene = active.IsValid()
                && string.Equals(active.name, sceneName, StringComparison.OrdinalIgnoreCase);

            if (isInsideProceduralHouse
                && string.Equals(sceneName, CityNavContext.MainSceneName, StringComparison.OrdinalIgnoreCase))
            {
                HouseInteriorManager interior = HouseInteriorManager.Instance;
                if (interior != null && interior.TryResumeInsideHouseAtSavedState(worldPosition, mainReturnPosition))
                {
                    return;
                }
            }

            if (!sameScene)
            {
                if (DeathPenaltyHandler.BlockSceneLoadForTests
                    || PlayerPositionRestoreBridge.SuppressRestoreForTests
                    || PlayModeTestRuntimeGuard.ShouldSuppressGameplayBoot())
                {
                    return;
                }

                ZoneSceneTeleport.LoadSceneWithSpawn(sceneName, worldPosition);
                return;
            }

            if (string.Equals(sceneName, CityNavContext.MainSceneName, StringComparison.OrdinalIgnoreCase))
            {
                PlayerPositionMainLateApplyBridge.ScheduleApply(worldPosition);
                return;
            }

            ZoneSceneTeleport.ApplyToPlayer(worldPosition);
        }

        private static GameObject ResolvePlayerGameObject()
        {
            PlayerStats stats = PlayerStats.Instance ??
                UnityEngine.Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            if (stats != null)
            {
                return stats.gameObject;
            }

            return GameObject.FindGameObjectWithTag("Player");
        }
    }
}
