using System;
using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.Equipment
{
    /// <summary>Upgrades wardrobe equipment tiers with gold via ledger (§HS9).</summary>
    public sealed class EquipmentUpgradeSystem : MonoBehaviour
    {
        public static EquipmentUpgradeSystem Instance { get; private set; }
        public static event Action<string, int> OnItemUpgraded;

        private void Awake()
        {
            RegisterInstance();
            EquipmentUpgradeSaveBridge.TryApplySaved();
        }

        private void OnEnable()
        {
            RegisterInstance();
        }

        private void RegisterInstance()
        {
            if (Instance != null && Instance != this)
            {
                return;
            }

            Instance = this;
        }

        public void RegisterInstanceForEditModeTests()
        {
            RegisterInstance();
            EquipmentUpgradeTierStore.ClearForTests();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public static void ClearInstanceForTests()
        {
            Instance = null;
            EquipmentUpgradeTierStore.ClearForTests();
            EquipmentUpgradeSaveBridge.ClearSaved();
        }

        public int GetTier(string itemId)
        {
            return EquipmentUpgradeTierStore.GetTier(itemId);
        }

        public bool TryUpgradeFromStack(string itemId, int sourceTier, out string message)
        {
            if (EquipmentUpgradeSlotBridge.TryUpgradeOneFromStack(itemId, sourceTier, out message))
            {
                string id = itemId.Trim();
                OnItemUpgraded?.Invoke(id, sourceTier + 1);
                return true;
            }

            return false;
        }

        public bool TryUpgrade(string itemId, out string message)
        {
            message = string.Empty;
            if (string.IsNullOrWhiteSpace(itemId))
            {
                message = "No item selected.";
                return false;
            }

            string id = itemId.Trim();
            if (!IsUpgradeableEquipment(id))
            {
                message = "Only weapons and armor can be upgraded.";
                return false;
            }

            if (!EquipmentUpgradeItemResolveBridge.HasItemForUpgrade(id))
            {
                message = "Keep the item in hero bag (I) or home wardrobe.";
                return false;
            }

            int tier = GetTier(id);
            if (!EquipmentUpgradeRules.CanUpgrade(tier))
            {
                message = "Already at max upgrade tier.";
                return false;
            }

            int cost = EquipmentUpgradeRules.GetUpgradeCostGold(id, tier);
            if (cost <= 0)
            {
                message = "Upgrade cost unavailable.";
                return false;
            }

            LedgerSystem ledger = ResolveLedger();
            if (ledger == null)
            {
                message = "Ledger unavailable.";
                return false;
            }

            if (!ledger.TryRecordExpense("equipment_upgrade", cost))
            {
                message = "Not enough gold.";
                return false;
            }

            if (EquipmentUpgradeDataV13Rules.IsRiskTier(tier))
            {
                float rate = EquipmentUpgradeDataV13Rules.GetSuccessRate(tier);
                if (UnityEngine.Random.value > rate)
                {
                    int regressed = EquipmentUpgradeDataV13Rules.GetTierAfterFailure(tier);
                    EquipmentUpgradeTierStore.SetTier(id, regressed);
                    EquipmentUpgradeSaveBridge.CaptureAndSave();
                    EquipmentUpgradeCombatBonusBridge.SyncEquippedTierBonuses();
                    message = "Upgrade failed — tier regressed to +" + regressed + ".";
                    return false;
                }
            }

            int newTier = tier + 1;
            EquipmentUpgradeTierStore.SetTier(id, newTier);
            EquipmentUpgradeSaveBridge.CaptureAndSave();
            EquipmentUpgradeCombatBonusBridge.SyncEquippedTierBonuses();
            OnItemUpgraded?.Invoke(id, newTier);
            message = "Upgraded to +" + newTier + ".";
            return true;
        }

        private static bool HasItemInWardrobe(string itemId)
        {
            WardrobeSystem wardrobe = WardrobeSystem.Instance;
            if (wardrobe == null)
            {
                return false;
            }

            var slots = wardrobe.GetSlotsReadOnly();
            for (int i = 0; i < slots.Count; i++)
            {
                if (slots[i].IsEmpty)
                {
                    continue;
                }

                if (string.Equals(slots[i].itemId, itemId, StringComparison.OrdinalIgnoreCase) && slots[i].quantity > 0)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsUpgradeableEquipment(string itemId)
        {
            EquipmentSystem equip = EquipmentSystem.Instance;
            if (equip != null && equip.IsEquippable(itemId))
            {
                return true;
            }

            return WardrobeRules.CanAccept(itemId);
        }

        private static LedgerSystem ResolveLedger()
        {
            if (LedgerSystem.Instance != null)
            {
                return LedgerSystem.Instance;
            }

            return UnityEngine.Object.FindAnyObjectByType<LedgerSystem>();
        }
    }
}
