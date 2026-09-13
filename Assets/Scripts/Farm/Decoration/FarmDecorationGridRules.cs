using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>1×1 decoration grid aligned with free-form farm tiles (<see cref="WorldFarmTillController"/>).</summary>
    public static class FarmDecorationGridRules
    {
        public const float CellSize = 1f;

        public static Vector2Int WorldToCell(Vector2 worldPosition) =>
            new Vector2Int(Mathf.RoundToInt(worldPosition.x), Mathf.RoundToInt(worldPosition.y));

        public static Vector2 CellToWorldCenter(Vector2Int cell) =>
            new Vector2(cell.x, cell.y);

        public static Vector3 CellToWorldCenter3(Vector2Int cell) =>
            new Vector3(cell.x, cell.y, 0f);
    }
}
