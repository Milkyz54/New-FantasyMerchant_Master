using FantasyMerchant.Economy;
using FantasyMerchant.Sounds;
using FantasyMerchant.Utilities;
using UnityEngine;

namespace FantasyMerchant.City
{
    public static class PlacedBuildingDemolishBridge
    {
        public static event System.Action<string> TornDown;
        private static bool busy;

        internal static bool Timed(string id) =>
            BuildingDataCatalog.TryGetBuilding(id, out var def) && ResearchBuildingRules.TryGetDurationDays(def, out _);

        internal static bool Quote(string id, string guid, out int refund)
        {
            refund = 0;
            if (UtilityBlueprintRegistry.IsUtilityBuildingCode(id))
            {
                if (!UtilityBlueprintRegistry.IsBuilt(id)) return false;
                refund = UtilityBlueprintInfoCatalog.GetBlueprintPriceGold(id) / 2;
                return refund > 0;
            }

            var lots = BuildingSystem.Instance;
            if (!lots || string.IsNullOrWhiteSpace(guid) || lots.IsPlacedDamaged(guid)
                || !CommercialPadPlacedBuildingResidentialInteractRules.IsInteractiveOnCommercialPad(id)
                || !BuildingDataCatalog.TryGetBuilding(id, out var def)) return false;
            foreach (var lot in lots.GetPlacedBuildings())
            {
                if (lot == null || lot.instanceGuid != guid || lot.buildingId != id) continue;
                refund = Mathf.Max(0, def.sellBackPrice);
                return true;
            }
            return false;
        }

        internal static bool TryDemolish(string id, string guid, GameObject marker, int quoted)
        {
            if (busy || !Quote(id, guid, out int refund) || refund != quoted) return false;
            busy = true;
            try
            {
                bool utility = UtilityBlueprintRegistry.IsUtilityBuildingCode(id);
                if (utility)
                {
                    var ledger = LedgerSystem.Instance;
                    if (!ledger || !marker || !marker.TryGetComponent<UtilityPlacedBuildingMarkerTag>(out var tag)
                        || tag.BuildingCode != id) return false;
                    var manager = UtilitiesManager.GetOrCreateForTests();
                    var service = manager != null ? manager.GetServiceByBuildingCode(id) : null;
                    service ??= UtilityUbServicesRuntimeBridge.GetService(id);
                    if (service == null || service.Tier < 1) return false;
                    UtilityBlueprintRegistry.UnmarkBuilt(id);
                    UtilityBlueprintRegistry.RemoveUnlock(id);
                    service.SetTierForTesting(0);
                    ledger.RecordIncome("BuildingSellBack", refund);
                }
                else if (!BuildingSystem.Instance.TrySellBackPlaced(guid)) return false;

                PlacedBuildingMarkerDestroyBridge.DestroyMarker(marker);
                UtilityPlacedBuildingSaveBridge.CaptureAndSave();
                if (utility) UtilitiesManager.NotifyServiceChanged(null);
                SoundHost.Noise("demolish");
                TornDown?.Invoke(id);
                return true;
            }
            finally { busy = false; }
        }
    }
}
