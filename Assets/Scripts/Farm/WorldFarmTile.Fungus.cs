using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// Season plan §9 on the hoe tiles (owner 2026-12-21) — the plot's fungus, moved to the tiles the game
    /// actually farms on. Rules live in <see cref="WorldFarmTileFungusRules"/>; this part holds the tile's
    /// state, the morning pass, the fungicide, the mark on the tile and the save fields.
    /// </summary>
    public sealed partial class WorldFarmTile
    {
        private static readonly Color FungusBackingColor = new Color(0.12f, 0.08f, 0.05f, 1f);
        private static readonly Color FungusInitialColor = new Color(0.95f, 0.75f, 0.15f, 1f);     // FarmPlotVisual, §9.2 yellow
        private static readonly Color FungusSpreadingColor = new Color(0.9f, 0.45f, 0.1f, 1f);     // FarmPlotVisual, §9.2 orange

        private static int lastFungusMorningDayIndex = -1;

        private FungusSeverity fungusSeverity = FungusSeverity.None;
        private int fungusDaysSinceInfection;
        private SpriteRenderer fungusFill;

        public FungusSeverity CurrentFungusSeverity => fungusSeverity;
        public bool HasActiveFungus => fungusSeverity != FungusSeverity.None;
        public int FungusDaysSinceInfection => fungusDaysSinceInfection;

        /// <summary>Statics outlive a play session while domain reload is off.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetFungusStatics()
        {
            lastFungusMorningDayIndex = -1;
        }

        private bool HasCropForFungus =>
            state != WorldFarmTileState.Untilled
            && state != WorldFarmTileState.Tilled
            && !string.IsNullOrWhiteSpace(plantedCropId);

        /// <summary>The first tile told about a new day runs the morning for every tile, as the plot did.</summary>
        private void HandleDayAdvancedFungus(int dayIndex)
        {
            if (lastFungusMorningDayIndex == dayIndex)
            {
                return;
            }

            lastFungusMorningDayIndex = dayIndex;
            DailyCycleEnvironmentSnapshot.GetForDailyCycle(dailyCycle, out SeasonType season, out _);
            RunFungusMorning(
                FindObjectsByType<WorldFarmTile>(FindObjectsInactive.Exclude, FindObjectsSortMode.None),
                season,
                FungusWeatherDayTracker.PreviousDayEndWeather,
                dayIndex);
        }

        /// <summary>One morning over the given tiles. Returns the message shown to the player, or null.</summary>
        public static string RunFungusMorning(WorldFarmTile[] tiles, SeasonType season, WeatherType previousDayWeather, int dayIndex)
        {
            if (tiles == null || tiles.Length == 0)
            {
                return null;
            }

            bool anyActive = false;
            for (int i = 0; i < tiles.Length; i++)
            {
                if (tiles[i] != null && tiles[i].HasActiveFungus)
                {
                    anyActive = true;
                    break;
                }
            }

            int chance = SeasonalFungusRules.GetInfectionChancePercent(anyActive);
            int infected = 0;
            int killed = 0;
            for (int i = 0; i < tiles.Length; i++)
            {
                WorldFarmTile tile = tiles[i];
                if (tile == null)
                {
                    continue;
                }

                Vector2Int cell = WorldFarmTileRules.CellOf(tile.transform.position);
                int roll = WorldFarmTileFungusRules.RollFor(dayIndex, cell.x, cell.y);
                WorldFarmTileFungusOutcome outcome = WorldFarmTileFungusRules.MorningTick(
                    ref tile.fungusSeverity,
                    ref tile.fungusDaysSinceInfection,
                    tile.HasCropForFungus,
                    season,
                    previousDayWeather,
                    chance,
                    roll);

                if (outcome == WorldFarmTileFungusOutcome.Infected)
                {
                    infected++;
                }
                else if (outcome == WorldFarmTileFungusOutcome.CropKilled)
                {
                    tile.ApplyHarvested();      // nothing goes to the bag: this only clears the crop back to tilled soil
                    killed++;
                }

                tile.ApplyStateVisual();
            }

            string message = WorldFarmTileFungusRules.DescribeMorning(infected, killed);
            if (message != null && Application.isPlaying)
            {
                // Ahead of the everyday toasts (a morning of "Watered!" ones buried it in the real-scene walk, 2026-12-21).
                ToastQueueManager.Enqueue(ToastQueuePriority.P2_Medium, message, ToastQueuePlacement.TopCenter,
                    ToastQueueStyle.Failure, 4f);
            }

            return message;
        }

        /// <summary>Season plan §9.3: [E] on a sick growing crop with Fungicide in the hero bag cures it.</summary>
        private bool TryTreatFungusOnInteract()
        {
            if (!WorldFarmTileFungusRules.CanTreat(state, fungusSeverity))
            {
                return false;
            }

            if (FarmPlotHeroBagBridge.CountItem(SeasonalFungusRules.FungicideItemId) < 1
                || !FarmPlotHeroBagBridge.TryRemoveItem(SeasonalFungusRules.FungicideItemId, 1))
            {
                return false;
            }

            ClearFungusState();
            ApplyStateVisual();
            Register();
            UIManager.Instance?.ShowPrompt("Fungus treated. The crop is healthy again.");   // at once, as the FP001 plot did
            return true;
        }

        private string FungusPromptOrNull()
        {
            if (!WorldFarmTileFungusRules.CanTreat(state, fungusSeverity))
            {
                return null;
            }

            return fungusSeverity == FungusSeverity.Spreading
                ? "Fungus spreading: half harvest, the crop dies soon! Press E with Fungicide to treat"
                : "Fungus! Press E with Fungicide to treat (" + WorldFarmTileFungusRules.FungicideShopText() + ")";
        }

        private string FungusVerbOrNull()
        {
            return WorldFarmTileFungusRules.CanTreat(state, fungusSeverity)
                   && FarmPlotHeroBagBridge.CountItem(SeasonalFungusRules.FungicideItemId) > 0
                ? "Treat"
                : null;
        }

        private void ClearFungusState()
        {
            fungusSeverity = FungusSeverity.None;
            fungusDaysSinceInfection = 0;
        }

        private string FungusSeverityForSave() =>
            fungusSeverity == FungusSeverity.None ? string.Empty : fungusSeverity.ToString();

        private void RestoreFungusFromSnapshot(WorldFarmTileSnapshot snap)
        {
            ClearFungusState();
            if (snap == null
                || string.IsNullOrWhiteSpace(snap.fungusSeverity)
                || !System.Enum.TryParse(snap.fungusSeverity.Trim(), true, out FungusSeverity loaded))
            {
                return;
            }

            fungusSeverity = loaded;
            fungusDaysSinceInfection = Mathf.Max(0, snap.fungusDaysSinceInfection);
        }

        /// <summary>A small square in the tile's corner, dark-edged so it shows on every soil colour.</summary>
        private void ApplyFungusVisual()
        {
            bool show = fungusSeverity != FungusSeverity.None;
            if (!show && fungusFill == null)
            {
                return;
            }

            EnsureFungusIndicator();
            if (fungusFill == null)
            {
                return;
            }

            fungusFill.transform.parent.gameObject.SetActive(show);
            if (show)
            {
                fungusFill.color = fungusSeverity == FungusSeverity.Spreading ? FungusSpreadingColor : FungusInitialColor;
            }
        }

        private void EnsureFungusIndicator()
        {
            if (fungusFill != null)
            {
                return;
            }

            Transform indicator = transform.Find("FungusIndicator");
            if (indicator == null)
            {
                GameObject backing = new GameObject("FungusIndicator");
                backing.transform.SetParent(transform, false);
                backing.transform.localPosition = new Vector3(0.28f, 0.28f, 0f);
                backing.transform.localScale = new Vector3(0.36f, 0.36f, 1f);
                SpriteRenderer back = backing.AddComponent<SpriteRenderer>();
                back.sprite = GetWhiteSprite();
                back.color = FungusBackingColor;
                back.sortingOrder = 54;

                GameObject fill = new GameObject("Fill");
                fill.transform.SetParent(backing.transform, false);
                fill.transform.localScale = new Vector3(0.7f, 0.7f, 1f);
                SpriteRenderer fillRenderer = fill.AddComponent<SpriteRenderer>();
                fillRenderer.sprite = GetWhiteSprite();
                fillRenderer.sortingOrder = 55;
                indicator = backing.transform;
            }

            Transform fillTransform = indicator.Find("Fill");
            fungusFill = fillTransform != null ? fillTransform.GetComponent<SpriteRenderer>() : null;
        }
    }
}
