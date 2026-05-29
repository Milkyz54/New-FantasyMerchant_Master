namespace FantasyMerchant.UI
{
    public static class EconomyDashboardSparklineRules
    {
        public static string BuildFromPnlValues(int[] values, int count)
        {
            if (values == null || count <= 0)
            {
                return "(no trend data)";
            }

            string ascii = EconomyDashboardSparklineAsciiRules.BuildFromPnlValues(values, count);
            return string.IsNullOrEmpty(ascii) ? "(no trend data)" : ascii;
        }

        public static string FormatTrendHeader()
        {
            return "Revenue trend (7 days)";
        }
    }
}
