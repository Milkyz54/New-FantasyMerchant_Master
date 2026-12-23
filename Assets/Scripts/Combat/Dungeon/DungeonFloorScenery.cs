using System;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>
    /// The look of each dungeon floor: its own ground, walls, lights and litter on the same map. Pictures only; nothing
    /// placed here blocks a step or can be used.
    /// </summary>
    public static class DungeonFloorScenery
    {
        private const int LightGap = 4;
        private const float FaceDrop = 9f / WorldArt.PixelsPerUnit;

        // Light of the place, colour of the sparks in the air, and which way those drift.
        private static readonly (Color tint, Color spark, float rise)[] Air =
        {
            (new Color(.82f, .79f, .88f), new Color(1f, .55f, .18f), .6f),   // 1 cellar
            (new Color(.68f, .88f, .86f), new Color(.45f, 1f, .60f), .25f),  // 2 sunken crypt
            (new Color(.94f, .82f, .70f), new Color(1f, .75f, .30f), .1f),   // 3 goblin mine
            (new Color(.90f, .84f, .74f), new Color(1f, .80f, .45f), .3f),   // 4 ossuary
            (new Color(.80f, .76f, 1f), new Color(.65f, .70f, 1f), .2f),     // 5 crystal cave
            (new Color(.98f, .76f, .68f), new Color(1f, .42f, .10f), 1f),    // 6 fire forge
            (new Color(.82f, .94f, 1f), new Color(.88f, .97f, 1f), -.5f),    // 7 frozen vault
            (new Color(.70f, .84f, .84f), new Color(.75f, .55f, 1f), .2f),   // 8 cursed wood
            (new Color(.95f, .74f, .76f), new Color(1f, .35f, .20f), .7f),   // 9 crimson gauntlet
            (new Color(.94f, .84f, .76f), new Color(1f, .78f, .28f), .6f),   // 10 dragon throne
        };

        /// <summary>The floor whose pictures are in use.</summary>
        public static int Floor { get; private set; } = 1;

        public static Color Tint => Air[Floor - 1].tint;
        public static Color Spark => Air[Floor - 1].spark;
        public static float Rise => Air[Floor - 1].rise;

        /// <summary>This floor's own version of a picture, or the shared one.</summary>
        public static string Pick(string id) => WorldArt.Has(id + "_" + Floor) ? id + "_" + Floor : id;

        /// <summary>The wall face at a place: mostly plain, now and then one with something on it.</summary>
        public static string Face(Vector2 at)
        {
            string special = "d_wallb_" + Floor;
            return Mathf.Abs(Mathf.RoundToInt(at.x) * 7 + Mathf.RoundToInt(at.y) * 3) % 5 == 0 && WorldArt.Has(special) ? special : Pick("d_wall");
        }

        /// <summary>Lays out a floor's scenery. <paramref name="rows"/> is null on floors without a map, which are one open hall.</summary>
        public static void Dress(int floor, string[] rows)
        {
            Floor = Mathf.Clamp(floor, 1, Air.Length);
            if (holder)
            {
                holder.gameObject.SetActive(false);
                if (Application.isPlaying) UnityEngine.Object.Destroy(holder.gameObject); else UnityEngine.Object.DestroyImmediate(holder.gameObject);
            }
            if (!Application.isPlaying || !WorldArt.Atlas) return;
            if (GameObject.Find(DungeonArenaLayoutRules.GroundObjectName) is { } ground && ground.TryGetComponent<SpriteRenderer>(out _))
                WorldArt.Cover(ground, Pick("t_dungeon"));
            holder = new GameObject("FloorScenery").transform;
            if (GameObject.Find(DungeonArenaLayoutRules.ArenaRootName) is { } arena) holder.SetParent(arena.transform, false);
            if (rows == null) Hall(); else Rooms(rows);
        }

        private static Transform holder;

        private static void Rooms(string[] rows)
        {
            bool Is(int col, int row, DungeonFloorLayoutCell kind) =>
                row >= 0 && row < rows.Length && rows[row] != null && col >= 0 && col < rows[row].Length && DungeonFloorAsciiLayoutRules.ParseCell(rows[row][col]) == kind;
            var dice = new System.Random(Floor * 101);
            int lights = 0, litter = 0;
            for (int row = 0; row < rows.Length; row++)
            {
                int since = LightGap;
                for (int col = 0; rows[row] != null && col < rows[row].Length; col++)
                {
                    since++;
                    Vector2 at = DungeonFloorAsciiLayoutRules.CellToWorld(rows, col, row);
                    // Row 0 is the south edge, so the cell in front of a wall is one row down.
                    if (Is(col, row, DungeonFloorLayoutCell.Wall))
                    {
                        if (since < LightGap || !Is(col, row - 1, DungeonFloorLayoutCell.Floor)) continue;
                        since = 0;
                        Light(lights++, at + new Vector2(0f, -.12f), WorldArt.Path + 2);
                    }
                    else if (Is(col, row, DungeonFloorLayoutCell.Floor) && !Is(col, row + 1, DungeonFloorLayoutCell.Wall) && dice.Next(100) < 9)
                    {
                        Litter(litter++, at, dice);
                    }
                }
            }
            Rock(rows);
        }

        // Solid rock from the outer walls to the edge of the ground, where nobody can go.
        private static void Rock(string[] rows)
        {
            float half = DungeonFloorAsciiLayoutRules.ResolveCellSize(rows) * .5f;
            Vector2 low = (Vector2)DungeonFloorAsciiLayoutRules.CellToWorld(rows, 0, 0) - Vector2.one * half;
            Vector2 high = (Vector2)DungeonFloorAsciiLayoutRules.CellToWorld(rows, DungeonFloorAsciiLayoutRules.GetColumnCount(rows) - 1, rows.Length - 1) + Vector2.one * half;
            Vector2 middle = DungeonArenaLayoutRules.ArenaCenter, reach = (Vector2)DungeonArenaLayoutRules.GroundScale * .5f;
            Vector2 min = middle - reach, max = middle + reach;
            low.y -= FaceDrop;                                          // the front of the south wall hangs over the edge
            void Fill(string name, float x0, float y0, float x1, float y1)
            {
                if (x1 - x0 > .05f && y1 - y0 > .05f) WorldArt.PlaceArea(holder, name, Pick("d_walltop"), Rect.MinMaxRect(x0, y0, x1, y1), WorldArt.Path);
            }
            Fill("RockSouth", min.x, min.y, max.x, low.y);
            Fill("RockNorth", min.x, high.y, max.x, max.y);
            Fill("RockWest", min.x, low.y, low.x, high.y);
            Fill("RockEast", high.x, low.y, max.x, high.y);
        }

        private static void Hall()
        {
            var dice = new System.Random(Floor * 101);
            Vector2 middle = DungeonArenaLayoutRules.ArenaCenter, reach = (Vector2)DungeonArenaLayoutRules.ArenaHalfExtents - Vector2.one * 2f;
            int lights = 0;
            for (float y = -reach.y; y <= reach.y; y += 5.5f)
                for (float x = -reach.x; x <= reach.x; x += 7f)
                    Light(lights++, middle + new Vector2(x, y), WorldArt.Path + 2);
            for (int i = 0; i < 46; i++)
                Litter(i, middle + new Vector2(Mathf.Lerp(-reach.x, reach.x, (float)dice.NextDouble()), Mathf.Lerp(-reach.y, reach.y, (float)dice.NextDouble())), dice);
        }

        private static void Light(int number, Vector2 at, int order)
        {
            string id = Pick("d_light");
            WorldArtLoop.Play(WorldArt.Place(holder, "Light_" + number, id, at, order), id, 7f, number * .7f);
        }

        private static void Litter(int number, Vector2 at, System.Random dice) =>
            WorldArt.Place(holder, "Litter_" + number, $"d_litter_{Floor}_{dice.Next(4)}", at, WorldArt.Path + 1);
    }
}
