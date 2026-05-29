using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.City
{
    /// <summary>Yes/No confirm before storing a placed building back to inventory.</summary>
    public sealed class PlacedBuildingStoreConfirmPanel : MonoBehaviour
    {
        private static PlacedBuildingStoreConfirmPanel instance;

        private GameObject root;
        private TextMeshProUGUI messageText;
        private Action onConfirm;

        public static PlacedBuildingStoreConfirmPanel EnsureInstance()
        {
            if (instance != null)
            {
                return instance;
            }

            GameObject host = new GameObject(nameof(PlacedBuildingStoreConfirmPanel));
            instance = host.AddComponent<PlacedBuildingStoreConfirmPanel>();
            instance.BuildUi();
            return instance;
        }

        public static void Show(string buildingDisplayName, Action confirm)
        {
            PlacedBuildingStoreConfirmPanel panel = EnsureInstance();
            panel.onConfirm = confirm;
            if (panel.messageText != null)
            {
                string name = string.IsNullOrWhiteSpace(buildingDisplayName) ? "this building" : buildingDisplayName;
                panel.messageText.text = $"Store {name} in your bag?\n(Removed from zone · place again or sell)";
            }

            if (panel.root != null)
            {
                panel.root.SetActive(true);
            }
        }

        public static void Hide()
        {
            if (instance?.root != null)
            {
                instance.root.SetActive(false);
            }

            if (instance != null)
            {
                instance.onConfirm = null;
            }
        }

        private void BuildUi()
        {
            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue - 10;
            gameObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            gameObject.AddComponent<GraphicRaycaster>();

            root = new GameObject("ConfirmRoot");
            root.transform.SetParent(transform, false);
            RectTransform rt = root.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(420f, 200f);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            root.AddComponent<Image>().color = new Color(0.06f, 0.08f, 0.12f, 0.98f);

            messageText = CreateLabel(root.transform, "Message", new Vector2(0f, 30f), 380f, 90f, 16);
            messageText.alignment = TextAlignmentOptions.Center;

            CreateButton(root.transform, "Yes", "Store in bag", new Vector2(-90f, -55f), OnYes);
            CreateButton(root.transform, "No", "Cancel", new Vector2(90f, -55f), () => Hide());
            root.SetActive(false);
        }

        private void OnYes()
        {
            Action action = onConfirm;
            Hide();
            action?.Invoke();
        }

        private static TextMeshProUGUI CreateLabel(
            Transform parent,
            string name,
            Vector2 pos,
            float w,
            float h,
            int size)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = pos;
            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.fontSize = size;
            tmp.color = Color.white;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            return tmp;
        }

        private static void CreateButton(Transform parent, string name, string label, Vector2 pos, UnityEngine.Events.UnityAction onClick)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(150f, 38f);
            rt.anchoredPosition = pos;
            go.AddComponent<Image>().color = new Color(0.2f, 0.35f, 0.55f, 1f);
            Button button = go.AddComponent<Button>();
            button.onClick.AddListener(onClick);
            TextMeshProUGUI tmp = CreateLabel(go.transform, "Label", Vector2.zero, 140f, 30f, 14);
            tmp.text = label;
            tmp.alignment = TextAlignmentOptions.Center;
        }
    }
}
