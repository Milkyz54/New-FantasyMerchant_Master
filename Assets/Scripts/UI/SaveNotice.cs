using FantasyMerchant.Core;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// What the title page has to say about the saves (owner 2027-01-01): that the game lying here is of a newer version. It is read once and closed with its button.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SaveNotice : MonoBehaviour
    {
        public const string PageName = "SaveNotice", CloseName = "SaveNoticeOkButton", TextName = "Text";
        public const string NewerTitle = "Update needed", NewerHint = "Update the game first.", NewerName = "From a newer version";
        public const string NewerText = "Your game was saved by a newer version. Update the game to play on. Until then your save stays just as it is.";
        private const float Wide = 760f, High = 400f, Side = 40f, Up = 70f;

        private static SaveNotice open;

        public static bool IsOpen => open;

        public static void ShowIfNeeded(Transform titlePage)
        {
            if (NewerGame.Waits) Show(titlePage, NewerTitle, NewerText);
            else if (RecoveryReport.Take(out string message, out bool hint))
            {
                if (!hint) Show(titlePage, RecoveryReport.Heading, message);
                else
                {
                    Image plate = PixelUi.Frame(titlePage, "LastSaveHint", PixelUi.Skin.Night);
                    plate.raycastTarget = false;
                    var rt = plate.rectTransform;
                    rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, .5f);
                    rt.anchoredPosition = new Vector2(0f, -346f);
                    rt.sizeDelta = new Vector2(590f, 38f);
                    var label = PixelUi.Label(rt, "Hint", message, 20, PixelUi.Cream, TextAnchor.MiddleCenter);
                    label.raycastTarget = false;
                    PixelUi.Stretch(label.rectTransform);
                }
            }
        }

        private static void Show(Transform titlePage, string heading, string text)
        {
            if (open) return;
            RectTransform page = PixelUi.Node(titlePage, PageName);
            PixelUi.Stretch(page);
            open = page.gameObject.AddComponent<SaveNotice>();
            PixelUi.Stretch(PixelUi.Box(page, "Dim", PixelUi.Dim).rectTransform);
            Image frame = PixelUi.Frame(page, "Sheet", PixelUi.Skin.Window);
            RectTransform sheet = frame.rectTransform;
            sheet.anchorMin = sheet.anchorMax = sheet.pivot = new Vector2(.5f, .5f);
            sheet.sizeDelta = new Vector2(Wide, High);
            sheet.anchoredPosition = new Vector2(0f, Up);
            PixelUiWindow.Hang(frame);
            Image ribbon = PixelUi.Frame(sheet, "Ribbon", PixelUi.Skin.Ribbon);
            PixelUi.At(ribbon, 0f, 0f, Wide, 72f);
            Text title = PixelUi.Label(ribbon.transform, "Title", heading, PixelUi.TitleText, PixelUi.Cream, TextAnchor.MiddleCenter);
            PixelUi.Stretch(title.rectTransform, 0f, 0f, 0f, 4f);
            PixelUiInk.Shade(title);
            Text body = PixelUi.Label(sheet, TextName, text, PixelUi.HeadText, PixelUi.Ink, TextAnchor.MiddleCenter);
            body.resizeTextForBestFit = true;
            body.resizeTextMinSize = 16;
            body.resizeTextMaxSize = PixelUi.HeadText;
            PixelUi.At(body, Side, 92f, Wide - Side * 2f, 190f);
            Button ok = PixelUi.Press(sheet, CloseName, "OK", PixelUi.Skin.Green, PixelUi.HeadText);
            PixelUi.At(ok, (Wide - 300f) * .5f, High - 100f, 300f, 68f);
            ok.onClick.AddListener(Close);
        }

        public static void Close()
        {
            if (open) open.gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            if (open == this) open = null;
            Destroy(gameObject);
        }
    }
}
