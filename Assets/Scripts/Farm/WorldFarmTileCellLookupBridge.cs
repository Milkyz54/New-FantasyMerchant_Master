using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>B-1b: runtime lookup of free-form farm tiles by grid cell.</summary>
    public static class WorldFarmTileCellLookupBridge
    {
        public static Dictionary<Vector2Int, WorldFarmTile> BuildCellMap()
        {
            var map = new Dictionary<Vector2Int, WorldFarmTile>();
            WorldFarmTile[] tiles = Object.FindObjectsByType<WorldFarmTile>(
                FindObjectsInactive.Exclude,
                FindObjectsSortMode.None);
            for (int i = 0; i < tiles.Length; i++)
            {
                WorldFarmTile tile = tiles[i];
                if (tile == null)
                {
                    continue;
                }

                Vector2Int cell = WateringCanAreaRules.CellOf(tile.transform.position);
                map[cell] = tile;
            }

            return map;
        }
    }
}
