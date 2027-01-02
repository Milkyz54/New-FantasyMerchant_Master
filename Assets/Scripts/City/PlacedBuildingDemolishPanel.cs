using FantasyMerchant.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.City
{
    internal static class PlacedBuildingDemolishPanel
    {
        private static GameObject shade;
        private static System.Action pending;

        private static RectTransform Box(Transform parent, string name, float x, float y, float w, float h)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.sizeDelta = new Vector2(w, h);
            rect.anchoredPosition = new Vector2(x, y);
            return rect;
        }

        private static void Icon(Transform parent, int pixels, int size, int y)
        {
            var icon = Box(parent, "Hammer", 0, y, size, size).gameObject.AddComponent<RawImage>();
            icon.texture = Resources.Load<Texture2D>("demolish_" + pixels);
            icon.raycastTarget = false;
        }

        internal static Button Add(GameObject root, int y, UnityEngine.Events.UnityAction ask)
        {
            var box = Box(root.transform, "DemolishButton", 192, y, 40, 40);
            var button = ButtonOn(box, true, ask);
            Icon(box, 20, 30, 0);
            return button;
        }

        private static Button ButtonOn(RectTransform box, bool danger, UnityEngine.Events.UnityAction clicked)
        {
            var image = box.gameObject.AddComponent<Image>();
            image.color = danger ? new Color32(172, 54, 38, 255) : new Color32(45, 101, 119, 255);
            var button = box.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(clicked);
            return button;
        }

        private static void Label(RectTransform box, string text, int size)
        {
            var label = box.gameObject.AddComponent<TextMeshProUGUI>();
            label.alignment = TextAlignmentOptions.Center;
            label.enableAutoSizing = true;
            label.fontSizeMin = 11;
            label.fontSizeMax = size;
            label.raycastTarget = false;
            label.text = text;
        }

        internal static bool Cancel()
        {
            pending = null;
            if (!shade) return false;
            shade.SetActive(false);
            Object.Destroy(shade);
            shade = null;
            return true;
        }

        internal static void Ask(GameObject root, string title, string id, string guid, GameObject marker,
            System.Action close, System.Action refresh)
        {
            if (shade || !PlacedBuildingDemolishBridge.Quote(id, guid, out int amount)) return;
            var cover = Box(root.transform, "DemolishCover", 0, 0, 4096, 4096);
            shade = cover.gameObject;
            shade.AddComponent<Image>().color = new Color32(13, 8, 21, 175);
            var card = Box(cover, "DemolishConfirm", 0, 0, 420, 240);
            card.gameObject.AddComponent<Image>().color = new Color32(33, 43, 55, 255);
            Icon(card, 32, 40, 87);
            Label(Box(card, "Question", 0, 39, 388, 48),
                string.Format(GameLanguage.Say("Tear down {0}?"), GameLanguage.Say(title)), 21);
            Label(Box(card, "Refund", 0, -16, 382, 60),
                string.Format(GameLanguage.Say("You get {0}G back. This cannot be undone."), amount), 17);
            var no = Box(card, "Cancel", -96, -81, 172, 44);
            var yes = Box(card, "Confirm", 96, -81, 172, 44);
            ButtonOn(no, false, () => Cancel());
            Label(Box(no, "Label", 0, 0, 160, 38), GameLanguage.Say("Cancel"), 17);
            Label(Box(yes, "Label", 0, 0, 160, 38), GameLanguage.Say("Tear Down"), 17);
            pending = () =>
            {
                if (PlacedBuildingDemolishBridge.TryDemolish(id, guid, marker, amount)) close();
                else refresh();
            };
            ButtonOn(yes, true, () =>
            {
                if (!cover || shade != cover.gameObject || pending == null) return;
                var confirm = pending;
                Cancel();
                confirm();
            });
        }
    }
}
