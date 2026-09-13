using UnityEngine;
using UnityEngine.EventSystems;

namespace FantasyMerchant.Farm
{
    public static class FarmTileCropDetailClickRules
    {
        public static bool ShouldHandleClick(bool mouseDown, int mouseButton)
        {
            return Application.isPlaying
                && mouseDown
                && mouseButton == 0;
        }

        public static bool ShouldBlockForUi(bool pointerOverUi)
        {
            return pointerOverUi;
        }

        public static bool TryPickCropTileAtWorldPoint(
            Vector2 worldPoint,
            out WorldFarmTile worldTile,
            out FarmPlotWorldInteract legacyPlot)
        {
            worldTile = null;
            legacyPlot = null;

            Collider2D[] hits = Physics2D.OverlapPointAll(worldPoint);
            if (hits == null || hits.Length == 0)
            {
                return false;
            }

            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D hit = hits[i];
                if (hit == null)
                {
                    continue;
                }

                WorldFarmTile tile = hit.GetComponentInParent<WorldFarmTile>();
                if (tile != null && WorldFarmTileRules.HasCrop(tile.State))
                {
                    worldTile = tile;
                    legacyPlot = null;
                    return true;
                }
            }

            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D hit = hits[i];
                if (hit == null)
                {
                    continue;
                }

                FarmPlotWorldInteract plot = hit.GetComponentInParent<FarmPlotWorldInteract>();
                if (plot != null && plot.TryGetCropDetailForUi(out _, out _, out _, out _, out _))
                {
                    legacyPlot = plot;
                    return true;
                }
            }

            return false;
        }

        public static bool TryResolveScreenClick(
            Camera camera,
            Vector2 screenPosition,
            out WorldFarmTile worldTile,
            out FarmPlotWorldInteract legacyPlot)
        {
            worldTile = null;
            legacyPlot = null;
            if (camera == null)
            {
                return false;
            }

            Vector3 world = camera.ScreenToWorldPoint(screenPosition);
            return TryPickCropTileAtWorldPoint(new Vector2(world.x, world.y), out worldTile, out legacyPlot);
        }
    }
}
