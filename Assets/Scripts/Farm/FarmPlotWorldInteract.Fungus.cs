using System;
using FantasyMerchant.Environment;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    public partial class FarmPlotWorldInteract
    {
        private static int lastGlobalFungusDayIndex = -1;

        private FungusSeverity fungusSeverity = FungusSeverity.None;
        private int fungusDaysSinceInfection;

        public FungusSeverity CurrentFungusSeverity => fungusSeverity;

        public bool HasActiveFungus => fungusSeverity != FungusSeverity.None;

        private bool HasPlantedCrop =>
            state != PlotState.Empty && !string.IsNullOrWhiteSpace(selectedSeedItemId);

        private void HandleDayAdvancedFungusGlobal(int dayIndex)
        {
            if (lastGlobalFungusDayIndex == dayIndex)
            {
                return;
            }

            lastGlobalFungusDayIndex = dayIndex;
            DailyCycleEnvironmentSnapshot.GetForDailyCycle(dailyCycle, out SeasonType season, out _);
            if (!SeasonalFungusRules.IsRainySeasonFungusContext(season))
            {
                return;
            }

            FarmPlotWorldInteract[] plots = FindObjectsByType<FarmPlotWorldInteract>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            bool anyActive = false;
            for (int i = 0; i < plots.Length; i++)
            {
                if (plots[i] != null && plots[i].HasActiveFungus)
                {
                    anyActive = true;
                    break;
                }
            }

            WeatherType previousWeather = FungusWeatherDayTracker.PreviousDayEndWeather;
            bool afterHeavyRain = SeasonalFungusRules.WasHeavyRainDay(previousWeather);
            int chance = SeasonalFungusRules.GetInfectionChancePercent(anyActive);

            for (int i = 0; i < plots.Length; i++)
            {
                FarmPlotWorldInteract plot = plots[i];
                if (plot == null)
                {
                    continue;
                }

                plot.ProcessFungusMorningTick(afterHeavyRain, chance, dayIndex, plot.GetInstanceID());
            }
        }

        private void ProcessFungusMorningTick(bool afterHeavyRain, int infectionChancePercent, int dayIndex, int plotSalt)
        {
            if (!HasPlantedCrop)
            {
                ClearFungusState();
                return;
            }

            if (HasActiveFungus)
            {
                fungusDaysSinceInfection++;
                fungusSeverity = SeasonalFungusRules.GetSeverityForDays(fungusDaysSinceInfection);
                if (SeasonalFungusRules.ShouldKillCrop(fungusSeverity))
                {
                    KillCropFromFungus();
                    return;
                }
            }
            else if (afterHeavyRain)
            {
                int roll = Mathf.Abs((dayIndex * 73856093) ^ (plotSalt * 19349663)) % 100;
                if (SeasonalFungusRules.RollInfects(roll, infectionChancePercent))
                {
                    fungusDaysSinceInfection = 1;
                    fungusSeverity = FungusSeverity.Initial;
                    UIManager.Instance?.ShowPrompt("Fungus detected on this plot!");
                }
#if UNITY_EDITOR
                else
                {
                    Debug.Log(
                        $"[Fungus] No infection on {name} (roll={roll}, need<{infectionChancePercent}, afterHeavyRain=true).");
                }
#endif
            }

            RefreshVisual();
        }

        private void TryApplyFungicide()
        {
            if (!HasActiveFungus)
            {
                return;
            }

            if (FarmPlotHeroBagBridge.CountItem(SeasonalFungusRules.FungicideItemId) < 1)
            {
                UIManager.Instance?.ShowPrompt("Need Fungicide (TL002) to treat fungus");
                return;
            }

            if (!FarmPlotHeroBagBridge.TryRemoveItem(SeasonalFungusRules.FungicideItemId, 1))
            {
                UIManager.Instance?.ShowPrompt("Need Fungicide (TL002) to treat fungus");
                return;
            }

            ClearFungusState();
            RefreshVisual();
            UIManager.Instance?.ShowPrompt("Fungus treated. Plot is healthy again.");
        }

        private void KillCropFromFungus()
        {
            UIManager.Instance?.ShowPrompt("Crop died from severe fungus. Replant required.");
            state = PlotState.Empty;
            selectedSeedItemId = string.Empty;
            harvestItemId = string.Empty;
            requiredGrowthDays = 1;
            elapsedGrowthDays = 0;
            ResetSeasonalWateringOnPlant();
            ClearFungusState();
            RefreshVisual();
        }

        private void ClearFungusState()
        {
            fungusSeverity = FungusSeverity.None;
            fungusDaysSinceInfection = 0;
        }

        private void ResetFungusOnPlant()
        {
            ClearFungusState();
        }

        private static bool TryParseFungusSeverity(string raw, out FungusSeverity severity)
        {
            severity = FungusSeverity.None;
            if (string.IsNullOrWhiteSpace(raw))
            {
                return false;
            }

            return Enum.TryParse(raw.Trim(), true, out severity);
        }
    }
}
