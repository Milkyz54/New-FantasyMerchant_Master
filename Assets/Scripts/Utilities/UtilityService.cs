using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.Utilities
{
    /// <summary>Abstract base for UT001–UT004 utility services (§U1).</summary>
    public abstract class UtilityService
    {
        private readonly UtilityServiceDefinition definition;

        protected UtilityService(UtilityServiceDefinition definition)
        {
            this.definition = definition;
        }

        public UtilityServiceId ServiceId => definition != null ? definition.serviceId : default;
        public string BuildingCode => definition?.buildingCode ?? string.Empty;
        public string DisplayName => definition?.displayName ?? "Utility";
        public int Tier { get; private set; }
        public bool IsBuilt => Tier >= 1;

        public int GetDailyCost() => GetDailyCostGold();

        public UtilityTierEntry GetCurrentTierEntry()
        {
            if (definition?.tiers == null || Tier < 1)
            {
                return null;
            }

            for (int i = 0; i < definition.tiers.Length; i++)
            {
                UtilityTierEntry entry = definition.tiers[i];
                if (entry != null && entry.tier == Tier)
                {
                    return entry;
                }
            }

            return null;
        }

        public UtilityTierEntry GetNextTierEntry()
        {
            int nextTier = Tier < 1 ? 1 : Tier + 1;
            if (definition?.tiers == null)
            {
                return null;
            }

            for (int i = 0; i < definition.tiers.Length; i++)
            {
                UtilityTierEntry entry = definition.tiers[i];
                if (entry != null && entry.tier == nextTier)
                {
                    return entry;
                }
            }

            return null;
        }

        public int GetDailyCostGold()
        {
            UtilityTierEntry entry = GetCurrentTierEntry();
            return entry != null ? Mathf.Max(0, entry.dailyCostGold) : 0;
        }

        public int GetHappinessContribution()
        {
            if (Tier < 1)
            {
                return definition != null ? definition.tier0HappinessPenalty : 0;
            }

            UtilityTierEntry entry = GetCurrentTierEntry();
            return entry != null ? entry.happinessBonus : 0;
        }

        public bool CanUpgradeTier(out string blockReason)
        {
            blockReason = string.Empty;
            UtilityTierEntry next = GetNextTierEntry();
            if (next == null)
            {
                blockReason = "Max tier reached.";
                return false;
            }

            if (!UtilityUpgradePhaseGateRules.CanUpgradeToTier(next.tier, out blockReason))
            {
                return false;
            }

            return true;
        }

        public bool TryUpgradeTier(LedgerSystem ledger, out int goldSpent)
        {
            goldSpent = 0;
            UtilityTierEntry next = GetNextTierEntry();
            if (next == null || !CanUpgradeTier(out _))
            {
                return false;
            }

            ledger ??= LedgerSystem.Instance;
            if (ledger == null)
            {
                return false;
            }

            int cost = Mathf.Max(0, next.buildOrUpgradeCostGold);
            if (!ledger.TryRecordExpense($"UtilityUpgrade_{BuildingCode}", cost))
            {
                return false;
            }

            goldSpent = cost;
            Tier = next.tier;
            UtilitiesManager.NotifyServiceChanged(this);
            return true;
        }

        public void SetTierForTesting(int tier)
        {
            Tier = Mathf.Clamp(tier, 0, 3);
            UtilitiesManager.NotifyServiceChanged(this);
        }

        protected UtilityServiceDefinition Definition => definition;
    }
}
