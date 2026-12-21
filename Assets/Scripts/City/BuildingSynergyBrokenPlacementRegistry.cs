using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>Snapshot of damaged buildings rebuilt on placement changes.</summary>
    public static class BuildingSynergyBrokenPlacementRegistry
    {
        private static readonly HashSet<string> BrokenGuids = new HashSet<string>();

        public static IReadOnlyCollection<string> BrokenInstanceGuids => BrokenGuids;

        public static void MarkBroken(string instanceGuid)
        {
            if (string.IsNullOrWhiteSpace(instanceGuid))
            {
                return;
            }

            BrokenGuids.Add(instanceGuid.Trim());
        }

        public static void ClearBroken(string instanceGuid)
        {
            if (string.IsNullOrWhiteSpace(instanceGuid))
            {
                return;
            }

            BrokenGuids.Remove(instanceGuid.Trim());
        }

        public static void ClearForTests() => Reset();

        public static void Reset()
        {
            BrokenGuids.Clear();
        }
    }
}
