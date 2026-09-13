using System;
using System.Collections.Generic;

namespace FantasyMerchant.UI
{
    /// <summary>§P3-A — unified toast queue (priority + FIFO within tier).</summary>
    public static class ToastQueueManager
    {
        private static readonly List<ToastQueueEntry> s_pending = new List<ToastQueueEntry>();
        private static ToastQueueEntry s_current;
        private static bool s_isDisplaying;
        private static int s_sequence;

        public static event Action<ToastQueueEntry> OnShowRequested;
        public static event Action OnHideRequested;

        public static bool IsDisplaying => s_isDisplaying;

        public static ToastQueuePriority? CurrentPriority =>
            s_isDisplaying && s_current != null ? s_current.Priority : (ToastQueuePriority?)null;

        public static int PendingCount => s_pending.Count;

        public static void ResetForTests()
        {
            s_pending.Clear();
            s_current = null;
            s_isDisplaying = false;
            s_sequence = 0;
            OnShowRequested = null;
            OnHideRequested = null;
        }

        public static void Enqueue(
            ToastQueuePriority priority,
            string message,
            ToastQueuePlacement placement = ToastQueuePlacement.TopCenter,
            ToastQueueStyle style = ToastQueueStyle.Neutral,
            float durationOverrideSeconds = 0f)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            var entry = new ToastQueueEntry
            {
                Priority = priority,
                Message = message.Trim(),
                Placement = placement,
                Style = style,
                DurationOverrideSeconds = durationOverrideSeconds,
                Sequence = s_sequence++
            };

            EnqueueEntry(entry);
        }

        internal static void EnqueueEntry(ToastQueueEntry entry)
        {
            if (entry == null)
            {
                return;
            }

            if (ToastQueueRules.ShouldPreemptCurrent(entry.Priority))
            {
                if (s_isDisplaying)
                {
                    CancelCurrentDisplay(cutInterrupted: true);
                }

                BeginDisplay(entry);
                return;
            }

            s_pending.Add(entry);
            ToastQueueRules.SortPending(s_pending);

            if (!s_isDisplaying)
            {
                TryBeginNext();
            }
        }

        public static void NotifyDisplayComplete()
        {
            s_isDisplaying = false;
            s_current = null;
            TryBeginNext();
        }

        public static void EnqueueAllPendingForTests(params ToastQueueEntry[] entries)
        {
            if (entries == null)
            {
                return;
            }

            for (int i = 0; i < entries.Length; i++)
            {
                ToastQueueEntry entry = entries[i];
                if (entry == null)
                {
                    continue;
                }

                entry.Sequence = s_sequence++;
                s_pending.Add(entry);
            }

            ToastQueueRules.SortPending(s_pending);
            TryBeginNext();
        }

        public static IReadOnlyList<ToastQueuePriority> DrainPlaybackOrderForTests()
        {
            var played = new List<ToastQueuePriority>();
            if (s_isDisplaying && s_current != null)
            {
                played.Add(s_current.Priority);
            }

            while (s_isDisplaying || s_pending.Count > 0)
            {
                if (!s_isDisplaying)
                {
                    if (!TryDequeueNext(out ToastQueueEntry next))
                    {
                        break;
                    }

                    s_current = next;
                    s_isDisplaying = true;
                    played.Add(next.Priority);
                }
                else
                {
                    s_isDisplaying = false;
                    s_current = null;
                }
            }

            return played;
        }

        private static void TryBeginNext()
        {
            if (s_isDisplaying || !TryDequeueNext(out ToastQueueEntry next))
            {
                return;
            }

            BeginDisplay(next);
        }

        private static bool TryDequeueNext(out ToastQueueEntry entry)
        {
            entry = null;
            if (s_pending.Count == 0)
            {
                return false;
            }

            ToastQueueRules.SortPending(s_pending);
            entry = s_pending[0];
            s_pending.RemoveAt(0);
            return true;
        }

        private static void BeginDisplay(ToastQueueEntry entry)
        {
            s_current = entry;
            s_isDisplaying = true;
            OnShowRequested?.Invoke(entry);
        }

        private static void CancelCurrentDisplay(bool cutInterrupted)
        {
            if (s_isDisplaying)
            {
                OnHideRequested?.Invoke();
            }

            s_isDisplaying = false;
            s_current = null;
        }
    }
}
