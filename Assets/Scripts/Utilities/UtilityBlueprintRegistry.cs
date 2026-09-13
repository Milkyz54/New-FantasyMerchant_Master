using System.Collections.Generic;

namespace FantasyMerchant.Utilities
{
    public static class UtilityBlueprintRegistry
    {
        private static readonly HashSet<string> Unlocked = new HashSet<string>();
        private static readonly HashSet<string> Built = new HashSet<string>();

        public static void ResetForTests()
        {
            Unlocked.Clear();
            Built.Clear();
        }

        public static bool IsUnlocked(string buildingCode)
        {
            return !string.IsNullOrWhiteSpace(buildingCode) && Unlocked.Contains(buildingCode);
        }

        public static bool IsBuilt(string buildingCode)
        {
            return !string.IsNullOrWhiteSpace(buildingCode) && Built.Contains(buildingCode);
        }

        public static void UnlockBlueprint(string buildingCode)
        {
            if (string.IsNullOrWhiteSpace(buildingCode))
            {
                return;
            }

            Unlocked.Add(buildingCode);
        }

        public static void RemoveUnlock(string buildingCode)
        {
            if (!string.IsNullOrWhiteSpace(buildingCode))
            {
                Unlocked.Remove(buildingCode.Trim());
            }
        }

        public static void MarkBuilt(string buildingCode)
        {
            if (string.IsNullOrWhiteSpace(buildingCode))
            {
                return;
            }

            Built.Add(buildingCode);
            UtilityUaPhaseSyncBridge.SyncFromBuiltRegistry();
        }

        public static void UnmarkBuilt(string buildingCode)
        {
            if (!string.IsNullOrWhiteSpace(buildingCode))
            {
                Built.Remove(buildingCode.Trim());
            }
        }

        public static bool IsUaPhaseComplete()
        {
            return IsBuilt("UT001") && IsBuilt("UT002");
        }

        public static bool IsUtilityBuildingCode(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return false;
            }

            return buildingId.StartsWith("UT00", System.StringComparison.OrdinalIgnoreCase);
        }

        public static string[] GetUnlockedSnapshot()
        {
            string[] snapshot = new string[Unlocked.Count];
            int i = 0;
            foreach (string code in Unlocked)
            {
                snapshot[i++] = code;
            }

            return snapshot;
        }

        public static string[] GetBuiltSnapshot()
        {
            string[] snapshot = new string[Built.Count];
            int i = 0;
            foreach (string code in Built)
            {
                snapshot[i++] = code;
            }

            return snapshot;
        }

        public static void RestoreSnapshot(string[] unlocked, string[] built)
        {
            ResetForTests();
            if (unlocked != null)
            {
                for (int i = 0; i < unlocked.Length; i++)
                {
                    UnlockBlueprint(unlocked[i]);
                }
            }

            if (built != null)
            {
                for (int i = 0; i < built.Length; i++)
                {
                    MarkBuilt(built[i]);
                }
            }
        }
    }
}
