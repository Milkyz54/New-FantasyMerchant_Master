using System;
using System.Collections;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Hero + skill level-up toasts (~2s fade). HS7.</summary>
    [DisallowMultipleComponent]
    public sealed class HeroLevelUpToastBridge : MonoBehaviour
    {
        private const string HostObjectName = "__HeroLevelUpToastBridgeHost";
        private const int OverlayCanvasSortingOrder = 30520;

        private Canvas toastCanvas;
        private CanvasGroup toastGroup;
        private TextMeshProUGUI toastText;
        private TMP_FontAsset fontAsset;
        private Coroutine hideRoutine;
        private bool systemsSubscribed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!Application.isPlaying || FindFirstObjectByType<HeroLevelUpToastBridge>() != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<HeroLevelUpToastBridge>();
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            BuildToastUi();
            HideImmediate();
        }

        private void Start()
        {
            TrySubscribeSystems();
        }

        private void OnDestroy()
        {
            UnsubscribeSystems();
        }

        private void TrySubscribeSystems()
        {
            if (systemsSubscribed)
            {
                return;
            }

            HeroProgressionSystem progression = HeroProgressionSystem.Instance;
            if (progression != null)
            {
                progression.OnHeroLevelUp += HandleHeroLevelUp;
            }

            SkillProgressionSystem skills = SkillProgressionSystem.Instance;
            if (skills != null)
            {
                skills.OnSkillLevelUp += HandleSkillLevelUp;
            }

            MerchantProgressionSystem merchant = MerchantProgressionSystem.Instance;
            if (merchant != null)
            {
                merchant.OnMerchantLevelUp += HandleMerchantLevelUp;
            }

            if (progression != null || skills != null || merchant != null)
            {
                systemsSubscribed = true;
            }
        }

        private void UnsubscribeSystems()
        {
            if (!systemsSubscribed)
            {
                return;
            }

            HeroProgressionSystem progression = HeroProgressionSystem.Instance;
            if (progression != null)
            {
                progression.OnHeroLevelUp -= HandleHeroLevelUp;
            }

            SkillProgressionSystem skills = SkillProgressionSystem.Instance;
            if (skills != null)
            {
                skills.OnSkillLevelUp -= HandleSkillLevelUp;
            }

            MerchantProgressionSystem merchant = MerchantProgressionSystem.Instance;
            if (merchant != null)
            {
                merchant.OnMerchantLevelUp -= HandleMerchantLevelUp;
            }

            systemsSubscribed = false;
        }

        private void HandleMerchantLevelUp(int newLevel)
        {
            int maxLevel = MerchantProgressionRules.GetMaxLevel();
            if (!HeroLevelUpToastUiRules.ShouldShowMerchantLevelUpToast(newLevel, maxLevel))
            {
                return;
            }

            ShowToast(HeroLevelUpToastUiRules.FormatMerchantLevelUp(newLevel));
        }

        private void HandleHeroLevelUp(string heroId, int newLevel)
        {
            if (!IsActiveHero(heroId))
            {
                return;
            }

            HeroProgressionRootJson data = HeroProgressionDataCatalog.HeroProgression;
            int maxLevel = data != null ? Mathf.Max(1, data.maxLevel) : HeroExpBarUiRules.GetActiveHeroProgress(heroId, null).maxLevel;
            if (!HeroLevelUpToastUiRules.ShouldShowHeroLevelUpToast(newLevel, maxLevel))
            {
                return;
            }

            string heroName = heroId;
            HeroRosterEntryJson entry = FindRosterEntry(heroId);
            if (entry != null && !string.IsNullOrWhiteSpace(entry.name))
            {
                heroName = entry.name;
            }

            ShowToast(HeroLevelUpToastUiRules.FormatHeroLevelUp(heroName, newLevel));
        }

        private void HandleSkillLevelUp(string heroId, SkillTrack track, int newLevel)
        {
            if (!IsActiveHero(heroId))
            {
                return;
            }

            if (!HeroLevelUpToastUiRules.ShouldShowSkillLevelUpToast(newLevel, track))
            {
                return;
            }

            string message = track == SkillTrack.Fishing
                ? HeroLevelUpToastUiRules.FormatFishingSkillLevelUp(newLevel)
                : HeroLevelUpToastUiRules.FormatFarmingSkillLevelUp(newLevel);
            ShowToast(message);
        }

        private static bool IsActiveHero(string heroId)
        {
            string active = HeroUnlockStateSystem.Instance?.ActiveHeroId ?? HeroProgressionRules.MerchantHeroId;
            return string.Equals(active, heroId?.Trim(), StringComparison.Ordinal);
        }

        private static HeroRosterEntryJson FindRosterEntry(string heroId)
        {
            HeroRosterRootJson roster = HeroProgressionDataCatalog.HeroRoster;
            if (roster?.heroes == null || string.IsNullOrWhiteSpace(heroId))
            {
                return null;
            }

            for (int i = 0; i < roster.heroes.Length; i++)
            {
                HeroRosterEntryJson entry = roster.heroes[i];
                if (entry != null && string.Equals(entry.id, heroId.Trim(), StringComparison.Ordinal))
                {
                    return entry;
                }
            }

            return null;
        }

        private void ShowToast(string message)
        {
            TrySubscribeSystems();
            if (toastText == null || toastGroup == null)
            {
                return;
            }

            toastText.text = message;
            toastGroup.alpha = 1f;
            if (toastCanvas != null)
            {
                toastCanvas.enabled = true;
            }

            if (hideRoutine != null)
            {
                StopCoroutine(hideRoutine);
            }

            hideRoutine = StartCoroutine(HideAfterDelay());
        }

        private IEnumerator HideAfterDelay()
        {
            float hold = Mathf.Max(0.1f, HeroLevelUpToastUiRules.ToastDurationSeconds - HeroLevelUpToastUiRules.FadeOutSeconds);
            yield return new WaitForSecondsRealtime(hold);

            float fade = Mathf.Max(0.05f, HeroLevelUpToastUiRules.FadeOutSeconds);
            float elapsed = 0f;
            while (elapsed < fade)
            {
                elapsed += Time.unscaledDeltaTime;
                if (toastGroup != null)
                {
                    toastGroup.alpha = 1f - Mathf.Clamp01(elapsed / fade);
                }

                yield return null;
            }

            HideImmediate();
            hideRoutine = null;
        }

        private void HideImmediate()
        {
            if (toastGroup != null)
            {
                toastGroup.alpha = 0f;
            }

            if (toastCanvas != null)
            {
                toastCanvas.enabled = false;
            }
        }

        private void BuildToastUi()
        {
            GameObject canvasGo = new GameObject("ToastCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            canvasGo.transform.SetParent(transform, false);
            toastCanvas = canvasGo.GetComponent<Canvas>();
            toastCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            toastCanvas.sortingOrder = OverlayCanvasSortingOrder;
            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            if (scaler != null)
            {
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);
            }

            GameObject panel = new GameObject("ToastPanel", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            panel.transform.SetParent(canvasGo.transform, false);
            RectTransform panelRt = panel.GetComponent<RectTransform>();
            panelRt.anchorMin = new Vector2(0.5f, 1f);
            panelRt.anchorMax = new Vector2(0.5f, 1f);
            panelRt.pivot = new Vector2(0.5f, 1f);
            panelRt.anchoredPosition = new Vector2(0f, -120f);
            panelRt.sizeDelta = new Vector2(480f, 44f);
            panel.GetComponent<Image>().color = new Color(0.08f, 0.1f, 0.16f, 0.88f);
            toastGroup = panel.GetComponent<CanvasGroup>();

            GameObject textGo = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            textGo.transform.SetParent(panel.transform, false);
            RectTransform textRt = textGo.GetComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = new Vector2(12f, 4f);
            textRt.offsetMax = new Vector2(-12f, -4f);
            toastText = textGo.GetComponent<TextMeshProUGUI>();
            toastText.fontSize = 22f;
            toastText.fontStyle = FontStyles.Bold;
            toastText.alignment = TextAlignmentOptions.Center;
            toastText.color = new Color(1f, 0.94f, 0.62f, 1f);
            if (fontAsset != null)
            {
                toastText.font = fontAsset;
            }
        }
    }
}
