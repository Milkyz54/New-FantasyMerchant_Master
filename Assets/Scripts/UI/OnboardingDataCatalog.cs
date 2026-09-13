using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-D — loads Resources/Data/OnboardingData.json (day curve source of truth).</summary>
    public static class OnboardingDataCatalog
    {
        private const string ResourcePath = "Data/OnboardingData";

        private static bool loaded;
        private static readonly List<OnboardingDayUnlockJson> Entries = new List<OnboardingDayUnlockJson>();

        public static void EnsureLoaded()
        {
            if (loaded)
            {
                return;
            }

            loaded = true;
            TextAsset ta = Resources.Load<TextAsset>(ResourcePath);
            if (ta == null || string.IsNullOrWhiteSpace(ta.text))
            {
                Debug.LogWarning("[OnboardingDataCatalog] Missing OnboardingData.json.");
                return;
            }

            try
            {
                OnboardingDataRootJson root = JsonUtility.FromJson<OnboardingDataRootJson>(ta.text);
                if (root?.dayUnlocks == null)
                {
                    return;
                }

                for (int i = 0; i < root.dayUnlocks.Length; i++)
                {
                    OnboardingDayUnlockJson row = root.dayUnlocks[i];
                    if (row == null || row.day < 1)
                    {
                        continue;
                    }

                    Entries.Add(row);
                }

                Entries.Sort((a, b) => a.day.CompareTo(b.day));
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[OnboardingDataCatalog] Parse failed: " + ex.Message);
            }
        }

        public static void ResetForTests()
        {
            loaded = false;
            Entries.Clear();
        }

        public static IReadOnlyList<OnboardingDayUnlockJson> GetDayUnlocks()
        {
            EnsureLoaded();
            return Entries;
        }
    }
}
