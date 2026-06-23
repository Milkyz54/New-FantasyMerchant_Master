using FantasyMerchant.Farm;
using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-A — advance CoachMark steps from gameplay signals (no frozen system edits).</summary>
    public static class CoachMarkAdvanceBridge
    {
        private const string DungeonSceneName = "Dungeon";

        public static void NotifyInteractInvoked(MonoBehaviour owner)
        {
            if (!CoachMarkSystem.IsRunning)
            {
                return;
            }

            int step = OnboardingSaveBridge.GetActiveCoachMarkStep();
            if (step == 6 && owner is FarmPlotWorldInteract)
            {
                CoachMarkSystem.AdvanceFromGameplay(step);
            }
        }

        public static void NotifyFarmPlotPlanted()
        {
            TryAdvancePlantStep();
        }

        public static void NotifyWorldFarmTilePlanted()
        {
            TryAdvancePlantStep();
        }

        public static void NotifyWorldFarmTileTilled()
        {
            if (!CoachMarkSystem.IsRunning)
            {
                return;
            }

            if (OnboardingSaveBridge.GetActiveCoachMarkStep() == 4)
            {
                CoachMarkSystem.AdvanceFromGameplay(4);
            }
        }

        private static void TryAdvancePlantStep()
        {
            if (!CoachMarkSystem.IsRunning)
            {
                return;
            }

            int saveStep = OnboardingSaveBridge.GetActiveCoachMarkStep();
            if (!CoachMarkPlantAdvanceRules.ShouldFinalizePlantAdvance(saveStep))
            {
                return;
            }

            for (int s = saveStep; s < CoachMarkPlantAdvanceRules.PlantAdvanceTargetStep; s++)
            {
                OnboardingSaveBridge.MarkCoachMarkStepCompleted(s);
            }

            CoachMarkSystem.AdvanceFromGameplay(CoachMarkPlantAdvanceRules.PlantAdvanceTargetStep);
        }

        public static void NotifySceneLoaded(Scene scene)
        {
            if (!CoachMarkSystem.IsRunning || !scene.IsValid())
            {
                return;
            }

            int step = OnboardingSaveBridge.GetActiveCoachMarkStep();
            if (step == 1 && CoachMarkTradeZoneAdvanceRules.IsInTradeZoneContext(scene.name, ZoneType.Path))
            {
                CoachMarkSystem.AdvanceFromGameplay(step);
                return;
            }

            if (step == 8 && string.Equals(scene.name, DungeonSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                CoachMarkSystem.AdvanceFromGameplay(step);
            }
        }

        public static void NotifyZoneEntered(ZoneType zone)
        {
            if (!CoachMarkSystem.IsRunning)
            {
                return;
            }

            int step = OnboardingSaveBridge.GetActiveCoachMarkStep();
            if (step == 1 && zone == ZoneType.City)
            {
                CoachMarkSystem.AdvanceFromGameplay(step);
                return;
            }

            if (step == 8 && zone == ZoneType.DungeonEntrance)
            {
                CoachMarkSystem.AdvanceFromGameplay(step);
            }
        }

        public static void NotifyFarmToolEquipped()
        {
            if (!CoachMarkSystem.IsRunning)
            {
                return;
            }

            int step = OnboardingSaveBridge.GetActiveCoachMarkStep();
            if (step == 3 && CoachMarkDismissStepAdvanceRules.ShouldAutoAdvanceOnPoll(step, 1, false))
            {
                CoachMarkSystem.AdvanceFromGameplay(step);
            }
        }

        public static void PollRuntimeSignals()
        {
            if (!CoachMarkSystem.IsRunning)
            {
                return;
            }

            int step = OnboardingSaveBridge.GetActiveCoachMarkStep();
            if (step == 4 && FarmToolSystem.IsEquippedTool(WorldFarmTileRules.HoeToolId))
            {
                CoachMarkSystem.AdvanceFromGameplay(step);
                return;
            }

            if (step == 5 && !string.IsNullOrWhiteSpace(ActiveSeedStore.EquippedSeedId))
            {
                CoachMarkSystem.AdvanceFromGameplay(step);
                return;
            }

            CoachMarkDismissStepAdvanceBridge.TryPollAutoAdvance(step);
        }

        public static void NotifyNpcShopOpened()
        {
            CoachMarkDismissStepAdvanceBridge.NotifyNpcShopOpened();
        }

        public static void NotifyHeroBagSold()
        {
            CoachMarkDismissStepAdvanceBridge.NotifyHeroBagSold();
        }
    }
}
