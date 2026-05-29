namespace FantasyMerchant.Utilities
{
    /// <summary>§U6-M4/M5 — one notice per night-market window for blocked vs open states.</summary>
    public static class UtilityNightMarketNoticeRules
    {
        public const string BlockedMessage =
            "Night Market closed — build Power Station (UT001) for 21:00–05:00";

        public const string OpenMessage =
            "Night Market open (21:00–05:00)";

        public static void ResetWindow(ref bool notifiedBlocked, ref bool notifiedOpen)
        {
            notifiedBlocked = false;
            notifiedOpen = false;
        }

        /// <returns>Notice text when a popup should fire; otherwise null.</returns>
        public static string TryConsumeNotice(
            bool scheduleOpen,
            bool hasPower,
            ref bool notifiedBlocked,
            ref bool notifiedOpen)
        {
            if (!scheduleOpen)
            {
                ResetWindow(ref notifiedBlocked, ref notifiedOpen);
                return null;
            }

            if (!hasPower)
            {
                if (notifiedBlocked)
                {
                    return null;
                }

                notifiedBlocked = true;
                return BlockedMessage;
            }

            if (notifiedOpen)
            {
                return null;
            }

            notifiedOpen = true;
            return OpenMessage;
        }
    }
}
