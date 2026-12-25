using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>A painted sheet in Resources with a list beside it, one picture to a line: name x y width height, from the top left.</summary>
    public sealed class PictureSheet
    {
        private readonly string path;
        private readonly Dictionary<string, Rect> areas = new();
        private readonly Dictionary<string, Sprite> sprites = new();
        private Texture2D sheet;

        public PictureSheet(string path) => this.path = path;

        private bool Load()
        {
            if (sheet) return true;
            sheet = Resources.Load<Texture2D>(path);
            var list = Resources.Load<TextAsset>(path);
            areas.Clear();
            sprites.Clear();
            if (!sheet || !list) return false;
            foreach (string line in list.text.Split('\n'))
            {
                string[] p = line.Trim().Split(' ');
                if (p.Length != 5) continue;
                int w = int.Parse(p[3]), h = int.Parse(p[4]);
                areas[p[0]] = new Rect(int.Parse(p[1]), sheet.height - int.Parse(p[2]) - h, w, h);
            }
            return true;
        }

        public bool Has(string name) => Load() && areas.ContainsKey(name);

        public Sprite Get(string name)
        {
            if (!Has(name)) return null;
            if (sprites.TryGetValue(name, out Sprite known) && known) return known;
            Sprite made = Sprite.Create(sheet, areas[name], new Vector2(.5f, .5f), 1f, 0, SpriteMeshType.FullRect);
            made.name = name;
            return sprites[name] = made;
        }
    }
}
