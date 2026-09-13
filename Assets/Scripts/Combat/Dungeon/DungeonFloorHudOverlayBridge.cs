using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>§Dg2 — popup label for current dungeon floor.</summary>
    public static class DungeonFloorHudOverlayBridge
    {
        public const string CanvasName = "DungeonFloorHudCanvas";
        public const string LabelName = "DungeonFloorLabel";

        public static void Refresh(int floor)
        {
            int f = Mathf.Clamp(floor, DungeonFloorAscendRules.MinFloor, DungeonFloorAscendRules.MaxFloor);
            TextMeshProUGUI label = EnsureLabel();
            if (label != null)
            {
                label.text = $"Dungeon Floor {f} / {DungeonFloorAscendRules.MaxFloor}";
            }
        }

        private static TextMeshProUGUI EnsureLabel()
        {
            GameObject canvasGo = GameObject.Find(CanvasName);
            if (canvasGo == null)
            {
                canvasGo = new GameObject(CanvasName);
                Canvas canvas = canvasGo.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 31000;
                canvasGo.AddComponent<CanvasScaler>();
                canvasGo.AddComponent<GraphicRaycaster>();
            }

            Transform labelTransform = canvasGo.transform.Find(LabelName);
            GameObject labelGo = labelTransform != null
                ? labelTransform.gameObject
                : new GameObject(LabelName, typeof(RectTransform));

            if (labelTransform == null)
            {
                labelGo.transform.SetParent(canvasGo.transform, false);
            }

            RectTransform rect = labelGo.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -24f);
            rect.sizeDelta = new Vector2(320f, 40f);

            TextMeshProUGUI tmp = labelGo.GetComponent<TextMeshProUGUI>();
            if (tmp == null)
            {
                tmp = labelGo.AddComponent<TextMeshProUGUI>();
                tmp.fontSize = 22f;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.color = Color.white;
            }

            return tmp;
        }
    }
}
