using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Shared overlay canvas + button helpers for runtime Ape loan panels.</summary>
    public static class LoanSharkApePanelUiHostBridge
    {
        public static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }

            GameObject eventSystemGo = new GameObject("LoanSharkApePanelEventSystem_Runtime");
            Object.DontDestroyOnLoad(eventSystemGo);
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<StandaloneInputModule>();
        }

        private const string OwnCanvasName = "LoanSharkApePanelCanvas_Runtime";

        /// <summary>
        /// Canvas the Ape loan panels draw on.
        ///
        /// It used to borrow whichever canvas had the highest sortingOrder, with no check that the
        /// canvas could show anything. That is how pressing E at the broker did nothing: the interact
        /// ran, the panel was built and SetActive(true) was called on it, and it was parented under a
        /// canvas that was not drawing — so nothing appeared and nothing was reported.
        ///
        /// A borrowed canvas is only accepted now if it is actually active and enabled. Otherwise the
        /// panels get one of their own, the same way EnsureEventSystem already makes an EventSystem
        /// when the scene has none. A modal loan panel should not depend on what else a scene happens
        /// to have built.
        /// </summary>
        public static Canvas FindOverlayCanvas()
        {
            Canvas best = null;
            int bestOrder = int.MinValue;
            Canvas[] canvases = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            for (int i = 0; i < canvases.Length; i++)
            {
                Canvas canvas = canvases[i];
                if (canvas == null || canvas.renderMode == RenderMode.WorldSpace)
                {
                    continue;
                }

                // The check that was missing: a canvas that is disabled, or sitting under an inactive
                // parent, draws nothing — and anything parented to it inherits that silence.
                if (!canvas.isActiveAndEnabled)
                {
                    continue;
                }

                if (canvas.sortingOrder >= bestOrder)
                {
                    bestOrder = canvas.sortingOrder;
                    best = canvas;
                }
            }

            if (best == null)
            {
                best = CreateOwnCanvas();
            }

            if (best != null && best.GetComponent<GraphicRaycaster>() == null)
            {
                best.gameObject.AddComponent<GraphicRaycaster>();
            }

            return best;
        }

        private static Canvas CreateOwnCanvas()
        {
            GameObject existing = GameObject.Find(OwnCanvasName);
            if (existing != null)
            {
                Canvas found = existing.GetComponent<Canvas>();
                if (found != null)
                {
                    return found;
                }
            }

            GameObject go = new GameObject(OwnCanvasName);
            Canvas canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 5000; // above the scene's own UI; this is a modal
            go.AddComponent<CanvasScaler>();
            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static Button CreateButton(
            Transform parent,
            string name,
            string label,
            Vector2 anchoredPos,
            Vector2 size,
            Color bgColor,
            UnityEngine.Events.UnityAction onClick)
        {
            GameObject btnGo = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(parent, false);
            RectTransform btnRect = btnGo.GetComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(0.5f, 0f);
            btnRect.anchorMax = new Vector2(0.5f, 0f);
            btnRect.pivot = new Vector2(0.5f, 0f);
            btnRect.anchoredPosition = anchoredPos;
            btnRect.sizeDelta = size;
            btnGo.GetComponent<Image>().color = bgColor;
            Button button = btnGo.GetComponent<Button>();
            button.onClick.AddListener(onClick);

            GameObject labelGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelGo.transform.SetParent(btnGo.transform, false);
            RectTransform labelRect = labelGo.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            TextMeshProUGUI labelText = labelGo.GetComponent<TextMeshProUGUI>();
            labelText.text = label;
            labelText.fontSize = 18f;
            labelText.alignment = TextAlignmentOptions.Center;
            labelText.color = Color.white;
            labelText.raycastTarget = false;
            return button;
        }
    }
}
