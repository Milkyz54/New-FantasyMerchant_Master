using System;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    [Serializable]
    public class MerchantProgressionRootJson
    {
        public int schemaVersion;
        public int maxLevel;
        public int[] levelThresholds;
    }

    /// <summary>Loads <c>Resources/Data/MerchantProgressionData.json</c> (MP1 display + gate sync).</summary>
    public static class MerchantProgressionDataCatalog
    {
        private const string ResourcePath = "Data/MerchantProgressionData";
        private static MerchantProgressionRootJson _cached;

        public static MerchantProgressionRootJson Data
        {
            get
            {
                if (_cached == null)
                {
                    Load();
                }

                return _cached;
            }
        }

        public static void EnsureLoaded()
        {
            _ = Data;
        }

        public static void Load()
        {
            TextAsset asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null || string.IsNullOrWhiteSpace(asset.text))
            {
                _cached = new MerchantProgressionRootJson
                {
                    schemaVersion = 1,
                    maxLevel = 10,
                    levelThresholds = new[] { 0, 80, 200, 380, 620, 920, 1280, 1700, 2200, 2800 }
                };
                return;
            }

            try
            {
                _cached = JsonUtility.FromJson<MerchantProgressionRootJson>(asset.text);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[MerchantProgressionDataCatalog] Parse failed: " + ex.Message);
                _cached = new MerchantProgressionRootJson { maxLevel = 10, levelThresholds = new[] { 0 } };
            }
        }

        public static void ClearCacheForTests()
        {
            _cached = null;
        }
    }
}
