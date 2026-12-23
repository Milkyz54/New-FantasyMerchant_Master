using FantasyMerchant.Hero;
using FantasyMerchant.House;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Active hero picker (HR000–HR006) via <see cref="HeroSwapSystem"/> — key J. HS3 UI (separate from dungeon <see cref="HeroSwapPanel"/>).</summary>
    [DisallowMultipleComponent]
    public sealed class HeroActiveSwapPanel : MonoBehaviour
    {
        public static HeroActiveSwapPanel Instance { get; private set; }

        private const string HostObjectName = "__HeroActiveSwapPanelHost";
        private const int OverlayCanvasSortingOrder = short.MaxValue - 18;

        [SerializeField] private KeyCode toggleKey = KeyCode.J;

        private Canvas rootCanvas;
        private TextMeshProUGUI headerText;
        private TextMeshProUGUI statusText;
        private Transform scrollContent;
        private TMP_FontAsset fontAsset;
        private bool panelOpen;

        public bool IsPanelOpen => panelOpen;

        public void OpenPanel()
        {
            SetPanelOpen(true);
        }

        public void ClosePanel()
        {
            SetPanelOpen(false);
        }

        public void RefreshIfOpen()
        {
            if (panelOpen)
            {
                RebuildRows();
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!Application.isPlaying || Object.FindFirstObjectByType<HeroActiveSwapPanel>() != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<HeroActiveSwapPanel>();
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

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            if (OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys)
            {
                return;
            }

            HeroSwapSystem.TickCooldownHud();

            if (panelOpen && Input.GetKeyDown(KeyCode.Escape))
            {
                SetPanelOpen(false);
                return;
            }

            if (!Input.GetKeyDown(toggleKey))
            {
                return;
            }

            if (!panelOpen &&
                !ProgressiveUIGatekeeperPanelOpenBridge.TryOpenOrShowLocked(
                    ProgressiveUIGatekeeperRules.HeroActiveSwapPanelKey))
            {
                return;
            }

            if (DecorationInventoryPanel.IsAnyVisible() ||
                (HouseDecorationSystem.Instance != null && HouseDecorationSystem.Instance.IsDecorationModeActive))
            {
                return;
            }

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
                RebuildRows();
            }
        }

        private void RebuildRows()
        {
            if (scrollContent == null)
            {
                return;
            }

            for (int i = scrollContent.childCount - 1; i >= 0; i--)
            {
                Destroy(scrollContent.GetChild(i).gameObject);
            }

            HeroUnlockStateSystem unlock = HeroUnlockStateSystem.Instance;
            HeroRosterRootJson roster = HeroProgressionDataCatalog.HeroRoster;
            if (unlock == null || roster?.heroes == null)
            {
                SetStatus("Hero systems not ready.");
                if (headerText != null)
                {
                    headerText.text = "Swap Hero (J / H)";
                }

                return;
            }

            int total = 0;
            int unlockedCount = 0;
            for (int i = 0; i < roster.heroes.Length; i++)
            {
                HeroRosterEntryJson e = roster.heroes[i];
                if (e == null || string.IsNullOrWhiteSpace(e.id))
                {
                    continue;
                }

                total++;
                if (unlock.IsUnlocked(e.id))
                {
                    unlockedCount++;
                }
            }

            float cd = HeroSwapCooldownBridge.GetRemainingSeconds();
            if (headerText != null)
            {
                headerText.text = HeroSelectPanelUiRules.FormatHeader(total, unlockedCount, cd);
            }

            if (cd > 0f)
            {
                SetStatus($"Swap cooldown: {HeroSwapCooldownBridge.FormatRemainingMmSs(cd)}");
            }
            else
            {
                SetStatus($"Active: {unlock.ActiveHeroId}");
            }

            for (int i = 0; i < roster.heroes.Length; i++)
            {
                HeroRosterEntryJson entry = roster.heroes[i];
                if (entry == null || string.IsNullOrWhiteSpace(entry.id))
                {
                    continue;
                }

                AddRow(entry, unlock);
            }
        }

        private void AddRow(HeroRosterEntryJson entry, HeroUnlockStateSystem unlock)
        {
            string id = entry.id.Trim();
            bool isActive = string.Equals(unlock.ActiveHeroId, id, System.StringComparison.Ordinal);
            bool isUnlocked = unlock.IsUnlocked(id);
            bool onCooldown = HeroSwapCooldownBridge.IsCooldownActive();

            GameObject row = new GameObject("Row_" + id, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            row.transform.SetParent(scrollContent, false);
            Image bg = row.GetComponent<Image>();
            bg.color = isActive ? new Color(0.88f, 0.96f, 0.92f, 1f) : new Color(1f, 1f, 1f, 0.72f);
            LayoutElement le = row.GetComponent<LayoutElement>();
            le.minHeight = 76f;
            le.preferredHeight = 76f;

            HorizontalLayoutGroup h = row.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(10, 10, 8, 8);
            h.spacing = 10f;
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = false;
            h.childForceExpandHeight = false;

            GameObject portraitGo = new GameObject("Portrait", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            portraitGo.transform.SetParent(row.transform, false);
            LayoutElement portraitLe = portraitGo.GetComponent<LayoutElement>();
            portraitLe.preferredWidth = 56f;
            portraitLe.preferredHeight = 56f;
            portraitLe.minWidth = 56f;
            portraitLe.minHeight = 56f;
            Image portraitImg = portraitGo.GetComponent<Image>();
            portraitImg.sprite = HeroSwapPortraitSprites.GetPortrait(id, 56);
            portraitImg.preserveAspect = true;
            portraitImg.color = isUnlocked ? Color.white : new Color(0.55f, 0.55f, 0.55f, 1f);

            GameObject textWrap = new GameObject("TextWrap", typeof(RectTransform), typeof(LayoutElement));
            textWrap.transform.SetParent(row.transform, false);
            LayoutElement textWrapLe = textWrap.GetComponent<LayoutElement>();
            textWrapLe.flexibleWidth = 1f;
            textWrapLe.minWidth = 120f;
            VerticalLayoutGroup textV = textWrap.AddComponent<VerticalLayoutGroup>();
            textV.spacing = 2f;
            textV.childAlignment = TextAnchor.MiddleLeft;
            textV.childControlWidth = true;
            textV.childControlHeight = true;
            textV.childForceExpandWidth = true;

            int heroLevel = 1;
            HeroProgressionSystem progression = HeroProgressionSystem.Instance;
            if (progression != null)
            {
                heroLevel = progression.GetLevel(id);
            }

            string nameText = isUnlocked
                ? HeroActiveSwapUiRules.FormatHeroNameLine(entry, true)
                : HeroSelectPanelUiRules.FormatLockedNameLine(entry);
            TextMeshProUGUI nameLine = CreateRowLabel(textWrap.transform, "Name", nameText, 22f, FontStyles.Bold);
            nameLine.color = isUnlocked ? Color.black : new Color(0.45f, 0.42f, 0.4f, 1f);

            string subText = isUnlocked
                ? HeroSelectPanelUiRules.FormatUnlockedSubLine(entry, heroLevel)
                : HeroActiveSwapUiRules.FormatHeroSubLine(entry);
            TextMeshProUGUI subLine = CreateRowLabel(textWrap.transform, "Sub", subText, 17f, FontStyles.Normal);
            subLine.color = new Color(0.38f, 0.34f, 0.32f, 1f);

            if (isActive)
            {
                AddRowBadge(row.transform, HeroSelectPanelUiRules.ActiveBadgeLabel, new Color(0.2f, 0.55f, 0.45f, 1f));
            }
            else if (!isUnlocked)
            {
                AddRowButton(
                    row.transform,
                    HeroSelectPanelUiRules.UnlockButtonLabel,
                    new Color(0.75f, 0.73f, 0.78f, 0.85f),
                    true,
                    HeroSelectPanelLockedHintBridge.ShowLockedHeroHint);
            }
            else
            {
                string captured = id;
                AddRowButton(
                    row.transform,
                    "Swap",
                    new Color(0.45f, 0.82f, 0.78f, 1f),
                    !onCooldown,
                    () => OnSelect(captured));
            }
        }

        private TextMeshProUGUI CreateRowLabel(Transform parent, string goName, string text, float fontSize, FontStyles style)
        {
            GameObject go = new GameObject(goName, typeof(RectTransform), typeof(TextMeshProUGUI), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.fontStyle = style;
            tmp.alignment = TextAlignmentOptions.MidlineLeft;
            tmp.enableWordWrapping = false;
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            if (fontAsset != null)
            {
                tmp.font = fontAsset;
            }

            LayoutElement le = go.GetComponent<LayoutElement>();
            le.minHeight = fontSize + 6f;
            le.preferredHeight = fontSize + 6f;
            return tmp;
        }

        private void AddRowBadge(Transform parent, string label, Color textColor)
        {
            GameObject badgeGo = new GameObject("Badge", typeof(RectTransform), typeof(TextMeshProUGUI), typeof(LayoutElement));
            badgeGo.transform.SetParent(parent, false);
            LayoutElement ble = badgeGo.GetComponent<LayoutElement>();
            ble.preferredWidth = 108f;
            ble.minWidth = 108f;
            ble.preferredHeight = 40f;
            TextMeshProUGUI tmp = badgeGo.GetComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = 18f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = textColor;
            if (fontAsset != null)
            {
                tmp.font = fontAsset;
            }
        }

        private Button AddRowButton(Transform parent, string label, Color bgColor, bool interactable, UnityEngine.Events.UnityAction onClick)
        {
            GameObject btnGo = new GameObject("SwapBtn", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            btnGo.transform.SetParent(parent, false);
            LayoutElement ble = btnGo.GetComponent<LayoutElement>();
            ble.preferredWidth = 88f;
            ble.minWidth = 88f;
            ble.preferredHeight = 40f;
            Image btnImg = btnGo.GetComponent<Image>();
            btnImg.color = bgColor;
            Button btn = btnGo.GetComponent<Button>();
            btn.interactable = interactable;
            btn.onClick.AddListener(onClick);

            GameObject btnLabelGo = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            btnLabelGo.transform.SetParent(btnGo.transform, false);
            RectTransform brt = btnLabelGo.GetComponent<RectTransform>();
            brt.anchorMin = Vector2.zero;
            brt.anchorMax = Vector2.one;
            brt.offsetMin = Vector2.zero;
            brt.offsetMax = Vector2.zero;
            TextMeshProUGUI btmp = btnLabelGo.GetComponent<TextMeshProUGUI>();
            btmp.text = label;
            btmp.fontSize = 18f;
            btmp.fontStyle = FontStyles.Bold;
            btmp.alignment = TextAlignmentOptions.Center;
            btmp.color = Color.black;
            if (fontAsset != null)
            {
                btmp.font = fontAsset;
            }

            return btn;
        }

        private void OnSelect(string heroId)
        {
            HeroSwapResult result = HeroSwapSystem.TrySwap(heroId);
            SetStatus(result.message);
            RebuildRows();
        }

        private void SetStatus(string message)
        {
            if (statusText != null)
            {
                statusText.text = message ?? string.Empty;
            }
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
            prt.sizeDelta = new Vector2(480f, 440f);
            panel.GetComponent<Image>().color = new Color(0.92f, 0.95f, 1f, 0.98f);

            GameObject header = new GameObject("Header", typeof(RectTransform), typeof(TextMeshProUGUI));
            header.transform.SetParent(panel.transform, false);
            RectTransform hrt = header.GetComponent<RectTransform>();
            hrt.anchorMin = new Vector2(0f, 1f);
            hrt.anchorMax = new Vector2(1f, 1f);
            hrt.pivot = new Vector2(0.5f, 1f);
            hrt.sizeDelta = new Vector2(0f, 48f);
            hrt.anchoredPosition = Vector2.zero;
            headerText = header.GetComponent<TextMeshProUGUI>();
            headerText.text = "Swap Hero (J / H)";
            headerText.fontSize = 24f;
            headerText.fontStyle = FontStyles.Bold;
            headerText.color = Color.black;
            headerText.alignment = TextAlignmentOptions.MidlineLeft;
            headerText.margin = new Vector4(14f, 0f, 14f, 0f);
            if (fontAsset != null)
            {
                headerText.font = fontAsset;
            }

            GameObject statusGo = new GameObject("Status", typeof(RectTransform), typeof(TextMeshProUGUI));
            statusGo.transform.SetParent(panel.transform, false);
            RectTransform srt = statusGo.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0f, 1f);
            srt.anchorMax = new Vector2(1f, 1f);
            srt.pivot = new Vector2(0.5f, 1f);
            srt.sizeDelta = new Vector2(-16f, 32f);
            srt.anchoredPosition = new Vector2(0f, -56f);
            statusText = statusGo.GetComponent<TextMeshProUGUI>();
            statusText.fontSize = 18f;
            statusText.alignment = TextAlignmentOptions.MidlineLeft;
            statusText.margin = new Vector4(14f, 0f, 14f, 0f);
            statusText.color = new Color(0.3f, 0.28f, 0.26f, 1f);
            if (fontAsset != null)
            {
                statusText.font = fontAsset;
            }

            GameObject scroll = new GameObject("Scroll", typeof(RectTransform), typeof(ScrollRect), typeof(Image));
            scroll.transform.SetParent(panel.transform, false);
            RectTransform scrt = scroll.GetComponent<RectTransform>();
            scrt.anchorMin = new Vector2(0f, 0f);
            scrt.anchorMax = new Vector2(1f, 1f);
            scrt.offsetMin = new Vector2(12f, 12f);
            scrt.offsetMax = new Vector2(-12f, -104f);
            scroll.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.35f);

            GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Mask), typeof(Image));
            viewport.transform.SetParent(scroll.transform, false);
            RectTransform vrt = viewport.GetComponent<RectTransform>();
            vrt.anchorMin = Vector2.zero;
            vrt.anchorMax = Vector2.one;
            vrt.offsetMin = Vector2.zero;
            vrt.offsetMax = Vector2.zero;
            viewport.GetComponent<Image>().color = Color.white;

            GameObject content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(viewport.transform, false);
            scrollContent = content.transform;
            RectTransform crt = content.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0f, 1f);
            crt.anchorMax = new Vector2(1f, 1f);
            crt.pivot = new Vector2(0.5f, 1f);
            crt.sizeDelta = Vector2.zero;                                                        // as wide as the window; the default is 100 wider and cut both ends off
            VerticalLayoutGroup vlg = content.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 8f;
            vlg.padding = new RectOffset(6, 6, 6, 6);
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            ContentSizeFitter csf = content.GetComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect sr = scroll.GetComponent<ScrollRect>();
            sr.viewport = vrt;
            sr.content = crt;
            sr.horizontal = false;
            sr.vertical = true;
        }
    }
}
