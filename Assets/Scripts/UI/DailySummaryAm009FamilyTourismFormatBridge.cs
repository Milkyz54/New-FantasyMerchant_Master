using FantasyMerchant.City;

namespace FantasyMerchant.UI
{
    /// <summary>§P5-D — Daily Summary bonus line when AM009 family tourism applied.</summary>
    public static class DailySummaryAm009FamilyTourismFormatBridge
    {
        public static string TryFormatLine()
        {
            int bonus = Am009FamilyVisitorDailySummaryStore.CaptureAndClear();
            if (bonus <= 0)
            {
                return string.Empty;
            }

            return $"\nFamily Tourism Bonus: +{bonus}G";
        }
    }
}
