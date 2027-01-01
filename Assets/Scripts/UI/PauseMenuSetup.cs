using System.Collections;
using FantasyMerchant.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(2147483640)]
    public class PauseMenuSetup : MonoBehaviour
    {
        [SerializeField] private KeyCode toggleKey = KeyCode.Escape;
        [SerializeField] private Color overlayColor = new Color(0f, 0f, 0f, 0.7058824f);
        [SerializeField] private Color resumeButtonColor = new Color(0f, 1f, 0f, 0.78431374f);
        [SerializeField] private Color bookButtonColor = new Color(0.9f, 0.68f, 0.2f, 1f);
        [SerializeField] private Color keysButtonColor = new Color(0.55f, 0.36f, 0.62f, 1f);
        [SerializeField] private Color settingsButtonColor = new Color(0.25f, 0.5f, 0.7f, 1f);
        [SerializeField] private Color quitButtonColor = new Color(1f, 0f, 0f, 0.78431374f);
        [SerializeField] private Color buttonTextColor = Color.black;
        [SerializeField] private Color statusTextColor = Color.white;
        [SerializeField] private int fontSize = 30;
        [SerializeField] private Vector2 buttonSize = new Vector2(360f, 72f);
        [SerializeField] private float quitDelaySeconds = 0.35f;
        [SerializeField] private string saveSystemObjectName = nameof(SaveSystem);

        private Canvas menuCanvas;
        private Image overlayImage;
        private Image sheet;
        private Button resumeButton;
        private Button bookButton;
        private Button keysButton;
        private Button settingsButton;
        private Button saveQuitButton;
        private Text statusText;
        private SaveSystem saveSystem;
        private bool isMenuOpen;
        private bool isQuitting;
        private EscapeWatch watch;

        /// <summary>The menu lies open, perhaps with the settings, the recipe book or the shortcut keys on top of it.</summary>
        public static bool IsOpen => instance != null && instance.isMenuOpen;
        private static PauseMenuSetup instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsurePauseMenuRuntime()
        {
            if (GameObject.Find(nameof(PauseMenuSetup)) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(PauseMenuSetup));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<PauseMenuSetup>();
        }

        private void Awake()
        {
            instance = this;
            watch = gameObject.AddComponent<EscapeWatch>();
            EnsureEventSystemExists();
            BuildMenuUi();
            if (menuCanvas != null)
            {
                menuCanvas.enabled = true;
            }

            ResolveSaveSystem();
            SetMenuVisible(false);
            if (menuCanvas != null)
            {
                menuCanvas.enabled = true;
            }

            Debug.Log(
                $"[PauseMenuSetup] Awake: goActiveSelf={gameObject.activeSelf} goActiveInHierarchy={gameObject.activeInHierarchy} menuCanvasNull={menuCanvas == null} menuCanvasEnabled={(menuCanvas != null && menuCanvas.enabled)}");
        }

        private void LateUpdate()
        {
            if (isQuitting)
            {
                return;
            }

            if (Input.GetKeyDown(toggleKey))
            {
                Escape();
            }
            else if (watch.Free())
            {
                OpenMenu();
            }
        }

        /// <summary>
        /// Escape puts away the topmost page of the menu. With none open the menu comes a frame later, if nothing else had a use for the
        /// key (<see cref="EscapeWatch"/>). On the title screen there is nothing to save or to go back to, so only the settings open.
        /// </summary>
        internal void Escape()
        {
            if (SaveNotice.IsOpen)
            {
                SaveNotice.Close();
            }
            else if (NewGameQuestion.IsOpen)
            {
                NewGameQuestion.Close();
            }
            else if (LanguagePage.IsOpen)
            {
                LanguagePage.Close();
            }
            else if (KeysWindow.IsOpen)
            {
                KeysWindow.CancelOrClose();
            }
            else if (SettingsWindow.IsOpen)
            {
                SettingsWindow.Close();
            }
            else if (RecipeBook.IsOpen)
            {
                RecipeBook.Close();
            }
            else if (isMenuOpen)
            {
                ResumeGame();
            }
            else if (OnboardingTitleScreenModal.IsVisible && !StudioLogoScene.IsVisible)
            {
                SettingsWindow.Open();
            }
        }

        /// <summary>For the button under the map.</summary>
        public static void Open()
        {
            if (instance != null && !instance.isMenuOpen && !instance.isQuitting)
            {
                instance.OpenMenu();
            }
        }

        private void OnDestroy()
        {
            if (isMenuOpen)
            {
                MenuPause.Release();
            }

            if (instance == this)
            {
                instance = null;
            }
        }

        private void BuildMenuUi()
        {
            Font arial = Font.CreateDynamicFontFromOSFont("Arial", fontSize);
            if (arial == null)
            {
                arial = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            menuCanvas = gameObject.AddComponent<Canvas>();
            menuCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            menuCanvas.sortingOrder = short.MaxValue - 10;
            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            gameObject.AddComponent<GraphicRaycaster>();

            RectTransform root = menuCanvas.GetComponent<RectTransform>();
            overlayImage = EnsureImage(root, "Overlay", overlayColor, stretch: true);
            if (overlayImage != null)
            {
                overlayImage.raycastTarget = false;
            }

            RectTransform panel = EnsureRect(root, "Panel");
            Center(panel, Vector2.zero, new Vector2(560f, 606f));
            sheet = PixelUi.Frame(panel, "Sheet", PixelUi.Skin.Window);
            Stretch(sheet.rectTransform);
            PixelUiWindow.Hang(sheet);
            Image ribbon = PixelUi.Frame(sheet.transform, "Ribbon", PixelUi.Skin.Ribbon);
            PixelUi.At(ribbon, 0f, 0f, 560f, 72f);
            Text title = PixelUi.Label(ribbon.transform, "Title", "Paused", PixelUi.TitleText, PixelUi.Cream, TextAnchor.MiddleCenter);
            PixelUi.Stretch(title.rectTransform, 0f, 0f, 0f, 4f);
            PixelUiInk.Shade(title);

            resumeButton = EnsureButton(panel, "ResumeButton", "Resume", new Vector2(0f, 173f), buttonSize, resumeButtonColor, arial);
            bookButton = EnsureButton(panel, "RecipeBookButton", "Recipe Book", new Vector2(0f, 87f), buttonSize, bookButtonColor, arial);
            keysButton = EnsureButton(panel, "KeysButton", "Shortcut Keys", new Vector2(0f, 1f), buttonSize, keysButtonColor, arial);
            settingsButton = EnsureButton(panel, "SettingsButton", "Settings", new Vector2(0f, -85f), buttonSize, settingsButtonColor, arial);
            saveQuitButton = EnsureButton(panel, "SaveQuitButton", "Save & Quit", new Vector2(0f, -171f), buttonSize, quitButtonColor, arial);
            statusText = EnsureText(panel, "StatusText", string.Empty, new Vector2(0f, -251f), new Vector2(480f, 40f), arial, PixelUi.SmallText, statusTextColor);
            bookButton.onClick.AddListener(RecipeBook.Open);
            keysButton.onClick.AddListener(KeysWindow.Open);
            settingsButton.onClick.AddListener(SettingsWindow.Open);

            if (resumeButton != null)
            {
                resumeButton.interactable = true;
                resumeButton.onClick.RemoveListener(HandleResumePressed);
                resumeButton.onClick.AddListener(HandleResumePressed);
            }

            if (saveQuitButton != null)
            {
                saveQuitButton.interactable = true;
                saveQuitButton.onClick.RemoveListener(HandleSaveQuitPressed);
                saveQuitButton.onClick.AddListener(HandleSaveQuitPressed);
            }
        }

        private void OpenMenu()
        {
            MenuPause.Hold();
            SetMenuVisible(true);
        }

        private void ResumeGame()
        {
            if (!isMenuOpen)
            {
                return;
            }

            SetMenuVisible(false);
            MenuPause.Release();
            SetStatusText(string.Empty);
        }

        private void HandleResumePressed()
        {
            ResumeGame();
        }

        private void HandleSaveQuitPressed()
        {
            if (!isQuitting)
            {
                StartCoroutine(SaveThenQuitRoutine());
            }
        }

        private IEnumerator SaveThenQuitRoutine()
        {
            isQuitting = true;
            SetStatusText("Saving...");
            if (saveQuitButton != null)
            {
                saveQuitButton.interactable = false;
            }

            if (resumeButton != null)
            {
                resumeButton.interactable = false;
            }

            ResolveSaveSystem();
            SaveLedgerWireBridge.EnsureSaveSystemWired(saveSystem);
            GameSaveHeroEquipmentWireBridge.CaptureBeforeMainSave();
            PlayerPositionQuitPersistBridge.CaptureForSaveQuit();
            GameClockSaveBridge.CaptureAndSave();
            FantasyMerchant.Utilities.UtilityPlacedBuildingSaveBridge.CaptureAndSave();
            if (saveSystem == null || !SaveSystemErrorNotifyBridge.TrySaveGame(saveSystem))
            {
                isQuitting = false;
                yield break;
            }
            OnboardingEntrySaveSlotBridge.SyncActiveSlotAfterSave();
            yield return new WaitForSecondsRealtime(Mathf.Max(0.01f, quitDelaySeconds));
            Application.Quit();
            isQuitting = false;
        }

        private void SetMenuVisible(bool visible)
        {
            isMenuOpen = visible;
            if (menuCanvas != null)
            {
                menuCanvas.enabled = true;
            }
            if (overlayImage != null)
            {
                overlayImage.gameObject.SetActive(visible);
            }

            if (sheet != null)
            {
                sheet.gameObject.SetActive(visible);
            }

            if (resumeButton != null)
            {
                resumeButton.gameObject.SetActive(visible);
                resumeButton.interactable = true;
            }

            foreach (Button page in new[] { bookButton, keysButton, settingsButton })
            {
                if (page != null)
                {
                    page.gameObject.SetActive(visible);
                }
            }

            if (saveQuitButton != null)
            {
                saveQuitButton.gameObject.SetActive(visible);
                saveQuitButton.interactable = true;
            }

            if (statusText != null)
            {
                statusText.gameObject.SetActive(visible);
            }
        }

        private void SetStatusText(string value)
        {
            if (statusText != null)
            {
                statusText.text = value ?? string.Empty;
            }
        }

        private void ResolveSaveSystem()
        {
            if (saveSystem != null)
            {
                return;
            }

            GameObject saveSystemObject = GameObject.Find(saveSystemObjectName);
            if (saveSystemObject != null)
            {
                saveSystem = saveSystemObject.GetComponent<SaveSystem>();
            }
        }

        private static void EnsureEventSystemExists()
        {
            if (EventSystem.current != null)
            {
                return;
            }

            GameObject eventSystemObject = GameObject.Find("EventSystem");
            EventSystem eventSystem = eventSystemObject != null ? eventSystemObject.GetComponent<EventSystem>() : null;
            if (eventSystem == null)
            {
                GameObject target = eventSystemObject ?? new GameObject("EventSystem");
                if (target.GetComponent<EventSystem>() == null)
                {
                    target.AddComponent<EventSystem>();
                }

                if (target.GetComponent<StandaloneInputModule>() == null)
                {
                    target.AddComponent<StandaloneInputModule>();
                }
            }
        }

        private Button EnsureButton(RectTransform parent, string name, string label, Vector2 anchoredPosition, Vector2 size, Color backgroundColor, Font font)
        {
            RectTransform rect = EnsureRect(parent, name);
            Center(rect, anchoredPosition, size);
            Image image = rect.GetComponent<Image>();
            if (image == null)
            {
                image = rect.gameObject.AddComponent<Image>();
            }

            image.color = backgroundColor;
            image.raycastTarget = true;

            Button button = rect.GetComponent<Button>();
            if (button == null)
            {
                button = rect.gameObject.AddComponent<Button>();
            }

            button.interactable = true;
            EnsureText(rect, "Text", label, Vector2.zero, Vector2.zero, font, fontSize, buttonTextColor);
            return button;
        }

        private Image EnsureImage(RectTransform parent, string name, Color color, bool stretch)
        {
            RectTransform rect = EnsureRect(parent, name);
            if (stretch)
            {
                Stretch(rect);
            }

            Image image = rect.GetComponent<Image>();
            if (image == null)
            {
                image = rect.gameObject.AddComponent<Image>();
            }

            image.color = color;
            return image;
        }

        private Text EnsureText(RectTransform parent, string name, string value, Vector2 anchoredPosition, Vector2 size, Font font, int sizePx, Color color)
        {
            RectTransform rect = EnsureRect(parent, name);
            if (size == Vector2.zero)
            {
                Stretch(rect);
            }
            else
            {
                Center(rect, anchoredPosition, size);
            }

            Text text = rect.GetComponent<Text>();
            if (text == null)
            {
                text = rect.gameObject.AddComponent<Text>();
            }

            text.font = font;
            text.fontSize = Mathf.Max(12, sizePx);
            text.color = color;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.text = value;
            text.raycastTarget = false;
            return text;
        }

        private static RectTransform EnsureRect(RectTransform parent, string name)
        {
            Transform existing = parent.Find(name);
            if (existing != null)
            {
                return existing as RectTransform;
            }

            GameObject child = new GameObject(name, typeof(RectTransform));
            child.transform.SetParent(parent, false);
            return child.GetComponent<RectTransform>();
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;
        }

        private static void Center(RectTransform rect, Vector2 anchoredPosition, Vector2 size)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;
        }
    }
}
