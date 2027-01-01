using UnityEngine;
using UnityEngine.UI;
using FantasyMerchant.Core;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-A-ENTRY — Stardew-style title placeholder (full-screen overlay on Main).</summary>
    [DisallowMultipleComponent]
    public sealed class OnboardingTitleScreenModal : MonoBehaviour
    {
        private const string HostObjectName = "__OnboardingTitleScreenModalHost";
        private const int OverlaySortingOrder = 32100;

        private static OnboardingTitleScreenModal s_instance;

        private Canvas rootCanvas;
        private RectTransform rootRt;
        private Button continueButton;
        private Button newGameButton;
        private Button playOldButton;
        private Text hintText;
        private GameObject hintPlate;
        private IntroStoryStage scenery;

        public static bool IsVisible =>
            s_instance != null && s_instance.rootRt != null && s_instance.rootRt.gameObject.activeSelf;

        public static void Show()
        {
            if (!Application.isPlaying || !OnboardingSaveBridge.ShouldShowEntryTitle())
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
            host.AddComponent<OnboardingTitleScreenModal>();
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

            GameObject canvasGo = new GameObject("TitleScreenCanvas");
            canvasGo.transform.SetParent(transform, false);
            rootCanvas = canvasGo.AddComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = OverlaySortingOrder;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasGo.AddComponent<GraphicRaycaster>();

            GameObject bgGo = new GameObject("Background");
            bgGo.transform.SetParent(canvasGo.transform, false);
            rootRt = bgGo.AddComponent<RectTransform>();
            rootRt.anchorMin = Vector2.zero;
            rootRt.anchorMax = Vector2.one;
            rootRt.offsetMin = Vector2.zero;
            rootRt.offsetMax = Vector2.zero;
            Image bgImg = bgGo.AddComponent<Image>();
            bgImg.raycastTarget = true;

            // The valley of the opening story moves behind the buttons, with the name of the game painted over it.
            scenery = IntroStoryStage.Create(transform, OverlaySortingOrder - 1);
            scenery.Show(IntroStoryRules.Title);
            bool painted = IntroStoryStage.Load("logo").Length > 0;
            bgImg.color = painted ? Color.clear : Color.black;
            if (!painted)
            {
                CreateLabel(bgGo.transform, uiFont, new Vector2(0f, 120f), new Vector2(900f, 72f), 48, FontStyle.Bold,
                    OnboardingEntryCopyRules.TitleGameName);
            }

            if (painted) Plate(bgGo.transform, new Vector2(0f, 92f), new Vector2(430f, 46f));
            CreateLabel(bgGo.transform, uiFont, new Vector2(0f, painted ? 92f : 40f), new Vector2(900f, 40f), 30, FontStyle.Italic,
                OnboardingEntryCopyRules.TitleSubtitle);

            continueButton = CreateButton(bgGo.transform, uiFont, new Vector2(0f, -200f));
            Text continueLabel = continueButton.GetComponentInChildren<Text>();
            continueLabel.text = OnboardingEntryCopyRules.TitleContinueLabel;
            continueButton.onClick.AddListener(OnContinueClicked);

            newGameButton = CreateButton(bgGo.transform, uiFont, new Vector2(0f, -200f));
            Text newLabel = newGameButton.GetComponentInChildren<Text>();
            newLabel.text = OnboardingEntryCopyRules.TitleNewGameLabel;
            newGameButton.onClick.AddListener(() => NewGameQuestion.Ask(rootRt, OnNewGameClicked));

            playOldButton = CreateButton(bgGo.transform, uiFont, new Vector2(0f, -276f));
            Text oldLabel = playOldButton.GetComponentInChildren<Text>();
            oldLabel.text = OnboardingEntryCopyRules.TitlePlayOldLabel;
            playOldButton.onClick.AddListener(OnPlayOldClicked);

            if (painted) hintPlate = Plate(bgGo.transform, new Vector2(0f, -346f), new Vector2(270f, 34f));
            hintText = CreateLabel(bgGo.transform, uiFont, new Vector2(0f, -346f), new Vector2(900f, 30f), 20, FontStyle.Normal, string.Empty);

            RectTransform language = PixelUi.At(LanguagePage.Key(bgGo.transform), 0f, 0f, 250f, 56f);
            language.anchorMin = language.anchorMax = language.pivot = Vector2.one;                     // always in sight, whatever shape the screen has
            language.anchoredPosition = new Vector2(-28f, -28f);
        }

        /// <summary>A dark board behind a line of small words, so they can be read on the painted valley.</summary>
        private static GameObject Plate(Transform parent, Vector2 at, Vector2 size)
        {
            Image plate = PixelUi.Frame(parent, "Plate", PixelUi.Skin.Night);
            plate.raycastTarget = false;
            RectTransform rt = plate.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = at;
            rt.sizeDelta = size;
            return plate.gameObject;
        }

        private void Present()
        {
            PhaseUnlockPopup.Hide();
            // ENTRY-T01: first-time players must see New Game button.
            bool newer = NewerGame.Waits, hasOld = !newer && OnboardingEntrySaveSlotBridge.HasAnyLegacyProfile();
            continueButton.gameObject.SetActive(false);
            newGameButton.gameObject.SetActive(true);
            playOldButton.gameObject.SetActive(true);
            playOldButton.interactable = hasOld;
            hintText.text = hasOld ? string.Empty : newer ? SaveNotice.NewerHint : OnboardingEntryCopyRules.TitlePlayOldMissingHint;
            if (hintPlate) hintPlate.SetActive(!hasOld);
            rootRt.gameObject.SetActive(true);
            rootCanvas.enabled = true;
            scenery.gameObject.SetActive(true);
            SaveNotice.ShowIfNeeded(rootRt);
        }

        private void OnContinueClicked()
        {
            OnboardingSaveBridge.MarkEntryTitleSeen();
            HideImmediate();
            OnboardingEntryRuntimeBridge.ShowNextInFlow();
        }

        private void OnNewGameClicked()
        {
            OnboardingNewGameSessionResetBridge.ApplyForNewGame();
            SaveSystem save = Object.FindFirstObjectByType<SaveSystem>(FindObjectsInactive.Include);
            if (save != null)
            {
                OnboardingEntrySaveSlotBridge.PrepareNewGame(save);
            }

            OnboardingSaveBridge.ResetForTests();
            OnboardingCharacterCreateSaveBridge.ResetForTests();
            OnboardingSaveBridge.MarkEntryTitleSeen();
            HideImmediate();
            OnboardingEntryRuntimeBridge.ShowNextInFlow();
        }

        private void OnPlayOldClicked()
        {
            if (NewerGame.Waits) return;
            SaveSystem save = Object.FindFirstObjectByType<SaveSystem>(FindObjectsInactive.Include);
            if (save != null)
            {
                OnboardingEntrySaveSlotBridge.PreparePlayOld(save);
            }

            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            OnboardingSaveBridge.ForceHeroSelectionForSession();
            HideImmediate();
            OnboardingEntryRuntimeBridge.ShowNextInFlow();
        }

        private void HideImmediate()
        {
            if (rootRt != null)
            {
                rootRt.gameObject.SetActive(false);
            }

            if (rootCanvas != null)
            {
                rootCanvas.enabled = false;
            }

            if (scenery != null)
            {
                scenery.gameObject.SetActive(false);
            }
        }

        private static Text CreateLabel(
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
            label.alignment = TextAnchor.MiddleCenter;
            label.text = text;
            return label;
        }

        private static Button CreateButton(Transform parent, Font font, Vector2 pos)
        {
            GameObject go = new GameObject("ContinueButton");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(320f, 60f);
            Image img = go.AddComponent<Image>();
            img.color = new Color(0.85f, 0.72f, 0.35f, 1f);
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
            label.fontSize = 30;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = new Color(0.15f, 0.12f, 0.08f, 1f);
            return button;
        }
    }
}
