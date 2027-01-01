using System;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// Persists house expansion tier separately from <see cref="HouseDecorationSaveBridge"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HouseTierSaveBridge : MonoBehaviour
    {
        public const string PlayerPrefsKey = "FantasyMerchant.HouseTierSave.v1";

        private const string HostObjectName = "__HouseTierSaveBridge";

        [Serializable]
        private class SaveRootV1
        {
            public int schemaVersion = 1;
            public int houseTier = 1;
        }

        private bool loadedOnce;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (GameObject.Find(HostObjectName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            DontDestroyOnLoad(host);
            host.AddComponent<HouseTierSaveBridge>();
        }

        private void Update()
        {
            HouseTierSystem sys = HouseTierSystem.Instance;
            if (sys == null)
            {
                return;
            }

            if (!loadedOnce)
            {
                TryLoad(sys);
                loadedOnce = true;
                sys.OnHouseTierChanged += HandleTierChanged;
            }
        }

        private void OnDestroy()
        {
            HouseTierSystem sys = HouseTierSystem.Instance;
            if (sys != null)
            {
                sys.OnHouseTierChanged -= HandleTierChanged;
            }
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused && loadedOnce)
            {
                Save();
            }
        }

        private void OnApplicationQuit()
        {
            if (loadedOnce) Save();        // never write an empty house over one that was not read yet
        }

        private void HandleTierChanged()
        {
            Save();
        }

        private void TryLoad(HouseTierSystem sys)
        {
            if (!PlayerPrefs.HasKey(PlayerPrefsKey))
            {
                sys.SetTierSilent(HouseTierSystem.MinTier);
                return;
            }

            string json = PlayerPrefs.GetString(PlayerPrefsKey, string.Empty);
            if (string.IsNullOrWhiteSpace(json))
            {
                sys.SetTierSilent(HouseTierSystem.MinTier);
                return;
            }

            SaveRootV1 root = Core.SaveSystemSavePayloadParseRules.ReadRecord<SaveRootV1>(PlayerPrefsKey);
            if (root == null)
            {
                sys.SetTierSilent(HouseTierSystem.MinTier);
                return;
            }

            int tier = Mathf.Clamp(root.houseTier, HouseTierSystem.MinTier, HouseTierSystem.MaxTier);
            sys.ApplyTierFromSave(tier);
            Debug.Log("[HouseTierSaveBridge] Restored house tier " + tier + ".");
        }

        private void Save()
        {
            HouseTierSystem sys = HouseTierSystem.Instance;
            if (sys == null)
            {
                return;
            }

            SaveRootV1 root = new SaveRootV1
            {
                schemaVersion = 1,
                houseTier = sys.CurrentTier
            };

            string json = JsonUtility.ToJson(root);
            PlayerPrefs.SetString(PlayerPrefsKey, json);
            PlayerPrefs.Save();
        }

        [ContextMenu("Clear House Tier Save")]
        private void DebugClearSave()
        {
            PlayerPrefs.DeleteKey(PlayerPrefsKey);
            PlayerPrefs.Save();
            HouseTierSystem sys = HouseTierSystem.Instance;
            if (sys != null)
            {
                sys.SetTierSilent(HouseTierSystem.MinTier);
            }

            Debug.Log("[HouseTierSaveBridge] Cleared tier save.");
        }
    }
}
