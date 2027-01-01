using System;
using FantasyMerchant.Core;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Asks before a new game takes the place of the old one (owner 2027-01-01). Only one game is kept: the first time the new one is saved, the old one is
    /// gone. The question lies on the title page, says which game it is about, and leaves everything as it is until the player has answered.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class NewGameQuestion : MonoBehaviour
    {
        public const string PageName = "NewGameQuestion", StartName = "StartNewGameButton", BackName = "KeepOldGameButton", OldGameName = "WhichGame";
        public const string Warning = "Only one game is kept. Once you play the new one, this one is gone for good.";
        private const float Wide = 760f, High = 430f, Side = 40f, Between = 20f, Up = 70f;

        private static NewGameQuestion open;

        public static bool IsOpen => open;

        /// <summary>Without an old game there is nothing to ask, and the new one starts at once.</summary>
        public static void Ask(Transform titlePage, Action start)
        {
            if (open) return;
            bool newer = NewerGame.Waits;
            if (!OnboardingEntrySaveSlotBridge.TryReadOldGame(out GameSaveFile old) && !newer)
            {
                start();
                return;
            }

            RectTransform page = PixelUi.Node(titlePage, PageName);
            PixelUi.Stretch(page);
            open = page.gameObject.AddComponent<NewGameQuestion>();
            PixelUi.Stretch(PixelUi.Box(page, "Dim", PixelUi.Dim).rectTransform);
            Image frame = PixelUi.Frame(page, "Sheet", PixelUi.Skin.Window);
            RectTransform sheet = frame.rectTransform;
            sheet.anchorMin = sheet.anchorMax = sheet.pivot = new Vector2(.5f, .5f);
            sheet.sizeDelta = new Vector2(Wide, High);
            sheet.anchoredPosition = new Vector2(0f, Up);          // clear of the button that opened it, or the second half of a double click would be an answer
            PixelUiWindow.Hang(frame);
            Image ribbon = PixelUi.Frame(sheet, "Ribbon", PixelUi.Skin.Ribbon);
            PixelUi.At(ribbon, 0f, 0f, Wide, 72f);
            Text title = PixelUi.Label(ribbon.transform, "Title", OnboardingEntryCopyRules.TitleNewGameLabel, PixelUi.TitleText, PixelUi.Cream, TextAnchor.MiddleCenter);
            PixelUi.Stretch(title.rectTransform, 0f, 0f, 0f, 4f);
            PixelUiInk.Shade(title);

            float within = Wide - Side * 2f, half = (within - Between) * .5f;
            Image card = PixelUi.Frame(sheet, "OldGame", PixelUi.Skin.Card);
            PixelUi.At(card, Side, 92f, within, 88f);
            PixelUi.At(PixelUi.Label(card.transform, "Title", "Your old game", PixelUi.SmallText, PixelUi.InkSoft, TextAnchor.MiddleCenter), 12f, 10f, within - 24f, 28f);
            string which = newer ? SaveNotice.NewerName : "Day " + Mathf.Max(1, old.currentDay, old.totalGameDaysElapsed + 1) + " · " + old.gold.ToString("N0") + " G";
            PixelUi.At(PixelUi.Label(card.transform, OldGameName, which, PixelUi.HeadText, PixelUi.Ink, TextAnchor.MiddleCenter), 12f, 38f, within - 24f, 40f);
            PixelUi.At(PixelUi.Label(sheet, "Warning", Warning, PixelUi.HeadText, PixelUi.InkRed, TextAnchor.MiddleCenter), Side, 188f, within, 132f);

            Button back = PixelUi.Press(sheet, BackName, "Back", PixelUi.Skin.Green, PixelUi.HeadText);
            PixelUi.At(back, Side, High - 100f, half, 68f);
            back.onClick.AddListener(Close);
            Button begin = PixelUi.Press(sheet, StartName, OnboardingEntryCopyRules.TitleNewGameLabel, PixelUi.Skin.Red, PixelUi.HeadText);
            PixelUi.At(begin, Side + half + Between, High - 100f, half, 68f);
            begin.onClick.AddListener(() =>
            {
                Close();
                start();
            });
        }

        public static void Close()
        {
            if (open) open.gameObject.SetActive(false);
        }

        /// <summary>Gone with the title page it lies on, too.</summary>
        private void OnDisable()
        {
            if (open == this) open = null;
            Destroy(gameObject);
        }
    }
}
