using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>The pictures of the achievements page: Resources/PixelArt/Honours, painted by Doc/Dev/PixelArt/honours.py.</summary>
    public static class HonourPictures
    {
        public const string SheetPath = "PixelArt/Honours";

        private static readonly Dictionary<string, Rect> areas = new();
        private static readonly Dictionary<string, Sprite> sprites = new();
        private static Texture2D sheet;

        private static bool Load()
        {
            if (sheet) return true;
            sheet = Resources.Load<Texture2D>(SheetPath);
            var list = Resources.Load<TextAsset>(SheetPath);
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

        public static bool Has(string name) => Load() && areas.ContainsKey(name);

        public static Sprite Get(string name)
        {
            if (!Has(name)) return null;
            if (sprites.TryGetValue(name, out Sprite known) && known) return known;
            Sprite made = Sprite.Create(sheet, areas[name], new Vector2(.5f, .5f), 1f, 0, SpriteMeshType.FullRect);
            made.name = name;
            return sprites[name] = made;
        }
    }
}
