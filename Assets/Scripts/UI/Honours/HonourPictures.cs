using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>The pictures of the achievements page: Resources/PixelArt/Honours, painted by Doc/Dev/PixelArt/honours.py.</summary>
    public static class HonourPictures
    {
        public const string SheetPath = "PixelArt/Honours";
        private static readonly PictureSheet sheet = new(SheetPath);

        public static bool Has(string name) => sheet.Has(name);
        public static Sprite Get(string name) => sheet.Get(name);
    }
}
