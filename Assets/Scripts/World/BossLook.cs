using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// The close-ups of the bosses and the places behind them, from Resources/PixelArt/Boss (drawn by Doc/Dev/PixelArt/bosses.py).
    /// The caller destroys the figures it asked for.
    /// </summary>
    public static class BossLook
    {
        /// <summary>The frames of a close-up, side by side: four breaths, the wind-up and the roar.</summary>
        public const int Frames = 6, Ready = 4, Roar = 5;
        private const string Folder = "PixelArt/Boss/";

        /// <summary>Size of one frame, and where the feet are in it from its top left.</summary>
        public readonly struct Cell
        {
            public readonly Vector2Int Size, Foot;
            public Cell(Vector2Int size, Vector2Int foot) => (Size, Foot) = (size, foot);
        }

        private static Dictionary<string, Cell> cells;

        public static IReadOnlyCollection<string> Everyone => Cells.Keys;

        public static bool Knows(string id) => id != null && Cells.ContainsKey(id);

        public static Cell CellOf(string id) => Cells[id];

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
