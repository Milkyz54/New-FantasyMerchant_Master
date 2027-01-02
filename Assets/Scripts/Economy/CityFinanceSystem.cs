using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    public class CityFinanceSystem : MonoBehaviour
    {
        [System.Serializable]
        private class LoanPlan
        {
            public string planId;
            public int principal;
            public float interestRate;
            public int termDays;
            public float missPenaltyRate;
        }

        [System.Serializable]
        private class ActiveLoan
        {
            public string planId;
            public int remainingDays;
            public int dailyInstallment;
            public int outstandingDebt;
            public float missPenaltyRate;
        }

        [SerializeField] private TextAsset loanPlansCsv;
        [SerializeField] private string loanPlansCsvPath = "Data/LoanPlans";
        [SerializeField] private DailyCycleSystem dailyCycle;
        [SerializeField] private CityBuildingSystem city;
        [SerializeField] private DelinquencySystem delinquencySystem;
        [SerializeField] private int apeSabotageThresholdDays = 3;
        [SerializeField] private bool loansEnabled = true;

        private readonly List<LoanPlan> loanPlans = new List<LoanPlan>();
        private ILedgerSystem ledger;
        private ActiveLoan activeLoan;
        private int delinquentDays;
        private int unpaidMaintenanceDebt;
        private bool lastLoanInstallmentPaid;

        public int DelinquentDays => delinquentDays;
        public bool HasActiveLoan => activeLoan != null;
        public int OutstandingLoanDebt => activeLoan != null ? Mathf.Max(0, activeLoan.outstandingDebt) : 0;
        public int UnpaidMaintenanceDebt => unpaidMaintenanceDebt;
        public int ActiveLoanDailyInstallment => activeLoan != null ? Mathf.Max(0, activeLoan.dailyInstallment) : 0;
        public bool IsActionBlocked => delinquencySystem != null ? delinquencySystem.IsActionBlocked : delinquentDays > 5;

        // ---- V9 R6/R7 Q26 (OWNER_APPROVED_CITYFINANCE_READONLY_API) — additive, read-only. No existing method changed. ----

        /// <summary>Read-only loan plan terms for UI. Numbers use the same formula as <see cref="TryTakeLoan"/> /
        /// the daily installment path (flat interest, ceil). Pinned by CityFinanceLoanTermsApiV9Tests.</summary>
        public struct LoanPlanTerms
        {
            public string planId;
            public int principal;
            public float interestRate;
            public int termDays;
            public float missPenaltyRate;
            /// <summary>ceil(principal × (1 + interest)).</summary>
            public int totalRepayment;
            /// <summary>max(1, ceil(totalRepayment ÷ termDays)) — same as ActiveLoanDailyInstallment after borrowing.</summary>
            public int dailyInstallment;
            /// <summary>ceil(dailyInstallment × missPenaltyRate) — debt added for one missed full installment.</summary>
            public int missPenaltyPerInstallment;
        }

        public bool TryGetLoanPlanTerms(string planId, out LoanPlanTerms terms)
        {
            terms = default;
            if (string.IsNullOrWhiteSpace(planId))
            {
                return false;
            }

            // No lazy load here: plans exist only after Initialize (unchanged behaviour of TryTakeLoan).
            LoanPlan plan = FindPlan(planId.Trim());
            if (plan == null)
            {
                return false;
            }

            int principal = Mathf.Max(0, plan.principal);
            // V9 R8 Q28 (OWNER_APPROVED_CITYFINANCE_ROUNDING): decimal, then ceil — float32 gave 240,001 for 200,000 × 1.2.
            int totalRepayment = (int)System.Math.Ceiling(principal * (1m + (decimal)Mathf.Max(0f, plan.interestRate)));
            int term = Mathf.Max(1, plan.termDays);
            int installment = Mathf.Max(1, Mathf.CeilToInt(totalRepayment / (float)term));
            float missRate = Mathf.Max(0f, plan.missPenaltyRate);
            terms = new LoanPlanTerms
            {
                planId = plan.planId,
                principal = principal,
                interestRate = Mathf.Max(0f, plan.interestRate),
                termDays = term,
                missPenaltyRate = missRate,
                totalRepayment = totalRepayment,
                dailyInstallment = installment,
                missPenaltyPerInstallment = Mathf.Max(0, Mathf.CeilToInt(installment * missRate))
            };
            return true;
        }

        // ---- end V9 Q26 ----

        public void Initialize(ILedgerSystem ledgerSystem, CityBuildingSystem cityBuildingSystem, DailyCycleSystem dailyCycleSystem)
        {
            ledger = ledgerSystem;
            city = cityBuildingSystem;
            dailyCycle = dailyCycleSystem;
            ResolveDelinquencySystemIfNeeded();
            LoadLoanPlans();

            if (dailyCycle != null)
            {
                dailyCycle.OnDayAdvanced -= HandleDayAdvanced;
                dailyCycle.OnDayAdvanced += HandleDayAdvanced;
            }
        }

        private void OnDestroy()
        {
            if (dailyCycle != null)
            {
                dailyCycle.OnDayAdvanced -= HandleDayAdvanced;
            }
        }

        public bool TryTakeLoan(string planId)
        {
            if (!loansEnabled)
            {
                Debug.LogWarning("[LoanShark] Loan denied: loans disabled (phase gate).");
                return false;
            }

            ledger ??= LedgerSystem.Instance;
            if (ledger == null)
            {
                Debug.LogWarning("[LoanShark] Loan denied: ledger not ready.");
                return false;
            }
            if (activeLoan != null)
            {
                Debug.LogWarning("[LoanShark] Loan denied: already has active loan.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(planId))
            {
                Debug.LogWarning("[LoanShark] Loan denied: planId is empty.");
                return false;
            }

            LoanPlan plan = FindPlan(planId);
            if (plan == null)
            {
                return false;
            }

            if (plan.principal > 200000)
            {
                Debug.LogWarning($"[LoanShark] Plan {planId} exceeds max loan cap of 200,000. Blocked.");
                return false;
            }

            int principal = Mathf.Max(0, plan.principal);
            // V9 R8 Q28 (OWNER_APPROVED_CITYFINANCE_ROUNDING): decimal, then ceil — float32 gave 240,001 for 200,000 × 1.2.
            int totalRepayment = (int)System.Math.Ceiling(principal * (1m + (decimal)Mathf.Max(0f, plan.interestRate)));
            int term = Mathf.Max(1, plan.termDays);
            int installment = Mathf.Max(1, Mathf.CeilToInt(totalRepayment / (float)term));

            activeLoan = new ActiveLoan
            {
                planId = plan.planId,
                remainingDays = term,
                dailyInstallment = installment,
                outstandingDebt = totalRepayment,
                missPenaltyRate = Mathf.Max(0f, plan.missPenaltyRate)
            };

            ledger.RecordIncome("LoanDisbursement", principal);
            ResolveDelinquencySystemIfNeeded();
            delinquencySystem?.RegisterLoan(plan.planId, principal);
            Debug.Log($"[LoanShark] Loan approved. planId={planId} principal={principal} delinquency.HasActiveLoan={delinquencySystem?.HasActiveLoan} overdueDays={delinquencySystem?.OverdueDays}");
            return true;
        }

        public bool TryTakeLoanFromApeNpc(string planId)
        {
            return TryTakeLoan(planId);
        }

        public bool TryRepayOutstandingDebt(int amount)
        {
            if (ledger == null || activeLoan == null || amount <= 0)
            {
                return false;
            }

            int repayment = Mathf.Min(amount, activeLoan.outstandingDebt);
            if (!ledger.TryRecordExpense("LoanManualRepay", repayment))
            {
                return false;
            }

            activeLoan.outstandingDebt = Mathf.Max(0, activeLoan.outstandingDebt - repayment);
            if (activeLoan.outstandingDebt == 0)
            {
                UI.TrophyBook.Did(7);
                activeLoan = null;
                delinquencySystem?.RecordPayment();
            }

            delinquentDays = Mathf.Max(0, delinquentDays - 1);
            if (activeLoan == null && unpaidMaintenanceDebt == 0)
            {
                delinquentDays = 0; // V9 LP8: debt fully paid → overdue days reset
            }

            city?.SetDelinquentDays(delinquentDays);
            return true;
        }

        /// <summary>V9 K2 (§3.4 #6) — opex the player could not pay is recorded as debt (never dropped, gold never negative).</summary>
        public void RecordUnpaidOpexDebt(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            long next = (long)unpaidMaintenanceDebt + amount;
            unpaidMaintenanceDebt = next > int.MaxValue ? int.MaxValue : (int)next;
        }

        /// <summary>V9 K2 — pays the whole recorded debt if gold allows (E01: all or nothing). True when no debt remains.</summary>
        public bool TryPayUnpaidMaintenanceDebt()
        {
            if (unpaidMaintenanceDebt <= 0)
            {
                return true;
            }

            if (ledger == null || !ledger.TryRecordExpense("MaintenanceDebtPaydown", unpaidMaintenanceDebt))
            {
                return false;
            }

            unpaidMaintenanceDebt = 0;
            return true;
        }

        public void SetLoansEnabled(bool enabled)
        {
            loansEnabled = enabled;
        }

        // TEST-ONLY: resets active loan/debt state for rapid phase and warning panel validation.
        public void ClearLoanForTesting()
        {
            activeLoan = null;
            delinquentDays = 0;
            unpaidMaintenanceDebt = 0;
            lastLoanInstallmentPaid = false;
            city?.SetDelinquentDays(delinquentDays);
            delinquencySystem?.RecordPayment();
        }

        private void ExtendTermForUnpaidBalance()
        {
            if (activeLoan == null || activeLoan.outstandingDebt <= 0 || activeLoan.remainingDays > 0) return;
            int installment = Mathf.Max(1, activeLoan.dailyInstallment);
            activeLoan.remainingDays = 1 + (activeLoan.outstandingDebt - 1) / installment;
        }

        public void TickDailyFinance()
        {
            if (ledger == null)
            {
                return;
            }

            lastLoanInstallmentPaid = false;
            int dueMaintenance = city != null ? city.GetDailyMaintenanceCost() : 0;
            int dueLoan = 0;
            if (activeLoan != null)
            {
                dueLoan = Mathf.Min(activeLoan.dailyInstallment, activeLoan.outstandingDebt);
            }

            bool maintenancePaid = dueMaintenance == 0 || ledger.TryRecordExpense("DailyMaintenance", dueMaintenance);
            if (!maintenancePaid)
            {
                unpaidMaintenanceDebt += dueMaintenance;
                delinquentDays++;
            }
            else if (unpaidMaintenanceDebt > 0 && ledger.TryRecordExpense("MaintenanceDebtPaydown", unpaidMaintenanceDebt))
            {
                unpaidMaintenanceDebt = 0;
            }

            if (activeLoan != null)
            {
                bool loanPaid = dueLoan == 0 || ledger.TryRecordExpense("LoanInstallment", dueLoan);
                if (loanPaid)
                {
                    lastLoanInstallmentPaid = true;
                    activeLoan.outstandingDebt = Mathf.Max(0, activeLoan.outstandingDebt - dueLoan);
                    activeLoan.remainingDays = Mathf.Max(0, activeLoan.remainingDays - 1);
                    // The original term excludes late penalties. Only a zero balance closes a loan.
                    ExtendTermForUnpaidBalance();
                    if (activeLoan.outstandingDebt == 0)
                    {
                        activeLoan = null;
                        UI.TrophyBook.Did(7);
                        // Match manual payoff. An overdue loan must not keep triggering
                        // sabotage once both the loan and unpaid maintenance are settled.
                        if (unpaidMaintenanceDebt == 0) delinquentDays = 0;
                        delinquencySystem?.RecordPayment();
                    }
                }
                else
                {
                    int penalty = Mathf.CeilToInt(dueLoan * activeLoan.missPenaltyRate);
                    // Bound the starter balance at the contractual repayment plus 10% of
                    // principal. A legacy balance already above it must never be written down.
                    if (activeLoan.planId == "STARTER_LOAN" && TryGetLoanPlanTerms(activeLoan.planId, out var terms))
                    {
                        int ceiling = terms.totalRepayment + Mathf.CeilToInt(terms.principal * .10f);
                        penalty = Mathf.Min(penalty, Mathf.Max(0, ceiling - activeLoan.outstandingDebt));
                    }
                    activeLoan.outstandingDebt += Mathf.Max(0, penalty);
                    delinquentDays++;
                }
            }

            if (maintenancePaid && (activeLoan == null || dueLoan == 0 || lastLoanInstallmentPaid))
            {
                delinquentDays = Mathf.Max(0, delinquentDays - 1);
            }

            city?.SetDelinquentDays(delinquentDays);

            delinquencySystem?.Evaluate(delinquentDays);
            // V9 §21.2 — single sabotage path (LoanApeSabotageExecutor), at most once per game day.
            if (delinquentDays > apeSabotageThresholdDays)
            {
                LoanApeSabotageExecutor.Result sabotage = LoanApeSabotageExecutor.ExecuteForCurrentDay(city, delinquentDays);
                if (sabotage.HasEffect)
                {
                    UIManager.Instance?.ShowPrompt(
                        $"Ape Loan Broker damaged {sabotage.NewlyDamagedTotal} building(s) due to overdue debt!");
                }
            }
        }

        private void HandleDayAdvanced(int _)
        {
            if (DailySettlementCoordinator.IsActive)
            {
                return; // V9 I1: settled in order by DailySettlementCoordinator
            }

            TickDailyFinance();
        }

        private void ResolveDelinquencySystemIfNeeded()
        {
            if (delinquencySystem == null)
            {
                delinquencySystem = UnityEngine.Object.FindFirstObjectByType<DelinquencySystem>();
            }
        }

        private void LoadLoanPlans()
        {
            loanPlans.Clear();
            TextAsset source = loanPlansCsv != null ? loanPlansCsv : Resources.Load<TextAsset>(loanPlansCsvPath);
            if (source == null)
            {
                AddDefaultPlans();
                return;
            }

            string[] lines = source.text.Split('\n');
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] cols = line.Split(',');
                if (cols.Length < 4)
                {
                    continue;
                }

                string id = cols[0].Trim();
                if (string.IsNullOrWhiteSpace(id))
                {
                    continue;
                }

                if (!int.TryParse(cols[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int principal))
                {
                    continue;
                }

                if (!float.TryParse(cols[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float interest))
                {
                    interest = 0f;
                }

                if (!int.TryParse(cols[3].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int term))
                {
                    term = 7;
                }

                float missPenalty = 0.1f;
                if (cols.Length >= 5)
                {
                    float.TryParse(cols[4].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out missPenalty);
                }

                loanPlans.Add(new LoanPlan
                {
                    planId = id,
                    principal = Mathf.Max(1, principal),
                    interestRate = Mathf.Max(0f, interest),
                    termDays = Mathf.Max(1, term),
                    missPenaltyRate = Mathf.Max(0f, missPenalty)
                });
            }

            if (loanPlans.Count == 0)
            {
                AddDefaultPlans();
            }
        }

        private void AddDefaultPlans()
        {
            loanPlans.Add(new LoanPlan { planId = "STARTER_LOAN", principal = 200, interestRate = 0.1f, termDays = 7, missPenaltyRate = 0.1f });
            loanPlans.Add(new LoanPlan { planId = "GROWTH_LOAN", principal = 500, interestRate = 0.15f, termDays = 10, missPenaltyRate = 0.12f });
        }

        private LoanPlan FindPlan(string planId)
        {
            for (int i = 0; i < loanPlans.Count; i++)
            {
                LoanPlan plan = loanPlans[i];
                if (plan != null && plan.planId == planId)
                {
                    return plan;
                }
            }

            return null;
        }

        public IReadOnlyList<string> GetAvailablePlanIds()
        {
            List<string> ids = new List<string>(loanPlans.Count);
            for (int i = 0; i < loanPlans.Count; i++)
            {
                LoanPlan plan = loanPlans[i];
                if (plan != null && !string.IsNullOrWhiteSpace(plan.planId))
                {
                    ids.Add(plan.planId);
                }
            }

            return ids;
        }

        /// <summary>Writes loan snapshot fields on <paramref name="file"/> for <see cref="SaveSystem.CaptureCurrentState"/>.</summary>
        public void PopulateLoanFieldsForSave(GameSaveFile file)
        {
            if (file == null)
            {
                return;
            }

            file.isLoanActive = activeLoan != null;
            file.loanPlanId = activeLoan != null ? activeLoan.planId : string.Empty;
            file.activeLoanAmount = activeLoan != null ? Mathf.Max(0, activeLoan.outstandingDebt) : 0;
            file.loanInterestRate = activeLoan != null ? activeLoan.missPenaltyRate : 0f;
            file.loanDueDay = activeLoan != null ? activeLoan.remainingDays : 0;
            file.loanDailyInstallment = activeLoan != null ? Mathf.Max(0, activeLoan.dailyInstallment) : 0;
            file.loanDelinquentDays = Mathf.Max(0, delinquentDays);
            file.loanUnpaidMaintenanceDebt = Mathf.Max(0, unpaidMaintenanceDebt);
        }

        /// <summary>Restores loan + delinquency counters from <paramref name="file"/> after <see cref="SaveSystem.ApplySaveFile"/>.</summary>
        public void ApplyLoanFieldsFromSave(GameSaveFile file)
        {
            if (file == null)
            {
                return;
            }

            if (file.isLoanActive
                && !string.IsNullOrWhiteSpace(file.loanPlanId)
                && FindPlan(file.loanPlanId.Trim()) != null
                && file.activeLoanAmount > 0)
            {
                activeLoan = new ActiveLoan
                {
                    planId = file.loanPlanId.Trim(),
                    remainingDays = Mathf.Max(0, file.loanDueDay),
                    dailyInstallment = Mathf.Max(0, file.loanDailyInstallment),
                    outstandingDebt = Mathf.Max(0, file.activeLoanAmount),
                    missPenaltyRate = Mathf.Max(0f, file.loanInterestRate)
                };
                // Older saves can carry a positive balance and zero remaining days.
                if (activeLoan.dailyInstallment <= 0 && activeLoan.remainingDays == 0
                    && TryGetLoanPlanTerms(activeLoan.planId, out LoanPlanTerms original))
                    activeLoan.dailyInstallment = original.dailyInstallment;
                ExtendTermForUnpaidBalance();
                if (activeLoan.remainingDays > 0 && activeLoan.dailyInstallment <= 0 && activeLoan.outstandingDebt > 0)
                {
                    activeLoan.dailyInstallment = Mathf.Max(1, Mathf.CeilToInt(activeLoan.outstandingDebt / (float)activeLoan.remainingDays));
                }
                ResolveDelinquencySystemIfNeeded();
                delinquencySystem?.RegisterLoan(file.loanPlanId.Trim(), 1);
            }
            else
            {
                activeLoan = null;
                delinquencySystem?.RecordPayment();
            }

            delinquentDays = Mathf.Max(0, file.loanDelinquentDays);
            unpaidMaintenanceDebt = Mathf.Max(0, file.loanUnpaidMaintenanceDebt);
            lastLoanInstallmentPaid = false;
            city?.SetDelinquentDays(delinquentDays);
        }
    }
}
