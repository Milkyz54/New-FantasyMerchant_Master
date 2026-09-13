namespace FantasyMerchant.UI
{
    /// <summary>§P3-A — lower numeric value = higher priority (P0 preempts all).</summary>
    public enum ToastQueuePriority
    {
        P0_Critical = 0,
        P1_High = 1,
        P2_Medium = 2,
        P3_Normal = 3,
        P4_Low = 4
    }
}
