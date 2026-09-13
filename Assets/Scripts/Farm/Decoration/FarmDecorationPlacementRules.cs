using System;
using System.Collections.Generic;
using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    public static class FarmDecorationPlacementRules
    {
        public const string MainSceneName = "Main";

        public static bool IsFarmDecorationItemId(string itemId) =>
            FarmDecorationItemDbRules.IsFarmDecorationItemId(itemId);

        public static bool IsAllowedPlacementScene(string sceneName) =>
            !string.IsNullOrWhiteSpace(sceneName)
            && string.Equals(sceneName.Trim(), MainSceneName, StringComparison.OrdinalIgnoreCase);

        public static bool IsCellOccupied(ISet<Vector2Int> occupiedCells, Vector2Int cell) =>
            occupiedCells != null && occupiedCells.Contains(cell);

        public static bool CanPlaceAt(
            string itemId,
            Vector2Int cell,
            ISet<Vector2Int> occupiedCells,
            bool sceneAllowed)
        {
            if (!IsFarmDecorationItemId(itemId))
            {
                return false;
            }

            if (!sceneAllowed)
            {
                return false;
            }

            return !IsCellOccupied(occupiedCells, cell);
        }
    }
}
