using System;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The two pennants behind the top of the achievements page: the levels and rewards the game has always shown, and the trophies. Both leaves are equally
    /// large and lie in the same place, so changing between them looks like turning a leaf.
    /// </summary>
    public static class TrophyTabs
    {
        public const string Progress = "Progress", Trophies = "Trophies";
        private const float Left = 26f, Top = 2f, Wide = 92f, High = 28f, Step = 94f, Free = 23f;

        /// <summary>Draws them behind everything that comes onto the page after this.</summary>
        public static void Hang(RectTransform page, float dot, bool trophies)
        {
            for (int i = 0; i < 2; i++)
            {
                bool on = (i == 1) == trophies;
                Image tab = PixelUi.Icon(page, i == 0 ? "ProgressTab" : "TrophiesTab", TrophyPictures.Hall(on ? "tab-on" : "tab-off"));
                tab.preserveAspect = false;
                PixelUi.At(tab, (Left + i * Step) * dot, Top * dot, Wide * dot, High * dot);
                Text words = PixelUi.Label(tab.transform, "Words", i == 0 ? Progress : Trophies, Mathf.RoundToInt(10f * dot), on ? PixelUi.Cream : PixelUi.CreamSoft, TextAnchor.MiddleCenter);
                PixelUiInk.Shade(words);
                PixelUi.At(words, 6f * dot, (on ? 5f : 8f) * dot, (Wide - 12f) * dot, 14f * dot);
            }
        }

        /// <summary>What is pressed lies on top of the page, for its picture covers the pennants.</summary>
        public static void Press(RectTransform page, float dot, bool trophies, Action other)
        {
            Image place = PixelUi.Box(page, trophies ? "ToProgress" : "ToTrophies", Color.clear);
            PixelUi.At(place, (Left + (trophies ? 0f : Step)) * dot, Top * dot, Wide * dot, Free * dot);
            var button = place.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.onClick.AddListener(() => other?.Invoke());
        }
    }
}
