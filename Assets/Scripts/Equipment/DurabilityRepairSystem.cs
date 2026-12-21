using System;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.Equipment
{
    /// <summary>Repairs equipment durability at crafting station (§HS9b).</summary>
    public sealed class DurabilityRepairSystem : MonoBehaviour
    {
        public static DurabilityRepairSystem Instance { get; private set; }
        public static event Action<string> OnItemRepaired;

        private void Awake()
        {
            RegisterInstance();
            EquipmentDurabilitySaveBridge.TryApplySaved();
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
            EquipmentDurabilityStore.ClearForTests();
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
            EquipmentDurabilityStore.ClearForTests();
            EquipmentDurabilitySaveBridge.ClearSaved();
        }

        public int GetCurrentDurability(string itemId)
        {
            return EquipmentDurabilityStore.GetCurrent(itemId);
        }

        public int GetMaxDurability(string itemId)
        {
            return EquipmentDurabilityRules.GetMaxDurability(itemId);
        }

        public bool TryRepair(string itemId, out string message)
        {
            message = string.Empty;
            if (string.IsNullOrWhiteSpace(itemId))
            {
                message = "No item selected.";
                return false;
            }

            string id = itemId.Trim();
            if (!EquipmentDurabilityRules.IsRepairableEquipment(id))
            {
                message = "Only weapons, armor and farm tools can be repaired.";
                return false;
            }

            if (!EquipmentUpgradeItemResolveBridge.HasItemForUpgrade(id))
            {
                message = "Keep the item in hero bag (I) or home wardrobe.";
                return false;
            }

            int max = GetMaxDurability(id);
            int current = GetCurrentDurability(id);
            int damagePct = EquipmentDurabilityRules.ComputeDamagePercent(current, max);
            if (damagePct <= 0)
            {
                message = "No repair needed — durability is full.";
                return false;
            }

            if (DurabilityRepairV12Rules.UsesSchemaV2() && DurabilityRepairV12Rules.IsGoldOnlyRepair())
            {
                int upgradeTier = EquipmentUpgradeTierStore.GetTier(id);
                int goldCost = DurabilityRepairV12Rules.GetRepairGoldCost(id, upgradeTier);
                if (goldCost <= 0)
                {
                    message = "Repair cost unavailable.";
                    return false;
                }

                LedgerSystem ledgerV12 = LedgerSystem.Instance;
                if (ledgerV12 == null)
                {
                    message = "Ledger unavailable.";
                    return false;
                }

                if (!ledgerV12.TryRecordExpense("equipment_repair", goldCost))
                {
                    message = "Not enough gold.";
                    return false;
                }
            }
            else
            {
                if (!EquipmentDurabilityRules.TryGetRepairTier(damagePct, out DurabilityRepairTierJson tier))
                {
                    message = "Repair tier data unavailable.";
                    return false;
                }

                if (!HasMaterials(tier, out string missing))
                {
                    message = "Missing materials: " + missing;
                    return false;
                }

                if (!ConsumeMaterials(tier))
                {
                    message = "Could not consume repair materials.";
                    return false;
                }
            }

            EquipmentDurabilityStore.RestoreToMax(id);
            EquipmentDurabilitySaveBridge.CaptureAndSave();
            OnItemRepaired?.Invoke(id);
            message = "Repaired " + ItemDatabase.GetItemDisplayName(id) + " to " + max + "/" + max + ".";
            return true;
        }

        private static bool HasMaterials(DurabilityRepairTierJson tier, out string missing)
        {
            missing = string.Empty;
            if (tier == null)
            {
                missing = "tier";
                return false;
            }

            LedgerSystem ledger = LedgerSystem.Instance;
            if (ledger == null || ledger.Gold < tier.gold)
            {
                missing = "Gold";
                return false;
            }

            if (DurabilityRepairMaterialBridge.CountItem(EquipmentDurabilityRules.IronOreItemId) < tier.ironOre)
            {
                missing = "Iron Ore";
                return false;
            }

            if (DurabilityRepairMaterialBridge.CountItem(EquipmentDurabilityRules.StoneOreItemId) < tier.stoneOre)
            {
                missing = "Stone Ore";
                return false;
            }

            return true;
        }

        private static bool ConsumeMaterials(DurabilityRepairTierJson tier)
        {
            LedgerSystem ledger = LedgerSystem.Instance;
            if (ledger == null || !ledger.TryRecordExpense("equipment_repair", tier.gold))
            {
                return false;
            }

            if (!DurabilityRepairMaterialBridge.TryConsume(EquipmentDurabilityRules.IronOreItemId, tier.ironOre))
            {
                return false;
            }

            if (!DurabilityRepairMaterialBridge.TryConsume(EquipmentDurabilityRules.StoneOreItemId, tier.stoneOre))
            {
                return false;
            }

            return true;
        }
    }
}
