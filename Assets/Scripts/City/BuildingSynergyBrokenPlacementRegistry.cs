using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>Runtime broken placed-building guids excluded from synergy (until durability hook).</summary>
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

        public static void ClearForTests()
        {
            BrokenGuids.Clear();
        }
    }
}
