using System.Collections;
using FantasyMerchant.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Combat.BossRaid
{
    /// <summary>Large on-screen popup when a raid targets the CityIndoor commerce zone.</summary>
    public sealed class BossRaidCommerceAlertPanel : MonoBehaviour
    {
        private const string PanelName = "BossRaidCommerceAlertPanel_Runtime";

        private static BossRaidCommerceAlertPanel s_instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void WarmInstance()
        {
            EnsureInstance();
        }

        public static void ShowRaidCommerceDefenseAlert()
        {
            BossRaidCommerceAlertPanel panel = EnsureInstance();
            if (panel == null)
            {
                UIManager.Instance?.ShowGlobalStatus(
                    "Boss raid on Commerce Zone! Go to CityIndoor to defend.");
                return;
            }

            panel.Present();
            UIManager.Instance?.ShowGlobalStatus("Boss raid on Commerce Zone — defend the city!");
        }

        private static BossRaidCommerceAlertPanel EnsureInstance()
        {
            if (s_instance != null)
            {
                return s_instance;
            }

            Canvas canvas = FindOverlayCanvas();
            if (canvas == null)
            {
                return null;
            }

            GameObject root = new GameObject(PanelName, typeof(RectTransform));
            root.transform.SetParent(canvas.transform, false);
            s_instance = root.AddComponent<BossRaidCommerceAlertPanel>();
            s_instance.BuildUi(root.GetComponent<RectTransform>());
            root.SetActive(false);
            return s_instance;
        }

        private static Canvas FindOverlayCanvas()
        {
            Canvas[] canvases = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            for (int i = 0; i < canvases.Length; i++)
            {
                if (canvases[i].renderMode != RenderMode.WorldSpace)
                {
                    return canvases[i];
                }
            }

            return null;
        }

        private const float AutoHideSeconds = 5f;

        private TextMeshProUGUI bodyText;
        private Button okButton;
        private Coroutine autoHideRoutine;

        private void BuildUi(RectTransform root)
        {
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.offsetMin = Vector2.zero;
            root.offsetMax = Vector2.zero;

            Image dim = root.gameObject.AddComponent<Image>();
            dim.color = new Color(0f, 0f, 0f, 0.55f);
            dim.raycastTarget = true;

            GameObject card = new GameObject("Card", typeof(RectTransform));
            card.transform.SetParent(root, false);
            RectTransform cardRect = card.GetComponent<RectTransform>();
            cardRect.anchorMin = new Vector2(0.5f, 0.5f);
            cardRect.anchorMax = new Vector2(0.5f, 0.5f);
            cardRect.sizeDelta = new Vector2(520f, 220f);
            Image cardBg = card.AddComponent<Image>();
            cardBg.color = new Color(0.12f, 0.08f, 0.14f, 0.95f);

            GameObject titleGo = new GameObject("Title", typeof(RectTransform));
            titleGo.transform.SetParent(card.transform, false);
            TextMeshProUGUI title = titleGo.AddComponent<TextMeshProUGUI>();
            title.text = "Boss Raid Incoming!";
            title.fontSize = 28f;
            title.alignment = TextAlignmentOptions.Center;
            title.color = new Color(1f, 0.45f, 0.35f, 1f);
            RectTransform titleRect = titleGo.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.5f, 1f);
            titleRect.anchorMax = new Vector2(0.5f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.anchoredPosition = new Vector2(0f, -16f);
            titleRect.sizeDelta = new Vector2(480f, 40f);

            GameObject bodyGo = new GameObject("Body", typeof(RectTransform));
            bodyGo.transform.SetParent(card.transform, false);
            bodyText = bodyGo.AddComponent<TextMeshProUGUI>();
            bodyText.text =
                "The boss will attack the Commerce Zone (CityIndoor).\nTravel there to defend the city and stop the siege!";
            bodyText.fontSize = 20f;
            bodyText.alignment = TextAlignmentOptions.Center;
            bodyText.color = Color.white;
            RectTransform bodyRect = bodyGo.GetComponent<RectTransform>();
            bodyRect.anchorMin = new Vector2(0.5f, 0.5f);
            bodyRect.anchorMax = new Vector2(0.5f, 0.5f);
            bodyRect.sizeDelta = new Vector2(480f, 90f);

            GameObject btnGo = new GameObject("OkButton", typeof(RectTransform));
            btnGo.transform.SetParent(card.transform, false);
            okButton = btnGo.AddComponent<Button>();
            Image btnImage = btnGo.AddComponent<Image>();
            btnImage.color = new Color(0.25f, 0.65f, 0.35f, 1f);
            RectTransform btnRect = btnGo.GetComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(0.5f, 0f);
            btnRect.anchorMax = new Vector2(0.5f, 0f);
            btnRect.pivot = new Vector2(0.5f, 0f);
            btnRect.anchoredPosition = new Vector2(0f, 16f);
            btnRect.sizeDelta = new Vector2(160f, 40f);
            okButton.onClick.AddListener(Hide);

            GameObject btnLabelGo = new GameObject("Label", typeof(RectTransform));
            btnLabelGo.transform.SetParent(btnGo.transform, false);
            TextMeshProUGUI btnLabel = btnLabelGo.AddComponent<TextMeshProUGUI>();
            btnLabel.text = "OK";
            btnLabel.fontSize = 18f;
            btnLabel.alignment = TextAlignmentOptions.Center;
            btnLabel.color = Color.white;
            RectTransform btnLabelRect = btnLabelGo.GetComponent<RectTransform>();
            btnLabelRect.anchorMin = Vector2.zero;
            btnLabelRect.anchorMax = Vector2.one;
            btnLabelRect.offsetMin = Vector2.zero;
            btnLabelRect.offsetMax = Vector2.zero;
        }

        private void Present()
        {
            transform.SetAsLastSibling();
            gameObject.SetActive(true);
            if (autoHideRoutine != null)
            {
                StopCoroutine(autoHideRoutine);
            }

            autoHideRoutine = StartCoroutine(AutoHideRoutine());
        }

        private IEnumerator AutoHideRoutine()
        {
            yield return new WaitForSecondsRealtime(AutoHideSeconds);
            Hide();
        }

        private void Hide()
        {
            if (autoHideRoutine != null)
            {
                StopCoroutine(autoHideRoutine);
                autoHideRoutine = null;
            }

            gameObject.SetActive(false);
        }
    }
}
