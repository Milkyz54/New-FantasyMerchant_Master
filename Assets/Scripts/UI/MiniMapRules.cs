using System;
using System.Collections.Generic;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Map;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Tells the small map what the objects of a scene can not: at sea the boat lies still and the water goes by, and in fog only the
    /// near part of a chart is worth anything.
    /// </summary>
    public interface IMiniMapGuide
    {
        /// <summary>Where the hero is, in the units of the map's land.</summary>
        Vector2 Hero { get; }

        /// <summary>What is marked besides the zone's own gates, each under a name of its own.</summary>
        IEnumerable<(string Name, string Mark, Vector2 At)> Marks { get; }

        /// <summary>How many units around the hero can be read on the map; 0 is all of it.</summary>
        float Sight { get; }
    }

    /// <summary>
    /// What the small map in the corner shows: which zone has which picture (Doc/Dev/PixelArt/maps.py), how a place in the world
    /// falls on it, and what is marked. Rooms have no map.
    /// </summary>
    public static class MiniMapRules
    {
        /// <summary>The size of a zone's picture in dots, sixteen pixels of the ground to a dot.</summary>
        public const int DotsWide = 162, DotsHigh = 106;
        public const float UnitsPerDot = 16f / 24f;
        public const string DungeonScene = "Dungeon";

        public readonly struct Zone
        {
            public readonly string Title, Picture;
            public readonly Rect Land;

            /// <summary>Objects of the scene that are marked, each with its mark.</summary>
            public readonly (string Object, string Mark)[] Gates;

            /// <summary>The picture that shows where the hero is: the hero's own mark, or the boat at sea.</summary>
            public readonly string Hero;

            public Zone(string title, string picture, Vector2 middle, params (string, string)[] gates)
                : this(title, picture, new Rect(middle - new Vector2(DotsWide, DotsHigh) * (UnitsPerDot * .5f), new Vector2(DotsWide, DotsHigh) * UnitsPerDot), "map_hero", gates) { }

            /// <summary>A zone whose picture has a scale of its own.</summary>
            public Zone(string title, string picture, Rect land, string hero, params (string, string)[] gates)
            {
                Title = title;
                Picture = picture;
                Land = land;
                Hero = hero;
                Gates = gates;
            }
        }

        private static readonly Dictionary<string, Zone> Zones = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Main"] = new("Home", "PixelArt/Map_Main", HomeHillLayoutRules.ZoneCenter, ("House", "map_home"), ("ForestZoneGate", "map_forest"), ("CommerceHubGate", "map_market")),
            ["CityIndoor"] = new("Market", "PixelArt/Map_City", CityIndoorCommercialZoneLayoutRules.ZoneCenter, ("CityExitDoor", "map_home")),
            ["ForestZone"] = new("Forest", "PixelArt/Map_Forest", ForestHillLayoutRules.ZoneCenter, ("ForestExitPortal", "map_home"), ("DungeonGate", "map_dungeon"), ("LakeZoneGate", "map_lake")),
            ["LakeZone"] = new("Lake", "PixelArt/Map_Lake", LakeHillLayoutRules.ZoneCenter, ("LakeForestExitGate", "map_forest")),
            [Sea.SeaNow.Scene] = new("The Long Blue", "PixelArt/Map_Sea", Sea.SeaMap.Painted, "map_boat"),
            [Pearlmere.PearlCity.Scene] = new("Pearlmere", "PixelArt/Map_Pearl", Pearlmere.PearlMap.Painted, "map_hero"),
            [Plumhollow.PlumTown.Scene] = new("Plumhollow", "PixelArt/Map_Hollow", Plumhollow.PlumMap.Drawn, "map_hero"),
            [Pawprint.PawHarbor.Scene] = new("Pawprint Harbor", "PixelArt/Map_Paw", Pawprint.PawMap.Charted, "map_hero"),
        };

        public static bool TryZone(string scene, out Zone zone) => Zones.TryGetValue(scene ?? string.Empty, out zone);

        /// <summary>True when the hero of this scene has a map to look at.</summary>
        public static bool HasMap(string scene) => TryZone(scene, out _) || string.Equals(scene, DungeonScene, StringComparison.OrdinalIgnoreCase);

        /// <summary>A place in the world as a share of the map, from the lower left corner, kept a little inside its edge.</summary>
        public static Vector2 OnMap(Rect land, Vector2 world) =>
            new(Mathf.Clamp(Mathf.InverseLerp(land.xMin, land.xMax, world.x), .015f, .985f), Mathf.Clamp(Mathf.InverseLerp(land.yMin, land.yMax, world.y), .02f, .98f));

        /// <summary>False while the hero is somewhere the map does not show, like a room that lies apart from its zone.</summary>
        public static bool Shows(Rect land, Vector2 world) => world.x > land.xMin - 4f && world.x < land.xMax + 4f && world.y > land.yMin - 4f && world.y < land.yMax + 4f;

        private static readonly Color32 Fog = new(206, 218, 226, 255);

        /// <summary>
        /// Fog over a map: nothing around the hero, and from there on more of it in steps, dot by dot, until only white is left.
        /// </summary>
        public static void Haze(Color32[] dots, int wide, int high, Rect land, Vector2 hero, float sight)
        {
            float perX = land.width / wide, perY = land.height / high;
            for (int y = 0; y < high; y++)
                for (int x = 0; x < wide; x++)
                {
                    float dx = land.xMin + (x + .5f) * perX - hero.x, dy = land.yMin + (y + .5f) * perY - hero.y;
                    float thick = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy) / sight - 1f) * 4f;
                    int step = (int)thick + ((x + y) % 2 == 0 && thick % 1f > .5f ? 1 : 0);
                    dots[y * wide + x] = new Color32(Fog.r, Fog.g, Fog.b, (byte)(Mathf.Min(step, 4) * 57));
                }
        }

        // ---- the floors of the dungeon ----------------------------------------------------------------------------------------------

        /// <summary>What a cell of a floor is marked with, or null.</summary>
        public static string MarkOf(DungeonFloorLayoutCell cell) => cell switch
        {
            DungeonFloorLayoutCell.TreasureChest => "map_chest",
            DungeonFloorLayoutCell.BossSpawn => "map_boss",
            DungeonFloorLayoutCell.StairDown => "map_stairs",
            DungeonFloorLayoutCell.EscapeExit => "map_home",
            DungeonFloorLayoutCell.ExitPortal => "map_exit",
            _ => null,
        };

        public static int DotsPerCell(string[] rows) =>
            Mathf.Max(2, Mathf.Min(DotsWide / Mathf.Max(1, DungeonFloorAsciiLayoutRules.GetColumnCount(rows)), DotsHigh / Mathf.Max(1, DungeonFloorAsciiLayoutRules.GetRowCount(rows))));

        /// <summary>The land a floor's plan covers, cell edges included.</summary>
        public static Rect FloorLand(string[] rows)
        {
            Vector2 half = Vector2.one * DungeonFloorAsciiLayoutRules.ResolveCellSize(rows) * .5f;
            Vector2 low = DungeonFloorAsciiLayoutRules.CellToWorld(rows, 0, 0),
                high = DungeonFloorAsciiLayoutRules.CellToWorld(rows, DungeonFloorAsciiLayoutRules.GetColumnCount(rows) - 1, DungeonFloorAsciiLayoutRules.GetRowCount(rows) - 1);
            return Rect.MinMaxRect(low.x - half.x, low.y - half.y, high.x + half.x, high.y + half.y);
        }

        private static readonly Color32 Rock = new(38, 32, 50, 255), RockTop = new(96, 84, 116, 255), RockEdge = new(66, 56, 84, 255), Joint = new(22, 17, 30, 255);
        private static readonly Color32[] Flags = { new(122, 110, 130, 255), new(112, 100, 122, 255), new(131, 118, 137, 255) };

        /// <summary>The plan of a floor in dots, from the lower left corner: flagstones, walls with a lit edge, fire, thorns and trees.</summary>
        public static Color32[] Plan(string[] rows, out int width, out int height)
        {
            int dots = DotsPerCell(rows), cols = DungeonFloorAsciiLayoutRules.GetColumnCount(rows), lines = DungeonFloorAsciiLayoutRules.GetRowCount(rows);
            width = cols * dots;
            height = lines * dots;
            var plan = new Color32[width * height];
            bool hasDoor = DungeonBossDoorRules.TryGetGap(rows, out int doorRow, out int doorFirst, out int doorLast);
            DungeonFloorLayoutCell At(int col, int row) => row < 0 || row >= lines || col < 0 || rows[row] == null || col >= rows[row].Length ? DungeonFloorLayoutCell.Wall : DungeonFloorAsciiLayoutRules.ParseCell(rows[row][col]);
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    int col = x / dots, row = y / dots, i = x % dots, j = y % dots;
                    DungeonFloorLayoutCell cell = At(col, row);
                    Color32 c;
                    if (cell is DungeonFloorLayoutCell.Wall or DungeonFloorLayoutCell.Empty)
                    {
                        // A wall is seen from the front where floor lies before it.
                        bool face = Open(At(col, row - 1)), rim = Open(At(col, row + 1));
                        c = face && j < dots / 2 ? (i + row) % 3 == 0 ? Rock : RockEdge : face && j == dots / 2 || rim && j == dots - 1 ? RockTop : Rock;
                    }
                    else
                    {
                        c = Flags[(col * 7 + row * 5 + col * row) % Flags.Length];
                        if (Open(At(col, row + 1)) == false && j == dots - 1) c = Joint;                       // the wall throws its shade
                        if (cell == DungeonFloorLayoutCell.Hazard) c = (x + y * 2) % 5 == 0 ? new Color32(255, 196, 84, 255) : (x * 3 + y) % 4 == 0 ? new Color32(238, 128, 44, 255) : new Color32(196, 66, 34, 255);
                        else if (cell == DungeonFloorLayoutCell.Trap && (i + j) % 2 == 0 && i > 0 && j > 0) c = new Color32(214, 208, 222, 255);
                        else if (cell == DungeonFloorLayoutCell.Tree) c = i + j < dots - 1 ? new Color32(30, 74, 48, 255) : new Color32(74, 136, 66, 255);
                        else if (hasDoor && row == doorRow && col >= doorFirst && col <= doorLast) c = j == dots / 2 ? new Color32(240, 188, 84, 255) : new Color32(138, 78, 38, 255);
                    }
                    plan[y * width + x] = c;
                }
            return plan;

            static bool Open(DungeonFloorLayoutCell cell) => cell is not (DungeonFloorLayoutCell.Wall or DungeonFloorLayoutCell.Empty);
        }
    }
}
