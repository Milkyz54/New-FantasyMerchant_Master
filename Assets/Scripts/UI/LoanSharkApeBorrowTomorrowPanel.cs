using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Ape sends the player away for now: until tomorrow after repaying a debt, or until the first day he lends at all.</summary>
    public sealed class LoanSharkApeBorrowTomorrowPanel : MonoBehaviour
    {
        private const string PanelName = "LoanSharkApeBorrowTomorrowPanel_Runtime";
        public const float DefaultShowSeconds = 5f;
        private const string TomorrowWords = "You may borrow again tomorrow.\nHAHAHAHA!";

        private static LoanSharkApeBorrowTomorrowPanel s_instance;
        private Coroutine hideRoutine;
        private TextMeshProUGUI body;

        public static void Show(float seconds = DefaultShowSeconds, string words = TomorrowWords)
        {
            LoanSharkApeBorrowTomorrowPanel panel = EnsureInstance();
            if (panel == null)
            {
                // Same silent drop as the borrow offer panel: no overlay canvas, no panel, no word
                // about it. See LoanSharkApeDebtRepayPanel, which has always warned here.
                Debug.LogWarning("[LoanShark] Borrow-tomorrow panel unavailable (no overlay canvas).");
                return;
            }

            panel.body.text = words;
            panel.Present(seconds);
        }

        private static LoanSharkApeBorrowTomorrowPanel EnsureInstance()
        {
            if (s_instance != null)
            {
                return s_instance;
            }

            LoanSharkApePanelUiHostBridge.EnsureEventSystem();
            Canvas canvas = LoanSharkApePanelUiHostBridge.FindOverlayCanvas();
            if (canvas == null)
            {
                return null;
            }

            GameObject root = new GameObject(PanelName, typeof(RectTransform));
            root.transform.SetParent(canvas.transform, false);
            s_instance = root.AddComponent<LoanSharkApeBorrowTomorrowPanel>();
            s_instance.BuildUi(root.GetComponent<RectTransform>());
            root.SetActive(false);
            return s_instance;
        }

        private void BuildUi(RectTransform root)
        {
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.offsetMin = Vector2.zero;
            root.offsetMax = Vector2.zero;

            Image dim = root.gameObject.AddComponent<Image>();
            dim.color = new Color(0f, 0f, 0f, 0.35f);
            dim.raycastTarget = false;

            GameObject card = new GameObject("Card", typeof(RectTransform));
            card.transform.SetParent(root, false);
            RectTransform cardRect = card.GetComponent<RectTransform>();
            cardRect.anchorMin = new Vector2(0.5f, 0.5f);
            cardRect.anchorMax = new Vector2(0.5f, 0.5f);
            cardRect.sizeDelta = new Vector2(480f, 160f);
            card.AddComponent<Image>().color = new Color(0.18f, 0.12f, 0.08f, 0.98f);

            GameObject bodyGo = new GameObject("Body", typeof(RectTransform));
            bodyGo.transform.SetParent(card.transform, false);
            body = bodyGo.AddComponent<TextMeshProUGUI>();
            body.text = TomorrowWords;
            body.fontSize = 22f;
            body.alignment = TextAlignmentOptions.Center;
            body.color = new Color(1f, 0.8f, 0.4f, 1f);
            RectTransform bodyRect = bodyGo.GetComponent<RectTransform>();
            bodyRect.anchorMin = Vector2.zero;
            bodyRect.anchorMax = Vector2.one;
            bodyRect.offsetMin = new Vector2(16f, 16f);
            bodyRect.offsetMax = new Vector2(-16f, -16f);
        }

        private void Present(float seconds)
        {
            if (hideRoutine != null)
            {
                StopCoroutine(hideRoutine);
            }

            transform.SetAsLastSibling();
            gameObject.SetActive(true);
            Sounds.SpokenWords.Say(body, Sounds.SpokenWords.Ape);
            hideRoutine = StartCoroutine(AutoHideRoutine(seconds));
        }

        private IEnumerator AutoHideRoutine(float seconds)
        {
            yield return new WaitForSecondsRealtime(Mathf.Max(0.5f, seconds));
            gameObject.SetActive(false);
            hideRoutine = null;
        }
    }
}
