using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The game stands still while the Esc menu, the settings, the recipe book, the achievements or Ape's letter lie open, however many of them at once.
    /// The hours of the day stand still with it (GameBootstrapper), and so does the hero's rest (FatigueSystem). The last one to close lets it run on.
    /// </summary>
    public static class MenuPause
    {
        private static int holds;
        private static float before = 1f;

        public static bool Held => holds > 0;

        /// <summary>True behind a page, and while a scene plays or the curtain falls: whatever counts time without the game's own seconds waits for this.</summary>
        public static bool GameStandsStill => Held || Time.timeScale <= 0f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Forget()
        {
            holds = 0;
            before = 1f;
        }

        public static void Hold()
        {
            if (holds++ > 0) return;
            before = Time.timeScale <= 0f ? 1f : Time.timeScale;
            Time.timeScale = 0f;
        }

        public static void Release()
        {
            if (holds == 0 || --holds > 0) return;
            if (Time.timeScale <= 0f) Time.timeScale = before;
        }
    }
}
