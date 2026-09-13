using System;
using System.Collections.Generic;

namespace FantasyMerchant.Farm
{
    /// <summary>Virtual stash for farm decorations — shown on Tab panel, not hero bag [I].</summary>
    public static class FarmDecorationTabInventoryRules
    {
        private static readonly Dictionary<string, int> Counts =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        public static int Count(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return 0;
            }

            return Counts.TryGetValue(itemId.Trim(), out int count) ? count : 0;
        }

        public static void Add(string itemId, int quantity)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0)
            {
                return;
            }

            string key = itemId.Trim();
            Counts.TryGetValue(key, out int existing);
            Counts[key] = existing + quantity;
        }

        public static bool TryConsumeOne(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            string key = itemId.Trim();
            if (!Counts.TryGetValue(key, out int existing) || existing <= 0)
            {
                return false;
            }

            if (existing <= 1)
            {
                Counts.Remove(key);
            }
            else
            {
                Counts[key] = existing - 1;
            }

            return true;
        }

        public static bool TryReturnOne(string itemId)
        {
            Add(itemId, 1);
            return true;
        }

        public static void CollectNonZeroEntries(List<(string itemId, int count)> dst)
        {
            if (dst == null)
            {
                return;
            }

            foreach (KeyValuePair<string, int> kv in Counts)
            {
                if (kv.Value > 0)
                {
                    dst.Add((kv.Key, kv.Value));
                }
            }
        }

        /// <summary>EditMode tests — reset between cases.</summary>
        public static void ClearForTests()
        {
            Counts.Clear();
        }
    }
}
