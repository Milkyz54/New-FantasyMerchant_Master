using FantasyMerchant.City;
using FantasyMerchant.Economy;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Visible on-screen alert when Ape loan debt is overdue (UIManager status overlay is hidden at runtime).</summary>
    public sealed class DelinquencyLoanAlertPanel : MonoBehaviour
    {
        private const string PanelName = "DelinquencyLoanAlertPanel_Runtime";

        private static DelinquencyLoanAlertPanel s_instance;

        private TextMeshProUGUI bodyText;
        private TextMeshProUGUI countdownText;
        private Button payDebtButton;
        private Button declinePayButton;
        private Button closeButton;
        private Coroutine autoHideRoutine;
        private bool awaitingPlayerChoice;
        private bool apeCountdownActive;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void WarmInstance()
        {
            EnsureInstance();
        }

        public static void ShowLoanDelinquencyAlert(int delinquentDays, int outstandingDebt, bool withApeCountdown = false)
        {
            if (delinquentDays < 1)
            {
                return;
            }

            DelinquencyLoanAlertPanel panel = EnsureInstance();
            if (panel == null)
            {
                Debug.LogWarning(
                    $"[DelinquencyLoan] {delinquentDays} day(s) overdue, debt {outstandingDebt}G (no overlay canvas).");
                return;
            }

            panel.Present(delinquentDays, outstandingDebt, withApeCountdown);
        }

        public static void SetStatusMessage(string message)
        {
            if (s_instance == null || s_instance.bodyText == null)
            {
                return;
            }

            s_instance.bodyText.text = message;
        }

        public static void SetChoiceButtonsVisible(bool visible)
        {
            if (s_instance == null)
            {
                return;
            }

            if (s_instance.payDebtButton != null)
            {
                s_instance.payDebtButton.gameObject.SetActive(visible);
                s_instance.payDebtButton.interactable = visible;
            }

            if (s_instance.declinePayButton != null)
            {
                s_instance.declinePayButton.gameObject.SetActive(visible);
                s_instance.declinePayButton.interactable = visible;
            }
        }

        public static void HidePanel()
        {
            s_instance?.Hide();
        }

        public static void SetApeArrivalCountdown(int secondsRemaining)
        {
            DelinquencyLoanAlertPanel panel = EnsureInstance();
            if (panel == null || panel.countdownText == null)
            {
                return;
            }

            panel.countdownText.text = $"Ape arriving in {Mathf.Max(0, secondsRemaining)}s…";
            panel.countdownText.gameObject.SetActive(true);
        }

        public static void ClearApeArrivalCountdown()
        {
            if (s_instance == null || s_instance.countdownText == null)
            {
                return;
            }

            s_instance.countdownText.gameObject.SetActive(false);
        }

        private static DelinquencyLoanAlertPanel EnsureInstance()
        {
            if (s_instance != null)
            {
                return s_instance;
            }

            EnsureEventSystem();
            Canvas canvas = EnsureOverlayCanvas();
            if (canvas == null)
            {
                return null;
            }

            GameObject root = new GameObject(PanelName, typeof(RectTransform));
            root.transform.SetParent(canvas.transform, false);
            s_instance = root.AddComponent<DelinquencyLoanAlertPanel>();
            s_instance.BuildUi(root.GetComponent<RectTransform>());
            root.SetActive(false);
            return s_instance;
        }

        private static Canvas EnsureOverlayCanvas()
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

            if (best != null)
            {
                if (best.GetComponent<GraphicRaycaster>() == null)
                {
                    best.gameObject.AddComponent<GraphicRaycaster>();
                }

                EnsureEventSystem();
                return best;
            }

            GameObject host = new GameObject("DelinquencyLoanAlertCanvas_Runtime");
            Object.DontDestroyOnLoad(host);
            Canvas created = host.AddComponent<Canvas>();
            created.renderMode = RenderMode.ScreenSpaceOverlay;
            created.sortingOrder = 12000;
            host.AddComponent<UnityEngine.UI.CanvasScaler>();
            host.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            EnsureEventSystem();
            return created;
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }

            GameObject eventSystemGo = new GameObject("DelinquencyLoanAlertEventSystem_Runtime");
            Object.DontDestroyOnLoad(eventSystemGo);
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<StandaloneInputModule>();
        }

        private const float AutoHideSeconds = 8f;
        private const float AutoHideWithApeSeconds = 25f;

        private void BuildUi(RectTransform root)
        {
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.offsetMin = Vector2.zero;
            root.offsetMax = Vector2.zero;

            Image dim = root.gameObject.AddComponent<Image>();
            dim.color = new Color(0f, 0f, 0f, 0.5f);
            dim.raycastTarget = false;

            GameObject card = new GameObject("Card", typeof(RectTransform));
            card.transform.SetParent(root, false);
            RectTransform cardRect = card.GetComponent<RectTransform>();
            cardRect.anchorMin = new Vector2(0.5f, 0.5f);
            cardRect.anchorMax = new Vector2(0.5f, 0.5f);
            cardRect.sizeDelta = new Vector2(520f, 260f);
            Image cardBg = card.AddComponent<Image>();
            cardBg.color = new Color(0.2f, 0.08f, 0.08f, 0.96f);
            cardBg.raycastTarget = true;

            GameObject titleGo = new GameObject("Title", typeof(RectTransform));
            titleGo.transform.SetParent(card.transform, false);
            TextMeshProUGUI title = titleGo.AddComponent<TextMeshProUGUI>();
            title.text = "Ape Loan — Overdue!";
            title.fontSize = 28f;
            title.alignment = TextAlignmentOptions.Center;
            title.color = new Color(1f, 0.55f, 0.35f, 1f);
            RectTransform titleRect = titleGo.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.5f, 1f);
            titleRect.anchorMax = new Vector2(0.5f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.anchoredPosition = new Vector2(0f, -16f);
            titleRect.sizeDelta = new Vector2(480f, 40f);

            GameObject bodyGo = new GameObject("Body", typeof(RectTransform));
            bodyGo.transform.SetParent(card.transform, false);
            bodyText = bodyGo.AddComponent<TextMeshProUGUI>();
            bodyText.fontSize = 20f;
            bodyText.alignment = TextAlignmentOptions.Center;
            bodyText.color = Color.white;
            RectTransform bodyRect = bodyGo.GetComponent<RectTransform>();
            bodyRect.anchorMin = new Vector2(0.5f, 0.5f);
            bodyRect.anchorMax = new Vector2(0.5f, 0.5f);
            bodyRect.sizeDelta = new Vector2(480f, 90f);

            GameObject countdownGo = new GameObject("Countdown", typeof(RectTransform));
            countdownGo.transform.SetParent(card.transform, false);
            countdownText = countdownGo.AddComponent<TextMeshProUGUI>();
            countdownText.fontSize = 24f;
            countdownText.alignment = TextAlignmentOptions.Center;
            countdownText.color = new Color(1f, 0.85f, 0.35f, 1f);
            countdownText.gameObject.SetActive(false);
            RectTransform countdownRect = countdownGo.GetComponent<RectTransform>();
            countdownRect.anchorMin = new Vector2(0.5f, 0.5f);
            countdownRect.anchorMax = new Vector2(0.5f, 0.5f);
            countdownRect.anchoredPosition = new Vector2(0f, -55f);
            countdownRect.sizeDelta = new Vector2(480f, 36f);

            payDebtButton = CreateChoiceButton(
                card.transform,
                "PayDebtButton",
                "Pay debt",
                new Vector2(-110f, 16f),
                new Color(0.2f, 0.55f, 0.25f, 1f),
                HandlePayDebtClicked);
            declinePayButton = CreateChoiceButton(
                card.transform,
                "DeclinePayButton",
                "Not yet",
                new Vector2(110f, 16f),
                new Color(0.55f, 0.2f, 0.2f, 1f),
                HandleDeclinePayClicked);

            closeButton = CreateCloseButton(card.transform);
        }

        private static Button CreateCloseButton(Transform cardRoot)
        {
            GameObject btnGo = new GameObject("CloseButton", typeof(RectTransform), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(cardRoot, false);
            RectTransform btnRect = btnGo.GetComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(1f, 1f);
            btnRect.anchorMax = new Vector2(1f, 1f);
            btnRect.pivot = new Vector2(1f, 1f);
            btnRect.anchoredPosition = new Vector2(-8f, -8f);
            btnRect.sizeDelta = new Vector2(88f, 36f);
            Image btnImage = btnGo.GetComponent<Image>();
            btnImage.color = new Color(0.35f, 0.35f, 0.4f, 1f);
            btnImage.raycastTarget = true;
            Button button = btnGo.GetComponent<Button>();
            button.onClick.AddListener(() =>
            {
                if (s_instance != null)
                {
                    s_instance.HandleCloseClicked();
                }
            });

            GameObject labelGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelGo.transform.SetParent(btnGo.transform, false);
            RectTransform labelRect = labelGo.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            TextMeshProUGUI labelText = labelGo.GetComponent<TextMeshProUGUI>();
            labelText.text = "Close";
            labelText.fontSize = 16f;
            labelText.alignment = TextAlignmentOptions.Center;
            labelText.color = Color.white;
            labelText.raycastTarget = false;
            return button;
        }

        private static Button CreateChoiceButton(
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
            btnRect.sizeDelta = new Vector2(180f, 40f);
            Image btnImage = btnGo.GetComponent<Image>();
            btnImage.color = bgColor;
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

        private void HandlePayDebtClicked()
        {
            DelinquencyLoanAlertChoiceBridge.TryPayFullOutstandingDebt();
        }

        private void HandleDeclinePayClicked()
        {
            if (awaitingPlayerChoice)
            {
                DelinquencyLoanAlertChoiceBridge.ConfirmDeclineAndStartApeCountdown();
                apeCountdownActive = true;
                autoHideRoutine = StartCoroutine(AutoHideRoutine(AutoHideWithApeSeconds));
                return;
            }

            Hide();
        }

        private void EnsureCloseButton()
        {
            if (closeButton != null)
            {
                return;
            }

            Transform card = transform.Find("Card");
            if (card == null)
            {
                return;
            }

            closeButton = CreateCloseButton(card);
            closeButton.transform.SetAsLastSibling();
        }

        private void HandleCloseClicked()
        {
            if (apeCountdownActive)
            {
                gameObject.SetActive(false);
                Debug.Log("[DelinquencyLoan] Alert closed — Ape countdown still running.");
                return;
            }

            Hide();
        }

        private void Present(int delinquentDays, int outstandingDebt, bool withApeCountdown)
        {
            awaitingPlayerChoice = withApeCountdown;
            apeCountdownActive = false;
            if (bodyText != null)
            {
                bodyText.text =
                    $"You are {delinquentDays} day(s) behind on Ape loan payments.\n" +
                    $"Outstanding debt: {Mathf.Max(0, outstandingDebt)} Gold.\n" +
                    (withApeCountdown
                        ? "Pay full debt now, or Ape will strike commercial buildings."
                        : "Pay full debt to clear the loan.");
            }

            if (countdownText != null)
            {
                countdownText.gameObject.SetActive(false);
            }

            SetChoiceButtonsVisible(true);
            EnsureCloseButton();
            if (closeButton != null)
            {
                closeButton.gameObject.SetActive(true);
                closeButton.interactable = true;
            }

            transform.SetAsLastSibling();
            if (closeButton != null)
            {
                closeButton.transform.SetAsLastSibling();
            }

            gameObject.SetActive(true);
            if (autoHideRoutine != null)
            {
                StopCoroutine(autoHideRoutine);
                autoHideRoutine = null;
            }

            if (!awaitingPlayerChoice)
            {
                autoHideRoutine = StartCoroutine(AutoHideRoutine(AutoHideSeconds));
            }

            Debug.Log($"[DelinquencyLoan] Alert shown: {delinquentDays} day(s), debt {outstandingDebt}G.");
        }

        private System.Collections.IEnumerator AutoHideRoutine(float hideDelaySeconds)
        {
            yield return new WaitForSecondsRealtime(hideDelaySeconds);
            Hide();
        }

        private void Hide()
        {
            awaitingPlayerChoice = false;
            apeCountdownActive = false;
            if (autoHideRoutine != null)
            {
                StopCoroutine(autoHideRoutine);
                autoHideRoutine = null;
            }

            SetChoiceButtonsVisible(true);
            gameObject.SetActive(false);
        }
    }
}
