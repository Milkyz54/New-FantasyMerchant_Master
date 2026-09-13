using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Hero face placeholders for <see cref="HeroSwapPanel"/> (reuses chibi blob art from shop placeholders).</summary>
    public static class HeroSwapPortraitSprites
    {
        public static Sprite GetPortrait(string heroId, int sizePixels = 56)
        {
            return ShopPlaceholderSprites.GetOrCreate(string.IsNullOrWhiteSpace(heroId) ? "hero" : heroId.Trim(), sizePixels);
        }
    }
}
