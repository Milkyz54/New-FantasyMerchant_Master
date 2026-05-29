using FantasyMerchant.Farm;
using FantasyMerchant.Map;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>Colored circle markers for buff buildings on CityIndoor commercial pad.</summary>
    public static class CommercialPadPlacedBuildingVisualRules
    {
        /// <summary>Was 5u — reduced ~90% (0.5 scale + PPU 32 ≈ ~1u world diameter, visible vs hero).</summary>
        public const float MarkerWorldScale = 0.5f;
        public const float PickColliderSize = 2.5f;
        public const float SpritePixelsPerUnit = 32f;
        public const int SortingOrderPlaced = 43;
        public const int SortingOrderGhost = 32000;

        public static bool IsCommercialPadBuffBuilding(BuildingEntryJson def)
        {
            if (def == null || string.IsNullOrWhiteSpace(def.id))
            {
                return false;
            }

            if (string.Equals(def.id, FarmPlotWorldInteract.FarmPlotBuildingId, System.StringComparison.OrdinalIgnoreCase)
                || string.Equals(def.id, AnimalFarmSystem.LivestockPenBuildingId, System.StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (CommercialPadApeSabotageBuildingIdBridge.IsCommercialPadBuildingId(def.id))
            {
                return true;
            }

            string category = def.category ?? string.Empty;
            return string.Equals(category, "Service", System.StringComparison.OrdinalIgnoreCase)
                || string.Equals(category, "Amusement", System.StringComparison.OrdinalIgnoreCase)
                || string.Equals(category, "Economic", System.StringComparison.OrdinalIgnoreCase);
        }

        public static bool ShouldUseLargeCircleAtPosition(BuildingEntryJson def, Vector3 worldPosition, string placementSceneName)
        {
            if (!IsCommercialPadBuffBuilding(def))
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(placementSceneName)
                && !string.Equals(placementSceneName, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return CityIndoorCommercialZoneLayoutRules.IsWorldPositionInBuildingPad(worldPosition);
        }

        public static bool ShouldUseLargeCircleGhost(BuildingEntryJson def)
        {
            if (!IsCommercialPadBuffBuilding(def))
            {
                return false;
            }

            UnityEngine.SceneManagement.Scene active = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            return active.IsValid()
                && string.Equals(active.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase);
        }

        public static Color GetMarkerColor(BuildingEntryJson def)
        {
            if (def == null)
            {
                return new Color(0.55f, 0.88f, 0.95f, 0.92f);
            }

            if (string.Equals(def.id, "AMUSEMENT_PARK", System.StringComparison.OrdinalIgnoreCase))
            {
                return new Color(0.95f, 0.45f, 0.72f, 0.94f);
            }

            if (string.Equals(def.id, "MARKET_HALL", System.StringComparison.OrdinalIgnoreCase)
                || string.Equals(def.id, "CITY_MARKET_HALL", System.StringComparison.OrdinalIgnoreCase))
            {
                return new Color(0.35f, 0.72f, 0.98f, 0.94f);
            }

            string category = def.category ?? string.Empty;
            if (string.Equals(category, "Service", System.StringComparison.OrdinalIgnoreCase))
            {
                return new Color(0.92f, 0.55f, 0.32f, 0.94f);
            }

            if (string.Equals(category, "Amusement", System.StringComparison.OrdinalIgnoreCase))
            {
                return new Color(0.88f, 0.42f, 0.78f, 0.94f);
            }

            if (string.Equals(category, "Economic", System.StringComparison.OrdinalIgnoreCase))
            {
                return new Color(0.38f, 0.78f, 0.95f, 0.94f);
            }

            if (string.Equals(category, "Recovery", System.StringComparison.OrdinalIgnoreCase))
            {
                return new Color(0.45f, 0.9f, 0.55f, 0.94f);
            }

            return new Color(0.5f, 0.82f, 0.68f, 0.94f);
        }

        public static Color GetGhostColor(BuildingEntryJson def)
        {
            Color c = GetMarkerColor(def);
            c.a = 0.48f;
            return c;
        }
    }
}
