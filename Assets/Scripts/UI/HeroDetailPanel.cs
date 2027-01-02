using System;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The achievements page, opened from the hero's bag: the active hero on a stage with their level, and beside it the shop, farming and
    /// fishing levels, each with a medal that grows finer and a road of rewards (<see cref="HonourRules"/>). It only shows what the
    /// progression systems hold. The game stands still while it is open, as it does behind the recipe book. HS6b.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HeroDetailPanel : MonoBehaviour
    {
        public static HeroDetailPanel Instance { get; private set; }

        public const string Title = "Achievements";
        private const string HostObjectName = "__HeroDetailPanelHost";
        private const int OverlayCanvasSortingOrder = short.MaxValue - 13;

        // Places in drawn dots, as in Doc/Dev/PixelArt/honours.py.
        private const float Wide = 736f, High = 440f, ShelfLeft = 272f, RoadLeft = 106f, RoadTop = 51f, RoadLong = 296f, HeroScale = 3f, Margin = 6f;
        private static readonly Rect Arch = new(40f, 54f, 192f, 280f);
        private static readonly Vector2 Feet = new(96f, 238f);                                   // on the pedestal, in the arch
        private static readonly float[] ShelfTops = { 60f, 180f, 300f };
        private const float CurtainWide = 100f, CurtainShows = 34f, CurtainFrom = .12f, CurtainFor = .8f, HopAt = .78f, HopFor = .32f, CountFor = .9f;
        private const int Bursts = 6, Motes = 16;

        private static readonly Color Gilt = new(1f, .85f, .48f), Asleep = new(.36f, .32f, .40f);
        private static readonly Color[] GradeInks = { PixelUi.CreamSoft, new(.56f, .82f, .98f), new(.88f, .66f, .96f), Gilt };
        private static readonly string[] Grades = { "Common", "Rare", "Epic", "Legendary" };

        private Canvas rootCanvas;
        private bool panelOpen, systemsSubscribed;
        private RectTransform page, curtainLeft, curtainRight, figure;
        private Image burst, hero;
        private Text heroName, heroGrade, count;
        private float dot, age;
        private readonly List<Track> tracks = new();
        private readonly List<(Image image, float phase, float x, float speed)> motes = new();
        private readonly List<(Image image, float born)> twinkles = new();
        private float nextTwinkle;

        /// <summary>One level on the page: its medal with the ring of experience, its road and its words.</summary>
        private sealed class Track
        {
            public HeroDetailBarKind Kind;
            public SkillProgressionRules.ExpProgress Now;
            public IReadOnlyList<HonourRules.Gift> Gifts;
            public RectTransform Medal, Gleam, GleamRoom;
            public Image Setting, Ring, Flow;
            public Text Level, Exp, Percent, Note;
            public readonly List<(RectTransform node, Image frame, Image picture, Image shut, Text level)> Badges = new();
            public float Shown = -1f, Delay, PopAt;                                                // Shown: how far the road is drawn, in levels
            public int Setted = -1, Lit = -1, Pointed = -1;
            public float Long;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!Application.isPlaying || FindFirstObjectByType<HeroDetailPanel>() != null) return;
            new GameObject(HostObjectName).AddComponent<HeroDetailPanel>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            TrophyRuntime.Install(this);
            DontDestroyOnLoad(gameObject);
            rootCanvas = PixelUi.Overlay(transform, "HeroDetailCanvas", OverlayCanvasSortingOrder);
            rootCanvas.gameObject.SetActive(false);
        }

        private void Start() => TrySubscribeSystems();

        private void OnDestroy()
        {
            UnsubscribeSystems();
            if (panelOpen) MenuPause.Release();
            if (Instance == this) Instance = null;
        }

        public bool IsPanelOpen => panelOpen;

        public void RefreshIfOpen()
        {
            if (panelOpen) RefreshAll();
        }

        public void Open() => SetPanelOpen(true);
        public void Close() => SetPanelOpen(false);
        public void Toggle() => SetPanelOpen(!panelOpen);

        private void SetPanelOpen(bool open)
        {
            if (panelOpen == open || !rootCanvas) return;
            panelOpen = open;
            rootCanvas.gameObject.SetActive(open);
            if (!open)
            {
                MenuPause.Release();
                return;
            }

            MenuPause.Hold();
            TrySubscribeSystems();
            if (!page || !Mathf.Approximately(dot, Dot())) Build();
            age = nextTwinkle = 0f;
            for (int i = 0; i < tracks.Count; i++)
            {
                tracks[i].Shown = 0f;
                tracks[i].Lit = tracks[i].Setted = tracks[i].Pointed = -1;
                tracks[i].Delay = tracks[i].PopAt = i == 0 ? .30f : .22f + .16f * i;                // the hero first, then the shelves from top to bottom
            }

            RefreshAll();
            Move(0f);
        }

        /// <summary>Everything where it comes to rest, without the show.</summary>
        internal void Settle()
        {
            for (int i = 0; i < 80; i++) Move(.05f);
        }

        // ---- what it listens to ------------------------------------------------------------------------------------------------------------

        private void TrySubscribeSystems()
        {
            if (systemsSubscribed) return;
            if (HeroProgressionSystem.Instance is { } progression && progression)
            {
                progression.OnExpChanged += HandleExpChanged;
                systemsSubscribed = true;
            }

            if (SkillProgressionSystem.Instance is { } skills && skills)
            {
                skills.OnSkillExpChanged += HandleSkillExpChanged;
                systemsSubscribed = true;
            }

            if (HeroUnlockStateSystem.Instance is { } unlock && unlock)
            {
                unlock.OnActiveHeroChanged += HandleActiveHeroChanged;
                systemsSubscribed = true;
            }

            if (MerchantProgressionSystem.Instance is { } merchant && merchant)
            {
                merchant.OnExpChanged += HandleMerchantExpChanged;
                systemsSubscribed = true;
            }
        }

        private void UnsubscribeSystems()
        {
            if (!systemsSubscribed) return;
            if (HeroProgressionSystem.Instance is { } progression) progression.OnExpChanged -= HandleExpChanged;
            if (SkillProgressionSystem.Instance is { } skills) skills.OnSkillExpChanged -= HandleSkillExpChanged;
            if (HeroUnlockStateSystem.Instance is { } unlock) unlock.OnActiveHeroChanged -= HandleActiveHeroChanged;
            if (MerchantProgressionSystem.Instance is { } merchant) merchant.OnExpChanged -= HandleMerchantExpChanged;
            systemsSubscribed = false;
        }

        private void HandleExpChanged(string heroId, int totalExp, int level) => RefreshIfOpen();
        private void HandleSkillExpChanged(string heroId, SkillTrack track, int totalExp, int level) => RefreshIfOpen();
        private void HandleActiveHeroChanged(string heroId) => RefreshIfOpen();
        private void HandleMerchantExpChanged(int totalExp, int level) => RefreshIfOpen();

        private void RefreshAll()
        {
            string heroId = HeroUnlockStateSystem.Instance?.ActiveHeroId ?? HeroProgressionRules.MerchantHeroId;
            HeroRosterEntryJson entry = HeroProgressionDataCatalog.HeroRoster?.heroes?.FirstOrDefault(h => h != null && string.Equals(h.id, heroId.Trim(), StringComparison.Ordinal));
            string grade = entry?.grade ?? Grades[0];
            heroName.text = entry?.name ?? heroId;
            heroGrade.text = grade;
            heroGrade.color = GradeInks[Mathf.Max(0, Array.IndexOf(Grades, grade))];
            hero.sprite = HeroSwapPortraitSprites.GetPortrait(heroId);
            hero.enabled = hero.sprite;
            if (hero.sprite)
            {
                Rect drawn = hero.sprite.rect;                                                      // it stands on its feet, wherever its picture ends
                hero.rectTransform.pivot = new Vector2(hero.sprite.pivot.x / drawn.width, hero.sprite.pivot.y / drawn.height);
                hero.rectTransform.sizeDelta = drawn.size * (dot * HeroScale);
            }

            SkillProgressionSystem skills = SkillProgressionSystem.Instance;
            foreach (Track track in tracks)
            {
                track.Now = track.Kind switch
                {
                    HeroDetailBarKind.HeroLevel => HeroDetailPanelUiRules.GetHeroProgress(HeroProgressionSystem.Instance ? HeroProgressionSystem.Instance.GetTotalExp(heroId) : 0),
                    HeroDetailBarKind.MerchantLevel => HeroDetailPanelMerchantUiRules.GetMerchantProgress(MerchantProgressionSystem.Instance ? MerchantProgressionSystem.Instance.GetTotalExp() : 0),
                    HeroDetailBarKind.FarmingSkill => HeroDetailPanelUiRules.GetSkillProgress(SkillTrack.Farming, skills ? skills.GetFarmingTotalExp(heroId) : 0),
                    _ => HeroDetailPanelUiRules.GetSkillProgress(SkillTrack.Fishing, skills ? skills.GetFishingTotalExp(heroId) : 0),
                };
                track.Percent.text = HeroDetailPanelUiRules.FormatPercentLabel(track.Now.isMax, track.Now.fill01);
                string exp = HeroDetailPanelUiRules.FormatExpLine(track.Kind, track.Now.isMax, track.Now.expInLevel, track.Now.expNeededInLevel);
                track.Exp.text = track.Kind == HeroDetailBarKind.HeroLevel ? exp.Replace(" (", "\n(") : exp;        // the plate is narrow
                Tell(track);
            }

            int all = tracks.Sum(t => t.Gifts.Count), got = tracks.Sum(t => t.Gifts.Count(g => g.Level <= t.Now.level));
            count.text = $"{got} of {all} rewards";
        }

        private static void Tell(Track track)
        {
            if (!track.Note) return;
            bool pointed = track.Pointed >= 0 && track.Pointed < track.Gifts.Count;
            track.Note.text = pointed ? HonourRules.Told(track.Gifts[track.Pointed], track.Now.level) : HonourRules.Next(track.Gifts, track.Now.level);
            track.Note.color = pointed ? PixelUi.Cream : PixelUi.CreamSoft;
        }

        // ---- how it is put together --------------------------------------------------------------------------------------------------------

        /// <summary>The dot of every other window, or a smaller one where the whole page would not fit: a narrow window must not lose the way out.</summary>
        private float Dot()
        {
            float scale = Mathf.Max(.01f, rootCanvas.scaleFactor);
            Rect screen = rootCanvas.pixelRect;
            return screen.width < 1f || screen.height < 1f ? PixelUi.Dot(rootCanvas) : Mathf.Min(PixelUi.Dot(rootCanvas), screen.width / scale / (Wide + Margin), screen.height / scale / (High + Margin));
        }

        private void Build()
        {
            for (int i = rootCanvas.transform.childCount - 1; i >= 0; i--) Destroy(rootCanvas.transform.GetChild(i).gameObject);
            tracks.Clear();
            motes.Clear();
            twinkles.Clear();
            dot = Dot();

            Image dim = PixelUi.Box(rootCanvas.transform, "Dim", PixelUi.Dim);
            PixelUi.Stretch(dim.rectTransform);
            page = PixelUi.Node(rootCanvas.transform, "Page");
            page.anchorMin = page.anchorMax = page.pivot = new Vector2(.5f, .5f);
            page.sizeDelta = new Vector2(Wide, High) * dot;
            TrophyTabs.Hang(page, dot, false);

            RectTransform opening = At(PixelUi.Node(page, "Opening"), Arch.x, Arch.y, Arch.width, Arch.height);
            opening.gameObject.AddComponent<RectMask2D>();
            burst = Picture(opening, "Burst", "burst-0", 0f, 0f);
            for (int i = 0; i < Motes; i++)
            {
                Image mote = Picture(opening, "Mote", "twinkle-" + i % 2, 0f, 0f);
                motes.Add((mote, i / (float)Motes, 14f + (i * 71 % 97) / 97f * 164f, .16f + (i * 37 % 11) / 110f));
            }

            Picture(opening, "Pedestal", "pedestal", 30f, 220f);
            figure = PixelUi.Node(opening, "Figure");
            Middle(figure, Feet.x, Feet.y, 0f, 0f);
            hero = PixelUi.Icon(figure, "Hero", null);
            hero.preserveAspect = false;
            curtainLeft = Picture(opening, "CurtainLeft", "curtain", 0f, 0f).rectTransform;
            curtainRight = Picture(opening, "CurtainRight", "curtain", 0f, 0f).rectTransform;
            curtainRight.localScale = new Vector3(-1f, 1f, 1f);

            Image hall = Picture(page, "Hall", "hall", 0f, 0f);
            PixelUiDrag.Hang(hall, fits: true);                                                                 // nothing under the page is pressed through it, and it is pulled aside by it
            TrophyTabs.Press(page, dot, false, () => GetComponent<TrophyRuntime>().Show(rootCanvas));
            Text title = Words(page, "Title", 228f, 21f, 280f, 28f, 20f, PixelUi.Cream, TextAnchor.MiddleCenter);
            title.text = Title;
            count = Words(page, "Count", 548f, 42f, 140f, 14f, 10f, Gilt, TextAnchor.MiddleRight);
            Button close = PixelUi.Press(page, "Close", "X", PixelUi.Skin.Red);
            At(close, Wide - 38f, 14f, 30f, 30f);
            close.onClick.AddListener(Close);

            heroName = Words(page, "HeroName", 110f, 348f, 128f, 17f, 15f, PixelUi.Cream);
            heroGrade = Words(page, "HeroGrade", 110f, 365f, 60f, 12f, 10f, Gilt);
            Track own = Begin(HeroDetailBarKind.HeroLevel, "hero", 60f, 382f);
            own.Level = Words(page, "HeroLevel", 164f, 365f, 74f, 12f, 10f, Gilt, TextAnchor.MiddleRight);
            Fill(own, page, "flow-hero", 110f, 380f, 126f, 8f);
            own.Exp = Words(page, "HeroExp", 110f, 390f, 98f, 23f, 10f, PixelUi.CreamSoft, TextAnchor.UpperLeft);
            own.Percent = Words(page, "HeroPercent", 204f, 390f, 34f, 12f, 10f, PixelUi.CreamSoft, TextAnchor.UpperRight);

            Shelf(HeroDetailBarKind.MerchantLevel, "trade", ShelfTops[0]);
            Shelf(HeroDetailBarKind.FarmingSkill, "farm", ShelfTops[1]);
            Shelf(HeroDetailBarKind.FishingSkill, "fish", ShelfTops[2]);
        }

        private Track Begin(HeroDetailBarKind kind, string seal, float x, float y)
        {
            var track = new Track { Kind = kind, Gifts = HonourRules.Gifts(kind) };
            track.Medal = Middle(PixelUi.Node(page, "Medal_" + kind), x, y, 96f, 96f);
            Picture(track.Medal, "Seal", "seal-" + seal, 22f, 22f);
            track.Setting = Picture(track.Medal, "Setting", "medal-0", 0f, 0f);
            track.Ring = Picture(track.Medal, "Ring", "ring", 16f, 16f);
            track.Ring.type = Image.Type.Filled;
            track.Ring.fillMethod = Image.FillMethod.Radial360;
            track.Ring.fillOrigin = (int)Image.Origin360.Top;
            tracks.Add(track);
            return track;
        }

        private void Fill(Track track, RectTransform on, string picture, float x, float y, float w, float h)
        {
            track.Long = w;
            track.Flow = Picture(on, "Flow", picture, x, y);
            track.Flow.type = Image.Type.Filled;
            track.Flow.fillMethod = Image.FillMethod.Horizontal;
            track.Flow.fillOrigin = (int)Image.OriginHorizontal.Left;
            track.GleamRoom = At(PixelUi.Node(on, "GleamRoom"), x, y, w, h);
            track.GleamRoom.gameObject.AddComponent<RectMask2D>();
            track.Gleam = Picture(track.GleamRoom, "Gleam", "gleam", -30f, 0f).rectTransform;
        }

        private void Shelf(HeroDetailBarKind kind, string seal, float top)
        {
            RectTransform shelf = At(PixelUi.Node(page, "Shelf_" + kind), ShelfLeft, top, 436f, 114f);
            Track track = Begin(kind, seal, ShelfLeft + 52f, top + 54f);
            Words(shelf, "Track", RoadLeft - 4f, 7f, 210f, 18f, 15f, PixelUi.Cream).text = HeroDetailPanelUiRules.FormatTrackLabel(kind);
            track.Level = Words(shelf, "Level", RoadLeft + RoadLong - 90f, 7f, 110f, 18f, 15f, Gilt, TextAnchor.MiddleRight);
            track.Exp = Words(shelf, "Exp", RoadLeft - 4f, 25f, 220f, 12f, 10f, PixelUi.CreamSoft);
            track.Percent = Words(shelf, "Percent", RoadLeft + RoadLong - 40f, 25f, 60f, 12f, 10f, PixelUi.CreamSoft, TextAnchor.MiddleRight);
            Fill(track, shelf, "flow-" + seal, RoadLeft, RoadTop, RoadLong, 10f);
            float last = Mathf.Max(1, MaxLevel(kind) - 1);
            for (int i = 0; i < track.Gifts.Count; i++)
            {
                HonourRules.Gift gift = track.Gifts[i];
                float x = RoadLeft + Mathf.Round(RoadLong * Mathf.Clamp01((gift.Level - 1) / last));
                RectTransform node = Middle(PixelUi.Node(shelf, "Badge_" + gift.Level), x, RoadTop + 5f, 34f, 36f);
                Image frame = Picture(node, "Setting", "badge-off", 0f, 0f);
                frame.raycastTarget = true;
                Image picture = Picture(node, "Gift", gift.Picture, 7f, 8f), shut = Picture(node, "Lock", "lock", 20f, 21f);
                Text level = Words(shelf, "BadgeLevel_" + gift.Level, x - 20f, 75f, 40f, 11f, 10f, PixelUi.CreamSoft, TextAnchor.MiddleCenter);
                level.text = gift.Level.ToString();
                track.Badges.Add((node, frame, picture, shut, level));
                int which = i;
                HonourPointer.On(frame.gameObject, over => { track.Pointed = over ? which : track.Pointed == which ? -1 : track.Pointed; Tell(track); });
            }

            track.Note = Words(shelf, "Note", RoadLeft - 4f, 86f, 324f, 24f, 10f, PixelUi.CreamSoft, TextAnchor.UpperLeft);
        }

        private static int MaxLevel(HeroDetailBarKind kind) => kind switch
        {
            HeroDetailBarKind.MerchantLevel => MerchantProgressionRules.GetMaxLevel(),
            HeroDetailBarKind.FarmingSkill => SkillProgressionRules.GetMaxLevel(SkillTrack.Farming),
            _ => SkillProgressionRules.GetMaxLevel(SkillTrack.Fishing),
        };

        private RectTransform At(Component node, float x, float y, float w, float h) => PixelUi.At(node, x * dot, y * dot, w * dot, h * dot);

        private RectTransform Middle(RectTransform node, float x, float y, float w, float h)
        {
            At(node, x, y, w, h);
            node.pivot = new Vector2(.5f, .5f);
            return node;
        }

        private Image Picture(RectTransform on, string name, string picture, float x, float y)
        {
            Sprite sprite = HonourPictures.Get(picture);
            Image image = PixelUi.Icon(on, name, sprite);
            image.preserveAspect = false;
            Vector2 size = sprite ? sprite.rect.size : Vector2.zero;
            At(image, x, y, size.x, size.y);
            return image;
        }

        private Text Words(RectTransform on, string name, float x, float y, float w, float h, float size, Color color, TextAnchor align = TextAnchor.MiddleLeft)
        {
            Text text = PixelUi.Label(on, name, string.Empty, Mathf.RoundToInt(size * dot), color, align);
            PixelUiInk.Shade(text);
            At(text, x, y, w, h);
            return text;
        }

        // ---- the show ----------------------------------------------------------------------------------------------------------------------

        private void Update()
        {
            if (!panelOpen) return;
            if (!Mathf.Approximately(dot, Dot()))                                                   // another window size, another dot
            {
                float[] shown = tracks.Select(t => t.Shown).ToArray();
                Build();
                for (int i = 0; i < shown.Length; i++)
                {
                    tracks[i].Shown = shown[i];
                    tracks[i].PopAt = -1f;
                }

                RefreshAll();
            }

            Move(Mathf.Min(.05f, Time.unscaledDeltaTime));
        }

        // After everyone's Update: the bag listens to the same two keys, and would hear them as soon as the page is gone. Escape closes the
        // page and leaves the bag it lies on, I puts both away.
        private void LateUpdate()
        {
            if (!panelOpen) return;
            if (ShortcutKeys.Down(KeyCode.I)) HeroInventoryPanelOpenBridge.CloseAll();
            else if (Input.GetKeyDown(KeyCode.Escape)) Close();
        }

        private void Move(float step)
        {
            age += step;
            float spring = Mathf.Clamp01(age / .18f);
            page.localScale = Vector3.one * (spring >= 1f ? 1f : 1f + .07f * (Mathf.Sin(spring * Mathf.PI * 1.35f) - (1f - spring)));

            float drawn = Mathf.Clamp01((age - CurtainFrom) / CurtainFor);
            drawn = 1f - Mathf.Pow(1f - drawn, 3f);
            float gone = Mathf.Round(drawn * (CurtainWide - CurtainShows));
            curtainLeft.anchoredPosition = new Vector2(-gone * dot, 0f);
            curtainRight.anchoredPosition = new Vector2((Arch.width + gone) * dot, 0f);              // mirrored, so its left is its right
            burst.sprite = HonourPictures.Get("burst-" + (int)(age * 5f) % Bursts);

            float hop = Mathf.Clamp01((age - HopAt) / HopFor);
            figure.anchoredPosition = new Vector2(Feet.x * dot, (-Feet.y + Mathf.Round(Mathf.Sin(hop * Mathf.PI) * 14f)) * dot);
            foreach ((Image mote, float phase, float x, float speed) in motes)
            {
                float t = Mathf.Repeat(phase + age * speed * .6f, 1f);
                At(mote, Mathf.Round(x + Mathf.Sin(age * .9f + phase * 17f) * 5f), Mathf.Round(Mathf.Lerp(236f, 34f, t)), 15f, 15f);
                mote.color = new Color(1f, 1f, 1f, Mathf.Sin(t * Mathf.PI) * .85f);
            }

            foreach (Track track in tracks) Move(track, step);
            Twinkle();
        }

        private void Move(Track track, float step)
        {
            float target = HonourRules.Way(track.Now), last = Mathf.Max(1, track.Now.maxLevel - 1);
            if (age >= track.Delay) track.Shown = Mathf.MoveTowards(track.Shown, target, Mathf.Max(target, 1f) / CountFor * step);
            bool full = track.Shown >= last;
            int level = Mathf.Min(track.Now.maxLevel, 1 + Mathf.FloorToInt(track.Shown + .0005f));
            track.Level.text = HeroDetailPanelUiRules.FormatLevelFraction(level, track.Now.maxLevel);
            track.Ring.fillAmount = full ? 1f : track.Shown - Mathf.Floor(track.Shown + .0005f);
            track.Ring.color = HeroDetailPanelUiRules.GetBarColor(track.Kind, full);

            // The hero has no road: the bar on the plate is the experience of this level.
            float part = track.Badges.Count > 0 ? track.Shown / last : track.Ring.fillAmount;
            track.Flow.fillAmount = Mathf.Round(part * track.Long) / track.Long;
            track.GleamRoom.sizeDelta = new Vector2(Mathf.Round(part * track.Long) * dot, track.GleamRoom.sizeDelta.y);
            track.Gleam.anchoredPosition = new Vector2(Mathf.Round(Mathf.Repeat(age * 150f + track.Delay * 400f, 620f) - 40f) * dot, 0f);

            int setting = HonourRules.Medal(level, track.Now.maxLevel);
            if (setting != track.Setted)
            {
                if (track.Setted >= 0) track.PopAt = age;
                track.Setted = setting;
                track.Setting.sprite = HonourPictures.Get("medal-" + setting);
            }

            track.Medal.localScale = Vector3.one * Pop(age - track.PopAt, track.PopAt <= track.Delay);
            int lit = track.Gifts.Count(g => g.Level <= level);
            if (lit == track.Lit) return;
            for (int i = 0; i < track.Badges.Count; i++)
            {
                var (_, frame, picture, shut, words) = track.Badges[i];
                bool on = i < lit;
                frame.sprite = HonourPictures.Get(on ? "badge-on" : "badge-off");
                picture.color = on ? Color.white : Asleep;
                shut.enabled = !on;
                words.color = on ? Gilt : PixelUi.CreamSoft;
                if (on && i >= track.Lit && track.Lit >= 0) Spark(frame.rectTransform, 9f, 10f);
            }

            track.Lit = lit;
        }

        /// <summary>From nothing to a little too large and back, or, for what is already there, only the last of it.</summary>
        private static float Pop(float since, bool first)
        {
            if (since < 0f) return first ? 0f : 1f;
            float t = Mathf.Clamp01(since / .32f);
            return t >= 1f ? 1f : first ? Mathf.Sin(t * Mathf.PI * .62f) / Mathf.Sin(Mathf.PI * .62f) * (1f + .18f * Mathf.Sin(t * Mathf.PI)) : 1f + .16f * Mathf.Sin(t * Mathf.PI);
        }

        private void Twinkle()
        {
            if (age >= nextTwinkle)
            {
                nextTwinkle = age + .16f;
                Track on = tracks[UnityEngine.Random.Range(0, tracks.Count)];
                if (on.Setted > 0 && age > on.Delay + .4f)
                {
                    float turn = UnityEngine.Random.value * Mathf.PI * 2f, far = UnityEngine.Random.Range(26f, 38f);
                    Spark(on.Medal, 48f + Mathf.Cos(turn) * far - 7f, 48f + Mathf.Sin(turn) * far - 7f);
                }
            }

            for (int i = twinkles.Count - 1; i >= 0; i--)
            {
                (Image image, float born) = twinkles[i];
                int frame = (int)((age - born) / .09f);
                if (image && frame < 4)
                {
                    image.sprite = HonourPictures.Get("twinkle-" + frame);
                    continue;
                }

                if (image) Destroy(image.gameObject);
                twinkles.RemoveAt(i);
            }
        }

        private void Spark(RectTransform on, float x, float y) => twinkles.Add((Picture(on, "Twinkle", "twinkle-0", Mathf.Round(x), Mathf.Round(y)), age));
    }
}
