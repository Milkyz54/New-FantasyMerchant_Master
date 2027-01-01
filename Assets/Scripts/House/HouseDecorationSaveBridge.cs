using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// Persists <see cref="HouseDecorationSystem"/> virtual inventory (Phase 1A) and later
    /// placements (Phase 1C) to <see cref="PlayerPrefs"/> — separate from main
    /// <see cref="FantasyMerchant.Core.SaveSystem"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HouseDecorationSaveBridge : MonoBehaviour
    {
        public const string PlayerPrefsKey = "FantasyMerchant.HouseDecorationSave.v1";

        private const string HostObjectName = "__HouseDecorationSaveBridge";

        [Serializable]
        private class SaveRootV1
        {
            public int schemaVersion = 1;
            public VirtualInvEntry[] virtualInventory = Array.Empty<VirtualInvEntry>();
            public FurnitureItem[] placements = Array.Empty<FurnitureItem>();
        }

        [Serializable]
        private class VirtualInvEntry
        {
            public string id;
            public int count;
        }

        private bool subscribed;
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
            host.AddComponent<HouseDecorationSaveBridge>();
        }

        private void Update()
        {
            HouseDecorationSystem sys = HouseDecorationSystem.Instance;
            if (sys == null)
            {
                return;
            }

            if (!loadedOnce)
            {
                TryLoad(sys);
                loadedOnce = true;
            }

            if (!subscribed)
            {
                sys.OnInventoryChanged += HandleInventoryChanged;
                sys.OnPlacementsChanged += HandlePlacementsChanged;
                subscribed = true;
            }
        }

        private void OnDisable()
        {
            HouseDecorationSystem sys = HouseDecorationSystem.Instance;
            if (sys != null)
            {
                sys.OnInventoryChanged -= HandleInventoryChanged;
                sys.OnPlacementsChanged -= HandlePlacementsChanged;
            }

            subscribed = false;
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

        private void HandleInventoryChanged()
        {
            Save();
        }

        private void HandlePlacementsChanged()
        {
            Save();
        }

        private void TryLoad(HouseDecorationSystem sys)
        {
            if (!PlayerPrefs.HasKey(PlayerPrefsKey))
            {
                return;
            }

            string json = PlayerPrefs.GetString(PlayerPrefsKey, string.Empty);
            if (string.IsNullOrWhiteSpace(json))
            {
                return;
            }

            SaveRootV1 root = Core.SaveSystemSavePayloadParseRules.ReadRecord<SaveRootV1>(PlayerPrefsKey);
            if (root == null || root.virtualInventory == null)
            {
                return;
            }

            Dictionary<string, int> dict = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < root.virtualInventory.Length; i++)
            {
                VirtualInvEntry e = root.virtualInventory[i];
                if (e == null || string.IsNullOrWhiteSpace(e.id) || e.count <= 0)
                {
                    continue;
                }

                dict[e.id.Trim()] = e.count;
            }

            sys.ReplaceVirtualInventoryFromSave(dict);
            if (root.placements != null && root.placements.Length > 0)
            {
                sys.ReplacePlacementsFromSave(root.placements);
            }
            else
            {
                sys.ReplacePlacementsFromSave(Array.Empty<FurnitureItem>());
            }

            Debug.Log("[HouseDecorationSaveBridge] Restored virtual inventory (" + dict.Count + " ids) + placements.");
        }

        private void Save()
        {
            HouseDecorationSystem sys = HouseDecorationSystem.Instance;
            if (sys == null)
            {
                return;
            }

            SaveRootV1 root = new SaveRootV1
            {
                schemaVersion = 1,
                virtualInventory = BuildVirtualEntries(sys),
                placements = BuildPlacementEntries(sys)
            };

            string json = JsonUtility.ToJson(root);
            PlayerPrefs.SetString(PlayerPrefsKey, json);
            PlayerPrefs.Save();
        }

        private static VirtualInvEntry[] BuildVirtualEntries(HouseDecorationSystem sys)
        {
            Dictionary<string, int> copy = sys.CopyVirtualInventory();
            if (copy.Count == 0)
            {
                return Array.Empty<VirtualInvEntry>();
            }

            List<VirtualInvEntry> list = new List<VirtualInvEntry>(copy.Count);
            foreach (KeyValuePair<string, int> kv in copy)
            {
                if (kv.Value <= 0)
                {
                    continue;
                }

                list.Add(new VirtualInvEntry { id = kv.Key, count = kv.Value });
            }

            return list.ToArray();
        }

        private static FurnitureItem[] BuildPlacementEntries(HouseDecorationSystem sys)
        {
            IReadOnlyList<FurnitureItem> list = sys.GetPlacedItems();
            if (list == null || list.Count == 0)
            {
                return Array.Empty<FurnitureItem>();
            }

            List<FurnitureItem> outList = new List<FurnitureItem>(list.Count);
            for (int i = 0; i < list.Count; i++)
            {
                FurnitureItem src = list[i];
                if (src == null)
                {
                    continue;
                }

                outList.Add(new FurnitureItem
                {
                    instanceGuid = src.instanceGuid,
                    itemId = src.itemId,
                    posX = src.posX,
                    posY = src.posY,
                    rotation = src.rotation
                });
            }

            return outList.ToArray();
        }

        [ContextMenu("Clear House Decoration Save")]
        private void DebugClearSave()
        {
            PlayerPrefs.DeleteKey(PlayerPrefsKey);
            PlayerPrefs.Save();
            HouseDecorationSystem sys = HouseDecorationSystem.Instance;
            if (sys != null)
            {
                sys.ReplaceVirtualInventoryFromSave(new Dictionary<string, int>());
                sys.ReplacePlacementsFromSave(Array.Empty<FurnitureItem>());
            }

            Debug.Log("[HouseDecorationSaveBridge] Cleared PlayerPrefs key + in-memory virtual inventory + placements.");
        }

        [ContextMenu("Force Save Now")]
        private void DebugForceSave()
        {
            Save();
            Debug.Log("[HouseDecorationSaveBridge] Force-saved.");
        }
    }
}
