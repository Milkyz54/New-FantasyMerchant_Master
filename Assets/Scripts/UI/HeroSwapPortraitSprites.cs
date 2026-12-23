using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Hero pictures for <see cref="HeroSwapPanel"/>: the same figure that walks the world, or a placeholder when it is missing.</summary>
    public static class HeroSwapPortraitSprites
    {
        public static Sprite GetPortrait(string heroId, int sizePixels = 56)
        {
            string id = string.IsNullOrWhiteSpace(heroId) ? "HR000" : heroId.Trim();
            Sprite figure = WorldArt.Get(WorldArtCatalog.Hero(id) + "-0"); // the merchant looks the way the player made them
            if (figure != null) return figure;
            return ShopPlaceholderSprites.GetOrCreate(string.IsNullOrWhiteSpace(heroId) ? "hero" : heroId.Trim(), sizePixels);
        }
    }
}
