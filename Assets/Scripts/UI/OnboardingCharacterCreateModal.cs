using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-A-ENTRY — Stardew-like character create step (placeholder, UI only).</summary>
    [DisallowMultipleComponent]
    public sealed class OnboardingCharacterCreateModal : MonoBehaviour
    {
        private const string HostObjectName = "__OnboardingCharacterCreateModalHost";
        private const int OverlaySortingOrder = short.MaxValue - 1;

        private static OnboardingCharacterCreateModal s_instance;

        private Canvas rootCanvas;
        private RectTransform panelRt;
        private InputField nameInput;
        private InputField surnameInput;
        private InputField farmNameInput;
        private InputField favoriteThingInput;
        private Slider skinSlider;
        private Slider hairSlider;
        private Slider hairColorSlider;
        private Slider shirtSlider;
        private Slider pantsSlider;
        private Slider accessorySlider;
        private Text genderValueText;
        private Image previewBodyImage;
        private Image previewHairImage;
        private Image previewAccentImage;
        private Text summaryText;
        private Button confirmButton;
        private bool restorePlayerCanMove = true;

        public static bool IsVisible =>
            s_instance != null && s_instance.panelRt != null && s_instance.panelRt.gameObject.activeSelf;

        public static void Show()
        {
            if (!Application.isPlaying || !OnboardingSaveBridge.ShouldShowEntryCharacterCreate())
            {
                return;
            }

            EnsureInstance();
            s_instance.Present();
        }

        private static void EnsureInstance()
        {
            if (s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<OnboardingCharacterCreateModal>();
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

            GameObject canvasGo = new GameObject("CharacterCreateCanvas");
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
            dimImg.color = Color.black;
            dimImg.raycastTarget = true;

            GameObject panelGo = new GameObject("Panel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            panelRt = panelGo.AddComponent<RectTransform>();
            panelRt.anchorMin = panelRt.anchorMax = new Vector2(0.5f, 0.5f);
            panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.sizeDelta = new Vector2(1060f, 800f);
            Image panelBg = panelGo.AddComponent<Image>();
            panelBg.color = new Color(0.1f, 0.14f, 0.2f, 0.98f);

            CreateLabel(panelGo.transform, uiFont, new Vector2(0f, 368f), new Vector2(940f, 48f), 30, FontStyle.Bold,
                OnboardingEntryCopyRules.CharacterCreateTitle);
            CreateLabel(panelGo.transform, uiFont, new Vector2(0f, 334f), new Vector2(940f, 28f), 14, FontStyle.Italic,
                OnboardingEntryCopyRules.CharacterCreateBody);

            nameInput = CreateLabeledInput(panelGo.transform, uiFont, "Name", new Vector2(-290f, 218f));
            surnameInput = CreateLabeledInput(panelGo.transform, uiFont, "Surname", new Vector2(-290f, 138f));
            farmNameInput = CreateLabeledInput(panelGo.transform, uiFont, "Farm Name", new Vector2(-290f, 58f));
            favoriteThingInput = CreateLabeledInput(panelGo.transform, uiFont, "Favorite Thing", new Vector2(-290f, -22f));

            CreateGenderRow(panelGo.transform, uiFont, new Vector2(290f, 218f));
            skinSlider = CreateLabeledSlider(panelGo.transform, uiFont, "Skin", new Vector2(290f, 164f));
            hairSlider = CreateLabeledSlider(panelGo.transform, uiFont, "Hair", new Vector2(290f, 116f));
            hairColorSlider = CreateLabeledSlider(panelGo.transform, uiFont, "Hair Color", new Vector2(290f, 68f));
            shirtSlider = CreateLabeledSlider(panelGo.transform, uiFont, "Shirt", new Vector2(290f, 20f));
            pantsSlider = CreateLabeledSlider(panelGo.transform, uiFont, "Pants", new Vector2(290f, -28f));
            accessorySlider = CreateLabeledSlider(panelGo.transform, uiFont, "Acc.", new Vector2(290f, -76f));

            CreatePreview(panelGo.transform, new Vector2(-400f, -258f));

            summaryText = CreateLabel(panelGo.transform, uiFont, new Vector2(145f, -270f), new Vector2(760f, 160f), 16, FontStyle.Normal,
                string.Empty);
            summaryText.alignment = TextAnchor.UpperLeft;

            confirmButton = CreateButton(panelGo.transform, uiFont, new Vector2(0f, -372f));
            Text confirmLabel = confirmButton.GetComponentInChildren<Text>();
            confirmLabel.text = OnboardingEntryCopyRules.CharacterCreateConfirmLabel;
            confirmButton.onClick.AddListener(OnConfirmClicked);

            nameInput.onValueChanged.AddListener(_ => RefreshSummary());
            surnameInput.onValueChanged.AddListener(_ => RefreshSummary());
            farmNameInput.onValueChanged.AddListener(_ => RefreshSummary());
            favoriteThingInput.onValueChanged.AddListener(_ => RefreshSummary());
            skinSlider.onValueChanged.AddListener(_ => RefreshSummary());
            hairSlider.onValueChanged.AddListener(_ => RefreshSummary());
            hairColorSlider.onValueChanged.AddListener(_ => RefreshSummary());
            shirtSlider.onValueChanged.AddListener(_ => RefreshSummary());
            pantsSlider.onValueChanged.AddListener(_ => RefreshSummary());
            accessorySlider.onValueChanged.AddListener(_ => RefreshSummary());
        }

        private void Present()
        {
            CaptureAndFreezePlayerMovement();
            nameInput.text = OnboardingCharacterCreateSaveBridge.DisplayName ?? string.Empty;
            surnameInput.text = OnboardingCharacterCreateSaveBridge.Surname ?? string.Empty;
            farmNameInput.text = OnboardingCharacterCreateSaveBridge.FarmName ?? "Farm";
            favoriteThingInput.text = OnboardingCharacterCreateSaveBridge.FavoriteThing ?? string.Empty;

            skinSlider.value = OnboardingCharacterCreateSaveBridge.SkinIndex;
            hairSlider.value = OnboardingCharacterCreateSaveBridge.HairIndex;
            hairColorSlider.value = OnboardingCharacterCreateSaveBridge.HairColorIndex;
            shirtSlider.value = OnboardingCharacterCreateSaveBridge.ShirtIndex;
            pantsSlider.value = OnboardingCharacterCreateSaveBridge.PantsIndex;
            accessorySlider.value = OnboardingCharacterCreateSaveBridge.AccessoryIndex;
            SetGender(OnboardingCharacterCreateSaveBridge.GenderIndex);

            RefreshSummary();
            panelRt.gameObject.SetActive(true);
            rootCanvas.enabled = true;
        }

        private void RefreshSummary()
        {
            summaryText.text =
                $"Name: {Safe(nameInput.text)}\n" +
                $"Surname: {Safe(surnameInput.text)}\n" +
                $"Farm: {Safe(farmNameInput.text)}\n" +
                $"Favorite: {Safe(favoriteThingInput.text)}\n" +
                $"Gender: {genderValueText.text}\n\n" +
                $"Skin {Mathf.RoundToInt(skinSlider.value)} · Hair {Mathf.RoundToInt(hairSlider.value)} · Hair Color {Mathf.RoundToInt(hairColorSlider.value)} · " +
                $"Shirt {Mathf.RoundToInt(shirtSlider.value)} · Pants {Mathf.RoundToInt(pantsSlider.value)} · " +
                $"Acc {Mathf.RoundToInt(accessorySlider.value)}";
            RefreshPreview();
        }

        private static string Safe(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "—" : value.Trim();
        }

        private void OnConfirmClicked()
        {
            OnboardingCharacterCreateSaveBridge.ApplyDraft(
                nameInput.text,
                surnameInput.text,
                farmNameInput.text,
                favoriteThingInput.text,
                Mathf.RoundToInt(skinSlider.value),
                Mathf.RoundToInt(hairSlider.value),
                Mathf.RoundToInt(hairColorSlider.value),
                Mathf.RoundToInt(shirtSlider.value),
                Mathf.RoundToInt(pantsSlider.value),
                Mathf.RoundToInt(accessorySlider.value),
                ParseGenderIndex(genderValueText.text));

            OnboardingSaveBridge.MarkEntryCharacterCreated();
            HideImmediate();
            OnboardingEntryRuntimeBridge.ShowNextInFlow();
        }

        private void HideImmediate()
        {
            RestorePlayerMovement();
            if (panelRt != null)
            {
                panelRt.gameObject.SetActive(false);
            }

            if (rootCanvas != null)
            {
                rootCanvas.enabled = false;
            }
        }

        private void CaptureAndFreezePlayerMovement()
        {
            var controller = UnityEngine.Object.FindFirstObjectByType<FantasyMerchant.Player.PlayerController>(FindObjectsInactive.Include);
            if (controller == null)
            {
                return;
            }

            restorePlayerCanMove = controller.CanMove;
            controller.CanMove = false;
        }

        private void RestorePlayerMovement()
        {
            var controller = UnityEngine.Object.FindFirstObjectByType<FantasyMerchant.Player.PlayerController>(FindObjectsInactive.Include);
            if (controller == null)
            {
                return;
            }

            controller.CanMove = restorePlayerCanMove;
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

        private static InputField CreateLabeledInput(Transform parent, Font font, string label, Vector2 pos)
        {
            CreateLabel(parent, font, pos + new Vector2(0f, 26f), new Vector2(360f, 22f), 14, FontStyle.Bold, label)
                .alignment = TextAnchor.MiddleLeft;

            GameObject go = new GameObject(label + "_Input");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(360f, 30f);
            Image bg = go.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.24f, 0.3f, 1f);

            GameObject textGo = new GameObject("Text");
            textGo.transform.SetParent(go.transform, false);
            RectTransform textRt = textGo.AddComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = new Vector2(10f, 6f);
            textRt.offsetMax = new Vector2(-10f, -6f);
            Text text = textGo.AddComponent<Text>();
            text.font = font;
            text.fontSize = 18;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleLeft;

            var input = go.AddComponent<InputField>();
            input.textComponent = text;
            input.lineType = InputField.LineType.SingleLine;
            input.characterLimit = 18;
            return input;
        }

        private void CreateGenderRow(Transform parent, Font font, Vector2 pos)
        {
            CreateLabel(parent, font, pos + new Vector2(-150f, 0f), new Vector2(140f, 20f), 14, FontStyle.Bold, "Gender")
                .alignment = TextAnchor.MiddleLeft;

            Button prev = CreateSmallButton(parent, font, "<", pos + new Vector2(-40f, 0f));
            prev.onClick.AddListener(() => SetGender(0));

            genderValueText = CreateLabel(parent, font, pos + new Vector2(35f, 0f), new Vector2(120f, 26f), 16, FontStyle.Bold, "Male");
            genderValueText.alignment = TextAnchor.MiddleCenter;

            Button next = CreateSmallButton(parent, font, ">", pos + new Vector2(110f, 0f));
            next.onClick.AddListener(() => SetGender(1));
        }

        private void CreatePreview(Transform parent, Vector2 pos)
        {
            GameObject frameGo = new GameObject("PreviewFrame");
            frameGo.transform.SetParent(parent, false);
            RectTransform frameRt = frameGo.AddComponent<RectTransform>();
            frameRt.anchorMin = frameRt.anchorMax = new Vector2(0.5f, 0.5f);
            frameRt.pivot = new Vector2(0.5f, 0.5f);
            frameRt.anchoredPosition = pos;
            frameRt.sizeDelta = new Vector2(190f, 230f);
            Image frameBg = frameGo.AddComponent<Image>();
            frameBg.color = new Color(0.17f, 0.2f, 0.28f, 1f);

            GameObject bodyGo = new GameObject("PreviewBody");
            bodyGo.transform.SetParent(frameGo.transform, false);
            RectTransform bodyRt = bodyGo.AddComponent<RectTransform>();
            bodyRt.anchorMin = bodyRt.anchorMax = new Vector2(0.5f, 0.5f);
            bodyRt.pivot = new Vector2(0.5f, 0.5f);
            bodyRt.anchoredPosition = new Vector2(0f, -8f);
            bodyRt.sizeDelta = new Vector2(84f, 128f);
            previewBodyImage = bodyGo.AddComponent<Image>();

            GameObject hairGo = new GameObject("PreviewHair");
            hairGo.transform.SetParent(frameGo.transform, false);
            RectTransform hairRt = hairGo.AddComponent<RectTransform>();
            hairRt.anchorMin = hairRt.anchorMax = new Vector2(0.5f, 0.5f);
            hairRt.pivot = new Vector2(0.5f, 0.5f);
            hairRt.anchoredPosition = new Vector2(0f, 58f);
            hairRt.sizeDelta = new Vector2(92f, 38f);
            previewHairImage = hairGo.AddComponent<Image>();

            GameObject accGo = new GameObject("PreviewAccent");
            accGo.transform.SetParent(frameGo.transform, false);
            RectTransform accRt = accGo.AddComponent<RectTransform>();
            accRt.anchorMin = accRt.anchorMax = new Vector2(0.5f, 0.5f);
            accRt.pivot = new Vector2(0.5f, 0.5f);
            accRt.anchoredPosition = new Vector2(0f, -88f);
            accRt.sizeDelta = new Vector2(92f, 14f);
            previewAccentImage = accGo.AddComponent<Image>();
        }

        private void SetGender(int genderIndex)
        {
            genderValueText.text = genderIndex <= 0 ? "Male" : "Female";
            RefreshSummary();
        }

        private void RefreshPreview()
        {
            int skin = Mathf.RoundToInt(skinSlider.value);
            int hair = Mathf.RoundToInt(hairSlider.value);
            int hairColor = Mathf.RoundToInt(hairColorSlider.value);
            int shirt = Mathf.RoundToInt(shirtSlider.value);
            int pants = Mathf.RoundToInt(pantsSlider.value);
            int acc = Mathf.RoundToInt(accessorySlider.value);
            int gender = ParseGenderIndex(genderValueText.text);

            previewBodyImage.color = Color.Lerp(new Color(0.95f, 0.82f, 0.67f), new Color(0.45f, 0.3f, 0.18f), skin / 9f);
            RectTransform hairRt = previewHairImage != null ? previewHairImage.rectTransform : null;
            if (hairRt != null)
            {
                hairRt.sizeDelta = new Vector2(72f + hair * 2f, 26f + hair * 1.2f);
            }

            previewHairImage.color = Color.HSVToRGB((hairColor * 0.08f + (gender == 1 ? 0.45f : 0f)) % 1f, 0.55f, 0.9f);
            previewAccentImage.color = Color.HSVToRGB((shirt * 0.07f + pants * 0.03f + acc * 0.1f) % 1f, 0.65f, 0.95f);
        }

        private static int ParseGenderIndex(string value)
        {
            return string.Equals(value, "Female", System.StringComparison.OrdinalIgnoreCase) ? 1 : 0;
        }

        private static Slider CreateLabeledSlider(Transform parent, Font font, string label, Vector2 pos)
        {
            CreateLabel(parent, font, pos + new Vector2(-150f, 0f), new Vector2(140f, 20f), 14, FontStyle.Bold, label)
                .alignment = TextAnchor.MiddleLeft;

            GameObject go = new GameObject(label + "_Slider");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(260f, 20f);

            Image bg = go.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.24f, 0.3f, 1f);

            GameObject fillGo = new GameObject("Fill");
            fillGo.transform.SetParent(go.transform, false);
            RectTransform fillRt = fillGo.AddComponent<RectTransform>();
            fillRt.anchorMin = new Vector2(0f, 0f);
            fillRt.anchorMax = new Vector2(1f, 1f);
            fillRt.offsetMin = new Vector2(2f, 2f);
            fillRt.offsetMax = new Vector2(-2f, -2f);
            Image fillImg = fillGo.AddComponent<Image>();
            fillImg.color = new Color(0.3f, 0.55f, 0.4f, 1f);

            var slider = go.AddComponent<Slider>();
            slider.minValue = 0f;
            slider.maxValue = 9f;
            slider.wholeNumbers = true;
            slider.targetGraphic = bg;
            slider.fillRect = fillRt;
            return slider;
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
            img.color = new Color(0.25f, 0.55f, 0.35f, 1f);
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

        private static Button CreateSmallButton(Transform parent, Font font, string text, Vector2 pos)
        {
            Button button = CreateButton(parent, font, pos);
            RectTransform rt = button.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(44f, 32f);
            Text label = button.GetComponentInChildren<Text>();
            label.fontSize = 18;
            label.text = text;
            return button;
        }
    }
}

