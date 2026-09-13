using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>§P4-A — loads Resources/Data/SynergyPairs.json (10 synergy pairs).</summary>
    public static class BuildingSynergyPairsCatalog
    {
        private const string ResourcePath = "Data/SynergyPairs";

        private static bool loaded;
        private static BuildingSynergyPairsRootJson root;
        private static readonly List<BuildingSynergyPairJson> pairs = new List<BuildingSynergyPairJson>();
        private static readonly Dictionary<string, BuildingSynergyPairJson> byId =
            new Dictionary<string, BuildingSynergyPairJson>(StringComparer.OrdinalIgnoreCase);

        public static void EnsureLoaded()
        {
            if (loaded)
            {
                return;
            }

            loaded = true;
            pairs.Clear();
            byId.Clear();
            root = null;

            TextAsset ta = Resources.Load<TextAsset>(ResourcePath);
            if (ta == null || string.IsNullOrWhiteSpace(ta.text))
            {
                Debug.LogWarning("[BuildingSynergyPairsCatalog] Missing Resources/" + ResourcePath);
                return;
            }

            try
            {
                root = JsonUtility.FromJson<BuildingSynergyPairsRootJson>(ta.text);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[BuildingSynergyPairsCatalog] Parse failed: " + ex.Message);
                return;
            }

            if (root?.synergyPairs == null)
            {
                return;
            }

            for (int i = 0; i < root.synergyPairs.Length; i++)
            {
                BuildingSynergyPairJson row = root.synergyPairs[i];
                if (row == null || string.IsNullOrWhiteSpace(row.synergyID))
                {
                    continue;
                }

                string id = row.synergyID.Trim();
                pairs.Add(row);
                byId[id] = row;
            }
        }

        public static void ResetForTests()
        {
            loaded = false;
            root = null;
            pairs.Clear();
            byId.Clear();
        }

        public static int SchemaVersion
        {
            get
            {
                EnsureLoaded();
                return root != null ? root.schemaVersion : 0;
            }
        }

        public static IReadOnlyList<BuildingSynergyPairJson> Pairs
        {
            get
            {
                EnsureLoaded();
                return pairs;
            }
        }

        public static bool TryGetPair(string synergyId, out BuildingSynergyPairJson pair)
        {
            EnsureLoaded();
            pair = null;
            if (string.IsNullOrWhiteSpace(synergyId))
            {
                return false;
            }

            return byId.TryGetValue(synergyId.Trim(), out pair) && pair != null;
        }
    }
}
