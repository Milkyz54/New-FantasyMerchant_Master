using System.Collections.Generic;

namespace FantasyMerchant.UI
{
    /// <summary>§P3-A — pure queue/preempt rules (P0 cuts; lower priority waits).</summary>
    public static class ToastQueueRules
    {
        public static bool ShouldPreemptCurrent(ToastQueuePriority incoming) =>
            incoming == ToastQueuePriority.P0_Critical;

        public static int CompareEntries(ToastQueueEntry a, ToastQueueEntry b)
        {
            if (a == null && b == null)
            {
                return 0;
            }

            if (a == null)
            {
                return 1;
            }

            if (b == null)
            {
                return -1;
            }

            int byPriority = ((int)a.Priority).CompareTo((int)b.Priority);
            if (byPriority != 0)
            {
                return byPriority;
            }

            return a.Sequence.CompareTo(b.Sequence);
        }

        public static void SortPending(List<ToastQueueEntry> pending)
        {
            if (pending == null || pending.Count < 2)
            {
                return;
            }

            pending.Sort(CompareEntries);
        }
    }
}
