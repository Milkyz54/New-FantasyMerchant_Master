using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Core;
using FantasyMerchant.Map;
using FantasyMerchant.UI;
using FantasyMerchant.Utilities;

namespace FantasyMerchant.City
{
    internal static class CityPhaseProgress
    {
        internal static void Check()
        {
            if (GamePhaseManager.Current != GamePhase.Phase2 || !UtilityBlueprintRegistry.IsUaPhaseComplete()) return;
            var town = BuildingSystem.Instance;
            if (!town) return;
            var types = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
            foreach (var lot in town.GetPlacedBuildings())
            {
                if (!string.IsNullOrEmpty(lot.placementSceneName) && lot.placementSceneName != CityNavContext.CityIndoorSceneName) continue;
                if (!BuildingDataCatalog.TryGetBuilding(lot.buildingId, out var def)
                    || BuildingPlacementSceneRules.IsFarmPlacementBuilding(def.id)
                    || UtilityBlueprintRegistry.IsUtilityBuildingCode(def.id)) continue;
                if (types.Add(def.id) && types.Count == 3)
                {
                    if (GamePhaseManager.Instance) GamePhaseManager.Instance.TryAdvance(GamePhase.Phase3);
                    else GamePhaseManager.SetPhase(GamePhase.Phase3);
                    return;
                }
            }
        }

        internal static void Restore(GameSaveFile file)
        {
            PhaseUnlockPopupRestoreSuppressBridge.Enter();
            try
            {
                bool utilities = UtilityBlueprintRegistry.IsUaPhaseComplete();
                // Older slots did not store the phase. Keep a previously earned heart unlock.
                bool legacy = file.cityPhase == 0 && file.hasCityBuildingState
                    && file.cityBuildingStates != null && file.cityBuildingStates
                        .Where(row => row != null && !string.IsNullOrWhiteSpace(row.buildingId))
                        .Select(row => row.buildingId.Trim()).Distinct(System.StringComparer.OrdinalIgnoreCase).Count() >= 3
                    // The utility registry is restored two frames after bootstrap.
                    && (utilities || (UtilityPlacedBuildingSaveBridge.TryLoad(out var saved)
                        && saved.builtBlueprints != null
                        && saved.builtBlueprints.Contains("UT001", System.StringComparer.OrdinalIgnoreCase)
                        && saved.builtBlueprints.Contains("UT002", System.StringComparer.OrdinalIgnoreCase)));
                var phase = file.cityPhase == (int)GamePhase.Phase3 || legacy ? GamePhase.Phase3
                    : utilities ? GamePhase.Phase2 : GamePhase.Phase1;
                if (GamePhaseManager.Current != phase) GamePhaseManager.SetPhase(phase);
                Check();
            }
            finally { PhaseUnlockPopupRestoreSuppressBridge.Exit(); }
        }
    }
}
