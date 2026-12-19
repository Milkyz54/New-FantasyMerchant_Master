using System.Collections.Generic;
using System.Text;

namespace FantasyMerchant.UI
{
    /// <summary>Ring buffer of daily P&amp;L for the economy dashboard (7 days).</summary>
    public static class EconomyDashboardHistoryRules
    {
        public const int MaxDays = 7;

        private static readonly int[] DailyPnl = new int[MaxDays];
        private static int count;

        public static int Count => count;

        public static void RecordDayPnl(int pnl)
        {
            if (count < MaxDays)
            {
                DailyPnl[count] = pnl;
                count++;
                return;
            }

            for (int i = 1; i < MaxDays; i++)
            {
                DailyPnl[i - 1] = DailyPnl[i];
            }

            DailyPnl[MaxDays - 1] = pnl;
        }

        public static void CopyPnlValues(int[] destination, out int written)
        {
            written = 0;
            if (destination == null || count <= 0)
            {
                return;
            }

            written = UnityEngine.Mathf.Min(count, destination.Length);
            int start = count - written;
            for (int i = 0; i < written; i++)
            {
                destination[i] = DailyPnl[start + i];
            }
        }

        public static string FormatHistoryLines()
        {
            if (count <= 0)
            {
                return "No daily history yet.";
            }

            var builder = new StringBuilder(128);
            for (int i = 0; i < count; i++)
            {
                int daysAgo = count - 1 - i;
                // A day is recorded when it ends, so the newest row is never the day being played.
                string label = daysAgo == 0 ? "Yesterday" : $"Day -{daysAgo}";
                int pnl = DailyPnl[i];
                string sign = pnl >= 0 ? "+" : string.Empty;
                builder.Append(label).Append(": ").Append(sign).Append(pnl).Append('G');
                if (i < count - 1)
                {
                    builder.Append('\n');
                }
            }

            return builder.ToString();
        }

        public static void Clear()
        {
            count = 0;
            for (int i = 0; i < DailyPnl.Length; i++)
            {
                DailyPnl[i] = 0;
            }
        }
    }
}
