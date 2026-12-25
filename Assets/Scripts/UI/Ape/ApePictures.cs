using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>The money lender's letter: Resources/PixelArt/ApeLetter, painted by Doc/Dev/PixelArt/letter.py.</summary>
    public static class ApePictures
    {
        public const string SheetPath = "PixelArt/ApeLetter";
        private static readonly PictureSheet sheet = new(SheetPath);

        public static bool Has(string name) => sheet.Has(name);
        public static Sprite Get(string name) => sheet.Get(name);
    }
}
