using System.Collections.Generic;
using FantasyMerchant.Hero;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-A-ENTRY — pick active hero before entering Main (uses <see cref="HeroUnlockStateSystem"/>).</summary>
    [DisallowMultipleComponent]
    public sealed class OnboardingHeroCreateModal : MonoBehaviour
    {
        private const string HostObjectName = "__OnboardingHeroCreateModalHost";
        private const int OverlaySortingOrder = 32110;

        private static OnboardingHeroCreateModal s_instance;

        private Canvas rootCanvas;
        private RectTransform panelRt;
        private Transform heroListParent;
        private Button confirmButton;
        private string selectedHeroId = HeroProgressionRules.MerchantHeroId;

        public static bool IsVisible =>
            s_instance != null && s_instance.panelRt != null && s_instance.panelRt.gameObject.activeSelf;

        public static void Show()
        {
            if (!Application.isPlaying || !OnboardingSaveBridge.ShouldShowEntryHeroCreate())
            {
                return;
            }

            EnsureInstance();
            s_instance.Present();
        }

        public static void Hide()
        {
            s_instance?.HideImmediate();
        }

        private static void EnsureInstance()
        {
            if (s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<OnboardingHeroCreateModal>();
        }

        private void Awake()
        {
            if (s_instance != null && s_instance != this)
            {
                Destroy(gameObject);
                return;
            }

            s_instance = this;
            DontDestroyOnLoad(gameObject);
            BuildUi();
            HideImmediate();
        }

        private void OnDestroy()
        {
            if (s_instance == this)
            {
                s_instance = null;
            }
        }

        private void BuildUi()
        {
            Font uiFont = Font.CreateDynamicFontFromOSFont("Arial", 20)
                ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            GameObject canvasGo = new GameObject("HeroCreateCanvas");
            canvasGo.transform.SetParent(transform, false);
            rootCanvas = canvasGo.AddComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = OverlaySortingOrder;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasGo.AddComponent<GraphicRaycaster>();

            GameObject dimGo = new GameObject("Dimmer");
            dimGo.transform.SetParent(canvasGo.transform, false);
            RectTransform dimRt = dimGo.AddComponent<RectTransform>();
            dimRt.anchorMin = Vector2.zero;
            dimRt.anchorMax = Vector2.one;
            dimRt.offsetMin = Vector2.zero;
            dimRt.offsetMax = Vector2.zero;
            Image dimImg = dimGo.AddComponent<Image>();
            dimImg.color = new Color(0.055f, 0.035f, 0.04f, 1f);
            dimImg.raycastTarget = true;

            GameObject panelGo = new GameObject("Panel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            panelRt = panelGo.AddComponent<RectTransform>();
            panelRt.anchorMin = panelRt.anchorMax = new Vector2(0.5f, 0.5f);
            panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.sizeDelta = new Vector2(640f, 480f);
            Image panelBg = panelGo.AddComponent<Image>();
            panelBg.color = new Color(0.13f, 0.085f, 0.07f, 1f);

            CreateStaticLabel(panelGo.transform, uiFont, new Vector2(0f, 190f), new Vector2(580f, 44f), 28, FontStyle.Bold,
                OnboardingEntryCopyRules.HeroCreateTitle);
            CreateStaticLabel(panelGo.transform, uiFont, new Vector2(0f, 130f), new Vector2(580f, 60f), 16, FontStyle.Normal,
                OnboardingEntryCopyRules.HeroCreateBody);

            GameObject listGo = new GameObject("HeroList");
            listGo.transform.SetParent(panelGo.transform, false);
            RectTransform listRt = listGo.AddComponent<RectTransform>();
            listRt.anchorMin = listRt.anchorMax = new Vector2(0.5f, 0.5f);
            listRt.pivot = new Vector2(0.5f, 0.5f);
            listRt.anchoredPosition = new Vector2(0f, -10f);
            listRt.sizeDelta = new Vector2(560f, 200f);
            heroListParent = listGo.transform;

            confirmButton = CreateButton(panelGo.transform, uiFont, new Vector2(0f, -190f));
            Text confirmLabel = confirmButton.GetComponentInChildren<Text>();
            confirmLabel.text = OnboardingEntryCopyRules.HeroCreateConfirmLabel;
            confirmButton.onClick.AddListener(OnConfirmClicked);
        }

        private void Present()
        {
            HeroUnlockStateSystem unlock = HeroUnlockStateSystem.Instance;
            selectedHeroId = unlock != null ? unlock.ActiveHeroId : HeroProgressionRules.MerchantHeroId;
            RebuildHeroList();
            panelRt.gameObject.SetActive(true);
            rootCanvas.enabled = true;
        }

        private void RebuildHeroList()
        {
            for (int i = heroListParent.childCount - 1; i >= 0; i--)
            {
                Destroy(heroListParent.GetChild(i).gameObject);
            }

            Font uiFont = Font.CreateDynamicFontFromOSFont("Arial", 18)
                ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            HeroRosterRootJson roster = HeroProgressionDataCatalog.HeroRoster;
            HeroUnlockStateSystem unlock = HeroUnlockStateSystem.Instance;
            if (roster?.heroes == null || unlock == null)
            {
                return;
            }

            float y = 80f;
            for (int i = 0; i < roster.heroes.Length; i++)
            {
                HeroRosterEntryJson entry = roster.heroes[i];
                if (entry == null || string.IsNullOrWhiteSpace(entry.id))
                {
                    continue;
                }

                if (!unlock.IsUnlocked(entry.id))
                {
                    continue;
                }

                string heroId = entry.id.Trim();
                bool isSelected = string.Equals(selectedHeroId, heroId, System.StringComparison.Ordinal);
                CreateHeroRow(heroListParent, uiFont, new Vector2(0f, y), entry, isSelected, heroId);
                y -= 56f;
            }
        }

        private void CreateHeroRow(
            Transform parent,
            Font font,
            Vector2 pos,
            HeroRosterEntryJson entry,
            bool isSelected,
            string heroId)
        {
            GameObject rowGo = new GameObject("HeroRow_" + heroId);
            rowGo.transform.SetParent(parent, false);
            RectTransform rt = rowGo.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(520f, 48f);
            Image bg = rowGo.AddComponent<Image>();
            bg.color = isSelected
                ? new Color(0.62f, 0.37f, 0.14f, 1f)
                : new Color(0.2f, 0.13f, 0.1f, 1f);

            GameObject labelGo = new GameObject("Label");
            labelGo.transform.SetParent(rowGo.transform, false);
            RectTransform labelRt = labelGo.AddComponent<RectTransform>();
            labelRt.anchorMin = Vector2.zero;
            labelRt.anchorMax = Vector2.one;
            labelRt.offsetMin = new Vector2(64f, 0f);
            labelRt.offsetMax = new Vector2(-12f, 0f);
            Text label = labelGo.AddComponent<Text>();
            label.font = font;
            label.fontSize = 18;
            label.alignment = TextAnchor.MiddleLeft;
            label.color = Color.white;
            label.text = HeroActiveSwapUiRules.FormatHeroNameLine(entry, true)
                + "  —  "
                + HeroActiveSwapUiRules.FormatHeroSubLine(entry);

            GameObject portraitGo = new GameObject("Portrait");
            portraitGo.transform.SetParent(rowGo.transform, false);
            RectTransform portraitRt = portraitGo.AddComponent<RectTransform>();
            portraitRt.anchorMin = portraitRt.anchorMax = new Vector2(0f, 0.5f);
            portraitRt.pivot = new Vector2(0.5f, 0.5f);
            portraitRt.anchoredPosition = new Vector2(34f, 0f);
            portraitRt.sizeDelta = new Vector2(44f, 46f);
            Image portrait = portraitGo.AddComponent<Image>();
            portrait.sprite = HeroSwapPortraitSprites.GetPortrait(heroId);
            portrait.preserveAspect = true;
            portrait.raycastTarget = false;

            Button button = rowGo.AddComponent<Button>();
            button.targetGraphic = bg;
            string capturedId = heroId;
            button.onClick.AddListener(() => OnHeroRowClicked(capturedId));
        }

        private void OnHeroRowClicked(string heroId)
        {
            selectedHeroId = heroId;
            RebuildHeroList();
        }

        private void OnConfirmClicked()
        {
            HeroUnlockStateSystem unlock = HeroUnlockStateSystem.Instance;
            if (unlock != null && !string.IsNullOrWhiteSpace(selectedHeroId))
            {
                unlock.SetActiveHero(selectedHeroId);
            }

            OnboardingSaveBridge.MarkEntryHeroCreated();
            HideImmediate();
            OnboardingEntryRuntimeBridge.ShowNextInFlow();
        }

        private void HideImmediate()
        {
            if (panelRt != null)
            {
                panelRt.gameObject.SetActive(false);
            }

            if (rootCanvas != null)
            {
                rootCanvas.enabled = false;
            }
        }

        private static void CreateStaticLabel(
            Transform parent,
            Font font,
            Vector2 pos,
            Vector2 size,
            int fontSize,
            FontStyle style,
            string text)
        {
            GameObject go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            Text label = go.AddComponent<Text>();
            label.font = font;
            label.fontSize = fontSize;
            label.fontStyle = style;
            label.color = Color.white;
            label.alignment = TextAnchor.UpperCenter;
            label.text = text;
        }

        private static Button CreateButton(Transform parent, Font font, Vector2 pos)
        {
            GameObject go = new GameObject("ConfirmButton");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(260f, 48f);
            Image img = go.AddComponent<Image>();
            img.color = new Color(0.74f, 0.42f, 0.13f, 1f);
            Button button = go.AddComponent<Button>();
            button.targetGraphic = img;

            GameObject labelGo = new GameObject("Label");
            labelGo.transform.SetParent(go.transform, false);
            RectTransform labelRt = labelGo.AddComponent<RectTransform>();
            labelRt.anchorMin = Vector2.zero;
            labelRt.anchorMax = Vector2.one;
            labelRt.offsetMin = Vector2.zero;
            labelRt.offsetMax = Vector2.zero;
            Text label = labelGo.AddComponent<Text>();
            label.font = font;
            label.fontSize = 20;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            return button;
        }
    }
}
