using System.Collections.Generic;
using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>
    /// V9 §3.4 / §24 LP8 / §25 (I1) — the ONE daily settlement point, run once per new day index on
    /// <c>DailyCycleSystem.OnDayAdvanced</c> (sleep or midnight). Fixed order:
    /// (1) real play day? → (2) building income (only on a real play day; damaged buildings excluded)
    /// → (3) opex (always, damaged excluded) → (4) loan installment → (5) overdue days → (6) Ape (&gt; 3)
    /// → (7) reset daily tallies. Steps 4–6 (and the heart-building CSV maintenance that is part of 3) are
    /// <see cref="CityFinanceSystem.TickDailyFinance"/>, which keeps its internal order.
    /// Nothing is paid at 06:00 wake-up. Guard <see cref="LastSettledDayIndex"/> is saved, so a load mid-day
    /// followed by the day change never settles twice.
    /// </summary>
    public static class DailySettlementCoordinator
    {
        private static Object s_owner;
        private static readonly List<string> s_lastOrder = new List<string>();

        public static int LastSettledDayIndex { get; private set; } = -1;

        /// <summary>Step names of the last settlement, in execution order (tests / diagnostics).</summary>
        public static IReadOnlyList<string> LastOrder => s_lastOrder;

        /// <summary>True while a live owner (GameBootstrapper) drives settlement; CityFinanceSystem then skips its own day handler.</summary>
        public static bool IsActive => s_owner != null;

        public static void Register(Object owner)
        {
            s_owner = owner;
        }

        public static void Unregister(Object owner)
        {
            if (s_owner == owner)
            {
                s_owner = null;
            }
        }

        public static void RestoreLastSettledDayIndex(int dayIndex)
        {
            StormFlood.Clear();
            LastSettledDayIndex = dayIndex < 0 ? -1 : dayIndex;
        }

        public static void ResetForTests()
        {
            s_owner = null;
            LastSettledDayIndex = -1;
            StormFlood.Clear();
            s_lastOrder.Clear();
        }

        public struct Result
        {
            public bool settled;
            public bool realPlayDay;
            public int goodsProduced;
            public int opexCharged;
            public int opexUnpaidRecordedAsDebt;
            public bool debtPaidBeforeIncome;
        }

        public static Result Settle(
            int dayIndex,
            PassiveIncomeSystem passiveIncome,
            BuildingSystem buildings,
            CityFinanceSystem finance)
        {
            Result result = default;
            if (dayIndex >= 0 && dayIndex <= LastSettledDayIndex)
            {
                Debug.Log($"[DailySettlement] day={dayIndex} already settled (last={LastSettledDayIndex}) — skipped.");
                return result;
            }

            StormFlood.Clear();
            s_lastOrder.Clear();

            // (1) real play day (§25)
            result.realPlayDay = ActivePlayDayTracker.IsActivePlayDay();
            s_lastOrder.Add("ActiveDayCheck");

            // (1b) K2: settle yesterday's unpaid opex/maintenance debt before any new income (all or nothing)
            result.debtPaidBeforeIncome = finance != null && finance.UnpaidMaintenanceDebt > 0 && finance.TryPayUnpaidMaintenanceDebt();
            s_lastOrder.Add("DebtPaydown");

            // (2) building income — only on a real play day
            if (result.realPlayDay && passiveIncome != null)
            {
                passiveIncome.TickIncome();
                passiveIncome.TickBuildingDbDailyIncome(buildings, dayIndex);
            }
            else
            {
                // This branch used to be empty, and that cost two playtest rounds: a destroyed
                // PassiveIncomeSystem compares equal to null, so a scene change turned the income step
                // off and the log looked exactly like a quiet day. Say which of the two reasons it was.
                Debug.Log(
                    "[BuildingIncome] skipped - "
                    + (!result.realPlayDay
                        ? "not a real play day (under the " + ActivePlayDayTracker.ActiveDayIncomeThreshold
                          + " gold threshold)."
                        : "no PassiveIncomeSystem is alive; it was destroyed by a scene load."));
            }

            // The workshops (PR001–003) are paid in goods, on the same days.
            int goods = BuildingProduction.WorkADay(result.realPlayDay ? buildings : null, dayIndex);
            result.goodsProduced = goods;
            if (goods > 0)
            {
                Debug.Log($"[BuildingProduction] {goods} goods made on day {dayIndex}:{BuildingProduction.LineForDay(dayIndex)}");
            }

            // The family bonus of AM009 belongs to the same day. Only the two sleep screens paid it, and at
            // midnight they open after the day has changed and its tallies are gone, so the night that the
            // clock ended earned 0 where the same night in bed earned 36. The bed still pays first; once a day.
            Am009FamilyVisitorDailyBridge.TryApplyForConcludingDay(dayIndex - 1);

            s_lastOrder.Add("Income");

            // (3) opex — always (damaged buildings excluded inside)
            if (buildings != null)
            {
                result.opexCharged = buildings.ChargeDailyOpex(dayIndex, out int unpaid);
                if (unpaid > 0)
                {
                    if (finance != null)
                    {
                        finance.RecordUnpaidOpexDebt(unpaid); // K2: never dropped silently
                        result.opexUnpaidRecordedAsDebt = unpaid;
                    }
                    else
                    {
                        Debug.LogWarning($"[DailySettlement] {unpaid} opex unpaid and no CityFinanceSystem to record the debt.");
                    }
                }
            }

            s_lastOrder.Add("Opex");

            // (4)+(5)+(6) maintenance CSV → installment → overdue days → Ape
            if (finance != null)
            {
                finance.TickDailyFinance();

                // Say the numbers out loud. Without this the step is unfalsifiable: on a save with no
                // loan and nothing unlocked the correct outcome is that nothing changes, which reads
                // exactly like the step not running at all - and it did not run, for every session
                // after the first scene load, because CityFinanceSystem was destroyed with it.
                Debug.Log(
                    $"[CityFinance] day={dayIndex} overdue={finance.DelinquentDays} "
                    + $"loanDebt={finance.OutstandingLoanDebt} installment={finance.ActiveLoanDailyInstallment} "
                    + $"unpaidUpkeep={finance.UnpaidMaintenanceDebt}");
            }
            else
            {
                Debug.Log(
                    "[CityFinance] skipped - no CityFinanceSystem is alive; it was destroyed by a "
                    + "scene load, so upkeep, loan installments and overdue days all stood still.");
            }
            s_lastOrder.Add("Installment");
            s_lastOrder.Add("OverdueDays");
            s_lastOrder.Add("ApeCheck");

            // (7) reset per-day tallies for the new day
            ClosedDayTotals.Capture(dayIndex);
            ActivePlayDayTracker.ResetForNewDay();
            LedgerOperatingIncomeTracker.ResetForNewDay();

            // The ledger's own day tally was only ever reset by SleepSequence, which runs when the
            // hero collapses from exhaustion - not when the player sleeps in a bed, which goes
            // through SleepPanel. So "Income today" and "Expense today" counted the whole session:
            // on day 3 the dashboard still showed day 1's load and day 2's sales. Resetting here
            // covers both sleep paths and midnight, because this is the one settlement point.
            // The summary shown after a forced sleep reads ClosedDayTotals, captured above, because at
            // midnight this has already run before that sleep begins.
            LedgerSystem.Instance?.ResetTodaySummary();

            MerchantExpSaleBridge.ResetForNewDay();
            MarketDemandState.ApplyDailyDecay(dayIndex);
            s_lastOrder.Add("ResetDailyTallies");

            result.settled = true;
            if (dayIndex >= 0)
            {
                LastSettledDayIndex = dayIndex;
            }

            Debug.Log(
                $"[DailySettlement] day={dayIndex} realPlayDay={result.realPlayDay} opex={result.opexCharged}");
            return result;
        }
    }
}
