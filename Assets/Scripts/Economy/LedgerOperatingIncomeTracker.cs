namespace FantasyMerchant.Economy
{
    /// <summary>
    /// V9 §14.2 — "สถิติที่ต้องตัดออก": <c>SaveLoadSync</c>, refunds (คืนอาคาร/ซ่อม/อัปเกรด) and
    /// <c>LoanDisbursement</c> are not revenue, so the dashboard's "Income today" must not count them.
    ///
    /// <para><see cref="LedgerSystem.TodaySummary"/> counts every coin that arrives, which is correct
    /// for a balance and wrong for a P&amp;L: loading a 5,000 gold save wrote 5,000 into "Income
    /// today", 5,000 into "Production", and 500 into "Taxes (est.)" on a day the player had sold
    /// nothing. <see cref="LedgerSystem"/> is a locked file and keeps no per-source figures, so the
    /// operating total is accumulated here instead, from the one call every income already makes
    /// (<see cref="ActivePlayDayTracker.NotifyIncome"/>), and reset with the other daily tallies in
    /// <c>DailySettlementCoordinator</c>.</para>
    ///
    /// <para>Exclusion, not inclusion: a source nobody listed here is revenue. A new way to earn
    /// gold should show up on the dashboard without anyone remembering to add it.</para>
    ///
    /// <para>Not excluded, because §14.2 does not name them: <c>EditorTestGold</c> and
    /// <c>P1CManualTestGold</c>. Both are editor-only grants with no path in a player build.</para>
    /// </summary>
    public static class LedgerOperatingIncomeTracker
    {
        /// <summary>§14.2 — refunds have no single prefix, so they are listed by the name each caller passes.</summary>
        private static readonly string[] ExcludedSources =
        {
            SaveLoadSyncSource,          // SaveSystem.ApplyGold — a sync to the saved balance, not a sale
            LoanDisbursementSource,      // CityFinanceSystem — financing
            "BuildingSellBack",          // BuildingSystem — refund
            "BuildingSellBackInventory", // BuildingSystem — refund
            "BuildingRepairRefund",      // CityBuildingSystem — refund
            "HouseUpgradeRefund",        // HouseUpgradeService — refund
            "equipment_upgrade_refund"   // EquipmentUpgradeSlotBridge — refund
        };

        /// <summary>SaveSystem.ApplyGold's source name.</summary>
        public const string SaveLoadSyncSource = "SaveLoadSync";

        private const string LoanDisbursementSource = "LoanDisbursement";

        /// <summary>WeddingShopNpc appends the item id, so this one is matched by prefix.</summary>
        private const string WeddingBuyRefundPrefix = "WeddingShop_BuyRefund_";

        public static int OperatingIncomeToday { get; private set; }

        // Plan §14.1 row 2 wants the day's P&L to be operating revenue minus operating expense, with
        // CapEx, financing and refunds shown apart from it. E02 names the same categories.
        public static int OperatingExpenseToday { get; private set; }
        public static int CapitalExpenseToday { get; private set; }
        public static int FinancingIncomeToday { get; private set; }
        public static int FinancingExpenseToday { get; private set; }
        public static int RefundIncomeToday { get; private set; }

        /// <summary>E05.</summary>
        public static int OperatingPnlToday => OperatingIncomeToday - OperatingExpenseToday;

        /// <summary>
        /// The expense twin of <see cref="NonOperatingIncomeTotalGold"/>: every gold that left without
        /// being an operating cost, over the whole session. Read only as a difference.
        /// </summary>
        public static int NonOperatingExpenseTotalGold { get; private set; }

        /// <summary>
        /// Running total of every gold §14.2 says is not revenue - what the loader wrote, loan
        /// principal, and refunds - taken over the whole session. Two day-start baselines are taken before <c>SaveSystem</c> has applied the
        /// saved balance - <c>SleepPanel</c>'s in <c>Awake</c>, and
        /// <c>EconomyDashboardHistoryDayAdvanceBridge</c>'s at <c>AfterSceneLoad</c> - so the
        /// arriving balance read as a day's profit: the first night of a loaded 5,000 gold save
        /// was locked into the dashboard's 7-day history as "+5000G". Neither baseline can simply
        /// be taken later without moving when the day starts, and <see cref="LedgerSystem"/> is a
        /// locked file with no load event to subscribe to, so each one instead keeps the value
        /// this had when it was taken and subtracts whatever arrived since.
        ///
        /// <para>Playtest 2026-12-19 found the same two figures reporting a 10,000 gold Ape loan as
        /// "Gold earned: +9400" on the night it was borrowed, while the dashboard beside them read
        /// "Income today: 0G". The dashboard was right; borrowing is financing, which §14.2 names
        /// alongside the loader's sync. So this counts the whole excluded set rather than the sync
        /// alone, and the two balance-delta figures obey the same rule the dashboard does.</para>
        ///
        /// <para>Cumulative on purpose - it is only ever read as a difference, never as a daily
        /// figure, so <see cref="ResetForNewDay"/> leaves it alone.</para>
        /// </summary>
        public static int NonOperatingIncomeTotalGold { get; private set; }

        public static bool IsOperatingIncome(string source)
        {
            if (string.IsNullOrWhiteSpace(source))
            {
                return true;
            }

            string trimmed = source.Trim();
            for (int i = 0; i < ExcludedSources.Length; i++)
            {
                if (string.Equals(trimmed, ExcludedSources[i], System.StringComparison.Ordinal))
                {
                    return false;
                }
            }

            return !trimmed.StartsWith(WeddingBuyRefundPrefix, System.StringComparison.Ordinal);
        }

        public static void NotifyIncome(string source, int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            if (!IsOperatingIncome(source))
            {
                long excluded = (long)NonOperatingIncomeTotalGold + amount;
                NonOperatingIncomeTotalGold = excluded > int.MaxValue ? int.MaxValue : (int)excluded;

                // §3.2 files SaveLoadSync as Technical: "ต้องตัดออกจากสถิติทุกอย่าง", so it is in no category.
                string trimmed = source.Trim();
                if (string.Equals(trimmed, LoanDisbursementSource, System.StringComparison.Ordinal))
                {
                    FinancingIncomeToday = AddCapped(FinancingIncomeToday, amount);
                }
                else if (!string.Equals(trimmed, SaveLoadSyncSource, System.StringComparison.Ordinal))
                {
                    RefundIncomeToday = AddCapped(RefundIncomeToday, amount);
                }

                return;
            }

            long next = (long)OperatingIncomeToday + amount;
            OperatingIncomeToday = next > int.MaxValue ? int.MaxValue : (int)next;
        }

        /// <summary>Called by <see cref="LedgerSystem.TryRecordExpense"/> once the gold has actually left.</summary>
        public static void NotifyExpense(string source, int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            LedgerExpenseCategory category = LedgerExpenseCategoryRules.Classify(source);
            if (category == LedgerExpenseCategory.Operating)
            {
                OperatingExpenseToday = AddCapped(OperatingExpenseToday, amount);
                return;
            }

            NonOperatingExpenseTotalGold = AddCapped(NonOperatingExpenseTotalGold, amount);
            if (category == LedgerExpenseCategory.Capital)
            {
                CapitalExpenseToday = AddCapped(CapitalExpenseToday, amount);
            }
            else if (category == LedgerExpenseCategory.Financing)
            {
                FinancingExpenseToday = AddCapped(FinancingExpenseToday, amount);
            }
        }

        private static int Positive(int saved)
        {
            return saved > 0 ? saved : 0;
        }

        private static int AddCapped(int total, int amount)
        {
            long next = (long)total + amount;
            return next > int.MaxValue ? int.MaxValue : (int)next;
        }

        /// <summary>The part of today that was played before the save. The session totals are not part of it.</summary>
        public static void RestoreTodayFromSave(
            int operatingIncome,
            int operatingExpense,
            int capitalExpense,
            int financingIncome,
            int financingExpense,
            int refundIncome)
        {
            OperatingIncomeToday = Positive(operatingIncome);
            OperatingExpenseToday = Positive(operatingExpense);
            CapitalExpenseToday = Positive(capitalExpense);
            FinancingIncomeToday = Positive(financingIncome);
            FinancingExpenseToday = Positive(financingExpense);
            RefundIncomeToday = Positive(refundIncome);
        }

        public static void ResetForNewDay()
        {
            OperatingIncomeToday = 0;
            OperatingExpenseToday = 0;
            CapitalExpenseToday = 0;
            FinancingIncomeToday = 0;
            FinancingExpenseToday = 0;
            RefundIncomeToday = 0;
        }

        /// <summary>
        /// Clears the session total as well. A real session never does this - the loader's sync is
        /// a fact about the session, not about the day - but each test has to start from a known
        /// one.
        /// </summary>
        public static void ResetSessionForTests()
        {
            ResetForNewDay();
            NonOperatingIncomeTotalGold = 0;
            NonOperatingExpenseTotalGold = 0;
        }
    }
}
