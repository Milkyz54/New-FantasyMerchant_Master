using System;
using System.Collections.Generic;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>
    /// Remembers which chests were opened on the current day. It is written the moment a chest opens, like the hero's bag, so
    /// neither walking back in nor restarting the game fills a chest again before the next day.
    /// </summary>
    public static class DungeonChestSaveBridge
    {
        public const string PlayerPrefsKey = "FantasyMerchant.DungeonChests.v1";

        [Serializable]
        private sealed class SaveRootV1
        {
            public int schemaVersion = 1;
            public int dayTick;
            public List<string> opened = new List<string>();
        }

        public static int Today => DailyCycleSystem.Instance != null ? DailyCycleSystem.Instance.TotalDaysElapsed : 0;

        public static bool IsOpened(int dayTick, int floor, int index)
        {
            SaveRootV1 root = Load();
            return root.dayTick == dayTick && root.opened.Contains(Id(floor, index));
        }

        public static void MarkOpened(int dayTick, int floor, int index)
        {
            SaveRootV1 root = Load();
            if (root.dayTick != dayTick) root = new SaveRootV1 { dayTick = dayTick };
            if (!root.opened.Contains(Id(floor, index))) root.opened.Add(Id(floor, index));
            PlayerPrefs.SetString(PlayerPrefsKey, JsonUtility.ToJson(root));
            PlayerPrefs.Save();
        }

        public static void ClearSaved()
        {
            PlayerPrefs.DeleteKey(PlayerPrefsKey);
            PlayerPrefs.Save();
        }

        private static string Id(int floor, int index) => floor + ":" + index;

        private static SaveRootV1 Load()
        {
            try
            {
                SaveRootV1 root = JsonUtility.FromJson<SaveRootV1>(PlayerPrefs.GetString(PlayerPrefsKey, string.Empty));
                if (root != null)
                {
                    root.opened ??= new List<string>();
                    return root;
                }
            }
            catch (ArgumentException)
            {
                // Unreadable: treat every chest as closed rather than stop the floor from being built.
            }

            return new SaveRootV1();
        }
    }
}
