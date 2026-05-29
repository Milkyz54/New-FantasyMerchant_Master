using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>Once-per-buildingId milestones for MP4 buy/place EXP (PlayerPrefs).</summary>
    public static class MerchantExpMilestoneStore
    {
        private const string BuyKey = "FantasyMerchant.MerchantExpMilestones.Buy.v1";
        private const string PlaceKey = "FantasyMerchant.MerchantExpMilestones.Place.v1";

        public static bool TryMarkFirstBuy(string buildingId)
        {
            return TryMarkFirst(TrimId(buildingId), BuyKey);
        }

        public static bool TryMarkFirstPlace(string buildingId)
        {
            return TryMarkFirst(TrimId(buildingId), PlaceKey);
        }

        public static void ClearForTests()
        {
            PlayerPrefs.DeleteKey(BuyKey);
            PlayerPrefs.DeleteKey(PlaceKey);
            PlayerPrefs.Save();
        }

        private static string TrimId(string buildingId)
        {
            return string.IsNullOrWhiteSpace(buildingId) ? string.Empty : buildingId.Trim();
        }

        private static bool TryMarkFirst(string id, string prefsKey)
        {
            if (string.IsNullOrEmpty(id))
            {
                return false;
            }

            HashSet<string> set = LoadSet(prefsKey);
            if (set.Contains(id))
            {
                return false;
            }

            set.Add(id);
            SaveSet(prefsKey, set);
            return true;
        }

        private static HashSet<string> LoadSet(string prefsKey)
        {
            string raw = PlayerPrefs.GetString(prefsKey, string.Empty);
            if (string.IsNullOrWhiteSpace(raw))
            {
                return new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            }

            string[] parts = raw.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
            return new HashSet<string>(parts, StringComparer.OrdinalIgnoreCase);
        }

        private static void SaveSet(string prefsKey, HashSet<string> set)
        {
            if (set == null || set.Count == 0)
            {
                PlayerPrefs.DeleteKey(prefsKey);
            }
            else
            {
                var list = new List<string>(set);
                list.Sort(StringComparer.OrdinalIgnoreCase);
                PlayerPrefs.SetString(prefsKey, string.Join("|", list));
            }

            PlayerPrefs.Save();
        }
    }
}
