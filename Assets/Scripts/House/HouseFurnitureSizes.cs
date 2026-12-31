using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// How large every piece of furniture is, in metres, as in life (Data/HouseFurnitureSizes, owner 2026-12-24). The painter
    /// (Doc/Dev/PixelArt/furniture.py) draws from the same list, so what is seen and what is in the way are one.
    /// </summary>
    public static class HouseFurnitureSizes
    {
        public const string RowsPath = "Data/HouseFurnitureSizes";

        /// <summary>A little over one unit to a metre: the hero stands 1.65 metres high.</summary>
        public const float UnitsPerMetre = 26f / 24f;

        /// <summary>What a piece without a row of its own takes up: the one cell everything used to.</summary>
        public static readonly Vector2 OneCell = new(.9f, .9f);

        // The floor is seen at a slant: things are drawn less deep than they are wide. A bed shows its whole length.
        private const float Slant = .62f, BedSlant = .92f, LeastDepth = .5f, LeastWidth = .4f;
        private static Dictionary<string, Vector3> rows;

        public static bool TryGet(string itemId, out Vector3 metres)
        {
            rows ??= Read(Resources.Load<TextAsset>(RowsPath)?.text);
            return rows.TryGetValue(itemId?.Trim() ?? string.Empty, out metres);
        }

        /// <summary>id,width,depth,height</summary>
        public static Dictionary<string, Vector3> Read(string csv)
        {
            var known = new Dictionary<string, Vector3>(StringComparer.OrdinalIgnoreCase);
            string[] lines = (csv ?? string.Empty).Split('\n');
            for (int i = 1; i < lines.Length; i++)
            {
                string[] part = lines[i].Trim().Split(',');
                if (part.Length != 4) continue;
                float Number(int at) => float.Parse(part[at], CultureInfo.InvariantCulture);
                known[part[0].Trim()] = new Vector3(Number(1), Number(2), Number(3));
            }
            return known;
        }

        /// <summary>Hung from the ceiling or on the wall: nobody bumps into it, and things may stand under it.</summary>
        public static bool Hangs(string itemId) => Overhead(itemId) || Is(itemId, "FEST_") || Is(itemId, "WIN_") || Is(itemId, "SHELF_02") || Is(itemId, "TIDE_08") || Is(itemId, "TIDE_09")
            || Is(itemId, "PAW_07") || Is(itemId, "PAW_08") || Is(itemId, "PAW_09") || Is(itemId, "PAW_13") || Is(itemId, "PAW_16") || Is(itemId, "PAW_19");

        private static bool Overhead(string itemId) => Is(itemId, "CLAMP_") || Is(itemId, "VASE_07") || Is(itemId, "PLANT_08");

        /// <summary>Small enough to stand on a table: televisions without legs, table lamps, vases, little pots, the microwave.</summary>
        public static bool IsSmall(string itemId) =>
            (Is(itemId, "TV_") && !Is(itemId, "TV_04")) || Is(itemId, "DLAMP_") || (Is(itemId, "VASE_") && !Hangs(itemId))
            || Is(itemId, "PLANT_01") || Is(itemId, "PLANT_07") || Is(itemId, "OVEN_04") || Is(itemId, "OVEN_06") || Is(itemId, "STAT_07") || Is(itemId, "TIDE_06")
            || Is(itemId, "PAW_01") || Is(itemId, "PAW_06") || Is(itemId, "PAW_10") || Is(itemId, "PAW_11") || Is(itemId, "PAW_12") || Is(itemId, "PAW_14") || Is(itemId, "PAW_17") || Is(itemId, "PAW_18");

        public static bool IsTable(string itemId) => Is(itemId, "TVTABLE_") || Is(itemId, "DTABLE_") || Is(itemId, "KITCHEN_");

        /// <summary>True when the small thing has room on the table it is put to.</summary>
        public static bool StandsOn(string small, Vector2 at, string table, Vector2 tableAt)
        {
            if (!IsSmall(small) || !IsTable(table)) return false;
            Rect thing = Footprint(small, at), top = Footprint(table, tableAt);
            const float over = .1f;
            return thing.xMin >= top.xMin - over && thing.xMax <= top.xMax + over && thing.yMin >= top.yMin - over && thing.yMin < top.yMax - over;
        }

        /// <summary>How high the middle of a table's top is drawn above its foot.</summary>
        public static float TableHeight(string table) =>
            TryGet(table, out Vector3 metres) ? (metres.z * .85f + metres.y * .25f) * UnitsPerMetre : 0f;

        /// <summary>How high a hanging piece is drawn above the floor.</summary>
        public static float HangsAt(string itemId) =>
            Overhead(itemId) ? 1.9f : Is(itemId, "FEST_") ? 1.6f : Hangs(itemId) ? 1.05f : 0f;

        /// <summary>Laid on the floor or the wall itself, always one cell.</summary>
        public static bool IsSurface(string itemId) => Is(itemId, "FLOOR_") || Is(itemId, "WALL_");

        /// <summary>Lies on the floor to be walked on, and other things may stand on it.</summary>
        public static bool IsRug(string itemId) => Is(itemId, "TIDE_03") || Is(itemId, "PAW_04");

        /// <summary>The ground a piece takes up when its marker is put here. Its foot is half a unit below the marker, as it is drawn.</summary>
        public static Rect Footprint(string itemId, Vector2 marker)
        {
            if (IsSurface(itemId) || !TryGet(itemId, out Vector3 metres)) return new Rect(marker - OneCell * .5f, OneCell);
            var size = new Vector2(Mathf.Max(LeastWidth, metres.x * UnitsPerMetre), Mathf.Max(LeastDepth, metres.y * UnitsPerMetre * (Is(itemId, "BED_") ? BedSlant : Slant)));
            return new Rect(marker.x - size.x * .5f, marker.y - .5f, size.x, size.y);
        }

        /// <summary>True when two pieces would stand in each other. What hangs only minds what hangs, a rug another rug, and a floor only another floor.</summary>
        public static bool Collide(string one, Vector2 at, string other, Vector2 otherAt)
        {
            if (Layer(one) != Layer(other) || StandsOn(one, at, other, otherAt) || StandsOn(other, otherAt, one, at)) return false;
            Rect a = Footprint(one, at), b = Footprint(other, otherAt);
            const float slack = .06f;
            return a.xMin < b.xMax - slack && a.xMax > b.xMin + slack && a.yMin < b.yMax - slack && a.yMax > b.yMin + slack;
        }

        private static int Layer(string itemId) => IsSurface(itemId) ? 0 : IsRug(itemId) ? 3 : Hangs(itemId) ? 2 : 1;
        private static bool Is(string itemId, string start) => itemId != null && itemId.StartsWith(start, StringComparison.OrdinalIgnoreCase);
    }
}
