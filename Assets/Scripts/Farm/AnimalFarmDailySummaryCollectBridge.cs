using System.Collections.Generic;

namespace FantasyMerchant.Farm
{
    /// <summary>Merges livestock + affection lines for daily summary display.</summary>
    public static class AnimalFarmDailySummaryCollectBridge
    {
        public static string[] Collect(AnimalFarmSystem farm)
        {
            var lines = new List<string>(16);
            if (farm != null)
            {
                string[] farmLines = farm.GetAndClearDailyAnimalSummaryLines();
                if (farmLines != null && farmLines.Length > 0)
                {
                    lines.AddRange(farmLines);
                }
            }

            string[] affectionLines = AnimalAffectionDailySummaryBridge.GetAndClearLines();
            if (affectionLines != null && affectionLines.Length > 0)
            {
                lines.AddRange(affectionLines);
            }

            return lines.Count == 0 ? System.Array.Empty<string>() : lines.ToArray();
        }
    }
}
