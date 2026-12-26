using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// The close-ups of the bosses and the rooms around them, from Resources/PixelArt/Boss: those of the scenes that open the fights
    /// (Doc/Dev/PixelArt/dread.py and stages.py) and the portraits on the raid board (foes.py). The caller destroys the figures it asked for.
    /// </summary>
    public static class BossLook
    {
        /// <summary>The frames of a close-up, in rows of four: six of one breath, three of winding up, one breaking loose and two of the roar.</summary>
        public const int Frames = 12, Breaths = 6, Ready = 6, Loose = 9, Roar = 10, Columns = 4, Rows = Frames / Columns;
        private const string Folder = "PixelArt/Boss/", StageSuffix = "_stage";

        /// <summary>A room is wider and a little higher than the stage of 480 by 270, whose top left lies at Seen in it.</summary>
        public static readonly Vector2Int RoomSize = new(816, 288), Seen = new(168, 9);

        /// <summary>Size of one frame on the stage, and where the feet are in it from its top left.</summary>
        public readonly struct Cell
        {
            public readonly Vector2Int Size, Foot;
            public Cell(Vector2Int size, Vector2Int foot) => (Size, Foot) = (size, foot);
        }

        private static Dictionary<string, Cell> cells;
        private static Dictionary<string, List<(string picture, Vector2 at)>> lights;

        public static IReadOnlyCollection<string> Everyone => Cells.Keys.Where(id => !id.EndsWith(StageSuffix, StringComparison.Ordinal)).ToArray();

        public static bool Knows(string id) => id != null && Cells.ContainsKey(id);

        /// <summary>What it is called in the scene that opens its fight. Under its plain name a raid boss is the portrait on the raid board.</summary>
        public static string OnStage(string id) => Knows(id + StageSuffix) ? id + StageSuffix : id;

        /// <summary>The lights that burn in a room: their pictures in the World sheet, and where they are on the stage.</summary>
        public static IReadOnlyList<(string picture, Vector2 at)> Lights(string id)
        {
            if (lights == null)
            {
                lights = new Dictionary<string, List<(string, Vector2)>>(StringComparer.Ordinal);
                foreach (string line in (Resources.Load<TextAsset>(Folder + "Room") is { } list ? list.text : string.Empty).Split('\n'))
                {
                    string[] part = line.Trim().Split(' ');
                    if (part.Length != 4) continue;
                    if (!lights.TryGetValue(part[0], out var here)) lights[part[0]] = here = new List<(string, Vector2)>();
                    here.Add((part[1], new Vector2(int.Parse(part[2], CultureInfo.InvariantCulture), int.Parse(part[3], CultureInfo.InvariantCulture)) - Seen));
                }
            }

            return id != null && lights.TryGetValue(id, out var found) ? found : Array.Empty<(string, Vector2)>();
        }

        public static Cell CellOf(string id) => Cells[id];

        /// <summary>The part of the whole picture that shows one frame.</summary>
        public static Rect Cut(int frame) => new((frame % Columns) / (float)Columns, 1f - (frame / Columns + 1f) / Rows, 1f / Columns, 1f / Rows);

        public static Texture2D Back(string id) => Resources.Load<Texture2D>(Folder + "back_" + id);

        public static Texture2D Shade => Resources.Load<Texture2D>(Folder + "shade");

        /// <summary>The ring that runs out over the ground, six pictures one under the other.</summary>
        public static Texture2D Wave => Resources.Load<Texture2D>(Folder + "wave");

        /// <summary>All frames of a boss in one picture; null when it has none. PNG files named .bytes, so the finished game stores them small.</summary>
        public static Texture2D Figure(string id)
        {
            var file = Knows(id) ? Resources.Load<TextAsset>(Folder + id) : null;
            if (!file) return null;
            var picture = new Texture2D(2, 2, TextureFormat.RGBA32, false) { name = "boss_close_" + id, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
            picture.LoadImage(file.bytes);
            return picture;
        }

        private static Dictionary<string, Cell> Cells
        {
            get
            {
                if (cells != null) return cells;
                cells = new Dictionary<string, Cell>(StringComparer.Ordinal);
                foreach (string line in (Resources.Load<TextAsset>(Folder + "Boss") is { } list ? list.text : string.Empty).Split('\n'))
                {
                    string[] part = line.Trim().Split(' ');
                    if (part.Length != 5) continue;
                    int N(int i) => int.Parse(part[i], CultureInfo.InvariantCulture);
                    cells[part[0]] = new Cell(new Vector2Int(N(1), N(2)), new Vector2Int(N(3), N(4)));
                }

                return cells;
            }
        }
    }
}
