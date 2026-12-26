using FantasyMerchant.Economy;
using FantasyMerchant.Map;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Ape loan offer: interested in borrowing? Borrow / No thanks.</summary>
    public sealed class LoanSharkApeBorrowOfferPanel : MonoBehaviour
    {
        private const string PanelName = "LoanSharkApeBorrowOfferPanel_Runtime";
        private const string DefaultPlanId = "STARTER_LOAN";

        private static LoanSharkApeBorrowOfferPanel s_instance;
        private TextMeshProUGUI bodyText;

        public static void Show(int principalGold)
        {
            LoanSharkApeBorrowOfferPanel panel = EnsureInstance();
            if (panel == null)
            {
                // EnsureInstance returns null when no overlay canvas can be found. Dropping that on
                // the floor is why pressing E at the Ape looked like nothing happened at all: the
                // interact ran, chose this panel, and failed without saying so. The debt repay panel
                // already warns here; these two did not.
                Debug.LogWarning($"[LoanShark] Borrow offer panel unavailable (no overlay canvas). principal={principalGold}G.");
                return;
            }

            panel.Present(principalGold);
        }

        public static bool IsShown => s_instance != null && s_instance.gameObject.activeInHierarchy;

        public static void HidePanel()
        {
            if (s_instance != null)
            {
                s_instance.gameObject.SetActive(false);
            }
        }

        private static LoanSharkApeBorrowOfferPanel EnsureInstance()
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
            s_instance = root.AddComponent<LoanSharkApeBorrowOfferPanel>();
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
            dim.color = new Color(0f, 0f, 0f, 0.4f);
            dim.raycastTarget = false;

            GameObject card = new GameObject("Card", typeof(RectTransform));
            card.transform.SetParent(root, false);
            RectTransform cardRect = card.GetComponent<RectTransform>();
            cardRect.anchorMin = new Vector2(0.5f, 0.5f);
            cardRect.anchorMax = new Vector2(0.5f, 0.5f);
            cardRect.sizeDelta = new Vector2(500f, 240f);
            card.AddComponent<Image>().color = new Color(0.16f, 0.1f, 0.06f, 0.98f);

            GameObject titleGo = new GameObject("Title", typeof(RectTransform));
            titleGo.transform.SetParent(card.transform, false);
            TextMeshProUGUI title = titleGo.AddComponent<TextMeshProUGUI>();
            title.text = "Ape Loan Broker";
            title.fontSize = 26f;
            title.alignment = TextAlignmentOptions.Center;
            title.color = new Color(1f, 0.6f, 0.3f, 1f);
            RectTransform titleRect = titleGo.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.5f, 1f);
            titleRect.anchorMax = new Vector2(0.5f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.anchoredPosition = new Vector2(0f, -12f);
            titleRect.sizeDelta = new Vector2(460f, 36f);

            GameObject bodyGo = new GameObject("Body", typeof(RectTransform));
            bodyGo.transform.SetParent(card.transform, false);
            bodyText = bodyGo.AddComponent<TextMeshProUGUI>();
            bodyText.fontSize = 19f;
            bodyText.enableAutoSizing = true; // V9 R6 A1: loan terms fit the existing 460×90 box
            bodyText.fontSizeMin = 12f;
            bodyText.fontSizeMax = 19f;
            bodyText.alignment = TextAlignmentOptions.Center;
            bodyText.color = Color.white;
            RectTransform bodyRect = bodyGo.GetComponent<RectTransform>();
            bodyRect.anchorMin = new Vector2(0.5f, 0.5f);
            bodyRect.anchorMax = new Vector2(0.5f, 0.5f);
            bodyRect.sizeDelta = new Vector2(460f, 90f);

            LoanSharkApePanelUiHostBridge.CreateButton(
                card.transform, "BorrowButton", "Borrow",
                new Vector2(-95f, 18f), new Vector2(170f, 42f),
                new Color(0.2f, 0.55f, 0.28f, 1f),
                () => LoanSharkApeBorrowChoiceBridge.ConfirmBorrow(DefaultPlanId));
            LoanSharkApePanelUiHostBridge.CreateButton(
                card.transform, "DeclineButton", "No thanks",
                new Vector2(95f, 18f), new Vector2(170f, 42f),
                new Color(0.45f, 0.25f, 0.2f, 1f),
                HidePanel);
        }

        private static string ResolveTermsSuffix()
        {
            CityFinanceSystem finance = LoanSharkFinanceCanonicalResolveBridge.Resolve(); // same instance ConfirmBorrow uses
            return LoanSharkLoanPlanReadBridge.TryGetPlanTerms(finance, DefaultPlanId, out CityFinanceSystem.LoanPlanTerms terms)
                ? "\n" + LoanInfoDisplayRules.FormatOffer(terms) // V9 R7 Q26: numbers from CityFinanceSystem
                : string.Empty;
        }

        private void Present(int principalGold)
        {
            if (bodyText != null)
            {
                bodyText.text =
                    "Want a loan? Interest is not too harsh.\n" +
                    $"Borrow {principalGold:N0} Gold now?" +
                    ResolveTermsSuffix(); // V9 R6 A1: total repay, G/day, consequences
            }

            transform.SetAsLastSibling();
            gameObject.SetActive(true);
            Sounds.SpokenWords.Say(bodyText, Sounds.SpokenWords.Ape);
        }
    }
}
