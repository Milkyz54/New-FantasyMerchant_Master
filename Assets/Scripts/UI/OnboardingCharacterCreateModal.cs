using System;
using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// §P2-A-ENTRY — the New Game screen where the merchant gets a name and a look. The figure shown is the one that walks the
    /// world afterwards: every choice goes through <see cref="MerchantLook"/>, and the save keeps the same numbers (0–9) as before.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class OnboardingCharacterCreateModal : MonoBehaviour
    {
        private const string HostObjectName = "__OnboardingCharacterCreateModalHost";
        private const int OverlaySortingOrder = short.MaxValue - 1;
        private const float Pixel = 6f;                    // one drawn pixel in the picture on the left
        private const float RowX = 335f, RowWidth = 740f;

        /// <summary>What the choices are called on screen, in the order of Doc/Dev/PixelArt/merchant.py.</summary>
        public static readonly string[] HairNames = { "Short", "Spiky", "Swept Back", "Side Part", "Mohawk", "Bob", "Long", "Twin Tails", "Bun", "Wavy" };
        public static readonly string[] ExtraNames = { "None", "Glasses", "Straw Hat", "Headband", "Flower", "Feather", "Eye Patch", "Beret", "Circlet", "Witch Hat" };
        public static readonly string[] BodyNames = { "Male", "Female" };

        /// <summary>The cut each of them wears until the player picks one: short for him, long for her.</summary>
        private static readonly int[] UsualHair = { 0, 6 };
        private const string PantsCaption = "Pants", SkirtCaption = "Skirt";

        private static Sprite plain;
        private static readonly Color Night = new(.055f, .035f, .04f, 1f), Board = new(.13f, .085f, .07f, 1f), Well = new(.075f, .048f, .045f, 1f);
        private static readonly Color Oak = new(.43f, .27f, .15f, 1f), Lamp = new(1f, .82f, .47f, 1f), Paper = new(.96f, .9f, .78f, 1f), Faded = new(.72f, .61f, .48f, 1f);

        private static OnboardingCharacterCreateModal s_instance;

        private enum Part { Body, Skin, Hair, HairColour, Shirt, Trousers, Extra }

        private readonly int[] chosen = new int[7];
        private readonly List<(Part part, int value, Image frame)> marks = new();
        private readonly Dictionary<Part, Text> words = new();
        private Text legsCaption;
        private bool ownHair;
        private Font font;
        private Canvas rootCanvas;
        private RectTransform panelRt;
        private InputField nameInput, surnameInput, farmNameInput, favoriteThingInput;
        private Image figure;
        private Text nameplate;
        private bool restorePlayerCanMove = true;

        public static bool IsVisible =>
            s_instance != null && s_instance.panelRt != null && s_instance.panelRt.gameObject.activeSelf;

        /// <summary>The look being tried on while the screen is open; nothing once it is confirmed.</summary>
        public static MerchantChoice? Draft => IsVisible ? s_instance.Choice : null;

        private MerchantChoice Choice => new(chosen[(int)Part.Skin], chosen[(int)Part.Hair], chosen[(int)Part.HairColour],
            chosen[(int)Part.Shirt], chosen[(int)Part.Trousers], chosen[(int)Part.Extra], chosen[(int)Part.Body] == 1);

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

        private void Update()
        {
            if (!IsVisible || figure == null) return;
            Sprite[] stroll = WorldArt.Frames(MerchantLook.Id + WorldArtSkin.WalkSuffix);   // on the spot
            Sprite frame = stroll.Length > 0 ? stroll[(int)(Time.unscaledTime / .11f) % stroll.Length] : WorldArt.Get(MerchantLook.Id + "-0");
            if (frame == null) return;
            figure.sprite = frame;
            figure.rectTransform.sizeDelta = frame.rect.size * Pixel;
        }

        private void BuildUi()
        {
            font = PixelUi.Font ? PixelUi.Font : Font.CreateDynamicFontFromOSFont("Arial", 20) ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            GameObject canvasGo = new GameObject("CharacterCreateCanvas");
            canvasGo.transform.SetParent(transform, false);
            rootCanvas = canvasGo.AddComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = OverlaySortingOrder;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = .5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            Image dim = Box(canvasGo.transform, "Dimmer", Vector2.zero, Vector2.zero, Night);
            dim.rectTransform.anchorMin = Vector2.zero;
            dim.rectTransform.anchorMax = Vector2.one;

            Image edge = Box(canvasGo.transform, "Panel", Vector2.zero, new Vector2(1520f, 940f), Oak);
            panelRt = edge.rectTransform;
            Transform panel = Box(panelRt, "Board", Vector2.zero, new Vector2(1508f, 928f), Board).transform;

            Label(panel, new Vector2(0f, 408f), new Vector2(1400f, 56f), 40, FontStyle.Bold, Lamp, OnboardingEntryCopyRules.CharacterCreateTitle);
            Label(panel, new Vector2(0f, 366f), new Vector2(1400f, 28f), 18, FontStyle.Italic, Faded, OnboardingEntryCopyRules.CharacterCreateBody);

            BuildPicture(panel, new Vector2(-430f, -28f));

            nameInput = Input(panel, "Name", new Vector2(RowX - 190f, 268f));
            surnameInput = Input(panel, "Surname", new Vector2(RowX + 190f, 268f));
            farmNameInput = Input(panel, "Farm Name", new Vector2(RowX - 190f, 184f));
            favoriteThingInput = Input(panel, "Favorite Thing", new Vector2(RowX + 190f, 184f));
            nameInput.onValueChanged.AddListener(_ => Refresh());
            surnameInput.onValueChanged.AddListener(_ => Refresh());

            float y = 104f;
            Bodies(panel, y);
            Dyes(panel, "Skin", Part.Skin, MerchantLook.Dye.Skin, y -= 66f);
            Names(panel, "Hair", Part.Hair, y -= 66f);
            Dyes(panel, "Hair Color", Part.HairColour, MerchantLook.Dye.Hair, y -= 66f);
            Dyes(panel, "Shirt", Part.Shirt, MerchantLook.Dye.Shirt, y -= 66f);
            legsCaption = Dyes(panel, PantsCaption, Part.Trousers, MerchantLook.Dye.Trousers, y -= 66f);
            Names(panel, "Accessory", Part.Extra, y -= 66f);

            Button confirm = Press(panel, "Confirm", new Vector2(RowX, -398f), new Vector2(360f, 62f), OnboardingEntryCopyRules.CharacterCreateConfirmLabel, 26,
                new Color(.74f, .42f, .13f, 1f), Paper);
            confirm.onClick.AddListener(OnConfirmClicked);
        }

        // The merchant in front of their own door, drawn with the same pictures as the farm.
        private void BuildPicture(Transform panel, Vector2 at)
        {
            Box(panel, "PictureEdge", at, new Vector2(580f, 712f), Oak);
            Image view = Box(panel, "Picture", at, new Vector2(568f, 700f), new Color(.16f, .24f, .14f, 1f));
            view.gameObject.AddComponent<RectMask2D>();
            Drawn(view.transform, "Lawn", "t_meadow", new Vector2(-300f, -360f), Vector2.zero);
            Drawn(view.transform, "Home", "house", new Vector2(-60f, -150f), null);
            Image shade = Box(view.transform, "Shade", new Vector2(70f, -262f), new Vector2(150f, 22f), new Color(.05f, .05f, .09f, .38f));
            shade.raycastTarget = false;
            figure = Drawn(view.transform, "Figure", MerchantLook.Id, new Vector2(70f, -266f), new Vector2(.5f, 2f / 46f));
            Box(view.transform, "Nameplate", new Vector2(0f, -318f), new Vector2(568f, 64f), new Color(.07f, .045f, .04f, .88f));
            nameplate = Label(view.transform, new Vector2(0f, -318f), new Vector2(540f, 56f), 26, FontStyle.Bold, Lamp, string.Empty);
        }

        private static Image Drawn(Transform parent, string objectName, string id, Vector2 foot, Vector2? pivot)
        {
            Sprite sprite = WorldArt.Get(id);
            Image image = Box(parent, objectName, foot, sprite != null ? sprite.rect.size * Pixel : Vector2.zero, sprite != null ? Color.white : Color.clear);
            image.sprite = sprite;
            image.raycastTarget = false;
            image.rectTransform.pivot = pivot ?? (sprite != null ? sprite.pivot / sprite.rect.size : Vector2.zero);
            image.rectTransform.anchoredPosition = foot;
            return image;
        }

        private void Bodies(Transform panel, float y)
        {
            Caption(panel, "Gender", y);
            for (int i = 0; i < BodyNames.Length; i++)
            {
                int value = i;
                Vector2 at = new(RowX - 98f + i * 192f, y);
                Image frame = Box(panel, "Frame", at, new Vector2(184f, 50f), Oak);
                Press(panel, $"Body_{i}", at, new Vector2(176f, 42f), BodyNames[i], 20, Well, Paper).onClick.AddListener(() => Choose(Part.Body, value));
                marks.Add((Part.Body, i, Plain(frame)));
            }
        }

        private Text Dyes(Transform panel, string caption, Part part, MerchantLook.Dye kind, float y)
        {
            Text title = Caption(panel, caption, y);
            for (int i = 0; i < MerchantLook.Choices; i++)
            {
                int value = i;
                Vector2 at = new(RowX - 168f + i * 54f, y);
                Image frame = Box(panel, "Frame", at, new Vector2(48f, 48f), Oak);
                Button dye = Press(panel, $"{part}_{i}", at, new Vector2(38f, 38f), string.Empty, 12, MerchantLook.Swatch(kind, i), Paper);
                dye.onClick.AddListener(() => Choose(part, value));
                Plain(dye.image);
                marks.Add((part, i, Plain(frame)));
            }
            return title;
        }

        /// <summary>A sample of a colour, or the ring round the chosen one: the window kit must leave its colour alone.</summary>
        private static Image Plain(Image image)
        {
            if (!plain)
            {
                Texture2D white = Texture2D.whiteTexture;
                plain = Sprite.Create(white, new Rect(0f, 0f, white.width, white.height), Vector2.one * .5f);
                plain.name = "Colour";
            }

            image.sprite = plain;
            return image;
        }

        private void Names(Transform panel, string caption, Part part, float y)
        {
            Caption(panel, caption, y);
            Vector2 at = new(RowX + 75f, y);
            Box(panel, "Frame", at, new Vector2(534f, 48f), Oak);
            Box(panel, "Well", at, new Vector2(526f, 40f), Well);
            Press(panel, part + "_Previous", at + new Vector2(-240f, 0f), new Vector2(46f, 40f), "<", 24, Oak, Lamp).onClick.AddListener(() => Choose(part, chosen[(int)part] - 1));
            Press(panel, part + "_Next", at + new Vector2(240f, 0f), new Vector2(46f, 40f), ">", 24, Oak, Lamp).onClick.AddListener(() => Choose(part, chosen[(int)part] + 1));
            words[part] = Label(panel, at, new Vector2(420f, 40f), 20, FontStyle.Bold, Paper, string.Empty);
        }

        private Text Caption(Transform panel, string text, float y)
        {
            Text title = Label(panel, new Vector2(RowX - RowWidth * .5f + 75f, y), new Vector2(150f, 40f), 18, FontStyle.Bold, Faded, text);
            title.alignment = TextAnchor.MiddleLeft;
            return title;
        }

        private void Choose(Part part, int value)
        {
            int count = part == Part.Body ? BodyNames.Length : MerchantLook.Choices;
            chosen[(int)part] = (value % count + count) % count;
            if (part == Part.Hair) ownHair = true;
            if (part == Part.Body && !ownHair) chosen[(int)Part.Hair] = UsualHair[chosen[(int)Part.Body]];
            Refresh();
        }

        private void Present()
        {
            CaptureAndFreezePlayerMovement();
            nameInput.text = OnboardingCharacterCreateSaveBridge.DisplayName ?? string.Empty;
            surnameInput.text = OnboardingCharacterCreateSaveBridge.Surname ?? string.Empty;
            farmNameInput.text = OnboardingCharacterCreateSaveBridge.FarmName ?? "Farm";
            favoriteThingInput.text = OnboardingCharacterCreateSaveBridge.FavoriteThing ?? string.Empty;

            chosen[(int)Part.Body] = OnboardingCharacterCreateSaveBridge.GenderIndex;
            chosen[(int)Part.Skin] = Known(OnboardingCharacterCreateSaveBridge.SkinIndex);
            chosen[(int)Part.Hair] = Known(OnboardingCharacterCreateSaveBridge.HairIndex);
            chosen[(int)Part.HairColour] = Known(OnboardingCharacterCreateSaveBridge.HairColorIndex);
            chosen[(int)Part.Shirt] = Known(OnboardingCharacterCreateSaveBridge.ShirtIndex);
            chosen[(int)Part.Trousers] = Known(OnboardingCharacterCreateSaveBridge.PantsIndex);
            chosen[(int)Part.Extra] = Known(OnboardingCharacterCreateSaveBridge.AccessoryIndex);
            ownHair = chosen[(int)Part.Hair] != UsualHair[0];                             // a cut chosen before stays

            panelRt.gameObject.SetActive(true);
            rootCanvas.enabled = true;
            Refresh();
        }

        private static int Known(int saved) => Mathf.Clamp(saved, 0, MerchantLook.Choices - 1);

        private void Refresh()
        {
            foreach ((Part part, int value, Image frame) in marks) frame.color = chosen[(int)part] == value ? Lamp : new Color(.25f, .16f, .11f, 1f);
            if (words.TryGetValue(Part.Hair, out Text hair)) hair.text = $"{HairNames[chosen[(int)Part.Hair]]}   {chosen[(int)Part.Hair] + 1}/{MerchantLook.Choices}";
            if (words.TryGetValue(Part.Extra, out Text extra)) extra.text = $"{ExtraNames[chosen[(int)Part.Extra]]}   {chosen[(int)Part.Extra] + 1}/{MerchantLook.Choices}";
            if (legsCaption) legsCaption.text = chosen[(int)Part.Body] == 1 ? SkirtCaption : PantsCaption;
            string full = $"{nameInput.text} {surnameInput.text}".Trim();
            nameplate.text = full.Length > 0 ? full : "Merchant";
            if (IsVisible) MerchantLook.Wear(Choice);
        }

        private void OnConfirmClicked()
        {
            OnboardingCharacterCreateSaveBridge.ApplyDraft(
                nameInput.text,
                surnameInput.text,
                farmNameInput.text,
                favoriteThingInput.text,
                chosen[(int)Part.Skin],
                chosen[(int)Part.Hair],
                chosen[(int)Part.HairColour],
                chosen[(int)Part.Shirt],
                chosen[(int)Part.Trousers],
                chosen[(int)Part.Extra],
                chosen[(int)Part.Body]);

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

        // ---- plain pieces ------------------------------------------------------------------------------------------
        private static Image Box(Transform parent, string objectName, Vector2 at, Vector2 size, Color colour)
        {
            var go = new GameObject(objectName, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, .5f);
            rt.anchoredPosition = at;
            rt.sizeDelta = size;
            Image image = go.AddComponent<Image>();
            image.color = colour;
            return image;
        }

        private Text Label(Transform parent, Vector2 at, Vector2 size, int fontSize, FontStyle style, Color colour, string text)
        {
            var go = new GameObject("Label", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, .5f);
            rt.anchoredPosition = at;
            rt.sizeDelta = size;
            Text label = go.AddComponent<Text>();
            label.font = font;
            label.fontSize = fontSize;
            label.fontStyle = style;
            label.color = colour;
            label.alignment = TextAnchor.MiddleCenter;
            label.raycastTarget = false;
            label.text = text;
            return label;
        }

        private Button Press(Transform parent, string objectName, Vector2 at, Vector2 size, string text, int fontSize, Color colour, Color ink)
        {
            Image image = Box(parent, objectName, at, size, colour);
            Button button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            if (text.Length > 0) Label(image.transform, Vector2.zero, size, fontSize, FontStyle.Bold, ink, text);
            return button;
        }

        private InputField Input(Transform panel, string caption, Vector2 at)
        {
            Label(panel, at + new Vector2(0f, 34f), new Vector2(360f, 24f), 16, FontStyle.Bold, Faded, caption).alignment = TextAnchor.MiddleLeft;
            Box(panel, "Frame", at, new Vector2(368f, 44f), Oak);
            Image back = Box(panel, caption + "_Input", at, new Vector2(360f, 36f), Well);
            Text text = Label(back.transform, Vector2.zero, new Vector2(336f, 30f), 20, FontStyle.Normal, Paper, string.Empty);
            text.alignment = TextAnchor.MiddleLeft;
            text.supportRichText = false;
            InputField input = back.gameObject.AddComponent<InputField>();
            input.textComponent = text;
            input.lineType = InputField.LineType.SingleLine;
            input.characterLimit = 18;
            input.customCaretColor = true;
            input.caretColor = Lamp;
            return input;
        }
    }
}
