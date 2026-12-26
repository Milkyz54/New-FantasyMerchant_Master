using FantasyMerchant.Economy;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Ape interior panel: pay existing debt before a new loan is allowed.</summary>
    public sealed class LoanSharkApeDebtRepayPanel : MonoBehaviour
    {
        private const string PanelName = "LoanSharkApeDebtRepayPanel_Runtime";

        private static LoanSharkApeDebtRepayPanel s_instance;

        private TextMeshProUGUI bodyText;
        private Button payDebtButton;
        private Button closeButton;

        public static void Show(int outstandingDebt)
        {
            CityFinanceSystem finance = FantasyMerchant.Map.LoanSharkFinanceCanonicalResolveBridge.Resolve();
            if (outstandingDebt <= 0
                || finance == null
                || !FantasyMerchant.Map.LoanSharkBorrowerDebtGateBridge.RequiresRepayBeforeNewBorrow(finance))
            {
                return;
            }

            LoanSharkApeDebtRepayPanel panel = EnsureInstance();
            if (panel == null)
            {
                Debug.LogWarning($"[LoanShark] Debt repay panel unavailable. debt={outstandingDebt}G.");
                return;
            }

            panel.Present(outstandingDebt);
        }

        public static void SetStatusMessage(string message)
        {
            if (s_instance == null || s_instance.bodyText == null)
            {
                return;
            }

            s_instance.bodyText.text = message;
            Sounds.SpokenWords.Say(s_instance.bodyText, Sounds.SpokenWords.Ape);
        }

        public static bool IsShown => s_instance != null && s_instance.gameObject.activeInHierarchy;

        public static void HidePanel()
        {
            if (s_instance != null)
            {
                s_instance.gameObject.SetActive(false);
            }
        }

        private static LoanSharkApeDebtRepayPanel EnsureInstance()
        {
            if (s_instance != null)
            {
                return s_instance;
            }

            EnsureEventSystem();
            Canvas canvas = FindOverlayCanvas();
            if (canvas == null)
            {
                return null;
            }

            GameObject root = new GameObject(PanelName, typeof(RectTransform));
            root.transform.SetParent(canvas.transform, false);
            s_instance = root.AddComponent<LoanSharkApeDebtRepayPanel>();
            s_instance.BuildUi(root.GetComponent<RectTransform>());
            root.SetActive(false);
            return s_instance;
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }

            GameObject eventSystemGo = new GameObject("LoanSharkApeDebtRepayEventSystem_Runtime");
            Object.DontDestroyOnLoad(eventSystemGo);
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<StandaloneInputModule>();
        }

        private static Canvas FindOverlayCanvas()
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

                if (canvas.sortingOrder >= bestOrder)
                {
                    bestOrder = canvas.sortingOrder;
                    best = canvas;
                }
            }

            if (best != null && best.GetComponent<GraphicRaycaster>() == null)
            {
                best.gameObject.AddComponent<GraphicRaycaster>();
            }

            return best;
        }

        private void BuildUi(RectTransform root)
        {
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.offsetMin = Vector2.zero;
            root.offsetMax = Vector2.zero;

            Image dim = root.gameObject.AddComponent<Image>();
            dim.color = new Color(0f, 0f, 0f, 0.45f);
            dim.raycastTarget = false;

            GameObject card = new GameObject("Card", typeof(RectTransform));
            card.transform.SetParent(root, false);
            RectTransform cardRect = card.GetComponent<RectTransform>();
            cardRect.anchorMin = new Vector2(0.5f, 0.5f);
            cardRect.anchorMax = new Vector2(0.5f, 0.5f);
            cardRect.sizeDelta = new Vector2(480f, 220f);
            Image cardBg = card.AddComponent<Image>();
            cardBg.color = new Color(0.18f, 0.1f, 0.08f, 0.98f);
            cardBg.raycastTarget = true;

            GameObject titleGo = new GameObject("Title", typeof(RectTransform));
            titleGo.transform.SetParent(card.transform, false);
            TextMeshProUGUI title = titleGo.AddComponent<TextMeshProUGUI>();
            title.text = "Ape Loan — Pay debt first";
            title.fontSize = 24f;
            title.alignment = TextAlignmentOptions.Center;
            title.color = new Color(1f, 0.55f, 0.35f, 1f);
            RectTransform titleRect = titleGo.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.5f, 1f);
            titleRect.anchorMax = new Vector2(0.5f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.anchoredPosition = new Vector2(0f, -12f);
            titleRect.sizeDelta = new Vector2(440f, 36f);

            GameObject bodyGo = new GameObject("Body", typeof(RectTransform));
            bodyGo.transform.SetParent(card.transform, false);
            bodyText = bodyGo.AddComponent<TextMeshProUGUI>();
            bodyText.fontSize = 18f;
            bodyText.alignment = TextAlignmentOptions.Center;
            bodyText.color = Color.white;
            RectTransform bodyRect = bodyGo.GetComponent<RectTransform>();
            bodyRect.anchorMin = new Vector2(0.5f, 0.5f);
            bodyRect.anchorMax = new Vector2(0.5f, 0.5f);
            bodyRect.sizeDelta = new Vector2(440f, 80f);

            payDebtButton = CreateButton(card.transform, "PayDebtButton", "Pay debt",
                new Vector2(-90f, 20f), new Color(0.2f, 0.55f, 0.25f, 1f),
                () => LoanSharkApeDebtRepayChoiceBridge.TryPayDebtFromApePanel());
            closeButton = CreateButton(card.transform, "CloseButton", "Close",
                new Vector2(90f, 20f), new Color(0.35f, 0.35f, 0.4f, 1f), HidePanel);
        }

        private static Button CreateButton(
            Transform parent,
            string name,
            string label,
            Vector2 anchoredPos,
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
            btnRect.sizeDelta = new Vector2(160f, 40f);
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

        private void Present(int outstandingDebt)
        {
            if (bodyText != null)
            {
                bodyText.text =
                    $"You must pay your previous loan ({outstandingDebt} Gold) before borrowing again.\n" +
                    "After payment you may borrow again tomorrow.";
            }

            transform.SetAsLastSibling();
            gameObject.SetActive(true);
            Sounds.SpokenWords.Say(bodyText, Sounds.SpokenWords.Ape);
            Debug.Log($"[LoanShark] Debt repay panel shown: {outstandingDebt}G.");
        }
    }
}
