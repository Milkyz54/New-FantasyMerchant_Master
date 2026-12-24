using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// The close-ups of the bosses and the places behind them, from Resources/PixelArt/Boss (drawn by Doc/Dev/PixelArt/foes.py and lairs.py).
    /// The caller destroys the figures it asked for.
    /// </summary>
    public static class BossLook
    {
        /// <summary>The frames of a close-up, in rows of four: six of one breath, three of winding up, one breaking loose and two of the roar.</summary>
        public const int Frames = 12, Breaths = 6, Ready = 6, Loose = 9, Roar = 10, Columns = 4, Rows = Frames / Columns;
        private const string Folder = "PixelArt/Boss/";

        /// <summary>Size of one frame on the stage, and where the feet are in it from its top left.</summary>
        public readonly struct Cell
        {
            public readonly Vector2Int Size, Foot;
            public Cell(Vector2Int size, Vector2Int foot) => (Size, Foot) = (size, foot);
        }

        private static Dictionary<string, Cell> cells;

        public static IReadOnlyCollection<string> Everyone => Cells.Keys;

        public static bool Knows(string id) => id != null && Cells.ContainsKey(id);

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
