using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-A-ENTRY — character create fields persisted to <see cref="GameSaveFile"/>.</summary>
    public static class OnboardingCharacterCreateSaveBridge
    {
        private static string s_displayName;
        private static string s_surname;
        private static string s_farmName;
        private static string s_favoriteThing;
        private static int s_skinIndex;
        private static int s_hairIndex;
        private static int s_hairColorIndex;
        private static int s_shirtIndex;
        private static int s_pantsIndex;
        private static int s_accessoryIndex;
        private static int s_genderIndex;

        public static string DisplayName => s_displayName;
        public static string Surname => s_surname;
        public static string FarmName => s_farmName;
        public static string FavoriteThing => s_favoriteThing;
        public static int SkinIndex => s_skinIndex;
        public static int HairIndex => s_hairIndex;
        public static int HairColorIndex => s_hairColorIndex;
        public static int ShirtIndex => s_shirtIndex;
        public static int PantsIndex => s_pantsIndex;
        public static int AccessoryIndex => s_accessoryIndex;
        public static int GenderIndex => s_genderIndex;

        public static void ResetForTests()
        {
            s_displayName = null;
            s_surname = null;
            s_farmName = null;
            s_favoriteThing = null;
            s_skinIndex = 0;
            s_hairIndex = 0;
            s_hairColorIndex = 0;
            s_shirtIndex = 0;
            s_pantsIndex = 0;
            s_accessoryIndex = 0;
            s_genderIndex = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetForPlayMode()
        {
            ResetForTests();
        }

        public static void ApplyFromSaveFile(GameSaveFile file)
        {
            if (file == null)
            {
                return;
            }

            s_displayName = file.playerDisplayName;
            s_surname = file.playerSurname;
            s_farmName = file.playerFarmName;
            s_favoriteThing = file.playerFavoriteThing;
            s_skinIndex = Mathf.Max(0, file.playerSkinIndex);
            s_hairIndex = Mathf.Max(0, file.playerHairIndex);
            s_hairColorIndex = Mathf.Max(0, file.playerHairColorIndex);
            s_shirtIndex = Mathf.Max(0, file.playerShirtIndex);
            s_pantsIndex = Mathf.Max(0, file.playerPantsIndex);
            s_accessoryIndex = Mathf.Max(0, file.playerAccessoryIndex);
            s_genderIndex = Mathf.Clamp(file.playerGenderIndex, 0, 1);
        }

        public static void PopulateCaptureFields(GameSaveFile file)
        {
            if (file == null)
            {
                return;
            }

            file.playerDisplayName = s_displayName;
            file.playerSurname = s_surname;
            file.playerFarmName = s_farmName;
            file.playerFavoriteThing = s_favoriteThing;
            file.playerSkinIndex = s_skinIndex;
            file.playerHairIndex = s_hairIndex;
            file.playerHairColorIndex = s_hairColorIndex;
            file.playerShirtIndex = s_shirtIndex;
            file.playerPantsIndex = s_pantsIndex;
            file.playerAccessoryIndex = s_accessoryIndex;
            file.playerGenderIndex = s_genderIndex;
        }

        public static void ApplyDraft(
            string displayName,
            string surname,
            string farmName,
            string favoriteThing,
            int skinIndex,
            int hairIndex,
            int hairColorIndex,
            int shirtIndex,
            int pantsIndex,
            int accessoryIndex,
            int genderIndex)
        {
            s_displayName = string.IsNullOrWhiteSpace(displayName) ? null : displayName.Trim();
            s_surname = string.IsNullOrWhiteSpace(surname) ? null : surname.Trim();
            s_farmName = string.IsNullOrWhiteSpace(farmName) ? null : farmName.Trim();
            s_favoriteThing = string.IsNullOrWhiteSpace(favoriteThing) ? null : favoriteThing.Trim();
            s_skinIndex = Mathf.Max(0, skinIndex);
            s_hairIndex = Mathf.Max(0, hairIndex);
            s_hairColorIndex = Mathf.Max(0, hairColorIndex);
            s_shirtIndex = Mathf.Max(0, shirtIndex);
            s_pantsIndex = Mathf.Max(0, pantsIndex);
            s_accessoryIndex = Mathf.Max(0, accessoryIndex);
            s_genderIndex = Mathf.Clamp(genderIndex, 0, 1);
        }
    }
}

