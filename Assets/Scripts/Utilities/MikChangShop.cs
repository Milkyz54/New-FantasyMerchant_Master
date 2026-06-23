using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.Utilities
{
    public sealed class MikChangShop
    {
        private readonly UtilityBlueprintData data;

        public MikChangShop(UtilityBlueprintData blueprintData)
        {
            data = blueprintData != null ? blueprintData : UtilityBlueprintData.CreateRuntimeDefaults();
        }

        public UtilityBlueprintData Data => data;

        public bool TryPurchaseBlueprint(string buildingCode, out string message)
        {
            message = string.Empty;
            UtilityBlueprintEntry entry = data.Find(buildingCode);
            if (entry == null)
            {
                message = "Unknown blueprint.";
                return false;
            }

            if (UtilityBlueprintRegistry.IsUnlocked(buildingCode))
            {
                message = "Already owned.";
                return false;
            }

            if (entry.requiresUaComplete && !UtilityBlueprintRegistry.IsUaPhaseComplete())
            {
                message = UtilityBlueprintShopRules.LockTooltipUaRequired;
                return false;
            }

            LedgerSystem ledger = MikChangShopLedgerBridge.ResolveLedger();
            if (ledger == null)
            {
                message = "Ledger not ready.";
                return false;
            }

            int price = Mathf.Max(0, entry.blueprintPriceGold);
            if (ledger.Gold < price)
            {
                message = "Not enough gold.";
                return false;
            }

            if (!ledger.TryRecordExpense($"UtilityBlueprint_{buildingCode}", price))
            {
                message = "Payment failed.";
                return false;
            }

            UtilityBlueprintRegistry.UnlockBlueprint(buildingCode);
            if (!UtilityBlueprintHeroBagCountBridge.HasTokenInActiveHero(buildingCode))
            {
                MikChangShopInventoryBridge.GrantBlueprintToken(buildingCode);
            }

            message = "Purchased.";
            return true;
        }
    }
}
