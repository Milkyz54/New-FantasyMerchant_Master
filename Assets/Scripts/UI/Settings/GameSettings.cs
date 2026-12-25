using System;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// What the player chose on the settings page (owner 2026-12-25). Kept on this machine beside the camera's distance, not in a game's
    /// save: it belongs to the player and the screen, not to one merchant.
    /// </summary>
    public static class GameSettings
    {
        public const string SoundKey = "FantasyMerchant_Sound_v1", MiniMapKey = "FantasyMerchant_MiniMap_v1";
        public const int Loudest = 10;

        /// <summary>0 is silent, 10 is as loud as the game was made. Holds for every sound, also for music once there is some.</summary>
        public static int Sound
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(SoundKey, Loudest), 0, Loudest);
            set
            {
                PlayerPrefs.SetInt(SoundKey, Mathf.Clamp(value, 0, Loudest));
                ApplySound();
            }
        }

        public static bool MiniMap
        {
            get => PlayerPrefs.GetInt(MiniMapKey, 1) != 0;
            set => PlayerPrefs.SetInt(MiniMapKey, value ? 1 : 0);
        }

        /// <summary>0 is nearest. The same steps the mouse wheel takes.</summary>
        public static int View
        {
            get => CameraZoom.Step;
            set => CameraZoom.Step = value;
        }

        public static bool TutorialTips
        {
            get => CoachMarkHintRules.HintsWanted;
            set
            {
                if (value) CoachMarkHintRules.TurnOn();
                else CoachMarkHintRules.TurnOff();
                CoachMarkSystem.Refresh();
            }
        }

        /// <summary>False when a merchant has heard every tip, and on the title screen, where no merchant has been chosen yet.</summary>
        public static bool TipsLeft => !OnboardingTitleScreenModal.IsVisible && !OnboardingSaveBridge.IsCoachMarkComplete();

        public static bool FullScreen
        {
            get => Screen.fullScreen;
            set
            {
                Vector2Int size = value ? new Vector2Int(Display.main.systemWidth, Display.main.systemHeight) : WindowFor(Display.main.systemWidth, Display.main.systemHeight);
                Screen.SetResolution(size.x, size.y, value ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
            }
        }

        /// <summary>A 16:9 window that leaves the desktop's bars and some of the desktop free.</summary>
        public static Vector2Int WindowFor(int screenWidth, int screenHeight)
        {
            int height = Mathf.Max(540, Mathf.Min(Mathf.FloorToInt(screenHeight * .8f), Mathf.FloorToInt(screenWidth * .8f * 9f / 16f)));
            height -= height % 18;
            return new Vector2Int(height * 16 / 9, height);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Begin() => ApplySound();

        public static void ApplySound() => AudioListener.volume = Sound / (float)Loudest;
    }
}
