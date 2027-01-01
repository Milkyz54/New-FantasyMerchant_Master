using System;
using System.Collections.Generic;
using FantasyMerchant.House;
using UnityEngine;

namespace FantasyMerchant.Core
{
    /// <summary>Only the result of this startup, never persisted or sent to another machine.</summary>
    public static class RecoveryReport
    {
        public const string Heading = "Save recovery";
        public const string Back = "Back at your last save.";
        public const string Furniture = "Home furnishings restored.";
        public const string FurnitureReset = "Home furnishings could not be read and were reset.";
        public const string Restored = "Damaged records were restored.";
        public const string Reset = "Some unreadable records were reset.";
        private static bool quiet, changed, shown;
        private static string backup;
        private static readonly List<string> lines = new();

        internal static void Begin()
        {
            quiet = PlayerPrefs.HasKey("FantasyMerchant.PendingNewProfile.v1");
            changed = shown = false;
            backup = null;
            lines.Clear();
        }

        internal static void Transfer() => quiet = true;

        internal static void Backup(string raw)
        {
            if (!SaveSystemSavePayloadParseRules.TryParseRaw(raw, out var file)) return;
            backup = $"Backup loaded. Day {Mathf.Max(1, file.currentDay, file.totalGameDaysElapsed + 1)} · {file.gold} G";
        }

        [Serializable] private sealed class Probe { public int version; }

        internal static void BeforeRestore(string key, bool present, string saved)
        {
            if (quiet) return;
            string current = PlayerPrefs.GetString(key);
            if (!present && (key == HouseTierSaveBridge.PlayerPrefsKey || key == "FantasyMerchant.HeartEventSave.v1") &&
                (current == "{\"schemaVersion\":1,\"houseTier\":1}" || current == "{\"version\":1,\"entries\":[]}")) return;

            bool broken = present && !PlayerPrefs.HasKey(key);
            if (current.TrimStart().StartsWith("{") || present && !string.IsNullOrEmpty(saved) && saved.TrimStart().StartsWith("{"))
            {
                try { broken |= JsonUtility.FromJson<Probe>(current) == null; }
                catch (ArgumentException) { broken = true; }
            }
            if (broken) Record(key, present);
            else changed = true;
        }

        internal static void Record(string key, bool restored)
        {
            string line = key == HouseDecorationSaveBridge.PlayerPrefsKey
                ? restored ? Furniture : FurnitureReset
                : restored ? Restored : Reset;
            if (!lines.Contains(line)) lines.Add(line);
        }

        public static bool Take(out string message, out bool hint)
        {
            message = null;
            hint = false;
            if (quiet || shown || backup == null && lines.Count == 0 && !changed) return false;
            shown = true;
            if (backup != null) lines.Insert(0, backup);
            hint = lines.Count == 0;
            message = hint ? Back : string.Join("\n", lines);
            return true;
        }
    }
}
