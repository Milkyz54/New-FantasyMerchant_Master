using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>The pictures of the wardrobe window: Resources/PixelArt/Wardrobe, painted by Doc/Dev/PixelArt/wardrobe.py.</summary>
    public static class WardrobePictures
    {
        public const string SheetPath = "PixelArt/Wardrobe";
        private static readonly PictureSheet sheet = new(SheetPath);

        public static bool Has(string name) => sheet.Has(name);
        public static Sprite Get(string name) => sheet.Get(name);
    }
}
