using System.Collections;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    public class SleepPanel : MonoBehaviour
    {
        [SerializeField] private DailyCycleSystem dailyCycleSystem;
        [SerializeField] private PlayerStats playerStats;
        [SerializeField] private FatigueSystem fatigueSystem;
        [SerializeField] private SaveSystem saveSystem;
        [SerializeField] private GameObject dailySummaryPanel;
        [SerializeField] private Button sleepButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private TMP_Text statusText;
        [SerializeField] private string houseDataResourcePath = "Data/HouseData";
        [SerializeField] private string sleepButtonLabel = "นอนหลับ";
        [SerializeField, Min(0.01f)] private float fadeDurationSeconds = 0.2f;
        [SerializeField, Min(0.01f)] private float fadeHoldSeconds = 0.1f;
        [SerializeField] private Color fadeColor = new Color(0f, 0f, 0f, 1f);
        [SerializeField] private Image fadeOverlay;

        private bool isSleeping;
        private float hpRestorePercent = 1f;
        private float staminaRestorePercent = 1f;

        private void Awake()
        {
            LoadHouseData();
            EnsureFadeOverlay();
            BindButtons();
            gameObject.SetActive(false);
        }

        public void Initialize(
            DailyCycleSystem dailyCycle,
            PlayerStats stats,
            FatigueSystem fatigue,
            SaveSystem save,
            GameObject summaryPanel)
        {
            dailyCycleSystem = dailyCycle;
            playerStats = stats;
            fatigueSystem = fatigue;
            saveSystem = save;
            dailySummaryPanel = summaryPanel;
            LoadHouseData();
            BindButtons();
        }

        public void Show()
        {
            if (isSleeping)
            {
                return;
            }

            gameObject.SetActive(true);
            SetStatusText(sleepButtonLabel);
        }

        public void Hide()
        {
            if (isSleeping)
            {
                return;
            }

            gameObject.SetActive(false);
        }

        public void OnSleepButtonPressed()
        {
            if (!isSleeping)
            {
                StartCoroutine(SleepSequenceRoutine());
            }
        }

        private IEnumerator SleepSequenceRoutine()
        {
            isSleeping = true;
            SetStatusText("กำลังนอนหลับ...");
            yield return FadeOverlay(0f, 1f, fadeDurationSeconds);
            yield return new WaitForSecondsRealtime(fadeHoldSeconds);

            dailyCycleSystem?.AdvanceDay();
            playerStats?.RestoreHpPercent(hpRestorePercent);
            playerStats?.RestoreStaminaPercent(staminaRestorePercent);
            fatigueSystem?.RestorePercent(staminaRestorePercent);
            saveSystem?.SaveGame();

            if (dailySummaryPanel != null)
            {
                dailySummaryPanel.SetActive(true);
            }

            yield return FadeOverlay(1f, 0f, fadeDurationSeconds);
            gameObject.SetActive(false);
            isSleeping = false;
        }

        private IEnumerator FadeOverlay(float from, float to, float duration)
        {
            if (fadeOverlay == null)
            {
                yield break;
            }

            fadeOverlay.gameObject.SetActive(true);
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = duration <= 0f ? 1f : Mathf.Clamp01(elapsed / duration);
                Color color = fadeOverlay.color;
                color.a = Mathf.Lerp(from, to, t);
                fadeOverlay.color = color;
                yield return null;
            }

            Color final = fadeOverlay.color;
            final.a = to;
            fadeOverlay.color = final;
            if (to <= 0.001f)
            {
                fadeOverlay.gameObject.SetActive(false);
            }
        }

        private void BindButtons()
        {
            if (sleepButton != null)
            {
                sleepButton.onClick.RemoveListener(OnSleepButtonPressed);
                sleepButton.onClick.AddListener(OnSleepButtonPressed);
                TMP_Text buttonText = sleepButton.GetComponentInChildren<TMP_Text>();
                if (buttonText != null)
                {
                    buttonText.text = sleepButtonLabel;
                }
            }

            if (closeButton != null)
            {
                closeButton.onClick.RemoveListener(Hide);
                closeButton.onClick.AddListener(Hide);
            }
        }

        private void SetStatusText(string value)
        {
            if (statusText != null)
            {
                statusText.text = value;
            }
        }

        private void LoadHouseData()
        {
            TextAsset dataAsset = Resources.Load<TextAsset>(houseDataResourcePath);
            if (dataAsset == null)
            {
                return;
            }

            string[] lines = dataAsset.text.Split('\n');
            if (lines.Length < 2)
            {
                return;
            }

            string[] headers = lines[0].Trim().Split(',');
            string[] values = lines[1].Trim().Split(',');
            int hpIndex = FindHeaderIndex(headers, "hp_restore_percent");
            int staminaIndex = FindHeaderIndex(headers, "stamina_restore_percent");

            if (hpIndex >= 0 && hpIndex < values.Length && float.TryParse(values[hpIndex], out float hp))
            {
                hpRestorePercent = Mathf.Clamp01(hp / 100f);
            }

            if (staminaIndex >= 0 && staminaIndex < values.Length && float.TryParse(values[staminaIndex], out float stamina))
            {
                staminaRestorePercent = Mathf.Clamp01(stamina / 100f);
            }
        }

        private static int FindHeaderIndex(string[] headers, string name)
        {
            for (int i = 0; i < headers.Length; i++)
            {
                if (string.Equals(headers[i].Trim(), name, System.StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }

        private void EnsureFadeOverlay()
        {
            if (fadeOverlay != null)
            {
                return;
            }

            GameObject overlayObject = new GameObject("SleepFadeOverlay");
            overlayObject.transform.SetParent(transform.root, false);
            Canvas canvas = overlayObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue;
            overlayObject.AddComponent<CanvasScaler>();
            overlayObject.AddComponent<GraphicRaycaster>();

            GameObject imageObject = new GameObject("FadeImage");
            imageObject.transform.SetParent(overlayObject.transform, false);
            fadeOverlay = imageObject.AddComponent<Image>();
            RectTransform rect = fadeOverlay.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Color color = fadeColor;
            color.a = 0f;
            fadeOverlay.color = color;
            overlayObject.SetActive(false);
        }
    }
}
