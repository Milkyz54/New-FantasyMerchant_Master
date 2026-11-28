using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// §NC — pixels-per-unit for the placeholder sprites built from <c>Texture2D.whiteTexture</c>.
    ///
    /// That texture is 4x4 pixels, so a hardcoded 64 ppu makes the sprite 4/64 = 0.0625 world unit.
    /// Every call site writes <c>localScale</c> as though the sprite were one unit (a shop NPC at scale
    /// 2.2 is meant to be 2.2 units wide), so the result rendered at 2.2 * 0.0625 = 0.14 unit — the
    /// "shops are tiny dots" symptom. Deriving ppu from the texture width keeps the sprite at exactly
    /// one unit, so <c>localScale</c> means world size and the authored numbers are what you see.
    /// </summary>
    public static class UnitWhiteSpriteRules
    {
        /// <summary>ppu that makes a texture exactly one world unit across.</summary>
        public static float ResolveUnitPixelsPerUnit(int textureWidth)
        {
            return Mathf.Max(1, textureWidth);
        }

        /// <summary>Centred, one-unit sprite covering the whole texture.</summary>
        public static Sprite CreateUnitSprite(Texture2D texture)
        {
            if (texture == null)
            {
                return null;
            }

            return Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                ResolveUnitPixelsPerUnit(texture.width));
        }
    }
}
