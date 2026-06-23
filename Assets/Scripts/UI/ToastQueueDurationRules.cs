namespace FantasyMerchant.UI
{
    /// <summary>§P3-A — default toast durations per priority (Design §19.5).</summary>
    public static class ToastQueueDurationRules
    {
        public static float ResolveSeconds(ToastQueueEntry entry)
        {
            if (entry != null && entry.DurationOverrideSeconds > 0f)
            {
                return entry.DurationOverrideSeconds;
            }

            return entry != null ? GetDefaultSeconds(entry.Priority) : 1.5f;
        }

        public static float GetDefaultSeconds(ToastQueuePriority priority)
        {
            switch (priority)
            {
                case ToastQueuePriority.P0_Critical:
                    return 5f;
                case ToastQueuePriority.P1_High:
                    return 5f;
                case ToastQueuePriority.P2_Medium:
                    return 3f;
                case ToastQueuePriority.P3_Normal:
                    return 1.5f;
                case ToastQueuePriority.P4_Low:
                    return 1.2f;
                default:
                    return 1.5f;
            }
        }
    }
}
