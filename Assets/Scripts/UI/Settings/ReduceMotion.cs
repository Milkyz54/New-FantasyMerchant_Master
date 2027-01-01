using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The player's wish for a calm picture (owner 2027-01-01). Until somebody asks for it every number here is 1, and the game looks as it was made. With it
    /// the screen no longer shakes, a flash is a quarter as bright, the clouds under Nightpaw go by slowly, the boat rocks half as far, and the view is at
    /// once where it has to be instead of gliding there. It never changes how long a scene lasts, how fast anyone is, what can be seen, or how hard the game
    /// is. Kept on this machine beside the loudness, not in a game's save.
    /// </summary>
    public static class ReduceMotion
    {
        public const string Key = "FantasyMerchant_ReduceMotion_v1";

        public static bool On
        {
            get => PlayerPrefs.GetInt(Key, 0) != 0;
            set => PlayerPrefs.SetInt(Key, value ? 1 : 0);
        }

        /// <summary>How much of a shake that takes the whole screen along is left.</summary>
        public static float Shaking => On ? 0f : 1f;
        /// <summary>How much of a flash over the whole screen is left.</summary>
        public static float Light => On ? .25f : 1f;
        /// <summary>How fast a background flies past.</summary>
        public static float Passing => On ? .25f : 1f;
        /// <summary>How far the boat rocks on the waves.</summary>
        public static float Rocking => On ? .5f : 1f;
    }
}
