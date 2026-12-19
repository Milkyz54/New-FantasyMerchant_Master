using System;

namespace FantasyMerchant.Economy
{
    /// <summary>Plan V9 §3.1 E02 - what a gold outflow is, for reporting.</summary>
    public enum LedgerExpenseCategory
    {
        /// <summary>Running the day: opex, upkeep, repairs, seeds and shop goods, the death penalty.</summary>
        Operating,

        /// <summary>Something that is still there tomorrow.</summary>
        Capital,

        /// <summary>Paying a loan back.</summary>
        Financing,

        /// <summary>The loader lining the ledger up with the save file. Not a transaction.</summary>
        Technical
    }

    /// <summary>
    /// Plan V9 §3.2 sorts every income source into the E02 categories but has no table for expenses.
    /// The owner settled this side on 2026-12-19: everything permanent is capital, loan payments are
    /// financing, and the rest is operating.
    ///
    /// <para>Anything not named here is operating. A new cost should lower the day's profit until
    /// someone decides it is an investment, not disappear from the report because nobody listed it.</para>
    /// </summary>
    public static class LedgerExpenseCategoryRules
    {
        private static readonly string[] CapitalSources =
        {
            "NpcBuildingBuy",    // BuildingSystem
            "BuildingUpgrade",   // BuildingSystem
            "HouseUpgrade",      // HouseUpgradeService
            "equipment_upgrade"  // EquipmentUpgradeSystem, EquipmentUpgradeSlotBridge
        };

        /// <summary>These callers append the item or building id.</summary>
        private static readonly string[] CapitalPrefixes =
        {
            "UtilityBlueprint_",      // MikChangShop
            "UtilityUpgrade_",        // UtilityService
            "RobinConstruction_Buy_", // DecorationShopPanel - furniture
            "RobinFarmDeco_Buy_"      // DecorationShopFarmDecorationPurchaseBridge
        };

        private static readonly string[] FinancingSources =
        {
            "LoanInstallment", // CityFinanceSystem.TickDailyFinance
            "LoanManualRepay"  // CityFinanceSystem.TryRepayOutstandingDebt
        };

        public static LedgerExpenseCategory Classify(string source)
        {
            if (string.IsNullOrWhiteSpace(source))
            {
                return LedgerExpenseCategory.Operating;
            }

            string trimmed = source.Trim();
            if (string.Equals(trimmed, LedgerOperatingIncomeTracker.SaveLoadSyncSource, StringComparison.Ordinal))
            {
                return LedgerExpenseCategory.Technical;
            }

            if (Array.IndexOf(FinancingSources, trimmed) >= 0)
            {
                return LedgerExpenseCategory.Financing;
            }

            if (Array.IndexOf(CapitalSources, trimmed) >= 0)
            {
                return LedgerExpenseCategory.Capital;
            }

            for (int i = 0; i < CapitalPrefixes.Length; i++)
            {
                if (trimmed.StartsWith(CapitalPrefixes[i], StringComparison.Ordinal))
                {
                    return LedgerExpenseCategory.Capital;
                }
            }

            return LedgerExpenseCategory.Operating;
        }
    }
}
