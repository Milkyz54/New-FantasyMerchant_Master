using FantasyMerchant.Core;
using FantasyMerchant.Farm;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// The plant on a tilled plot: every crop has its own look while it grows, when it is ripe, when it is parched and when its own
    /// kind of fungus gets at it. The soil lies flat; the plant stands on it, so the hero can walk behind it.
    /// </summary>
    public static class WorldCrop
    {
        public const string ChildName = "WorldCrop";
        private const float FootAbovePlotEdge = 3f / WorldArt.PixelsPerUnit;

        /// <summary>The picture for a crop in a given state; null when nothing grows.</summary>
        public static string Picture(string cropId, WorldFarmTileState state, float grown, bool parched, FungusSeverity fungus)
        {
            if (string.IsNullOrWhiteSpace(cropId) || !WorldFarmTileRules.HasCrop(state)) return null;
            string crop = "crop_" + cropId.Trim();
            if (!WorldArt.Has(crop + "_0")) crop = "crop_RedBean"; // a crop added to the table before it has been drawn
            int stage = state switch { WorldFarmTileState.Seeded => 0, WorldFarmTileState.Ready => 3, _ => grown < .5f ? 1 : 2 };
            if (fungus != FungusSeverity.None) return crop + "_" + stage + (fungus == FungusSeverity.Spreading ? "b" : "a");
            return crop + "_" + (parched && stage > 0 ? "dry" : stage.ToString());
        }

        public static string Soil(WorldFarmTileState state, bool wet) => state == WorldFarmTileState.Untilled ? "soil_bare" : wet ? "soil_wet" : "soil_dry";

        /// <summary>Shows a plot as it is now.</summary>
        public static WorldArtSkin Dress(WorldFarmTile tile)
        {
            float grown = Mathf.Max(tile.PlotGrowthProgress, (float)tile.ElapsedGrowthDays / Mathf.Max(1, tile.RequiredGrowthDays));
            Plant(tile.gameObject, Picture(tile.PlantedCropId, tile.State, grown, tile.IsCropWilted, tile.CurrentFungusSeverity));
            return WorldArt.Stand(tile.gameObject, Soil(tile.State, tile.IsWateredToday), order: WorldArt.Flat);
        }

        /// <summary>Shows a farm plot that was put up from the building menu: one bed with room for four plants.</summary>
        public static WorldArtSkin Dress(FarmPlotWorldInteract plot)
        {
            var state = (WorldFarmTileState)((int)plot.CurrentState + 1); // the same steps, without the untilled one in front
            string crop = CropCatalog.TryGetBySeedItemId(plot.PlantedSeedItemId, out CropDefinition known) ? known.CropId : plot.PlantedSeedItemId;
            Plant(plot.gameObject, Picture(crop, state, plot.GrownShare, false, plot.CurrentFungusSeverity), BedRows);
            return WorldArt.Stand(plot.gameObject, "plot_Empty", order: WorldArt.Flat);
        }

        // Where the plants stand, from the middle of the plot's lower edge.
        private static readonly Vector2[] OneRow = { new(0f, FootAbovePlotEdge) };
        private static readonly Vector2[] BedRows =
        {
            new(-10f / WorldArt.PixelsPerUnit, 28f / WorldArt.PixelsPerUnit), new(10f / WorldArt.PixelsPerUnit, 28f / WorldArt.PixelsPerUnit),
            new(-10f / WorldArt.PixelsPerUnit, 9f / WorldArt.PixelsPerUnit), new(10f / WorldArt.PixelsPerUnit, 9f / WorldArt.PixelsPerUnit)
        };

        internal static void Plant(GameObject plot, string picture, Vector2[] feet = null)
        {
            feet ??= OneRow;
            for (int i = 0; i < feet.Length; i++)
            {
                string childName = i == 0 ? ChildName : ChildName + i;
                Transform known = plot.transform.Find(childName);
                if (picture == null)
                {
                    if (known) known.gameObject.SetActive(false);
                    continue;
                }
                if (!known)
                {
                    known = new GameObject(childName).transform;
                    known.SetParent(plot.transform, false);
                    known.gameObject.AddComponent<SpriteRenderer>();
                }
                known.gameObject.SetActive(true);
                Bounds bed = plot.GetComponent<SpriteRenderer>().bounds;
                WorldArt.StandAt(known.gameObject, picture, new Vector2(bed.center.x, bed.min.y) + feet[i]);
            }
        }
    }
}
