using System;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Active hero level + skill EXP bars — opened from hero bag [Details]. HS6b.</summary>
    [DisallowMultipleComponent]
    public sealed class HeroDetailPanel : MonoBehaviour
    {
        public static HeroDetailPanel Instance { get; private set; }

        private const string HostObjectName = "__HeroDetailPanelHost";
        private const int OverlayCanvasSortingOrder = short.MaxValue - 13;

        private Canvas rootCanvas;
        private TMP_FontAsset fontAsset;
        private bool panelOpen;
        private bool systemsSubscribed;
        private TextMeshProUGUI titleText;
        private BarRowWidgets merchantRow;
        private BarRowWidgets heroRow;
        private BarRowWidgets farmingRow;
        private BarRowWidgets fishingRow;

        private struct BarRowWidgets
        {
            public TextMeshProUGUI trackLabel;
            public TextMeshProUGUI levelLabel;
            public TextMeshProUGUI percentLabel;
            public TextMeshProUGUI expLabel;
            public Image fillImage;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!Application.isPlaying || FindFirstObjectByType<HeroDetailPanel>() != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<HeroDetailPanel>();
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
            BuildPanel();
            SetPanelOpen(false);
        }

        private void Start()
        {
            TrySubscribeSystems();
        }

        private void OnDestroy()
        {
            UnsubscribeSystems();
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            if (panelOpen && Input.GetKeyDown(KeyCode.Escape))
            {
                SetPanelOpen(false);
            }
        }

        public bool IsPanelOpen => panelOpen;

        public void RefreshIfOpen()
        {
            if (panelOpen)
            {
                RefreshAll();
            }
        }

        public void Open()
        {
            SetPanelOpen(true);
        }

        public void Close()
        {
            SetPanelOpen(false);
        }

        public void Toggle()
        {
            SetPanelOpen(!panelOpen);
        }

        private void SetPanelOpen(bool open)
        {
            panelOpen = open;
            if (rootCanvas != null)
            {
                rootCanvas.enabled = open;
            }

            if (open)
            {
                TrySubscribeSystems();
                RefreshAll();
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
                progression.OnHeroLevelUp += HandleHeroLevelUp;
            }

            SkillProgressionSystem skills = SkillProgressionSystem.Instance;
            if (skills != null)
            {
                skills.OnSkillExpChanged += HandleSkillExpChanged;
                skills.OnSkillLevelUp += HandleSkillLevelUp;
            }

            HeroUnlockStateSystem unlock = HeroUnlockStateSystem.Instance;
            if (unlock != null)
            {
                unlock.OnActiveHeroChanged += HandleActiveHeroChanged;
            }

            MerchantProgressionSystem merchant = MerchantProgressionSystem.Instance;
            if (merchant != null)
            {
                merchant.OnExpChanged += HandleMerchantExpChanged;
            }

            if (progression != null || skills != null || unlock != null || merchant != null)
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
                progression.OnHeroLevelUp -= HandleHeroLevelUp;
            }

            SkillProgressionSystem skills = SkillProgressionSystem.Instance;
            if (skills != null)
            {
                skills.OnSkillExpChanged -= HandleSkillExpChanged;
                skills.OnSkillLevelUp -= HandleSkillLevelUp;
            }

            HeroUnlockStateSystem unlock = HeroUnlockStateSystem.Instance;
            if (unlock != null)
            {
                unlock.OnActiveHeroChanged -= HandleActiveHeroChanged;
            }

            MerchantProgressionSystem merchant = MerchantProgressionSystem.Instance;
            if (merchant != null)
            {
                merchant.OnExpChanged -= HandleMerchantExpChanged;
            }

            systemsSubscribed = false;
        }

        private void HandleMerchantExpChanged(int totalExp, int level)
        {
            if (panelOpen)
            {
                RefreshAll();
            }
        }

        private void HandleHeroExpChanged(string heroId, int totalExp, int level)
        {
            if (!panelOpen || !IsActiveHero(heroId))
            {
                return;
            }

            RefreshAll();
        }

        private void HandleHeroLevelUp(string heroId, int level)
        {
            HandleHeroExpChanged(heroId, 0, level);
        }

        private void HandleSkillExpChanged(string heroId, SkillTrack track, int totalExp, int level)
        {
            if (!panelOpen || !IsActiveHero(heroId))
            {
                return;
            }

            RefreshAll();
        }

        private void HandleSkillLevelUp(string heroId, SkillTrack track, int level)
        {
            HandleSkillExpChanged(heroId, track, 0, level);
        }

        private void HandleActiveHeroChanged(string heroId)
        {
            if (panelOpen)
            {
                RefreshAll();
            }
        }

        private static bool IsActiveHero(string heroId)
        {
            string active = HeroUnlockStateSystem.Instance?.ActiveHeroId ?? HeroProgressionRules.MerchantHeroId;
            return string.Equals(active, heroId?.Trim(), StringComparison.Ordinal);
        }

        private void RefreshAll()
        {
            string heroId = HeroUnlockStateSystem.Instance?.ActiveHeroId ?? HeroProgressionRules.MerchantHeroId;
            HeroRosterEntryJson entry = FindRosterEntry(heroId);
            string heroName = entry?.name ?? heroId;
            string grade = entry?.grade ?? "—";

            HeroProgressionSystem progression = HeroProgressionSystem.Instance;
            int heroTotalExp = progression != null ? progression.GetTotalExp(heroId) : 0;
            SkillProgressionRules.ExpProgress heroProgress = HeroDetailPanelUiRules.GetHeroProgress(heroTotalExp);

            if (titleText != null)
            {
                titleText.text = HeroDetailPanelUiRules.FormatTitleLine(
                    heroName,
                    heroProgress.level,
                    grade,
                    heroProgress.maxLevel);
            }

            SkillProgressionSystem skills = SkillProgressionSystem.Instance;
            int farmingExp = skills != null ? skills.GetFarmingTotalExp(heroId) : 0;
            int fishingExp = skills != null ? skills.GetFishingTotalExp(heroId) : 0;

            MerchantProgressionSystem merchant = MerchantProgressionSystem.Instance;
            int merchantExp = merchant != null ? merchant.GetTotalExp() : 0;
            ApplyBarRow(
                merchantRow,
                HeroDetailBarKind.MerchantLevel,
                HeroDetailPanelMerchantUiRules.GetMerchantProgress(merchantExp));
            ApplyBarRow(
                heroRow,
                HeroDetailBarKind.HeroLevel,
                heroProgress);
            ApplyBarRow(
                farmingRow,
                HeroDetailBarKind.FarmingSkill,
                HeroDetailPanelUiRules.GetSkillProgress(SkillTrack.Farming, farmingExp));
            ApplyBarRow(
                fishingRow,
                HeroDetailBarKind.FishingSkill,
                HeroDetailPanelUiRules.GetSkillProgress(SkillTrack.Fishing, fishingExp));
        }

        private static void ApplyBarRow(
            BarRowWidgets row,
            HeroDetailBarKind kind,
            SkillProgressionRules.ExpProgress progress)
        {
            if (row.trackLabel != null)
            {
                row.trackLabel.text = HeroDetailPanelUiRules.FormatTrackLabel(kind);
            }

            if (row.levelLabel != null)
            {
                row.levelLabel.text = HeroDetailPanelUiRules.FormatLevelFraction(progress.level, progress.maxLevel);
            }

            if (row.percentLabel != null)
            {
                row.percentLabel.text = HeroDetailPanelUiRules.FormatPercentLabel(progress.isMax, progress.fill01);
            }

            if (row.expLabel != null)
            {
                row.expLabel.text = HeroDetailPanelUiRules.FormatExpLine(
                    kind,
                    progress.isMax,
                    progress.expInLevel,
                    progress.expNeededInLevel);
            }

            if (row.fillImage != null)
            {
                row.fillImage.fillAmount = progress.fill01;
                row.fillImage.color = HeroDetailPanelUiRules.GetBarColor(kind, progress.isMax);
            }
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

        private void BuildPanel()
        {
            rootCanvas = gameObject.AddComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = OverlayCanvasSortingOrder;
            gameObject.AddComponent<GraphicRaycaster>();
            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            GameObject panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(transform, false);
            RectTransform prt = panel.GetComponent<RectTransform>();
            prt.anchorMin = new Vector2(0.5f, 0.5f);
            prt.anchorMax = new Vector2(0.5f, 0.5f);
            prt.sizeDelta = new Vector2(560f, 532f);
            panel.GetComponent<Image>().color = new Color(0.96f, 0.97f, 1f, 0.98f);

            float y = -18f;
            CreateHeader(panel.transform, ref y);
            merchantRow = CreateBarRow(panel.transform, ref y, HeroDetailBarKind.MerchantLevel);
            heroRow = CreateBarRow(panel.transform, ref y, HeroDetailBarKind.HeroLevel);
            farmingRow = CreateBarRow(panel.transform, ref y, HeroDetailBarKind.FarmingSkill);
            fishingRow = CreateBarRow(panel.transform, ref y, HeroDetailBarKind.FishingSkill);

            GameObject hint = new GameObject("Hint", typeof(RectTransform), typeof(TextMeshProUGUI));
            hint.transform.SetParent(panel.transform, false);
            RectTransform hintRt = hint.GetComponent<RectTransform>();
            hintRt.anchorMin = new Vector2(0f, 0f);
            hintRt.anchorMax = new Vector2(1f, 0f);
            hintRt.pivot = new Vector2(0.5f, 0f);
            hintRt.sizeDelta = new Vector2(0f, 28f);
            hintRt.anchoredPosition = new Vector2(0f, 10f);
            TextMeshProUGUI hintTmp = hint.GetComponent<TextMeshProUGUI>();
            hintTmp.text = "Details / ESC to close";
            hintTmp.fontSize = 15f;
            hintTmp.color = new Color(0.35f, 0.32f, 0.38f, 1f);
            hintTmp.alignment = TextAlignmentOptions.MidlineLeft;
            hintTmp.margin = new Vector4(18f, 0f, 18f, 0f);
            ApplyFont(hintTmp);
        }

        private void CreateHeader(Transform panelRoot, ref float y)
        {
            GameObject header = new GameObject("Header", typeof(RectTransform), typeof(TextMeshProUGUI));
            header.transform.SetParent(panelRoot, false);
            RectTransform hrt = header.GetComponent<RectTransform>();
            hrt.anchorMin = new Vector2(0f, 1f);
            hrt.anchorMax = new Vector2(1f, 1f);
            hrt.pivot = new Vector2(0.5f, 1f);
            hrt.anchoredPosition = new Vector2(0f, y);
            hrt.sizeDelta = new Vector2(0f, 72f);
            y -= 78f;

            GameObject titleGo = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI));
            titleGo.transform.SetParent(header.transform, false);
            RectTransform titleRt = titleGo.GetComponent<RectTransform>();
            titleRt.anchorMin = new Vector2(0f, 1f);
            titleRt.anchorMax = new Vector2(1f, 1f);
            titleRt.pivot = new Vector2(0.5f, 1f);
            titleRt.sizeDelta = new Vector2(0f, 30f);
            titleRt.anchoredPosition = new Vector2(0f, -6f);
            TextMeshProUGUI titleTmp = titleGo.GetComponent<TextMeshProUGUI>();
            titleTmp.text = "Character Details";
            titleTmp.fontSize = 22f;
            titleTmp.fontStyle = FontStyles.Bold;
            titleTmp.alignment = TextAlignmentOptions.MidlineLeft;
            titleTmp.margin = new Vector4(18f, 0f, 18f, 0f);
            titleTmp.color = Color.black;
            ApplyFont(titleTmp);

            GameObject subGo = new GameObject("Subtitle", typeof(RectTransform), typeof(TextMeshProUGUI));
            subGo.transform.SetParent(header.transform, false);
            RectTransform subRt = subGo.GetComponent<RectTransform>();
            subRt.anchorMin = new Vector2(0f, 1f);
            subRt.anchorMax = new Vector2(1f, 1f);
            subRt.pivot = new Vector2(0.5f, 1f);
            subRt.sizeDelta = new Vector2(0f, 26f);
            subRt.anchoredPosition = new Vector2(0f, -36f);
            titleText = subGo.GetComponent<TextMeshProUGUI>();
            titleText.fontSize = 18f;
            titleText.alignment = TextAlignmentOptions.MidlineLeft;
            titleText.margin = new Vector4(18f, 0f, 18f, 0f);
            titleText.color = new Color(0.2f, 0.2f, 0.24f, 1f);
            ApplyFont(titleText);

            AddCloseButton(header.transform);
        }

        private void AddCloseButton(Transform headerRoot)
        {
            GameObject btnGo = new GameObject("CloseBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(headerRoot, false);
            RectTransform rt = btnGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.sizeDelta = new Vector2(44f, 40f);
            rt.anchoredPosition = new Vector2(-10f, -8f);
            btnGo.GetComponent<Image>().color = new Color(0.85f, 0.91f, 1f, 1f);
            btnGo.GetComponent<Button>().onClick.AddListener(Close);

            GameObject labelGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelGo.transform.SetParent(btnGo.transform, false);
            RectTransform lrt = labelGo.GetComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;
            TextMeshProUGUI tmp = labelGo.GetComponent<TextMeshProUGUI>();
            tmp.text = "X";
            tmp.fontSize = 26f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.black;
            ApplyFont(tmp);
        }

        private BarRowWidgets CreateBarRow(Transform panelRoot, ref float y, HeroDetailBarKind kind)
        {
            GameObject row = new GameObject(kind + "Row", typeof(RectTransform));
            row.transform.SetParent(panelRoot, false);
            RectTransform rowRt = row.GetComponent<RectTransform>();
            rowRt.anchorMin = new Vector2(0f, 1f);
            rowRt.anchorMax = new Vector2(1f, 1f);
            rowRt.pivot = new Vector2(0.5f, 1f);
            rowRt.anchoredPosition = new Vector2(0f, y);
            rowRt.sizeDelta = new Vector2(0f, 96f);
            y -= 102f;

            GameObject top = new GameObject("Top", typeof(RectTransform));
            top.transform.SetParent(row.transform, false);
            RectTransform topRt = top.GetComponent<RectTransform>();
            topRt.anchorMin = new Vector2(0f, 1f);
            topRt.anchorMax = new Vector2(1f, 1f);
            topRt.pivot = new Vector2(0.5f, 1f);
            topRt.sizeDelta = new Vector2(0f, 24f);
            topRt.anchoredPosition = new Vector2(0f, -4f);

            TextMeshProUGUI trackLabel = CreateText(top.transform, "Track", 17f, TextAlignmentOptions.MidlineLeft, new Vector4(18f, 0f, 0f, 0f));
            TextMeshProUGUI levelLabel = CreateText(top.transform, "Level", 17f, TextAlignmentOptions.MidlineRight, new Vector4(0f, 0f, 18f, 0f));
            RectTransform levelRt = levelLabel.rectTransform;
            levelRt.anchorMin = new Vector2(0f, 0f);
            levelRt.anchorMax = new Vector2(1f, 1f);

            GameObject barBg = new GameObject("BarBg", typeof(RectTransform), typeof(Image));
            barBg.transform.SetParent(row.transform, false);
            RectTransform barBgRt = barBg.GetComponent<RectTransform>();
            barBgRt.anchorMin = new Vector2(0f, 1f);
            barBgRt.anchorMax = new Vector2(1f, 1f);
            barBgRt.pivot = new Vector2(0.5f, 1f);
            barBgRt.sizeDelta = new Vector2(-36f, 18f);
            barBgRt.anchoredPosition = new Vector2(0f, -34f);
            barBg.GetComponent<Image>().color = new Color(0.82f, 0.84f, 0.88f, 1f);

            GameObject barFill = new GameObject("BarFill", typeof(RectTransform), typeof(Image));
            barFill.transform.SetParent(barBg.transform, false);
            RectTransform fillRt = barFill.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;
            Image fillImage = barFill.GetComponent<Image>();
            fillImage.type = Image.Type.Filled;
            fillImage.fillMethod = Image.FillMethod.Horizontal;
            fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
            fillImage.color = HeroDetailPanelUiRules.GetBarColor(kind, false);

            GameObject bottom = new GameObject("Bottom", typeof(RectTransform));
            bottom.transform.SetParent(row.transform, false);
            RectTransform bottomRt = bottom.GetComponent<RectTransform>();
            bottomRt.anchorMin = new Vector2(0f, 1f);
            bottomRt.anchorMax = new Vector2(1f, 1f);
            bottomRt.pivot = new Vector2(0.5f, 1f);
            bottomRt.sizeDelta = new Vector2(0f, 22f);
            bottomRt.anchoredPosition = new Vector2(0f, -58f);

            TextMeshProUGUI percentLabel = CreateText(bottom.transform, "0%", 16f, TextAlignmentOptions.MidlineLeft, new Vector4(18f, 0f, 0f, 0f));
            TextMeshProUGUI expLabel = CreateText(bottom.transform, string.Empty, 15f, TextAlignmentOptions.MidlineRight, new Vector4(0f, 0f, 18f, 0f));
            RectTransform expRt = expLabel.rectTransform;
            expRt.anchorMin = new Vector2(0f, 0f);
            expRt.anchorMax = new Vector2(1f, 1f);

            return new BarRowWidgets
            {
                trackLabel = trackLabel,
                levelLabel = levelLabel,
                percentLabel = percentLabel,
                expLabel = expLabel,
                fillImage = fillImage
            };
        }

        private TextMeshProUGUI CreateText(
            Transform parent,
            string text,
            float fontSize,
            TextAlignmentOptions alignment,
            Vector4 margin)
        {
            GameObject go = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = alignment;
            tmp.margin = margin;
            tmp.color = Color.black;
            ApplyFont(tmp);
            return tmp;
        }

        private void ApplyFont(TextMeshProUGUI tmp)
        {
            if (fontAsset != null && tmp != null)
            {
                tmp.font = fontAsset;
            }
        }
    }
}
