using System.Collections.Generic;

namespace FantasyMerchant.Economy
{
    /// <summary>
    /// V9 §4.2 (J2) — per-item market Q (pieces sold, recovering ×0.70 per day). Persisted via EconomyV9SaveBridge
    /// together with the last decay day; legacy saves have no entries → Q = 0 for every item (no migration).
    /// </summary>
    public static class MarketDemandState
    {
        private static readonly Dictionary<string, double> s_q = new Dictionary<string, double>(System.StringComparer.Ordinal);

        public static int LastDecayDayIndex { get; private set; } = -1;

        public static double GetQ(string itemId)
        {
            return !string.IsNullOrWhiteSpace(itemId) && s_q.TryGetValue(itemId.Trim(), out double q) ? q : 0.0;
        }

        public static void AddSold(string itemId, int amount)
        {
            if (string.IsNullOrWhiteSpace(itemId) || amount <= 0)
            {
                return;
            }

            string id = itemId.Trim();
            s_q[id] = GetQ(id) + amount;
        }

        /// <summary>Q ← Q × 0.70 once per new day index (idempotent for the same day).</summary>
        public static void ApplyDailyDecay(int dayIndex)
        {
            if (dayIndex >= 0 && dayIndex <= LastDecayDayIndex)
            {
                return;
            }

            var keys = new List<string>(s_q.Keys);
            for (int i = 0; i < keys.Count; i++)
            {
                double next = s_q[keys[i]] * MarketPriceRules.DailyQDecay;
                if (next < 0.0001)
                {
                    s_q.Remove(keys[i]);
                }
                else
                {
                    s_q[keys[i]] = next;
                }
            }

            if (dayIndex >= 0)
            {
                LastDecayDayIndex = dayIndex;
            }
        }

        public static void Capture(out string[] itemIds, out float[] qs, out int lastDecayDayIndex)
        {
            itemIds = new string[s_q.Count];
            qs = new float[s_q.Count];
            int i = 0;
            foreach (KeyValuePair<string, double> kv in s_q)
            {
                itemIds[i] = kv.Key;
                qs[i] = (float)kv.Value;
                i++;
            }

            lastDecayDayIndex = LastDecayDayIndex;
        }

        public static void Restore(string[] itemIds, float[] qs, int lastDecayDayIndex)
        {
            s_q.Clear();
            LastDecayDayIndex = lastDecayDayIndex < 0 ? -1 : lastDecayDayIndex;
            if (itemIds == null || qs == null)
            {
                return;
            }

            int n = itemIds.Length < qs.Length ? itemIds.Length : qs.Length;
            for (int i = 0; i < n; i++)
            {
                if (!string.IsNullOrWhiteSpace(itemIds[i]) && qs[i] > 0f)
                {
                    s_q[itemIds[i].Trim()] = qs[i];
                }
            }
        }

        public static void ResetForTests()
        {
            s_q.Clear();
            LastDecayDayIndex = -1;
        }
    }
}
