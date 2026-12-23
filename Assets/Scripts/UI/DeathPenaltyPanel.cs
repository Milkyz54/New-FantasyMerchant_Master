using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Runtime-built confirmation panel for HP=0 return-home flow.</summary>
    public sealed class DeathPenaltyPanel : MonoBehaviour
    {
        private static DeathPenaltyPanel instance;

        private Canvas panelCanvas;
        private Text messageText;
        private Button confirmButton;
        private Action onConfirm;

        public static DeathPenaltyPanel Ensure()
        {
            if (instance != null)
            {
                return instance;
            }

            GameObject host = new GameObject(nameof(DeathPenaltyPanel));
            DontDestroyOnLoad(host);
            instance = host.AddComponent<DeathPenaltyPanel>();
            instance.BuildUi();
            instance.Hide();
            return instance;
        }

        public void Show(int penaltyGold, Action confirmCallback)
        {
            if (panelCanvas == null)
            {
                BuildUi();
            }

            onConfirm = confirmCallback;
            if (messageText != null)
            {
                messageText.text =
                    "You collapsed from your wounds.\n" +
                    $"Return home and pay {Mathf.Max(0, penaltyGold)} gold for treatment?\n" +
                    "(Partial HP will be restored.)";
            }

            transform.SetAsLastSibling();
            gameObject.SetActive(true);
            if (panelCanvas != null)
            {
                panelCanvas.enabled = true;
            }
        }

        public void Hide()
        {
            onConfirm = null;
            if (panelCanvas != null)
            {
                panelCanvas.enabled = false;
            }

            gameObject.SetActive(false);
        }

        private void BuildUi()
        {
            EnsureEventSystemExists();

            panelCanvas = gameObject.AddComponent<Canvas>();
            panelCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            panelCanvas.sortingOrder = 9500;
            gameObject.AddComponent<GraphicRaycaster>();

            GameObject overlayGo = new GameObject("Overlay");
            overlayGo.transform.SetParent(transform, false);
            Image overlay = overlayGo.AddComponent<Image>();
            overlay.color = new Color(0f, 0f, 0f, 0.38f); // the fallen hero and the soul above them stay in sight
            RectTransform overlayRect = overlay.GetComponent<RectTransform>();
            overlayRect.anchorMin = Vector2.zero;
            overlayRect.anchorMax = Vector2.one;
            overlayRect.offsetMin = Vector2.zero;
            overlayRect.offsetMax = Vector2.zero;

            GameObject panelGo = new GameObject("Panel");
            panelGo.transform.SetParent(overlayGo.transform, false);
            Image panelBg = panelGo.AddComponent<Image>();
            panelBg.color = new Color(0.12f, 0.1f, 0.14f, 0.95f);
            RectTransform panelRect = panelGo.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0f);
            panelRect.anchorMax = new Vector2(0.5f, 0f);
            panelRect.pivot = new Vector2(0.5f, 0f);
            panelRect.anchoredPosition = new Vector2(0f, 36f);
            panelRect.sizeDelta = new Vector2(520f, 220f);

            GameObject textGo = new GameObject("Message");
            textGo.transform.SetParent(panelGo.transform, false);
            messageText = textGo.AddComponent<Text>();
            messageText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            messageText.fontSize = 22;
            messageText.alignment = TextAnchor.MiddleCenter;
            messageText.color = Color.white;
            messageText.horizontalOverflow = HorizontalWrapMode.Wrap;
            messageText.verticalOverflow = VerticalWrapMode.Overflow;
            RectTransform textRect = textGo.GetComponent<RectTransform>();
            textRect.anchorMin = new Vector2(0.05f, 0.35f);
            textRect.anchorMax = new Vector2(0.95f, 0.95f);
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            GameObject buttonGo = new GameObject("ConfirmButton");
            buttonGo.transform.SetParent(panelGo.transform, false);
            Image buttonImage = buttonGo.AddComponent<Image>();
            buttonImage.color = new Color(0.85f, 0.35f, 0.25f, 1f);
            confirmButton = buttonGo.AddComponent<Button>();
            confirmButton.onClick.AddListener(HandleConfirmClicked);
            RectTransform buttonRect = buttonGo.GetComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0.25f, 0.08f);
            buttonRect.anchorMax = new Vector2(0.75f, 0.28f);
            buttonRect.offsetMin = Vector2.zero;
            buttonRect.offsetMax = Vector2.zero;

            GameObject buttonLabelGo = new GameObject("Label");
            buttonLabelGo.transform.SetParent(buttonGo.transform, false);
            Text buttonLabel = buttonLabelGo.AddComponent<Text>();
            buttonLabel.font = messageText.font;
            buttonLabel.fontSize = 20;
            buttonLabel.alignment = TextAnchor.MiddleCenter;
            buttonLabel.color = Color.white;
            buttonLabel.text = "Return Home";
            RectTransform labelRect = buttonLabelGo.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
        }

        private void HandleConfirmClicked()
        {
            Action callback = onConfirm;
            onConfirm = null;
            callback?.Invoke();
        }

        private static void EnsureEventSystemExists()
        {
            if (EventSystem.current != null)
            {
                return;
            }

            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<StandaloneInputModule>();
        }
    }
}
