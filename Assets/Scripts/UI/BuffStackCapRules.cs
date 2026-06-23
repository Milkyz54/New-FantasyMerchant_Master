namespace FantasyMerchant.UI
{
    /// <summary>§P3-C per-building stack caps (Design §14 · BuildingData.md).</summary>
    public static class BuffStackCapRules
    {
        public static bool TryGetStackCap(string buildingId, out int cap)
        {
            cap = 0;
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return false;
            }

            switch (buildingId.Trim().ToUpperInvariant())
            {
                case "AM001":
                    cap = 4;
                    return true;
                case "AM003":
                    cap = 3;
                    return true;
                default:
                    return false;
            }
        }

        public static bool ShouldNotifyCapReached(int countAfterPlace, int cap)
        {
            return cap > 0 && countAfterPlace == cap;
        }
    }
}
