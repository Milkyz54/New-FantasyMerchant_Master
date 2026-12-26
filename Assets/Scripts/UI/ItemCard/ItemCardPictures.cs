using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>The pictures of the window with a thing's details: Resources/PixelArt/ItemCard, painted by Doc/Dev/PixelArt/showcase.py.</summary>
    public static class ItemCardPictures
    {
        public const string SheetPath = "PixelArt/ItemCard";
        private const int Solid = 100;                                  // the soft shadow some things bring along is no part of them
        private static readonly PictureSheet sheet = new(SheetPath);
        private static readonly Dictionary<Sprite, RectInt> drawn = new();

        public static bool Has(string name) => sheet.Has(name);
        public static Sprite Get(string name) => sheet.Get(name);

        /// <summary>The part of a picture that is not empty, from its lower left corner. The sheets are kept on the graphics card only, so it is looked up there, once.</summary>
        public static RectInt Drawn(Sprite picture)
        {
            if (drawn.TryGetValue(picture, out RectInt known)) return known;
            Rect part = picture.rect;
            int wide = (int)part.width, high = (int)part.height, left = wide, right = 0, low = high, top = 0;
            var sheetSize = new Vector2(picture.texture.width, picture.texture.height);
            RenderTexture held = RenderTexture.active, small = RenderTexture.GetTemporary(wide, high, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(picture.texture, small, part.size / sheetSize, part.position / sheetSize);
            RenderTexture.active = small;
            var copy = new Texture2D(wide, high, TextureFormat.RGBA32, false);
            copy.ReadPixels(new Rect(0f, 0f, wide, high), 0, 0);
            RenderTexture.active = held;
            RenderTexture.ReleaseTemporary(small);
            Color32[] dots = copy.GetPixels32();
            Object.Destroy(copy);
            for (int i = 0; i < dots.Length; i++)
            {
                if (dots[i].a < Solid) continue;
                left = Mathf.Min(left, i % wide);
                right = Mathf.Max(right, i % wide + 1);
                low = Mathf.Min(low, i / wide);
                top = Mathf.Max(top, i / wide + 1);
            }
            return drawn[picture] = right > left ? new RectInt(left, low, right - left, top - low) : new RectInt(0, 0, wide, high);
        }
    }
}
