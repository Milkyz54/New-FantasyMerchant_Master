using System.Collections.Generic;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>
    /// V9 K3 (Q13) — one <see cref="TransactionId"/> per player sell command. The same command repeated within
    /// <see cref="DoubleClickWindowSeconds"/> (same owner + item + amount + price) reuses the id, so the replay guard
    /// returns the first result and a double-click never sells twice. Window is TARGET (VERIFY with playtest).
    /// </summary>
    public static class SellCommandIdCache
    {
        public const float DoubleClickWindowSeconds = 0.35f;

        private struct Entry
        {
            public string key;
            public float time;
            public TransactionId id;
        }

        private static readonly Dictionary<string, Entry> s_lastByOwner = new Dictionary<string, Entry>(System.StringComparer.Ordinal);

        public static TransactionId GetOrCreate(string owner, string commandKey)
        {
            return GetOrCreate(owner, commandKey, CurrentDayIndex(), Time.realtimeSinceStartup);
        }

        public static TransactionId GetOrCreate(string owner, string commandKey, int dayIndex, float nowSeconds)
        {
            string o = string.IsNullOrWhiteSpace(owner) ? "default" : owner;
            string k = commandKey ?? string.Empty;
            if (s_lastByOwner.TryGetValue(o, out Entry last)
                && last.key == k
                && nowSeconds - last.time >= 0f
                && nowSeconds - last.time <= DoubleClickWindowSeconds)
            {
                return last.id;
            }

            TransactionId id = TransactionReplayGuard.Next(o, dayIndex);
            s_lastByOwner[o] = new Entry { key = k, time = nowSeconds, id = id };
            return id;
        }

        public static int CurrentDayIndex()
        {
            DailyCycleSystem cycle = DailyCycleSystem.Instance;
            return cycle != null ? cycle.TotalDaysElapsed : 0;
        }

        public static void ResetForTests()
        {
            s_lastByOwner.Clear();
        }
    }
}
