using System.Collections.Generic;
using FantasyMerchant.Economy;

namespace FantasyMerchant.Farm
{
    /// <summary>§C-4 lines for daily summary (decay / unfed streak).</summary>
    public static class AnimalAffectionDailySummaryBridge
    {
        private static readonly List<string> Lines = new List<string>(8);

        public static void RecordUnfedDecay(string animalDefId, int before, int after, int consecutiveUnfedDays)
        {
            if (string.IsNullOrWhiteSpace(animalDefId) || after >= before)
            {
                return;
            }

            ItemDatabase.EnsureLoaded();
            string name = ItemDatabase.GetAnimalDisplayNameById(animalDefId);
            Lines.Add(
                $"{name}: bond -{before - after} (now {after}/{AnimalAffectionRules.MaxAffection}) " +
                $"[unfed {consecutiveUnfedDays} days]");
        }

        public static void RecordUnfedStreakWarning(string animalDefId, int consecutiveUnfedDays)
        {
            if (consecutiveUnfedDays != AnimalAffectionRules.UnfedDaysBeforeDecay)
            {
                return;
            }

            ItemDatabase.EnsureLoaded();
            string name = ItemDatabase.GetAnimalDisplayNameById(animalDefId);
            Lines.Add($"{name}: unfed {consecutiveUnfedDays} days — bond will drop tomorrow if still unfed");
        }

        public static string[] GetAndClearLines()
        {
            if (Lines.Count == 0)
            {
                return System.Array.Empty<string>();
            }

            string[] copy = Lines.ToArray();
            Lines.Clear();
            return copy;
        }

        public static void ResetForTests()
        {
            Lines.Clear();
        }
    }
}
