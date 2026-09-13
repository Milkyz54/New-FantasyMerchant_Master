using FantasyMerchant.Economy;

namespace FantasyMerchant.Utilities
{
    public static class MikChangShopBlueprintSellBridge
    {
        public static bool TrySellBlueprintFromBag(string buildingCode, out int goldEarned)
        {
            goldEarned = 0;
            if (string.IsNullOrWhiteSpace(buildingCode))
            {
                return false;
            }

            string code = buildingCode.Trim();
            if (!UtilityBlueprintHeroBagCountBridge.HasTokenInActiveHero(code))
            {
                InventorySystem inv = MikChangShopInventoryBridge.ResolveInventory();
                if (inv == null || inv.GetCount(code) < 1)
                {
                    return false;
                }

                if (!inv.RemoveItem(code, 1))
                {
                    return false;
                }
            }
            else if (!UtilityBlueprintHeroBagConsumeBridge.TryConsumeFromActiveHero(code))
            {
                return false;
            }

            UtilityBlueprintEntry entry = UtilityBlueprintData.CreateRuntimeDefaults().Find(code);
            int sellPrice = entry != null ? entry.blueprintPriceGold / 2 : 0;
            if (sellPrice < 1)
            {
                sellPrice = 1;
            }

            UtilityBlueprintRegistry.UnmarkBuilt(code);
            UtilityBlueprintRegistry.RemoveUnlock(code);
            UtilitiesManager manager = UtilitiesManager.Instance;
            if (manager != null)
            {
                UtilityService service = manager.GetServiceByBuildingCode(code);
                service?.SetTierForTesting(0);
            }

            LedgerSystem ledger = MikChangShopLedgerBridge.ResolveLedger();
            if (ledger != null)
            {
                ledger.RecordIncome("UtilityBlueprintSell", sellPrice);
            }

            goldEarned = sellPrice;
            UtilityPlacedBuildingSaveBridge.CaptureAndSave();
            return true;
        }
    }
}
