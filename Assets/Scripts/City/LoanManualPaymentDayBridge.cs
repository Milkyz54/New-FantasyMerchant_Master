namespace FantasyMerchant.City
{
    /// <summary>Manual debt payment at Ape (Repay) clears the overdue streak; auto Sleep deductions do not.</summary>
    public static class LoanManualPaymentDayBridge
    {
        public static void NotifyManualDebtPayment()
        {
            LoanDelinquencyStreakBridge.ResetStreakForManualPayment();
        }
    }
}
