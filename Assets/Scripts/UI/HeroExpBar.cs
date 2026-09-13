using System;
using FantasyMerchant.Hero;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Bottom-screen hero EXP bar (portrait + Lv + fill). HS7.</summary>
    [DisallowMultipleComponent]
    public sealed class HeroExpBar : MonoBehaviour
    {
        public static HeroExpBar Instance { get; private set; }

        private const string HostObjectName = "__HeroExpBarHost";
        private const int OverlayCanvasSortingOrder = 30490;

        private Canvas rootCanvas;
        private TMP_FontAsset fontAsset;
        private Image portraitImage;
        private TextMeshProUGUI levelLabel;
        private TextMeshProUGUI percentLabel;
        private Image barFillImage;
        private RectTransform expRowRect;
        private float barBaseWidth = -1f;
        private bool systemsSubscribed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!Application.isPlaying || FindFirstObjectByType<HeroExpBar>() != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<HeroExpBar>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            BuildHud();
            RefreshBar();
        }

        private void Start()
        {
            TrySubscribeSystems();
            RefreshBar();
        }

        private void OnDestroy()
        {
            UnsubscribeSystems();
            if (Instance == this)
            {
                Instance = null;
            }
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
                progression.OnExpChanged += HandleHeroExpChanged;
            }

            HeroUnlockStateSystem unlock = HeroUnlockStateSystem.Instance;
            if (unlock != null)
            {
                unlock.OnActiveHeroChanged += HandleActiveHeroChanged;
            }

            if (progression != null || unlock != null)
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
                progression.OnExpChanged -= HandleHeroExpChanged;
            }

            HeroUnlockStateSystem unlock = HeroUnlockStateSystem.Instance;
            if (unlock != null)
            {
                unlock.OnActiveHeroChanged -= HandleActiveHeroChanged;
            }

            systemsSubscribed = false;
        }

        private void HandleHeroExpChanged(string heroId, int totalExp, int level)
        {
            if (IsActiveHero(heroId))
            {
                RefreshBar();
            }
        }

        private void HandleActiveHeroChanged(string heroId)
        {
            RefreshBar();
        }

        private static bool IsActiveHero(string heroId)
        {
            string active = HeroUnlockStateSystem.Instance?.ActiveHeroId ?? HeroProgressionRules.MerchantHeroId;
            return string.Equals(active, heroId?.Trim(), StringComparison.Ordinal);
        }

        private void RefreshBar()
        {
            TrySubscribeSystems();
            string heroId = HeroUnlockStateSystem.Instance?.ActiveHeroId ?? HeroProgressionRules.MerchantHeroId;
            HeroProgressionSystem progression = HeroProgressionSystem.Instance;
            SkillProgressionRules.ExpProgress progress =
                HeroExpBarUiRules.GetActiveHeroProgress(heroId, progression);

            if (portraitImage != null)
            {
                portraitImage.sprite = HeroSwapPortraitSprites.GetPortrait(heroId, HeroExpBarUiRules.PortraitPixels);
            }

            if (levelLabel != null)
            {
                levelLabel.text = HeroExpBarUiRules.FormatLevelLabel(progress.level, progress.maxLevel, progress.isMax);
            }

            if (percentLabel != null)
            {
                percentLabel.text = HeroExpBarUiRules.FormatPercentSuffix(progress.isMax, progress.fill01);
            }

            if (barFillImage != null)
            {
                barFillImage.color = progress.isMax ? HeroExpBarUiRules.BarMaxColor : HeroExpBarUiRules.BarFillColor;
                RuntimeHudFillVisual.ApplyRatio(barFillImage, ref barBaseWidth, progress.fill01);
            }
        }

        private void BuildHud()
        {
            rootCanvas = gameObject.AddComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = OverlayCanvasSortingOrder;
            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            float side = HeroExpBarUiRules.SideInsetPixels;
            float bottom = HeroExpBarUiRules.BottomInsetPixels;
            float rowH = HeroExpBarUiRules.RowHeightPixels;
            float barLeft = side + HeroExpBarUiRules.PortraitPixels + HeroExpBarUiRules.LevelColumnWidthPixels + 8f;
            float barRight = side + HeroExpBarUiRules.PercentColumnWidthPixels + 8f;

            GameObject row = new GameObject("HeroExpRow", typeof(RectTransform));
            row.transform.SetParent(transform, false);
            RectTransform rowRt = row.GetComponent<RectTransform>();
            rowRt.anchorMin = new Vector2(0f, 0f);
            rowRt.anchorMax = new Vector2(1f, 0f);
            rowRt.pivot = new Vector2(0.5f, 0f);
            rowRt.offsetMin = new Vector2(side, bottom);
            rowRt.offsetMax = new Vector2(-side, bottom + rowH);
            expRowRect = rowRt;

            GameObject portraitGo = new GameObject("Portrait", typeof(RectTransform), typeof(Image));
            portraitGo.transform.SetParent(row.transform, false);
            RectTransform portraitRt = portraitGo.GetComponent<RectTransform>();
            portraitRt.anchorMin = new Vector2(0f, 0.5f);
            portraitRt.anchorMax = new Vector2(0f, 0.5f);
            portraitRt.pivot = new Vector2(0f, 0.5f);
            portraitRt.anchoredPosition = new Vector2(4f, 0f);
            portraitRt.sizeDelta = new Vector2(HeroExpBarUiRules.PortraitPixels, HeroExpBarUiRules.PortraitPixels);
            portraitImage = portraitGo.GetComponent<Image>();
            portraitImage.preserveAspect = true;

            GameObject levelGo = new GameObject("Level", typeof(RectTransform), typeof(TextMeshProUGUI));
            levelGo.transform.SetParent(row.transform, false);
            RectTransform levelRt = levelGo.GetComponent<RectTransform>();
            levelRt.anchorMin = new Vector2(0f, 0.5f);
            levelRt.anchorMax = new Vector2(0f, 0.5f);
            levelRt.pivot = new Vector2(0f, 0.5f);
            levelRt.anchoredPosition = new Vector2(HeroExpBarUiRules.PortraitPixels + 6f, 0f);
            levelRt.sizeDelta = new Vector2(HeroExpBarUiRules.LevelColumnWidthPixels, rowH);
            levelLabel = levelGo.GetComponent<TextMeshProUGUI>();
            levelLabel.text = "Lv.1";
            levelLabel.fontSize = 18f;
            levelLabel.fontStyle = FontStyles.Bold;
            levelLabel.alignment = TextAlignmentOptions.MidlineLeft;
            levelLabel.color = new Color(0.95f, 0.92f, 0.78f, 1f);
            if (fontAsset != null)
            {
                levelLabel.font = fontAsset;
            }

            GameObject barBg = new GameObject("BarBg", typeof(RectTransform), typeof(Image));
            barBg.transform.SetParent(row.transform, false);
            RectTransform barBgRt = barBg.GetComponent<RectTransform>();
            barBgRt.anchorMin = new Vector2(0f, 0.5f);
            barBgRt.anchorMax = new Vector2(1f, 0.5f);
            barBgRt.pivot = new Vector2(0.5f, 0.5f);
            barBgRt.offsetMin = new Vector2(barLeft - side, -HeroExpBarUiRules.BarHeightPixels * 0.5f);
            barBgRt.offsetMax = new Vector2(-(barRight - side), HeroExpBarUiRules.BarHeightPixels * 0.5f);
            barBg.GetComponent<Image>().color = new Color(0.2f, 0.22f, 0.28f, 0.92f);

            GameObject barFill = new GameObject("BarFill", typeof(RectTransform), typeof(Image));
            barFill.transform.SetParent(barBg.transform, false);
            RectTransform fillRt = barFill.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;
            barFillImage = barFill.GetComponent<Image>();
            RuntimeHudFillVisual.ConfigureFillImage(barFillImage);
            barBaseWidth = -1f;

            GameObject pctGo = new GameObject("Percent", typeof(RectTransform), typeof(TextMeshProUGUI));
            pctGo.transform.SetParent(row.transform, false);
            RectTransform pctRt = pctGo.GetComponent<RectTransform>();
            pctRt.anchorMin = new Vector2(1f, 0.5f);
            pctRt.anchorMax = new Vector2(1f, 0.5f);
            pctRt.pivot = new Vector2(1f, 0.5f);
            pctRt.anchoredPosition = new Vector2(-4f, 0f);
            pctRt.sizeDelta = new Vector2(HeroExpBarUiRules.PercentColumnWidthPixels, rowH);
            percentLabel = pctGo.GetComponent<TextMeshProUGUI>();
            percentLabel.text = "0%";
            percentLabel.fontSize = 17f;
            percentLabel.fontStyle = FontStyles.Bold;
            percentLabel.alignment = TextAlignmentOptions.MidlineRight;
            percentLabel.color = new Color(0.95f, 0.92f, 0.78f, 1f);
            if (fontAsset != null)
            {
                percentLabel.font = fontAsset;
            }
        }

        private TextMeshProUGUI CreateText(
            Transform parent,
            string text,
            float fontSize,
            FontStyles style,
            TextAlignmentOptions alignment)
        {
            GameObject go = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.fontStyle = style;
            tmp.alignment = alignment;
            tmp.color = new Color(0.12f, 0.12f, 0.16f, 1f);
            if (fontAsset != null)
            {
                tmp.font = fontAsset;
            }

            return tmp;
        }
    }
}
