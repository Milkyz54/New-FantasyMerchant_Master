using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using FantasyMerchant.Core;

namespace FantasyMerchant.UI
{
    public class RaidAlertUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI countdownText;
        [SerializeField] private TextMeshProUGUI victoryText;
        [SerializeField] private Image flashOverlay;
        [SerializeField, Min(0f)] private float flashDuration = 0.2f;
        [SerializeField, Min(1f)] private float transientBannerSeconds = 5f;
        [SerializeField] private bool showRegardlessOfPhase;

        /// <summary>
        /// When true, phase-based hiding (Phase 3 gate) is skipped — e.g. during an active raid warning or battle.
        /// </summary>
        private bool raidPresentationActive;

        private Coroutine warningRoutine;
        private Coroutine transientHideRoutine;
        private static Sprite cachedWhiteSprite;
        // A short warm glow; plain white over the whole screen hurt the eyes.
        private static readonly Color FlashColor = new Color(1f, 0.42f, 0.2f, 0.18f);

        public bool ShouldRemainVisibleRegardlessOfPhase()
        {
            return showRegardlessOfPhase || raidPresentationActive;
        }

        public void SetRaidPresentationActive(bool active)
        {
            raidPresentationActive = active;
            if (!active)
            {
                HandlePhaseChanged(GamePhaseManager.Current);
            }
        }

        private void Awake()
        {
            EnsureDefaultPresentation();
        }

        private void OnEnable()
        {
            EnsureDefaultPresentation();
            GamePhaseManager.OnPhaseChanged += HandlePhaseChanged;
            HandlePhaseChanged(GamePhaseManager.Current);
        }

        private void OnDisable()
        {
            GamePhaseManager.OnPhaseChanged -= HandlePhaseChanged;
        }

        public void ShowWarning(float seconds)
        {
            if (!this)
            {
                return;
            }

            EnsureDefaultPresentation();
            transform.SetAsLastSibling();
            if (countdownText != null)
            {
                countdownText.gameObject.SetActive(true);
            }

            if (warningRoutine != null)
            {
                StopCoroutine(warningRoutine);
            }

            warningRoutine = StartCoroutine(ShowWarningRoutine(seconds));
            Debug.Log($"[RaidAlertUI] Boss raid incoming in {seconds:0}s");
        }

        public void ShowSoftIntroResolved()
        {
            Debug.Log("[RaidAlertUI] Raid warning ended without attack (soft intro mode)");
        }

        public void ShowVictory()
        {
            if (!this)
            {
                return;
            }

            EnsureDefaultPresentation();
            if (countdownText != null)
            {
                countdownText.text = string.Empty;
                countdownText.gameObject.SetActive(false);
            }

            if (victoryText != null)
            {
                victoryText.text = "Victory!";
                victoryText.gameObject.SetActive(true);
            }

            ScheduleHideTransientMessages(transientBannerSeconds);
            Debug.Log("[RaidAlertUI] Raid cleared");
        }

        public void ShowRaidStartFlash()
        {
            EnsureDefaultPresentation();
            if (flashOverlay != null)
            {
                StartCoroutine(FlashOnce());
            }
        }

