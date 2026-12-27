using System;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Hero;
using FantasyMerchant.House;
using FantasyMerchant.NPC;
using FantasyMerchant.Player;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The hall of heroes (key J): a card for each of the seven (HR000–HR006) and one for Zincrae, who calls them, and a stage for the one
    /// who is looked at. Who may go out, and when, is up to <see cref="HeroSwapSystem"/>. HS3 UI (separate from dungeon <see cref="HeroSwapPanel"/>).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HeroActiveSwapPanel : MonoBehaviour
    {
        public static HeroActiveSwapPanel Instance { get; private set; }

        private const string HostObjectName = "__HeroActiveSwapPanelHost";
        private const int OverlayCanvasSortingOrder = short.MaxValue - 18;

        // Places in drawn dots, as in Doc/Dev/PixelArt/muster.py.
        private const float Wide = 736f, High = 440f, Margin = 6f, CardWide = 102f, CardHigh = 174f, StepX = 107f, StepY = 180f;
        private static readonly Rect Arch = new(40f, 54f, 212f, 244f), Niche = new(6f, 6f, 90f, 104f);
        private static readonly Vector2 Cards = new(290f, 60f), Plate = new(26f, 310f);
        private const int Bursts = 4, Motes = 14, Sparks = 18, CallerLight = 2;
        private const float HopFor = .34f, SaysFor = 3.5f;

        /// <summary>Where the niche of a card is cut from a portrait: the face, with whatever is worn on it.</summary>
        private static readonly Dictionary<string, Vector2> Faces = new()
        {
            ["HR000"] = new Vector2(46f, 42f), ["HR001"] = new Vector2(43f, 32f), ["HR002"] = new Vector2(43f, 24f), ["HR003"] = new Vector2(41f, 20f),
            ["HR004"] = new Vector2(44f, 44f), ["HR005"] = new Vector2(46f, 44f), ["HR006"] = new Vector2(44f, 28f), [HeroPortrait.Zincrae] = new Vector2(44f, 30f)
        };

        private static readonly Color Gilt = new(1f, .85f, .48f), Warn = new(1f, .62f, .50f);

        [SerializeField] private KeyCode toggleKey = KeyCode.J;

        private Canvas rootCanvas;
        private RectTransform page, figure;
        private Image burst, pick;
        private RawImage hero;
        private Text heroName, heroGrade, heroLevel, hp, attack, words, count;
        private Image hpIcon, attackIcon;
        private Button act;
        private Text actLabel;
        private readonly List<Image> stars = new();
        private readonly List<Card> cards = new();
        private readonly List<(Image image, float phase, float x, float speed)> motes = new();
        private readonly List<Image> sparks = new();
        private readonly HashSet<string> seen = new();
        private bool panelOpen, shut, sheetKnown;
        private float dot, age, shownAt, sparkedAt = -9f, saidAt = -9f;
        private int second = -1;
        private string chosen, said;

        private sealed class Card
        {
            public string Id;
            public HeroRosterEntryJson Entry;                                                       // none: Zincrae
            public RectTransform Node;
            public RawImage Face;
            public Image Frame, Lock, Tag;
            public Text Name, Low, TagWords;
            public bool Met, Over;
            public float Grown;
        }

        public bool IsPanelOpen => panelOpen;
        /// <summary>The hero on the stage; Zincrae's is "zincrae".</summary>
        public string Chosen => chosen;

        public void OpenPanel() => SetPanelOpen(true);
        public void ClosePanel() => SetPanelOpen(false);

        public void RefreshIfOpen()
        {
            if (panelOpen) Refresh();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!Application.isPlaying || FindFirstObjectByType<HeroActiveSwapPanel>() != null) return;
            new GameObject(HostObjectName).AddComponent<HeroActiveSwapPanel>();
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
            rootCanvas = PixelUi.Overlay(transform, "HeroSwapCanvas", OverlayCanvasSortingOrder);
            rootCanvas.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            if (panelOpen) Show(Mathf.Min(.05f, Time.unscaledDeltaTime));
            if (OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys) return;

            HeroSwapSystem.TickCooldownHud();
            if (panelOpen && Input.GetKeyDown(KeyCode.Escape))
            {
                SetPanelOpen(false);
                return;
            }

            if (!ShortcutKeys.Down(toggleKey)) return;
            if (!panelOpen && !ProgressiveUIGatekeeperPanelOpenBridge.TryOpenOrShowLocked(ProgressiveUIGatekeeperRules.HeroActiveSwapPanelKey)) return;
            if (DecorationInventoryPanel.IsAnyVisible() || HouseDecorationSystem.Instance != null && HouseDecorationSystem.Instance.IsDecorationModeActive) return;
            SetPanelOpen(!panelOpen);
        }

        private void SetPanelOpen(bool open)
        {
            if (panelOpen == open || !rootCanvas) return;
            panelOpen = open;
            rootCanvas.gameObject.SetActive(open);
            if (!open) return;
            if (!page || !Mathf.Approximately(dot, Dot())) Build();
            age = 0f;
            said = null;
            sparkedAt = saidAt = -9f;
            Refresh();
            Choose(HeroUnlockStateSystem.Instance ? HeroUnlockStateSystem.Instance.ActiveHeroId : HeroPortrait.Merchant);
            Show(0f);
        }

        /// <summary>Everything where it comes to rest, without the show.</summary>
        internal void Settle()
        {
            for (int i = 0; i < 60; i++) Show(.05f);
        }

        // ---- who is there ------------------------------------------------------------------------------------------------------------------

        private static HeroRosterEntryJson[] Roster => HeroProgressionDataCatalog.HeroRoster?.heroes ?? Array.Empty<HeroRosterEntryJson>();
        private static bool Met(string id) => HeroUnlockStateSystem.Instance ? HeroUnlockStateSystem.Instance.IsUnlocked(id) : id == HeroPortrait.Merchant;
        private static bool IsOut(string id) => HeroUnlockStateSystem.Instance && string.Equals(HeroUnlockStateSystem.Instance.ActiveHeroId, id, StringComparison.Ordinal);
        private static int LevelOf(string id) => Mathf.Max(1, HeroProgressionSystem.Instance ? HeroProgressionSystem.Instance.GetLevel(id) : 1);
        private static Color Light(int grade) => SummonRules.Lights[grade];

        private void Refresh()
        {
            foreach (Card card in cards)
            {
                if (card.Entry == null)
                {
                    card.Met = true;
                    Face(card.Face, HeroPortrait.Zincrae, true, 0);
                    card.Low.text = MusterRules.CallerCard;
                    continue;
                }

                card.Met = Met(card.Id);
                Face(card.Face, card.Id, card.Met, SummonRules.GradeOf(card.Entry.grade));
                card.Lock.enabled = !card.Met;
                card.Name.color = card.Met ? PixelUi.Cream : PixelUi.CreamSoft;
                card.Low.text = card.Met ? "Lv. " + LevelOf(card.Id) : MusterRules.NotMet;
                bool isOut = IsOut(card.Id), fresh = sheetKnown && card.Met && !isOut && !seen.Contains(card.Id);
                card.Tag.enabled = card.TagWords.enabled = isOut || fresh;
                card.Tag.sprite = MusterPictures.Get(isOut ? "tag-out" : "tag-new");
                card.TagWords.text = isOut ? MusterRules.Active : MusterRules.New;
            }

            // "New!" is for whoever joins while the game runs; those of the first look were there before.
            if (!sheetKnown)
                foreach (Card card in cards) if (card.Met) seen.Add(card.Id);
            sheetKnown = true;
            count.text = MusterRules.Count(cards.Count(c => c.Entry != null && c.Met), cards.Count(c => c.Entry != null));
            Tell();
        }

        // The face of a card, or the outline of someone nobody has met, in the light of their grade.
        private void Face(RawImage raw, string id, bool met, int grade)
        {
            Vector2 from = Faces.TryGetValue(id, out Vector2 known) ? known : new Vector2(44f, 40f);
            Paint(raw, id, met, grade, false);
            Rect whole = raw.uvRect;
            raw.uvRect = new Rect(whole.x + whole.width * from.x / HeroPortrait.Width, whole.height * (1f - (from.y + Niche.height) / HeroPortrait.Height),
                whole.width * Niche.width / HeroPortrait.Width, whole.height * Niche.height / HeroPortrait.Height);
        }

        private static void Paint(RawImage raw, string id, bool met, int grade, bool eyesShut)
        {
            (Texture2D picture, Rect part) = met ? HeroPortrait.Get(id, eyesShut) : (HeroPortrait.Shade(id), new Rect(0f, 0f, 1f, 1f));
            raw.texture = picture;
            raw.uvRect = part;
            raw.color = met ? Color.white : Color.Lerp(Light(grade), Color.white, .1f);
            raw.enabled = picture;
        }

        /// <summary>Puts this hero on the stage. Only to be looked at: they go out when Swap is pressed.</summary>
        public void Choose(string id)
        {
            if (cards.All(c => c.Id != id)) return;
            seen.Add(id);
            if (chosen != id) said = null;
            chosen = id;
            shownAt = age;
            shut = false;
            Refresh();
        }

        private void Tell()
        {
            Card card = cards.Find(c => c.Id == chosen);
            if (card == null) return;
            bool isHero = card.Entry != null;
            int grade = isHero ? SummonRules.GradeOf(card.Entry.grade) : CallerLight;
            Paint(hero, card.Id, card.Met, grade, shut);
            heroName.text = isHero ? card.Entry.name : MusterRules.Caller;
            heroName.color = Color.Lerp(Light(grade), Color.white, .35f);
            foreach (Graphic part in new Graphic[] { heroGrade, heroLevel, hp, attack, hpIcon, attackIcon }) part.enabled = isHero;
            for (int i = 0; i < stars.Count; i++)
            {
                stars[i].enabled = isHero;
                stars[i].sprite = MusterPictures.Get(i <= grade ? "star-on" : "star-off");
            }

            act.gameObject.SetActive(isHero);
            words.rectTransform.sizeDelta = new Vector2(224f, isHero ? 14f : 58f) * dot;
            words.rectTransform.anchoredPosition = new Vector2(Plate.x + 9f, -Plate.y - (isHero ? 63f : 46f)) * dot;
            if (!isHero)
            {
                words.alignment = TextAnchor.UpperLeft;
                words.color = PixelUi.CreamSoft;
                words.text = MusterRules.CallerWords(cards.Count(c => c.Entry != null && c.Met), cards.Count(c => c.Entry != null), ZincraeBossHeartInventoryBridge.GetAvailableCount(),
                    ZincraeFriendshipSystem.Instance && ZincraeFriendshipSystem.Instance.CanOfferBossHeart);
                return;
            }

            heroGrade.text = SummonRules.Grades[grade];
            heroGrade.color = heroName.color;
            int level = LevelOf(card.Id);
            heroLevel.text = card.Met ? "Lv. " + level : MusterRules.NotMet;
            HeroRosterEntryJson plain = Array.Find(Roster, h => h?.id == HeroStatsAndRingsRules.BaselineHeroId);
            int extra = HeroStatsAndRingsRules.HpExtra(card.Entry, plain);
            hp.text = (PlayerStats.Instance ? MusterRules.Hp(HeroStatsAndRingsBridge.PlainMaxHp(PlayerStats.Instance), extra) : card.Entry.baseHP).ToString();
            attack.text = MusterRules.Attack(HeroStatsAndRingsRules.AttackExtra(card.Entry, plain, level)).ToString();
            words.alignment = TextAnchor.MiddleLeft;
            words.text = said ?? MusterRules.Gift(card.Id);
            words.color = said != null ? Warn : PixelUi.CreamSoft;

            float wait = HeroSwapCooldownBridge.GetRemainingSeconds();
            MusterRules.Act can = MusterRules.For(card.Met, IsOut(card.Id), wait);
            act.interactable = can is MusterRules.Act.Swap or MusterRules.Act.Locked;
            PixelUiLook.Put((Image)act.targetGraphic, can switch { MusterRules.Act.Swap => PixelUi.Skin.Green, MusterRules.Act.Locked => PixelUi.Skin.Plum, _ => PixelUi.Skin.Grey });
            actLabel.text = MusterRules.Label(can, wait);
        }

        private void Press()
        {
            Card card = cards.Find(c => c.Id == chosen);
            LetGo();
            if (card?.Entry == null) return;
            if (!card.Met)
            {
                Choose(HeroPortrait.Zincrae);                                                       // she tells how; the hint of HS13 lies on a layer below this window and was never seen
                return;
            }

            HeroSwapResult result = HeroSwapSystem.TrySwap(card.Id);
            said = result.success ? null : result.message;
            saidAt = age;
            if (result.success) shownAt = sparkedAt = age;
            Refresh();
        }

        // The game goes on behind the page: a button that stays selected would be pressed again by the next Space or Enter.
        private static void LetGo()
        {
            if (EventSystem.current) EventSystem.current.SetSelectedGameObject(null);
        }

        // ---- how it is put together --------------------------------------------------------------------------------------------------------

        /// <summary>The dot of every other window, or a smaller one where the whole page would not fit.</summary>
        private float Dot()
        {
            float scale = Mathf.Max(.01f, rootCanvas.scaleFactor);
            Rect screen = rootCanvas.pixelRect;
            return screen.width < 1f || screen.height < 1f ? PixelUi.Dot(rootCanvas) : Mathf.Min(PixelUi.Dot(rootCanvas), screen.width / scale / (Wide + Margin), screen.height / scale / (High + Margin));
        }

        private void Build()
        {
            for (int i = rootCanvas.transform.childCount - 1; i >= 0; i--) Destroy(rootCanvas.transform.GetChild(i).gameObject);
            cards.Clear();
            motes.Clear();
            sparks.Clear();
            stars.Clear();
            dot = Dot();

            PixelUi.Stretch(PixelUi.Box(rootCanvas.transform, "Dim", PixelUi.Dim).rectTransform);
            page = PixelUi.Node(rootCanvas.transform, "Page");
            page.anchorMin = page.anchorMax = page.pivot = new Vector2(.5f, .5f);
            page.sizeDelta = new Vector2(Wide, High) * dot;

            RectTransform opening = At(PixelUi.Node(page, "Opening"), Arch.x, Arch.y, Arch.width, Arch.height);
            opening.gameObject.AddComponent<RectMask2D>();
            burst = Picture(opening, "Burst", "burst-0-0", 0f, 0f);
            for (int i = 0; i < Motes; i++) motes.Add((Dust(opening), i / (float)Motes, 12f + (i * 71 % 97) / 97f * 188f, .14f + (i * 37 % 11) / 110f));
            figure = At(PixelUi.Node(opening, "Figure"), 0f, 0f, Arch.width, Arch.height);
            hero = Portrait(figure, "Hero", (Arch.width - HeroPortrait.Width) * .5f, Arch.height - HeroPortrait.Height + 1f, HeroPortrait.Width, HeroPortrait.Height);
            for (int i = 0; i < Sparks; i++) sparks.Add(Dust(opening));

            PixelUiDrag.Hang(Picture(page, "Hall", "hall", 0f, 0f), fits: true);                                // nothing under the page is pressed through it, and it is pulled aside by it
            Words(page, "Title", 228f, 21f, 280f, 28f, 20f, PixelUi.Cream, TextAnchor.MiddleCenter).text = MusterRules.Title;
            count = Words(page, "Count", 548f, 43f, 140f, 14f, 10f, Gilt, TextAnchor.MiddleRight);
            Button close = PixelUi.Press(page, "Close", "X", PixelUi.Skin.Red);
            At(close, Wide - 38f, 14f, 30f, 30f);
            close.onClick.AddListener(() => { LetGo(); ClosePanel(); });

            float x = Plate.x + 9f, y = Plate.y;
            heroName = Words(page, "HeroName", x, y + 5f, 164f, 21f, 20f, PixelUi.Cream);
            heroGrade = Words(page, "HeroGrade", x + 150f, y + 25f, 72f, 12f, 10f, Gilt, TextAnchor.MiddleRight);
            heroLevel = Words(page, "HeroLevel", x, y + 25f, 120f, 12f, 10f, PixelUi.CreamSoft);
            for (int i = 0; i < SummonRules.Grades.Length; i++) stars.Add(Picture(page, "Star", "star-off", x + 166f + i * 14f, y + 9f));
            hpIcon = Picture(page, "HpIcon", "hp", x, y + 46f);
            hp = Words(page, "Hp", x + 20f, y + 45f, 60f, 16f, 15f, PixelUi.Cream);
            attackIcon = Picture(page, "AttackIcon", "atk", x + 82f, y + 45f);
            attack = Words(page, "Attack", x + 102f, y + 45f, 60f, 16f, 15f, PixelUi.Cream);
            words = Words(page, "Words", x, y + 63f, 224f, 14f, 10f, PixelUi.CreamSoft);
            act = PixelUi.Press(page, "Act", string.Empty, PixelUi.Skin.Green, Mathf.RoundToInt(10f * dot));
            At(act, x, y + 79f, 222f, 25f);
            actLabel = act.GetComponentInChildren<Text>();
            act.onClick.AddListener(Press);

            HeroRosterEntryJson[] all = Roster.Where(h => h != null && !string.IsNullOrWhiteSpace(h.id)).Take(7).ToArray();
            for (int i = 0; i < all.Length; i++) Deal(all[i], i);
            Deal(null, all.Length);
            pick = Picture(page, "Pick", "pick", 0f, 0f);
        }

        private void Deal(HeroRosterEntryJson entry, int place)
        {
            var card = new Card { Entry = entry, Id = entry == null ? HeroPortrait.Zincrae : entry.id.Trim() };
            float x = Cards.x + place % 4 * StepX, y = Cards.y + place / 4 * StepY;
            card.Node = At(PixelUi.Node(page, "Card_" + card.Id), x + CardWide * .5f, y + CardHigh * .5f, CardWide, CardHigh);
            card.Node.pivot = new Vector2(.5f, .5f);
            int grade = entry == null ? -1 : SummonRules.GradeOf(entry.grade);
            card.Frame = Picture(card.Node, "Frame", "card-" + (entry == null ? 4 : grade), 0f, 0f);
            card.Frame.raycastTarget = true;
            card.Face = Portrait(card.Node, "Face", Niche.x, Niche.y, Niche.width, Niche.height);
            if (MusterPictures.Get("gem-" + (entry == null ? 4 : grade))) Picture(card.Node, "Gem", "gem-" + (entry == null ? 4 : grade), CardWide * .5f - 14f, 104f);
            card.Name = Words(card.Node, "Name", 4f, 118f, CardWide - 8f, 15f, 10f, PixelUi.Cream, TextAnchor.MiddleCenter);
            card.Name.text = entry == null ? MusterRules.Caller : entry.name;
            for (int i = 0; entry != null && i < SummonRules.Grades.Length; i++) Picture(card.Node, "Star", i <= grade ? "star-on" : "star-off", 22f + i * 15f, 134f);
            card.Low = Words(card.Node, "Low", 4f, entry == null ? 135f : 150f, CardWide - 8f, 13f, 10f, PixelUi.CreamSoft, TextAnchor.MiddleCenter);
            card.Lock = Picture(card.Node, "Lock", "lock", 36f, 68f);
            card.Lock.enabled = false;
            card.Tag = Picture(card.Node, "Tag", "tag-out", -4f, 7f);
            card.TagWords = Words(card.Node, "TagWords", 1f, 8f, 50f, 15f, 10f, PixelUi.Cream, TextAnchor.MiddleCenter);
            card.Tag.enabled = card.TagWords.enabled = false;

            var button = card.Frame.gameObject.AddComponent<Button>();
            button.targetGraphic = card.Frame;
            button.transition = Selectable.Transition.None;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.onClick.AddListener(() => { LetGo(); Choose(card.Id); });
            HonourPointer.On(card.Frame.gameObject, over => card.Over = over);
            cards.Add(card);
        }

        private RectTransform At(Component node, float x, float y, float w, float h) => PixelUi.At(node, x * dot, y * dot, w * dot, h * dot);

        private Image Picture(RectTransform on, string name, string picture, float x, float y)
        {
            Sprite sprite = MusterPictures.Get(picture);
            Image image = PixelUi.Icon(on, name, sprite);
            image.preserveAspect = false;
            Vector2 size = sprite ? sprite.rect.size : Vector2.zero;
            At(image, x, y, size.x, size.y);
            return image;
        }

        private Image Dust(RectTransform on)
        {
            Image image = PixelUi.Icon(on, "Mote", HonourPictures.Get("twinkle-0"));
            At(image, 0f, 0f, 15f, 15f);
            return image;
        }

        private RawImage Portrait(RectTransform on, string name, float x, float y, float w, float h)
        {
            var raw = PixelUi.Node(on, name).gameObject.AddComponent<RawImage>();
            raw.raycastTarget = false;
            At(raw, x, y, w, h);
            return raw;
        }

        private Text Words(RectTransform on, string name, float x, float y, float w, float h, float size, Color color, TextAnchor align = TextAnchor.MiddleLeft)
        {
            Text text = PixelUi.Label(on, name, string.Empty, Mathf.RoundToInt(size * dot), color, align);
            PixelUiInk.Shade(text);
            At(text, x, y, w, h);
            return text;
        }

        // ---- the show ----------------------------------------------------------------------------------------------------------------------

        private void Show(float step)
        {
            if (!Mathf.Approximately(dot, Dot()))                                                   // another window size, another dot
            {
                Build();
                Refresh();
            }

            age += step;
            float spring = Mathf.Clamp01(age / .18f);
            page.localScale = Vector3.one * (spring >= 1f ? 1f : 1f + .07f * (Mathf.Sin(spring * Mathf.PI * 1.35f) - (1f - spring)));

            int now = Mathf.CeilToInt(HeroSwapCooldownBridge.GetRemainingSeconds());
            if (now != second || said != null && age - saidAt > SaysFor)                            // the wait runs down on the button
            {
                if (age - saidAt > SaysFor) said = null;
                second = now;
                Tell();
            }

            Card on = cards.Find(c => c.Id == chosen);
            int grade = on?.Entry == null ? CallerLight : SummonRules.GradeOf(on.Entry.grade);
            bool met = on == null || on.Met;
            burst.sprite = MusterPictures.Get($"burst-{grade}-{(int)(age * 5f) % Bursts}");
            burst.color = met ? Color.white : new Color(.46f, .44f, .54f);

            float since = age - shownAt, hop = Mathf.Clamp01(since / HopFor);
            figure.anchoredPosition = new Vector2(0f, (Mathf.Round(12f * Mathf.Sin(hop * Mathf.PI)) - Mathf.Round(26f * (1f - Mathf.Clamp01(since / .12f))) - Mathf.Round(.5f + .5f * Mathf.Sin(age * 1.7f))) * dot);
            bool blink = met && since > 1f && Mathf.Repeat(since, 3.4f) > 3.24f;
            if (blink != shut && on != null)
            {
                shut = blink;
                Paint(hero, on.Id, on.Met, grade, shut);
            }

            foreach ((Image mote, float phase, float x, float speed) in motes)
            {
                float t = Mathf.Repeat(phase + age * speed * .6f, 1f);
                Put(mote, x + Mathf.Sin(age * .9f + phase * 17f) * 5f, Mathf.Lerp(224f, 30f, t), Mathf.Sin(t * Mathf.PI) * (met ? .85f : .35f), (int)(phase * 40f) % 2);
            }

            float spray = age - sparkedAt;                                                          // the one who goes out does so in a shower of light
            for (int i = 0; i < sparks.Count; i++)
            {
                float way = i * 2.399f, far = (46f + i * 37 % 60) * (1f - Mathf.Pow(1f - Mathf.Clamp01(spray / .7f), 3f));
                Put(sparks[i], 98f + Mathf.Cos(way) * far, 128f + Mathf.Sin(way) * far * .9f + 40f * spray * spray, spray < 1f ? 1.6f * (1f - spray) : 0f, Mathf.Clamp((int)(spray * 9f), 0, 3));
            }

            foreach (Card card in cards)
            {
                card.Grown = Mathf.MoveTowards(card.Grown, card.Over ? 1f : 0f, step * 9f);
                float dealt = Mathf.Clamp01((age - .05f - cards.IndexOf(card) * .035f) / .2f);       // dealt one after the other
                card.Node.anchoredPosition = new Vector2(card.Node.anchoredPosition.x, -(Cards.y + cards.IndexOf(card) / 4 * StepY + CardHigh * .5f - Mathf.Round(3f * card.Grown) + Mathf.Round(16f * (1f - dealt) * (1f - dealt))) * dot);
                Color tint = card.Met || card == on || card.Over ? Color.white : new Color(.72f, .70f, .78f);
                card.Frame.color = new Color(tint.r, tint.g, tint.b, dealt);
            }

            if (on == null) return;
            Vector2 at = on.Node.anchoredPosition;
            pick.rectTransform.anchoredPosition = new Vector2(at.x - (CardWide * .5f + 5f) * dot, at.y + (CardHigh * .5f + 5f) * dot);
            pick.color = new Color(1f, 1f, 1f, .78f + .22f * Mathf.Sin(age * 4f));
        }

        private void Put(Image spark, float x, float y, float alpha, int frame)
        {
            spark.enabled = alpha > .01f;
            if (!spark.enabled) return;
            spark.sprite = HonourPictures.Get("twinkle-" + frame);
            spark.rectTransform.anchoredPosition = new Vector2(Mathf.Round(x), -Mathf.Round(y)) * dot;
            spark.color = new Color(1f, 1f, 1f, Mathf.Clamp01(alpha));
        }
    }
}
