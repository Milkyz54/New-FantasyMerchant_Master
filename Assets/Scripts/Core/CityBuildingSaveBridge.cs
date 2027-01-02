using FantasyMerchant.City;
using UnityEngine;

namespace FantasyMerchant.Core
{
    /// <summary>
    /// V9 H — persists <see cref="CityBuildingSystem"/> unlocked/tier/damaged state and its Ape sabotage day guard.
    /// Placed BuildingDB damage is persisted on <see cref="PlacedBuildingSnapshot.isDamaged"/> by <see cref="BuildingSystem"/>.
    /// Legacy saves (<see cref="GameSaveFile.hasCityBuildingState"/> = false) leave runtime city state unchanged.
    /// </summary>
    public static class CityBuildingSaveBridge
    {
        public static void PopulateCaptureFields(GameSaveFile file)
        {
            if (file == null)
            {
                return;
            }

            file.cityPhase = (int)GamePhaseManager.Current;
            CityBuildingSystem city = Object.FindFirstObjectByType<CityBuildingSystem>(FindObjectsInactive.Include);
            if (city != null)
            {
                file.cityBuildingStates = city.CaptureStateForSave();
                file.hasCityBuildingState = true;
                file.apeSabotageLastDayIndex = city.LastApeSabotageDayIndex;
            }
        }

        public static void ApplyFromSaveFile(GameSaveFile file)
        {
            if (file == null)
            {
                return;
            }

            CityPhaseProgress.Restore(file);
            if (file.hasCityBuildingState)
            {
                CityBuildingSystem city = Object.FindFirstObjectByType<CityBuildingSystem>(FindObjectsInactive.Include);
                if (city != null)
                {
                    city.RestoreStateFromSave(file.cityBuildingStates);
                    city.MarkApeSabotageDay(file.apeSabotageLastDayIndex);
                }
            }
        }
    }
}
