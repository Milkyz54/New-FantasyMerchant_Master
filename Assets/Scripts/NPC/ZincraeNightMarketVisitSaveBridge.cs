using System;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.NPC
{
    /// <summary>Persists Zincrae/Note spawn + BossHeart rolls for the current night visit (§HS11).</summary>
    public static class ZincraeNightMarketVisitSaveBridge
    {
        public const string PlayerPrefsKey = "FantasyMerchant.ZincraeNightMarketVisit.v1";

        public enum VisitSpawnKind
        {
            None = 0,
            Zincrae = 1,
            Note = 2,
            Empty = 3
        }

        [Serializable]
        private sealed class SaveRootV1
        {
            public int schemaVersion = 1;
            public int dayTick;
            public int spawnKind;
            public int rollsUsed;
        }

        public static int ResolveDayTick()
        {
            DailyCycleSystem cycle = DailyCycleSystem.Instance != null ? DailyCycleSystem.Instance : UnityEngine.Object.FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            return cycle != null ? cycle.TotalDaysElapsed : 0;
        }

        public static bool TryGetVisitForCurrentDay(out VisitSpawnKind kind, out int rollsUsed)
        {
            return TryGetVisitForDayTick(ResolveDayTick(), out kind, out rollsUsed);
        }

        public static bool TryGetVisitForDayTick(int dayTick, out VisitSpawnKind kind, out int rollsUsed)
        {
            kind = VisitSpawnKind.None;
            rollsUsed = 0;
            if (!TryLoad(out SaveRootV1 root) || root == null || root.dayTick != dayTick)
            {
                return false;
            }

            if (root.spawnKind < (int)VisitSpawnKind.Zincrae || root.spawnKind > (int)VisitSpawnKind.Empty)
            {
                return false;
            }

            kind = (VisitSpawnKind)root.spawnKind;
            rollsUsed = Mathf.Max(0, root.rollsUsed);
            return true;
        }

        public static void CaptureVisit(int dayTick, VisitSpawnKind kind, int rollsUsed)
        {
            SaveRootV1 root = new SaveRootV1
            {
                dayTick = dayTick,
                spawnKind = (int)kind,
                rollsUsed = Mathf.Max(0, rollsUsed)
            };
            PlayerPrefs.SetString(PlayerPrefsKey, JsonUtility.ToJson(root));
            PlayerPrefs.Save();
        }

        public static void CaptureRollsUsed(int rollsUsed)
        {
            if (!TryLoad(out SaveRootV1 root) || root == null)
            {
                return;
            }

            root.rollsUsed = Mathf.Max(0, rollsUsed);
            PlayerPrefs.SetString(PlayerPrefsKey, JsonUtility.ToJson(root));
            PlayerPrefs.Save();
        }

        public static void ClearForTests()
        {
            PlayerPrefs.DeleteKey(PlayerPrefsKey);
            PlayerPrefs.Save();
        }

        private static bool TryLoad(out SaveRootV1 root)
        {
            root = null;
            if (!PlayerPrefs.HasKey(PlayerPrefsKey))
            {
                return false;
            }

            string json = PlayerPrefs.GetString(PlayerPrefsKey, string.Empty);
            if (string.IsNullOrWhiteSpace(json))
            {
                return false;
            }

            try
            {
                root = JsonUtility.FromJson<SaveRootV1>(json);
                return root != null;
            }
            catch
            {
                return false;
            }
        }
    }
}
