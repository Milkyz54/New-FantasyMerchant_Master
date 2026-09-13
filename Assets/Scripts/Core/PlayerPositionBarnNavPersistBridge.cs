using System;
using FantasyMerchant.Farm;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Core
{
    /// <summary>
    /// Persists <see cref="BarnNavContext"/> alongside <see cref="PlayerPositionSaveBridge"/> so Save &amp; Quit inside Barn restores the correct pen.
    /// </summary>
    public static class PlayerPositionBarnNavPersistBridge
    {
        public const string PlayerPrefsKey = "FantasyMerchant.PlayerPositionBarnNav.v1";

        [Serializable]
        private sealed class SaveRootV1
        {
            public int schemaVersion = 1;
            public string penInstanceGuid;
            public float mainReturnX;
            public float mainReturnY;
            public float mainReturnZ;
        }

        public static void CaptureFromActiveNavContext()
        {
            Scene active = SceneManager.GetActiveScene();
            if (!active.IsValid()
                || !string.Equals(active.name, BarnNavContext.BarnSceneName, StringComparison.OrdinalIgnoreCase)
                || !BarnNavContext.HasActivePen)
            {
                ClearSaved();
                return;
            }

            Vector3 mainReturn = BarnNavContext.MainReturnWorldPosition;
            mainReturn.z = 0f;

            SaveRootV1 root = new SaveRootV1
            {
                penInstanceGuid = BarnNavContext.ActivePenInstanceGuid.Trim(),
                mainReturnX = mainReturn.x,
                mainReturnY = mainReturn.y,
                mainReturnZ = mainReturn.z
            };

            PlayerPrefs.SetString(PlayerPrefsKey, JsonUtility.ToJson(root));
            PlayerPrefs.Save();
        }

        public static bool TryLoad(out string penInstanceGuid, out Vector3 mainReturnWorldPosition)
        {
            penInstanceGuid = string.Empty;
            mainReturnWorldPosition = Vector3.zero;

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

            if (root == null || string.IsNullOrWhiteSpace(root.penInstanceGuid))
            {
                return false;
            }

            penInstanceGuid = root.penInstanceGuid.Trim();
            mainReturnWorldPosition = new Vector3(root.mainReturnX, root.mainReturnY, root.mainReturnZ);
            mainReturnWorldPosition.z = 0f;
            return true;
        }

        public static void TryApplyBeforeSceneRestore(string targetSceneName)
        {
            if (string.IsNullOrWhiteSpace(targetSceneName)
                || !string.Equals(targetSceneName, BarnNavContext.BarnSceneName, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (!TryLoad(out string penGuid, out Vector3 mainReturn))
            {
                return;
            }

            BarnNavContext.SetEntering(penGuid, mainReturn);
        }

        public static void ClearSaved()
        {
            if (!PlayerPrefs.HasKey(PlayerPrefsKey))
            {
                return;
            }

            PlayerPrefs.DeleteKey(PlayerPrefsKey);
            PlayerPrefs.Save();
        }
    }
}
