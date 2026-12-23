using System;
using System.Collections.Generic;
using FantasyMerchant.Core;
using FantasyMerchant.Hero;
using FantasyMerchant.House;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Runtime dungeon-hero picker: open via the on-screen Swap Hero button. The H key was removed
    /// on 2026-12-06; the progression hero panel is J only.
    /// Uses <see cref="HeroRosterSystem.SetActiveDungeonHero"/> (day cooldown + stamina) without modifying roster code.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HeroSwapPanel : MonoBehaviour
    {
        public static HeroSwapPanel Instance { get; private set; }

        private const string HostObjectName = "__HeroSwapPanelHost";
        private const int OverlayCanvasSortingOrder = short.MaxValue - 16;
        private const float PanelHeaderHeight = 76f;
        private const float PanelFooterHeight = 116f;
        private const float PanelSideInset = 16f;

        private static readonly Color PastelPanel = new Color(0.92f, 0.95f, 1f, 1f);
        private static readonly Color PastelHeader = new Color(0.82f, 0.88f, 1f, 1f);
        private static readonly Color OutlineBrown = new Color(0.32f, 0.22f, 0.18f, 1f);
        private static readonly Color ActionTeal = new Color(0.45f, 0.82f, 0.78f, 1f);
        private static readonly Color ActionMuted = new Color(0.78f, 0.76f, 0.82f, 0.72f);
        private static readonly Color OpenButtonBg = new Color(0.55f, 0.72f, 0.95f, 1f);


        private Canvas rootCanvas;
        private Canvas openButtonCanvas;
        private TextMeshProUGUI cooldownFooterText;
        private TextMeshProUGUI statusText;
        private Transform scrollContent;
        private TMP_FontAsset fontAsset;
        private bool panelOpen;
        private HeroRosterSystem subscribedRoster;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (UnityEngine.Object.FindFirstObjectByType<HeroSwapPanel>() != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<HeroSwapPanel>();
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
            ResolveFont();
            BuildOpenButton();
            BuildPanel();
            SetPanelOpen(false);
        }

        private void OnDestroy()
        {
            UnsubscribeRoster();
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void OnEnable()
        {
            TrySubscribeRoster();
        }

        private void Update()
        {
            if (OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys)
            {
                return;
            }

            if (panelOpen && Input.GetKeyDown(KeyCode.Escape))
            {
                SetPanelOpen(false);
                return;
            }

            // H used to open the progression hero panel from here. Owner decision 2026-12-06:
            // one key for one panel, and J keeps it. H also reached the panel without asking
            // ProgressiveUIGatekeeper, so on day 1 it opened a panel J correctly refused.
            // The gate now lives in HeroSwapUnifiedOpenBridge, which covers the Swap Hero button too.
        }

        public void TogglePanel()
        {
            SetPanelOpen(!panelOpen);
        }

        public void OpenPanel()
        {
            SetPanelOpen(true);
        }

        public void ClosePanel()
        {
            SetPanelOpen(false);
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
                RebuildHeroRows();
            }
        }

        private static HeroRosterSystem ResolveRoster()
        {
            return UnityEngine.Object.FindFirstObjectByType<HeroRosterSystem>();
        }

        private void TrySubscribeRoster()
        {
            HeroRosterSystem roster = ResolveRoster();
            if (roster == subscribedRoster)
            {
                return;
            }

            UnsubscribeRoster();
            subscribedRoster = roster;
            if (subscribedRoster != null)
            {
                subscribedRoster.OnDungeonHeroChanged += HandleDungeonHeroChanged;
            }
        }

        private void UnsubscribeRoster()
        {
            if (subscribedRoster != null)
            {
                subscribedRoster.OnDungeonHeroChanged -= HandleDungeonHeroChanged;
                subscribedRoster = null;
            }
        }

        private void HandleDungeonHeroChanged(string _)
        {
            if (panelOpen)
            {
                RebuildHeroRows();
            }
        }

        private void RebuildHeroRows()
        {
            if (scrollContent == null)
            {
                return;
            }

            while (scrollContent.childCount > 0)
            {
                DestroyImmediate(scrollContent.GetChild(0).gameObject);
            }

            TrySubscribeRoster();
            HeroRosterSystem roster = subscribedRoster;
            if (cooldownFooterText != null)
            {
                cooldownFooterText.text = HeroSwapUiRules.FormatCooldownMessage(roster);
            }

            if (roster == null)
            {
                SetStatus("Hero roster not ready.");
                AddPlaceholderRow("No hero roster.");
                return;
            }

            IReadOnlyList<HeroInstanceState> heroes = roster.Heroes;
            if (heroes == null || heroes.Count == 0)
            {
                SetStatus(string.Empty);
                AddPlaceholderRow("No heroes in roster.");
                return;
            }

            var rows = new List<HeroInstanceState>(heroes.Count);
            for (int i = 0; i < heroes.Count; i++)
            {
                if (heroes[i] != null && !string.IsNullOrWhiteSpace(heroes[i].heroId))
                {
                    rows.Add(heroes[i]);
                }
            }

            rows.Sort((a, b) => string.Compare(a.heroId, b.heroId, StringComparison.OrdinalIgnoreCase));
            for (int i = 0; i < rows.Count; i++)
            {
                AddHeroRow(roster, rows[i]);
            }

            string activeLabel = HeroSwapUiRules.FormatHeroDisplayName(roster.ActiveDungeonHeroId);
            SetStatus($"Active: {activeLabel}");
        }

        private void AddPlaceholderRow(string message)
        {
            GameObject row = CreateChild(scrollContent.gameObject, "Placeholder", true);
            LayoutElement le = row.AddComponent<LayoutElement>();
            le.minHeight = 48f;
            TextMeshProUGUI tmp = CreateTmp(row.transform, "Msg", message, 24, TextAlignmentOptions.MidlineLeft);
            tmp.raycastTarget = false;
        }

        private void AddHeroRow(HeroRosterSystem roster, HeroInstanceState hero)
        {
            string id = hero.heroId.Trim();
            bool isActive = HeroSwapUiRules.IsActiveDungeonHero(roster, id);
            bool canSelect = HeroSwapUiRules.CanAttemptSwitch(roster, id);

            GameObject row = CreateChild(scrollContent.gameObject, "Row_" + id, true);
            LayoutElement rowLe = row.AddComponent<LayoutElement>();
            rowLe.minHeight = 88f;
            rowLe.preferredHeight = 88f;
            Image rowBg = row.AddComponent<Image>();
            rowBg.color = isActive
                ? new Color(0.88f, 0.96f, 0.92f, 1f)
                : new Color(1f, 1f, 1f, 0.55f);

            HorizontalLayoutGroup h = row.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(10, 10, 8, 8);
            h.spacing = 12f;
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childForceExpandHeight = false;
            h.childForceExpandWidth = false;
            h.childControlWidth = true;
            h.childControlHeight = false;

            GameObject iconGo = CreateChild(row, "Portrait", true);
            LayoutElement ile = iconGo.AddComponent<LayoutElement>();
            ile.preferredWidth = 56f;
            ile.preferredHeight = 56f;
            Image iconImg = iconGo.AddComponent<Image>();
            iconImg.sprite = HeroSwapPortraitSprites.GetPortrait(id, 56);
            iconImg.preserveAspect = true;
            Outline io = iconGo.AddComponent<Outline>();
            io.effectColor = OutlineBrown;
            io.effectDistance = new Vector2(2f, -2f);

            GameObject textWrap = CreateChild(row, "Text", true);
            LayoutElement tle = textWrap.AddComponent<LayoutElement>();
            tle.flexibleWidth = 1f;
            VerticalLayoutGroup tv = textWrap.AddComponent<VerticalLayoutGroup>();
            tv.spacing = 2f;
            tv.childAlignment = TextAnchor.MiddleLeft;
            tv.childControlHeight = true;
            tv.childControlWidth = true;
            tv.childForceExpandWidth = true;

            string displayName = HeroSwapUiRules.FormatHeroDisplayName(id);
            TextMeshProUGUI nameLine = CreateTmp(textWrap.transform, "Name", displayName, 24, TextAlignmentOptions.MidlineLeft);
            nameLine.fontStyle = FontStyles.Bold;
            nameLine.raycastTarget = false;
            LayoutElement nle = nameLine.gameObject.AddComponent<LayoutElement>();
            nle.minHeight = 28f;
            nle.preferredHeight = 28f;

            string sub = $"Grade {hero.grade}  ·  {hero.specialization}";
            if (hero.assignedToCityDefense)
            {
                sub += "  ·  City defense (" + HeroManagementPanel.CityDefenseNotWiredNote + ")"; // V9 R6 A1
            }

            TextMeshProUGUI subLine = CreateTmp(textWrap.transform, "Sub", sub, 18, TextAlignmentOptions.MidlineLeft);
            subLine.color = new Color(0.38f, 0.34f, 0.32f, 1f);
            subLine.enableWordWrapping = false;
            subLine.overflowMode = TextOverflowModes.Ellipsis;
            subLine.raycastTarget = false;
            LayoutElement sle2 = subLine.gameObject.AddComponent<LayoutElement>();
            sle2.minHeight = 22f;
            sle2.preferredHeight = 22f;

            GameObject btnCol = CreateChild(row, "ActionCol", true);
            LayoutElement ble = btnCol.AddComponent<LayoutElement>();
            ble.preferredWidth = 96f;
            ble.minWidth = 96f;
            if (isActive)
            {
                TextMeshProUGUI badge = CreateTmp(btnCol.transform, "InUseBadge", "In use", 18, TextAlignmentOptions.Midline);
                badge.color = new Color(0.2f, 0.55f, 0.45f, 1f);
                badge.raycastTarget = false;
                LayoutElement ble2 = badge.gameObject.AddComponent<LayoutElement>();
                ble2.preferredWidth = 88f;
                ble2.preferredHeight = 36f;
            }
            else
            {
                string idCaptured = id;
                Button selectBtn = CreateButton(btnCol.transform, "Select", "Select", 20, ActionTeal, () => OnSelectHero(idCaptured));
                selectBtn.interactable = canSelect;
                LayoutElement sle = selectBtn.gameObject.AddComponent<LayoutElement>();
                sle.preferredWidth = 100f;
                sle.preferredHeight = 40f;
            }
        }

        private void OnSelectHero(string heroId)
        {
            TrySubscribeRoster();
            HeroRosterSystem roster = subscribedRoster;
            if (roster == null)
            {
                SetStatus("Hero roster not ready.");
                return;
            }

            if (!HeroSwapUiRules.CanAttemptSwitch(roster, heroId))
            {
                if (HeroSwapUiRules.IsActiveDungeonHero(roster, heroId))
                {
                    SetStatus($"{heroId} is already active.");
                }
                else
                {
                    SetStatus(HeroSwapUiRules.FormatCooldownMessage(roster));
                }

                RebuildHeroRows();
                return;
            }

            bool ok = roster.SetActiveDungeonHero(heroId);
            if (ok)
            {
                SetStatus($"Dungeon hero set: {heroId}");
                Debug.Log($"[HeroSwapPanel] Selected dungeon hero: {heroId}");
                RebuildHeroRows();
                return;
            }

            int cd = roster.GetRemainingSwitchCooldownDays();
            if (cd > 0)
            {
                SetStatus($"Switch cooldown: {cd} day(s) remaining.");
            }
            else
            {
                SetStatus($"Could not switch to {heroId} (stamina or city strike?).");
            }

            RebuildHeroRows();
        }

        private void SetStatus(string message)
        {
            if (statusText != null)
            {
                statusText.text = string.IsNullOrWhiteSpace(message) ? string.Empty : message.Trim();
            }
        }

        private void ResolveFont()
        {
            fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        }

        private void BuildOpenButton()
        {
            GameObject openHost = CreateChild(gameObject, "OpenButtonCanvas", true);
            openButtonCanvas = openHost.AddComponent<Canvas>();
            openButtonCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            openButtonCanvas.sortingOrder = OverlayCanvasSortingOrder - 1;
            openHost.AddComponent<GraphicRaycaster>();

            CanvasScaler scaler = openHost.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            Button openBtn = CreateButton(openHost.transform, "OpenHeroSwap", "Swap Hero", 20, OpenButtonBg,
                () => HeroSwapUnifiedOpenBridge.TryOpenProgressionHeroPanel());
            RectTransform ort = openBtn.GetComponent<RectTransform>();
            ort.anchorMin = new Vector2(0f, 0f);
            ort.anchorMax = new Vector2(0f, 0f);
            ort.pivot = new Vector2(0f, 0f);
            ort.sizeDelta = new Vector2(140f, 44f);
            ort.anchoredPosition = new Vector2(20f, 20f);
        }

        private void BuildPanel()
        {
            rootCanvas = gameObject.AddComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = OverlayCanvasSortingOrder;
            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            gameObject.AddComponent<GraphicRaycaster>();

            GameObject dim = CreateChild(gameObject, "Dim", true);
            StretchFull(dim.GetComponent<RectTransform>());
            Image dimImg = dim.AddComponent<Image>();
            dimImg.color = new Color(0.1f, 0.12f, 0.18f, 0.45f);
            Button dimBtn = dim.AddComponent<Button>();
            dimBtn.onClick.AddListener(ClosePanel);

            GameObject panel = CreateChild(gameObject, "Panel", true);
            RectTransform prt = panel.GetComponent<RectTransform>();
            prt.anchorMin = new Vector2(0.5f, 0.5f);
            prt.anchorMax = new Vector2(0.5f, 0.5f);
            prt.pivot = new Vector2(0.5f, 0.5f);
            prt.sizeDelta = new Vector2(680f, 560f);
            Image panelBg = panel.AddComponent<Image>();
            panelBg.color = PastelPanel;
            Outline outline = panel.AddComponent<Outline>();
            outline.effectColor = OutlineBrown;
            outline.effectDistance = new Vector2(4f, -4f);

            GameObject header = CreateChild(panel, "Header", true);
            RectTransform hr = header.GetComponent<RectTransform>();
            hr.anchorMin = new Vector2(0f, 1f);
            hr.anchorMax = new Vector2(1f, 1f);
            hr.pivot = new Vector2(0.5f, 1f);
            hr.sizeDelta = new Vector2(0f, PanelHeaderHeight);
            Image hBg = header.AddComponent<Image>();
            hBg.color = PastelHeader;
            hBg.raycastTarget = true;

            TextMeshProUGUI title = CreateTmp(header.transform, "Title", "Choose Dungeon Hero", 28, TextAlignmentOptions.MidlineLeft);
            RectTransform trt = title.rectTransform;
            trt.anchorMin = new Vector2(0f, 0f);
            trt.anchorMax = new Vector2(0.78f, 1f);
            trt.offsetMin = new Vector2(20f, 8f);
            trt.offsetMax = new Vector2(-8f, -8f);

            Button closeBtn = CreateButton(header.transform, "CloseBtn", "X", 28, ActionMuted, ClosePanel);
            RectTransform crt = closeBtn.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(1f, 0.5f);
            crt.anchorMax = new Vector2(1f, 0.5f);
            crt.pivot = new Vector2(1f, 0.5f);
            crt.sizeDelta = new Vector2(56f, 48f);
            crt.anchoredPosition = new Vector2(-12f, 0f);

            GameObject scrollGo = CreateChild(panel, "Scroll", true);
            RectTransform srt = scrollGo.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0f, 0f);
            srt.anchorMax = new Vector2(1f, 1f);
            float scrollBottom = PanelFooterHeight + 10f;
            float scrollTop = PanelHeaderHeight + 10f;
            srt.offsetMin = new Vector2(PanelSideInset, scrollBottom);
            srt.offsetMax = new Vector2(-PanelSideInset, -scrollTop);
            ScrollRect sr = scrollGo.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            Image scrollBg = scrollGo.AddComponent<Image>();
            scrollBg.color = new Color(1f, 1f, 1f, 0.25f);

            GameObject viewport = CreateChild(scrollGo, "Viewport", true);
            StretchFull(viewport.GetComponent<RectTransform>());
            viewport.AddComponent<RectMask2D>();
            viewport.AddComponent<Image>().color = Color.white;
            sr.viewport = viewport.GetComponent<RectTransform>();

            GameObject content = CreateChild(viewport, "Content", true);
            RectTransform crt2 = content.GetComponent<RectTransform>();
            crt2.anchorMin = new Vector2(0f, 1f);
            crt2.anchorMax = new Vector2(1f, 1f);
            crt2.pivot = new Vector2(0.5f, 1f);
            crt2.sizeDelta = Vector2.zero;                                                       // as wide as the window; the default is 100 wider and cut both ends off
            VerticalLayoutGroup vlg = content.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 8f;
            vlg.padding = new RectOffset(6, 6, 6, 6);
            vlg.childControlHeight = true;
            vlg.childControlWidth = true;
            vlg.childForceExpandWidth = true;
            ContentSizeFitter csf = content.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.content = crt2;
            scrollContent = content.transform;

            GameObject footer = CreateChild(panel, "Footer", true);
            RectTransform frt = footer.GetComponent<RectTransform>();
            frt.anchorMin = new Vector2(0f, 0f);
            frt.anchorMax = new Vector2(1f, 0f);
            frt.pivot = new Vector2(0.5f, 0f);
            frt.sizeDelta = new Vector2(0f, PanelFooterHeight);
            Image fBg = footer.AddComponent<Image>();
            fBg.color = PastelHeader;

            VerticalLayoutGroup fVlg = footer.AddComponent<VerticalLayoutGroup>();
            fVlg.padding = new RectOffset(20, 20, 12, 12);
            fVlg.spacing = 6f;
            fVlg.childAlignment = TextAnchor.UpperLeft;
            fVlg.childControlHeight = true;
            fVlg.childControlWidth = true;
            fVlg.childForceExpandHeight = false;
            fVlg.childForceExpandWidth = true;

            cooldownFooterText = CreateTmp(footer.transform, "Cooldown", string.Empty, 22, TextAlignmentOptions.MidlineLeft);
            cooldownFooterText.enableWordWrapping = false;
            LayoutElement cLe = cooldownFooterText.gameObject.AddComponent<LayoutElement>();
            cLe.preferredHeight = 28f;

            statusText = CreateTmp(footer.transform, "Status", string.Empty, 18, TextAlignmentOptions.MidlineLeft);
            statusText.color = new Color(0.35f, 0.3f, 0.28f, 1f);
            statusText.enableWordWrapping = false;
            statusText.overflowMode = TextOverflowModes.Ellipsis;
            LayoutElement sLe = statusText.gameObject.AddComponent<LayoutElement>();
            sLe.preferredHeight = 24f;
        }

        private static GameObject CreateChild(GameObject parent, string name, bool hasRect)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            if (hasRect)
            {
                go.AddComponent<RectTransform>();
            }

            return go;
        }

        private static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private TextMeshProUGUI CreateTmp(Transform parent, string name, string text, float fontSize, TextAlignmentOptions align)
        {
            GameObject go = CreateChild(parent.gameObject, name, true);
            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = align;
            tmp.fontStyle = FontStyles.Bold;
            tmp.enableAutoSizing = false;
            if (fontAsset != null)
            {
                tmp.font = fontAsset;
            }

            tmp.color = new Color(0.22f, 0.2f, 0.24f, 1f);
            tmp.raycastTarget = false;
            Material matInstance = new Material(tmp.fontSharedMaterial);
            tmp.fontSharedMaterial = matInstance;
            matInstance.SetFloat(TMPro.ShaderUtilities.ID_OutlineWidth, 0.16f);
            matInstance.SetColor(TMPro.ShaderUtilities.ID_OutlineColor, OutlineBrown);
            return tmp;
        }

        private Button CreateButton(Transform parent, string name, string label, float fontSize, Color bg, Action onClick)
        {
            GameObject go = CreateChild(parent.gameObject, name, true);
            Image img = go.AddComponent<Image>();
            img.color = bg;
            img.raycastTarget = true;
            Outline o = go.AddComponent<Outline>();
            o.effectColor = OutlineBrown;
            o.effectDistance = new Vector2(2f, -2f);
            Button btn = go.AddComponent<Button>();
            btn.onClick.AddListener(() => onClick?.Invoke());
            GameObject txtGo = CreateChild(go, "Label", true);
            StretchFull(txtGo.GetComponent<RectTransform>());
            TextMeshProUGUI tmp = txtGo.AddComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = fontSize;
            tmp.alignment = TextAlignmentOptions.Midline;
            tmp.fontStyle = FontStyles.Bold;
            if (fontAsset != null)
            {
                tmp.font = fontAsset;
            }

            tmp.color = OutlineBrown;
            tmp.raycastTarget = false;
            return btn;
        }
    }
}
