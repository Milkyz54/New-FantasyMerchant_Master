using System.Collections.Generic;

namespace FantasyMerchant.Economy
{
    /// <summary>V9 §3.4 (J3) — transactionId = dayIndex + per-owner sequence (sequence grows by 1 per owner).</summary>
    public readonly struct TransactionId
    {
        public readonly int DayIndex;
        public readonly long Sequence;

        public TransactionId(int dayIndex, long sequence)
        {
            DayIndex = dayIndex;
            Sequence = sequence;
        }

        public bool Equals(TransactionId other)
        {
            return DayIndex == other.DayIndex && Sequence == other.Sequence;
        }

        public override string ToString()
        {
            return DayIndex + ":" + Sequence;
        }
    }

    public struct TransactionResult
    {
        public bool success;
        public int amount;
    }

    public enum ReplayDecision
    {
        Accept,
        ReturnPrevious,
        Reject
    }

    /// <summary>
    /// V9 §3.4 #5 (J3) — replay protection that still works after old processed markers are dropped:
    /// keeps a permanent high-water mark (<c>lastAcceptedSequence</c>) and ONE <c>lastResult</c> per owner (saved).
    /// Check order: (1) same id as the last committed one → return the stored result, no second commit;
    /// (2) sequence ≤ high-water mark, or day older than 3 days → (3) reject.
    /// </summary>
    public static class TransactionReplayGuard
    {
        public const int MaxAgeDays = 3;

        private sealed class OwnerState
        {
            public long lastAcceptedSequence;
            public long lastIssuedSequence;
            public bool hasLast;
            public int lastDayIndex;
            public long lastSequence;
            public TransactionResult lastResult;
        }

        private static readonly Dictionary<string, OwnerState> s_owners = new Dictionary<string, OwnerState>(System.StringComparer.Ordinal);

        /// <summary>New id for <paramref name="owner"/>: sequence = max(issued, accepted) + 1. Retries must reuse the id.</summary>
        public static TransactionId Next(string owner, int dayIndex)
        {
            OwnerState s = Get(owner);
            long seq = (s.lastIssuedSequence > s.lastAcceptedSequence ? s.lastIssuedSequence : s.lastAcceptedSequence) + 1;
            s.lastIssuedSequence = seq;
            return new TransactionId(dayIndex, seq);
        }

        public static ReplayDecision Check(string owner, TransactionId id, int currentDayIndex, out TransactionResult previous)
        {
            OwnerState s = Get(owner);
            previous = default;
            if (s.hasLast && s.lastDayIndex == id.DayIndex && s.lastSequence == id.Sequence)
            {
                previous = s.lastResult;
                return ReplayDecision.ReturnPrevious;
            }

            if (id.Sequence <= s.lastAcceptedSequence)
            {
                return ReplayDecision.Reject;
            }

            if (currentDayIndex >= 0 && id.DayIndex < currentDayIndex - MaxAgeDays)
            {
                return ReplayDecision.Reject;
            }

            return ReplayDecision.Accept;
        }

        public static void Commit(string owner, TransactionId id, TransactionResult result)
        {
            OwnerState s = Get(owner);
            if (id.Sequence > s.lastAcceptedSequence)
            {
                s.lastAcceptedSequence = id.Sequence;
            }

            s.hasLast = true;
            s.lastDayIndex = id.DayIndex;
            s.lastSequence = id.Sequence;
            s.lastResult = result;
        }

        public static long GetLastAcceptedSequence(string owner)
        {
            return Get(owner).lastAcceptedSequence;
        }

        public static FantasyMerchant.Core.TransactionReplaySnapshot[] Capture()
        {
            var rows = new List<FantasyMerchant.Core.TransactionReplaySnapshot>(s_owners.Count);
            foreach (KeyValuePair<string, OwnerState> kv in s_owners)
            {
                OwnerState s = kv.Value;
                rows.Add(new FantasyMerchant.Core.TransactionReplaySnapshot
                {
                    owner = kv.Key,
                    lastAcceptedSequence = s.lastAcceptedSequence,
                    hasLastResult = s.hasLast,
                    lastDayIndex = s.lastDayIndex,
                    lastSequence = s.lastSequence,
                    lastSuccess = s.lastResult.success,
                    lastAmount = s.lastResult.amount
                });
            }

            return rows.ToArray();
        }

        /// <summary>Legacy saves pass null → empty state (high-water 0), which is safe for new ids.</summary>
        public static void Restore(FantasyMerchant.Core.TransactionReplaySnapshot[] rows)
        {
            s_owners.Clear();
            if (rows == null)
            {
                return;
            }

            for (int i = 0; i < rows.Length; i++)
            {
                FantasyMerchant.Core.TransactionReplaySnapshot r = rows[i];
                if (r == null || string.IsNullOrWhiteSpace(r.owner))
                {
                    continue;
                }

                s_owners[r.owner] = new OwnerState
                {
                    lastAcceptedSequence = r.lastAcceptedSequence < 0 ? 0 : r.lastAcceptedSequence,
                    lastIssuedSequence = r.lastAcceptedSequence < 0 ? 0 : r.lastAcceptedSequence,
                    hasLast = r.hasLastResult,
                    lastDayIndex = r.lastDayIndex,
                    lastSequence = r.lastSequence,
                    lastResult = new TransactionResult { success = r.lastSuccess, amount = r.lastAmount }
                };
            }
        }

        public static void ResetForTests()
        {
            s_owners.Clear();
        }

        private static OwnerState Get(string owner)
        {
            string key = string.IsNullOrWhiteSpace(owner) ? "default" : owner.Trim();
            if (!s_owners.TryGetValue(key, out OwnerState s))
            {
                s = new OwnerState();
                s_owners[key] = s;
            }

            return s;
        }
    }
}
