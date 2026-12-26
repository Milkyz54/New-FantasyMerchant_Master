using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>
    /// The doorway between the hall of a floor and the room of its boss (DUNGEON_FloorLayouts.md: B = Boss Door, open once every
    /// ordinary monster is beaten). On the maps the B stands in the middle of a gap of several cells; the door shuts the whole of it.
    /// </summary>
    public static class DungeonBossDoorRules
    {
        /// <summary>The cells from wall to wall around the B in its row of the map. False on a floor without a door, such as the last one.</summary>
        public static bool TryGetGap(IReadOnlyList<string> rows, out int row, out int first, out int last)
        {
            for (row = 0; rows != null && row < rows.Count; row++)
            {
                string line = rows[row] ?? string.Empty;
                for (int col = 0; col < line.Length; col++)
                {
                    if (DungeonFloorAsciiLayoutRules.ParseCell(line[col]) != DungeonFloorLayoutCell.BossDoor) continue;
                    for (first = col; IsOpen(line, first - 1); first--) { }
                    for (last = col; IsOpen(line, last + 1); last++) { }
                    return true;
                }
            }

            row = first = last = -1;
            return false;
        }

        /// <summary>The same doorway in the world.</summary>
        public static bool TryGetGap(int floor, out Rect gap)
        {
            gap = default;
            if (!DungeonFloorAsciiLayoutRules.TryGetGrid(floor, out string[] rows) || !TryGetGap(rows, out int row, out int first, out int last)) return false;
            Vector2 half = Vector2.one * (DungeonFloorAsciiLayoutRules.ResolveCellSize(rows) * .5f);
            Vector2 low = (Vector2)DungeonFloorAsciiLayoutRules.CellToWorld(rows, first, row) - half;
            Vector2 high = (Vector2)DungeonFloorAsciiLayoutRules.CellToWorld(rows, last, row) + half;
            gap = Rect.MinMaxRect(low.x, low.y, high.x, high.y);
            return true;
        }

        /// <summary>In the doorway or beyond it: the boss's room, where nobody else waits. The hall is all that lies below the door.</summary>
        public static bool IsBeyond(Rect gap, Vector2 world) => world.y > gap.center.y - .01f;

        private static bool IsOpen(string line, int col) => col >= 0 && col < line.Length
            && DungeonFloorAsciiLayoutRules.ParseCell(line[col]) is not (DungeonFloorLayoutCell.Wall or DungeonFloorLayoutCell.Tree or DungeonFloorLayoutCell.Empty);
    }
}
