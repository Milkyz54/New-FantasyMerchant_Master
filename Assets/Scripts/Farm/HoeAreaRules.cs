using System;
using System.Collections.Generic;
using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// B-6b: one swing of the rare hoe opens three cells in a row (FarmEnhancement_Design_v1_3 TL-HO02
    /// "ขุดได้ 3 ช่องต่อการสวิง (แนวนอน)"); the cell the hero stands on comes first.
    /// </summary>
    public static class HoeAreaRules
    {
        private static readonly Vector2Int[] OneCell = { Vector2Int.zero };
        private static readonly Vector2Int[] ThreeInARow = { Vector2Int.zero, Vector2Int.left, Vector2Int.right };

        public static IReadOnlyList<Vector2Int> CellsPerSwing(string hoeId)
        {
            return !string.IsNullOrWhiteSpace(hoeId)
                && string.Equals(hoeId.Trim(), FarmToolItemDbRules.HoeRareId, StringComparison.OrdinalIgnoreCase)
                    ? ThreeInARow
                    : OneCell;
        }
    }
}