        private void EnsureDefaultPresentation()
        {
            if (!this)
            {
                return;
            }

            if (flashOverlay != null && countdownText != null && victoryText != null)
            {
                return;
            }

            RectTransform root = transform as RectTransform;
            if (root != null)
            {
                root.anchorMin = Vector2.zero;
                root.anchorMax = Vector2.one;
                root.offsetMin = Vector2.zero;
                root.offsetMax = Vector2.zero;
            }

            if (flashOverlay == null)
            {
                Transform existing = transform.Find("RaidFlashOverlay");
                if (existing != null)
                {
                    flashOverlay = existing.GetComponent<Image>();
                }
            }

            if (flashOverlay == null)
            {
                GameObject flashGo = new GameObject("RaidFlashOverlay", typeof(RectTransform), typeof(Image));
                flashGo.transform.SetParent(transform, false);
                flashGo.transform.SetAsFirstSibling();
                StretchToParent(flashGo.GetComponent<RectTransform>());
                Image img = flashGo.GetComponent<Image>();
                img.sprite = GetWhiteSprite();
                img.color = new Color(1f, 1f, 1f, 0f);
                img.raycastTarget = false;
                flashOverlay = img;
            }

            if (countdownText == null)
            {
                Transform existing = transform.Find("RaidCountdownText");
                if (existing != null)
                {
                    countdownText = existing.GetComponent<TextMeshProUGUI>();
                }
            }

            if (countdownText == null)
            {
                GameObject textGo = new GameObject("RaidCountdownText", typeof(RectTransform));
                textGo.transform.SetParent(transform, false);
                StretchToParent(textGo.GetComponent<RectTransform>());
                TextMeshProUGUI tmp = textGo.AddComponent<TextMeshProUGUI>();
                TryAssignDefaultFont(tmp);
                tmp.fontSize = 48f;
                tmp.color = new Color(1f, 0.92f, 0.2f, 1f);
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.raycastTarget = false;
                tmp.text = string.Empty;
                countdownText = tmp;
            }

            if (victoryText == null)
            {
                Transform existing = transform.Find("RaidVictoryText");
                if (existing != null)
                {
                    victoryText = existing.GetComponent<TextMeshProUGUI>();
                }
            }

            if (victoryText == null)
            {
                GameObject vGo = new GameObject("RaidVictoryText", typeof(RectTransform));
                vGo.transform.SetParent(transform, false);
                RectTransform vrt = vGo.GetComponent<RectTransform>();
                vrt.anchorMin = new Vector2(0.5f, 0.65f);
                vrt.anchorMax = new Vector2(0.5f, 0.65f);
                vrt.pivot = new Vector2(0.5f, 0.5f);
                vrt.sizeDelta = new Vector2(800f, 120f);
                vrt.anchoredPosition = Vector2.zero;
                TextMeshProUGUI vtmp = vGo.AddComponent<TextMeshProUGUI>();
                TryAssignDefaultFont(vtmp);
                vtmp.fontSize = 56f;
                vtmp.color = Color.white;
                vtmp.alignment = TextAlignmentOptions.Center;
                vtmp.raycastTarget = false;
                vtmp.text = string.Empty;
                vGo.SetActive(false);
                victoryText = vtmp;
            }
        }

        private static void StretchToParent(RectTransform rt)
        {
            if (rt == null)
            {
                return;
            }

            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            rt.localScale = Vector3.one;
        }

        private static void TryAssignDefaultFont(TextMeshProUGUI tmp)
        {
            if (tmp == null)
            {
                return;
            }

            TMP_FontAsset font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            if (font != null)
            {
                tmp.font = font;
            }
        }

        private static Sprite GetWhiteSprite()
        {
            if (cachedWhiteSprite != null)
            {
                return cachedWhiteSprite;
            }

            Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.DontSave
            };
            tex.SetPixel(0, 0, Color.white);
            tex.Apply(false, true);
            cachedWhiteSprite = Sprite.Create(tex, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 100f);
            cachedWhiteSprite.name = "RaidAlertUI_WhitePixel";
            return cachedWhiteSprite;
        }

        private IEnumerator ShowWarningRoutine(float seconds)
        {
            float remaining = Mathf.Max(0f, seconds);
            while (remaining > 0f)
            {
                if (!this)
                {
                    yield break;
                }

                if (countdownText != null)
                {
                    countdownText.text = $"Raid incoming in {Mathf.CeilToInt(remaining)}s";
                }

                yield return FlashOnce();
                yield return new WaitForSecondsRealtime(1f);
                remaining -= 1f;
            }

            if (countdownText != null)
            {
                countdownText.text = "Raid active!";
            }

            ScheduleHideTransientMessages(transientBannerSeconds);
        }

        private void ScheduleHideTransientMessages(float seconds)
        {
            if (transientHideRoutine != null)
            {
                StopCoroutine(transientHideRoutine);
            }

            transientHideRoutine = StartCoroutine(HideTransientMessagesRoutine(seconds));
        }

        private IEnumerator HideTransientMessagesRoutine(float seconds)
        {
            yield return new WaitForSecondsRealtime(Mathf.Max(0.1f, seconds));
            if (countdownText != null)
            {
                countdownText.text = string.Empty;
                countdownText.gameObject.SetActive(false);
            }

            if (victoryText != null)
            {
                victoryText.gameObject.SetActive(false);
            }

            transientHideRoutine = null;
        }

        private IEnumerator FlashOnce()
        {
            if (flashOverlay == null)
            {
                yield break;
            }

            flashOverlay.gameObject.SetActive(true);
            Color original = flashOverlay.color;
            flashOverlay.color = new Color(FlashColor.r, FlashColor.g, FlashColor.b, FlashColor.a * ReduceMotion.Light);
            yield return new WaitForSecondsRealtime(flashDuration);
            flashOverlay.color = new Color(original.r, original.g, original.b, 0f);
        }

        private void HandlePhaseChanged(GamePhase phase)
        {
            if (showRegardlessOfPhase || raidPresentationActive)
            {
                return;
            }

            gameObject.SetActive(phase >= GamePhase.Phase3);
        }
    }
}
