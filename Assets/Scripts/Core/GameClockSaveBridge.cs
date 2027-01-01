using System;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Core
{
    /// <summary>
    /// Persists <see cref="GameClock"/> to <see cref="PlayerPrefs"/> (separate from frozen <see cref="SaveSystem"/>).
    /// </summary>
    public static class GameClockSaveBridge
    {
        public const string PlayerPrefsKey = "FantasyMerchant.GameClockSave.v1";

        [Serializable]
        private sealed class SaveRootV1
        {
            public int schemaVersion = 1;
            public int hour;
            public int minute;
            public int day;
            public int month;
            public int year;
        }

        public static void CaptureAndSave()
        {
            GameClock clock = ResolveClock();
            if (clock == null)
            {
                return;
            }

            SaveRootV1 root = new SaveRootV1
            {
                hour = clock.Hour,
                minute = clock.Minute,
                day = clock.Day,
                month = clock.Month,
                year = clock.Year
            };

            PlayerPrefs.SetString(PlayerPrefsKey, JsonUtility.ToJson(root));
            PlayerPrefs.Save();
        }

        public static bool TryApplySaved(GameClock clock)
        {
            if (clock == null || !TryLoad(out int hour, out int minute, out int day, out int month, out int year))
            {
                return false;
            }

            clock.SetTime(hour, minute, day, month, year);
            return true;
        }

        public static bool TryLoad(out int hour, out int minute, out int day, out int month, out int year)
        {
            hour = 6;
            minute = 0;
            day = 1;
            month = 1;
            year = 1;

            if (!PlayerPrefs.HasKey(PlayerPrefsKey))
            {
                return false;
            }

            string json = PlayerPrefs.GetString(PlayerPrefsKey, string.Empty);
            if (string.IsNullOrWhiteSpace(json))
            {
                return false;
            }

            SaveRootV1 root = SaveSystemSavePayloadParseRules.ReadRecord<SaveRootV1>(PlayerPrefsKey);
            if (root == null || root.schemaVersion < 1)
            {
                return false;
            }

            hour = Mathf.Clamp(root.hour, 0, 23);
            minute = Mathf.Clamp(root.minute, 0, 59);
            day = Mathf.Max(1, root.day);
            month = Mathf.Clamp(root.month, 1, 12);
            year = Mathf.Max(1, root.year);
            return true;
        }

        public static void ClearSaved()
        {
            if (PlayerPrefs.HasKey(PlayerPrefsKey))
            {
                PlayerPrefs.DeleteKey(PlayerPrefsKey);
            }
        }

        private static GameClock ResolveClock()
        {
            return UnityEngine.Object.FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);
        }
    }
}
