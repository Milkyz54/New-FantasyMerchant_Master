using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The pictures of the trophies ("on1", "off1", "veil5", "group0") and of the hall they stand in. Painted by Doc/Dev/Achievements/Art: icons.py and trophy_hall.py.
    /// </summary>
    public static class TrophyPictures
    {
        public const string TrophyPath = "Achievements/Trophies", HallPath = "Achievements/TrophyHall";
        private static readonly PictureSheet trophies = new(TrophyPath), hall = new(HallPath);

        public static Sprite Trophy(string name) => trophies.Get(name);
        public static Sprite Hall(string name) => hall.Get(name);
    }
}
