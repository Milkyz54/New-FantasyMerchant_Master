using System.Collections.Generic;
using FantasyMerchant.Hero;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Shows how a hero answers a boss's heart, or that nobody does, and then gives the game back. Zincrae listens to the heart, it bursts
    /// into light, the shapes of all who could come run past in it, and one stays. Its eyes open; then it lands in a place of its own. The game
    /// stands still meanwhile. Skip or Esc goes straight to the answer; what is shown was drawn and saved before. The pictures are painted by
    /// Doc/Dev/PixelArt/summon.py, splash.py and heroes.py.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SummonScene : MonoBehaviour
    {
        public enum Part { Listen, Call, Eyes, Answer }

        private const int Order = short.MaxValue - 3;
        private const float TopBar = 72f, WordsBar = 176f, Fade = .45f;                             // bars in reference pixels, four to a drawn one
        private const float Middle = 240f, Ground = 206f, Floor = 270f - WordsBar / 4f;             // the circle, and where the words begin, on the stage
        private const float Apart = 118f;                                                           // between two shapes that run past
        private const int Sparks = 40, Behind = 24;                                                 // of the sparks, so many are behind the hero
        private const float SeerLeft = 131f, SeerTop = 5f, HeroTop = 5f;                            // the large pictures on the stage
        private static readonly Vector2 InHands = new(243f, 187f), High = new(240f, 104f);          // where the heart is held, and where it bursts

        private static readonly Color Gilt = new(1f, .85f, .48f), Dark = new(.05f, .04f, .12f);
        private static readonly string[] Drop = { "back", "dark", "sky", "rays", "circle", "wave", "pillar", "zincrae", "shape:0", "shape:1", "shape:2" }, Near = { "hero", "heart" }, Over = { "night", "eyes", "edge:0", "edge:1" };

        private static SummonScene live;

        private readonly Dictionary<string, Texture2D[]> art = new();
        private readonly List<Image> stars = new();
        private List<string> callers = new();
        private IntroStoryStage stage;
        private RectTransform scene;
        private Image veil;
        private Text words, title, small, grade;
        private Button skip, close;
        private AudioSource voice;
        private string hero, heroName, line = string.Empty;
        private Part part;
        private float age, wordsAge, before = 1f, settledAt;
        private int left, rank, stays, highest, lamp, shown, spoken, ticked, starred;
        private float gone;
        private bool leaving, skipped;

        public static bool IsVisible => live != null;
        public static Part Now => live ? live.part : Part.Listen;
        /// <summary>How many seconds this part has been on.</summary>
        public static float Age => live ? live.age : 0f;
        /// <summary>Who has come; null when nobody has.</summary>
        public static string Hero => live ? live.hero : null;

        /// <summary>This hero answers. False when it cannot be shown; the hero is won all the same.</summary>
        public static bool ShowUnlock(string heroId, int rollsLeft) => HeroPortrait.Knows(heroId) && Begin(heroId.Trim(), rollsLeft);

        /// <summary>The heart falls silent.</summary>
        public static bool ShowFailure(int rollsLeft) => Begin(null, rollsLeft);

        private static bool Begin(string heroId, int rollsLeft)
        {
            if (!Application.isPlaying || live || !HeroPortrait.Knows(HeroPortrait.Zincrae)) return false;
            var host = new GameObject("__SummonScene");
            DontDestroyOnLoad(host);
            live = host.AddComponent<SummonScene>();
            live.Take(heroId, rollsLeft);
            return true;
        }

        private void Take(string heroId, int rollsLeft)
        {
            before = Time.timeScale <= 0f ? 1f : Time.timeScale;
            Time.timeScale = 0f;
            hero = heroId;
            left = rollsLeft;
            HeroRosterEntryJson[] roster = HeroProgressionDataCatalog.HeroRoster?.heroes;
            HeroUnlockStateSystem unlock = HeroUnlockStateSystem.Instance;
            callers = SummonRules.Callers(roster, id => unlock && unlock.IsUnlocked(id), hero);
            callers.RemoveAll(id => !HeroPortrait.Knows(id));
            HeroRosterEntryJson entry = roster == null ? null : System.Array.Find(roster, h => h != null && h.id == hero);
            heroName = string.IsNullOrWhiteSpace(entry?.name) ? hero : entry.name.Trim();
            rank = SummonRules.GradeOf(entry?.grade);
            // A light that will go out does not climb high, so that it promises nothing.
            highest = hero == null ? Random.Range(0, 2) : rank;
            stays = SummonRules.Stays(callers.Count, hero == null ? Random.Range(0, Mathf.Max(1, callers.Count)) : callers.IndexOf(hero));
            voice = gameObject.AddComponent<AudioSource>();
            voice.playOnAwake = false;
            voice.ignoreListenerPause = true;
            stage = IntroStoryStage.Create(transform, Order);
            stage.Direct = Move;
            Build();
            var layers = new List<StoryLayer>();
            void Put(IEnumerable<string> actors) { foreach (string actor in actors) layers.Add(new StoryLayer(actor, StoryLayer.Move.Actor, 0f, 0f)); }
            Put(Drop);
            for (int i = 0; i < Sparks; i++)
            {
                if (i == Behind) Put(Near);
                layers.Add(new StoryLayer("spark:" + i, StoryLayer.Move.Actor, 0f, 0f));
            }

            layers.Add(new StoryLayer("front", StoryLayer.Move.Actor, 0f, 0f));
            Put(Over);
            Open(Part.Listen);
            stage.Show(new StoryPage { Id = "summon", Layers = layers.ToArray(), Dust = new Color(.80f, .86f, 1f, .7f), Rise = 9f });
            scene = (RectTransform)stage.transform.Find("Scene");
            Step(0f);
        }

        private void OnDestroy()
        {
            if (live != this) return;
            live = null;
            if (Time.timeScale == 0f) Time.timeScale = before;
        }

        // ---- the words around the stage ----------------------------------------------------------------------------------------------------

        private void Build()
        {
            Canvas front = PixelUi.Overlay(transform, "SummonWords", Order + 1);
            veil = PixelUi.Box(front.transform, "Veil", Color.black);
            PixelUi.Stretch(veil.rectTransform);
            veil.raycastTarget = false;
            Bar(front, "BarTop", 1f, TopBar);
            Transform low = Bar(front, "BarLow", 0f, WordsBar).transform;
            words = Line(low, "Line", PixelUi.HeadText, PixelUi.Cream, 60f, WordsBar);
            title = Line(low, "Name", PixelUi.TitleText + PixelUi.SmallText, Gilt, 30f, 66f);
            small = Line(low, "Small", PixelUi.SmallText, PixelUi.CreamSoft, 134f, 26f);
            grade = Line(low, "Grade", PixelUi.HeadText, Gilt, 10f, 60f, TextAnchor.MiddleLeft);
            skip = Press(front.transform, "Skip", SummonRules.SkipLabel, PixelUi.Skin.Wood, new Vector2(-34f, -9f), Vector2.one, new Vector2(190f, 54f), Skip);
            close = Press(low, "Close", SummonRules.CloseLabel, PixelUi.Skin.Gold, new Vector2(-40f, 0f), new Vector2(1f, .5f), new Vector2(210f, 62f), Leave);
            for (int i = 0; i < SummonRules.Grades.Length; i++)
            {
                Image star = PixelUi.Box(low, "Star", Color.white);
                star.raycastTarget = false;
                RectTransform rt = star.rectTransform;
                rt.anchorMin = rt.anchorMax = new Vector2(.5f, 1f);
                rt.pivot = new Vector2(.5f, .5f);
                rt.sizeDelta = Vector2.one * 24f * 3f;
                rt.anchoredPosition = new Vector2((i - (SummonRules.Grades.Length - 1) * .5f) * 78f, 6f);
                stars.Add(star);
            }
        }

        private static Button Press(Transform on, string name, string label, PixelUi.Skin skin, Vector2 at, Vector2 corner, Vector2 size, UnityEngine.Events.UnityAction does)
        {
            Button button = PixelUi.Press(on, name, label, skin);
            var rt = (RectTransform)button.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = corner;
            rt.anchoredPosition = at;
            rt.sizeDelta = size;
            button.onClick.AddListener(does);
            return button;
        }

        private static Text Line(Transform on, string name, int size, Color color, float top, float high, TextAnchor align = TextAnchor.MiddleCenter)
        {
            Text text = PixelUi.Label(on, name, string.Empty, size, color, align);
            PixelUiInk.Shade(text);
            RectTransform rt = text.rectTransform;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(.5f, 1f);
            rt.offsetMin = new Vector2(80f, -top - high);
            rt.offsetMax = new Vector2(-80f, -top);
            return text;
        }

        private static Image Bar(Canvas front, string name, float edge, float height)
        {
            Image bar = PixelUi.Frame(front.transform, name, PixelUi.Skin.Night);
            RectTransform rt = bar.rectTransform;
            rt.anchorMin = new Vector2(0f, edge);
            rt.anchorMax = new Vector2(1f, edge);
            rt.pivot = new Vector2(.5f, edge);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(0f, height);
            return bar;
        }

        // ---- what happens ------------------------------------------------------------------------------------------------------------------

        private void Open(Part next)
        {
            part = next;
            age = settledAt = 0f;
            spoken = ticked = -1;
            starred = 0;
            bool answer = part == Part.Answer, came = answer && hero != null;
            skip.gameObject.SetActive(!answer);
            close.gameObject.SetActive(answer);
            title.enabled = small.enabled = answer;
            grade.enabled = came;
            // While they talk the line has the whole bar; under a name it has its own row. Tall signs, and the marks above and below Thai letters, need all
            // the room from the stars down.
            bool tall = LanguageText.Tall;
            (float name, float line, float little) row = GameLanguage.Code == "th" ? (27f, 92f, 142f) : tall ? (30f, 91f, 140f) : (32f, 92f, 136f);
            Place(words, answer ? row.line : 0f, answer ? 42f : WordsBar);
            Place(small, row.little, 26f);
            Place(title, came ? row.name : 20f, came ? 56f : 60f);
            foreach (Image star in stars) star.enabled = came;
            Star();
            Say(part == Part.Call ? SummonRules.Calling : part != Part.Answer ? string.Empty : came ? SummonRules.Welcome(heroName) : SummonRules.Quiet);
            if (!answer) return;
            lamp = came ? rank : SummonRules.Lights.Length - 1;
            title.text = came ? heroName : SummonRules.QuietTitle;
            title.fontSize = PixelUi.TitleText + (tall ? PixelUi.SmallText / 2 : PixelUi.SmallText);
            title.color = came ? Color.Lerp(SummonRules.Lights[rank], Color.white, .25f) : PixelUi.CreamSoft;
            grade.text = came ? SummonRules.Grades[rank] : string.Empty;
            grade.color = Color.Lerp(SummonRules.Lights[rank], Color.white, .2f);
            small.text = came ? SummonRules.SwapHint : SummonRules.RollsLeft(left);
        }

        private static void Place(Text text, float top, float high)
        {
            text.rectTransform.offsetMin = new Vector2(text.rectTransform.offsetMin.x, -top - high);
            text.rectTransform.offsetMax = new Vector2(text.rectTransform.offsetMax.x, -top);
        }

        private void Say(string what)
        {
            line = what;
            wordsAge = 0f;
            shown = 0;
            words.text = string.Empty;
        }

        /// <summary>To the answer at once, without the light before it.</summary>
        public void Skip()
        {
            if (part == Part.Answer) return;
            Open(Part.Answer);
            skipped = true;
            settledAt = SummonRules.FlashSeconds;
            age = SummonRules.FlashSeconds;
        }

        /// <summary>From the answer back to the game.</summary>
        public void Leave()
        {
            if (part != Part.Answer || leaving) return;
            leaving = true;
            wordsAge = age;
        }

        private void Update()
        {
            bool esc = Input.GetKeyDown(KeyCode.Escape);
            if (part != Part.Answer)
            {
                if (esc) Skip();
                else if (part == Part.Listen && age > Fade && Onward()) Open(Part.Call);
            }
            else if (age - settledAt > SummonRules.ReadAfter && (esc || Onward())) Leave();
            Step(Mathf.Min(.1f, Time.unscaledDeltaTime));
        }

        private static bool Onward()
        {
            if (ShortcutKeys.Down(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || ShortcutKeys.Down(KeyCode.E)) return true;
            var events = UnityEngine.EventSystems.EventSystem.current;
            return Input.GetMouseButtonDown(0) && !(events && events.IsPointerOverGameObject());      // the buttons hear their own clicks
        }



        private void Step(float dt)
        {
            age += dt;
            if (leaving)
            {
                gone += dt;
                if (gone >= Fade)
                {
                    Finish();
                    return;
                }
            }

            if (part == Part.Listen)
            {
                for (int i = spoken + 1; i < SummonRules.Words.Length; i++)
                    if (age >= SummonRules.Words[i].at)
                    {
                        spoken = i;
                        Say(SummonRules.Words[i].line);
                    }

                if (age >= SummonRules.Listening) Open(Part.Call);
            }
            else if (part == Part.Call)
            {
                Run();
                if (age >= SummonRules.CallSeconds) Open(hero != null && Art("summon_eyes_" + hero).Length > 0 ? Part.Eyes : Part.Answer);
            }
            else if (part == Part.Eyes)
            {
                if (age >= SummonRules.Eyes) Open(Part.Answer);
            }
            else Star();

            Speak(dt);
            float dark = Mathf.Max(part == Part.Listen ? 1f - age / Fade : 0f, leaving ? gone / Fade : 0f);
            float white = ReduceMotion.Light * (part == Part.Answer && hero != null ? 1f - age / SummonRules.FlashSeconds : part == Part.Call ? .8f * (1f - Mathf.Abs(age - SummonRules.Rising) / .22f) : 0f);
            Color tone = dark > 0f ? Color.black : Color.white;
            tone.a = Mathf.Clamp01(Mathf.Max(dark, white));
            veil.color = tone;
            if (part == Part.Eyes) white = Mathf.Max(1f - age / .14f, (age - SummonRules.Eyes + .10f) / .10f);
            float shake = ReduceMotion.Shaking * (part == Part.Answer && hero != null ? Mathf.Clamp01(1.5f - age / .4f) : part == Part.Call ? Mathf.Clamp01((age - SummonRules.CallSeconds + SummonRules.Holding) / SummonRules.Holding) * .6f : 0f);
            if (scene) scene.anchoredPosition = shake <= 0f ? Vector2.zero : new Vector2(Mathf.Round(3f * shake * Mathf.Sin(age * 71f)), Mathf.Round(3f * shake * Mathf.Sin(age * 93f)));
        }

        private void Run()
        {
            float run = age - SummonRules.Rising;
            if (run < 0f) return;
            lamp = SummonRules.Light(run, highest);
            int now = Mathf.RoundToInt(SummonRules.Gone(run, stays));
            if (now != ticked) Note(.8f + .05f * now);                                              // a tick for every shape, higher and higher
            ticked = now;
        }

        // The stars of the grade come one after the other, and each sounds higher.
        private void Star()
        {
            if (hero == null) return;
            for (int i = 0; i < stars.Count; i++)
            {
                float since = age - .35f - i * .22f;
                bool on = i <= rank;
                Texture2D[] both = Art("summon_star");
                if (both.Length > 1) PixelStar(stars[i], both[on && since >= 0f ? 1 : 0]);
                float t = Mathf.Clamp01(since / .24f);
                stars[i].rectTransform.localScale = Vector3.one * (on && since >= 0f ? 1f + .7f * (1f - t) * (1f - t) : .8f);
                if (!on || since < 0f || starred > i) continue;
                starred = i + 1;
                Note(1.3f + .28f * i);
            }
        }

        private readonly Dictionary<Texture2D, Sprite> cut = new();

        private void PixelStar(Image star, Texture2D picture)
        {
            if (!cut.TryGetValue(picture, out Sprite sprite) || !sprite) cut[picture] = sprite = Sprite.Create(picture, new Rect(0f, 0f, picture.width, picture.height), new Vector2(.5f, .5f), 1f, 0, SpriteMeshType.FullRect);
            star.sprite = sprite;
        }

        // While the shapes run past, the piece of music that belongs to them ticks along.
        private void Note(float pitch)
        {
            if (part == Part.Answer) Sounds.SoundHost.Noise("tick", 1f, pitch);
        }

        private void Speak(float dt)
        {
            if (leaving) return;
            wordsAge += dt;
            int now = IntroStoryRules.LettersAt(line, wordsAge);
            if (now == shown) return;
            if (part == Part.Listen && now - shown < 6 && now % 2 == 0) RetroTextBlip.Speak(voice, line[now - 1], 1.18f);
            shown = now;
            words.text = shown >= line.Length ? line : line.Substring(0, shown) + "<color=#00000000>" + line.Substring(shown) + "</color>";
        }

        private void Finish()
        {
            live = null;
            Time.timeScale = before;
            Destroy(gameObject);
        }

        // ---- the actors --------------------------------------------------------------------------------------------------------------------

        private Texture2D[] Art(string picture)
        {
            if (!art.TryGetValue(picture, out Texture2D[] frames)) art[picture] = frames = IntroStoryStage.Load(picture);
            return frames;
        }

        private Color Glow => SummonRules.Lights[lamp];

        private void Move(string actor, RawImage raw, float t)
        {
            int cut_ = actor.IndexOf(':'), n = cut_ < 0 ? 0 : int.Parse(actor.Substring(cut_ + 1));
            switch (cut_ < 0 ? actor : actor.Substring(0, cut_))
            {
                case "back": Put(raw, First("summon_back"), 0f, 0f, Color.white); break;
                case "front": Put(raw, First("summon_front"), Mathf.Sin(t * .5f) * 1.5f, 0f, Faint(Color.white, part == Part.Answer && hero != null ? 0f : 1f)); break;
                case "sky": Sky(raw, t); break;
                case "wave": Wave(raw); break;
                case "night": Put(raw, Texture2D.whiteTexture, new Rect(0f, 0f, 1f, 1f), 0f, 0f, 480f, 270f, Faint(Dark, part == Part.Eyes ? .94f : 0f)); break;
                case "eyes": Eyes(raw); break;
                case "edge": Edge(raw, n); break;
                case "dark": Night(raw); break;
                case "rays": Rays(raw, t); break;
                case "circle": Circle(raw, t); break;
                case "pillar": Pillar(raw, t); break;
                case "zincrae": Zincrae(raw, t); break;
                case "shape": Shape(raw, n - 1); break;
                case "hero": Answers(raw, t); break;
                case "heart": Heart(raw); break;
                case "spark": Spark(raw, n, t); break;
            }
        }

        private Texture2D First(string picture) => Art(picture) is { Length: > 0 } all ? all[0] : null;

        private Texture2D Frame(string picture, float n) => Art(picture) is { Length: > 0 } all ? all[(int)Mathf.Repeat(n, all.Length)] : null;

        private static void Put(RawImage raw, Texture2D picture, float x, float y, Color color) => Put(raw, picture, new Rect(0f, 0f, 1f, 1f), x, y, picture ? picture.width : 0f, picture ? picture.height : 0f, color);

        private static void Put(RawImage raw, Texture2D picture, Rect of, float x, float y, float w, float h, Color color)
        {
            raw.enabled = picture && color.a > .01f;
            if (!raw.enabled) return;
            raw.texture = picture;
            raw.uvRect = of;
            raw.color = color;
            raw.rectTransform.sizeDelta = new Vector2(w, h);
            raw.rectTransform.anchoredPosition = new Vector2(Mathf.Round(x), -Mathf.Round(y));
        }

        private static Color Faint(Color color, float a) => new(color.r, color.g, color.b, Mathf.Clamp01(a));

        private float Running => part == Part.Call ? age - SummonRules.Rising : -1f;

        private void Night(RawImage raw)
        {
            float deep = part == Part.Listen ? .18f : part == Part.Call ? Mathf.Lerp(.18f, .56f, age / SummonRules.Rising) : hero != null ? .56f : .42f;
            Put(raw, Texture2D.whiteTexture, new Rect(0f, 0f, 1f, 1f), 0f, 0f, 480f, 270f, Faint(Dark, deep));
        }

        private void Rays(RawImage raw, float t)
        {
            float a = part == Part.Answer && hero != null ? Mathf.Lerp(.95f, .26f, (age - .15f) / 1.3f) * (.86f + .14f * Mathf.Sin(t * 2.3f)) : 0f;
            Put(raw, Frame("summon_rays", t * 7f), 0f, 0f, Faint(Color.Lerp(Glow, Color.white, .3f), a));
        }

        private void Circle(RawImage raw, float t)
        {
            float a = part switch
            {
                Part.Listen => .10f + .22f * SummonRules.Beat(age, 1.15f),                          // it already answers the heart a little
                Part.Call => Mathf.Lerp(.35f, 1f, age / SummonRules.Rising),
                _ => hero != null ? 0f : Mathf.Lerp(.7f, 0f, age / 1.6f)
            };
            Texture2D picture = Frame("summon_circle", t * (part == Part.Call ? 14f : 6f));
            if (picture) Put(raw, picture, Middle - picture.width * .5f, Ground - picture.height * .5f, Faint(part == Part.Listen ? SummonRules.Lights[0] : Glow, a));
        }

        private void Pillar(RawImage raw, float t)
        {
            float run = Running, a = run >= 0f ? Mathf.Clamp01(run / .35f) * (.80f + .20f * Mathf.Sin(t * 9f)) : part == Part.Answer && hero == null ? 1f - age / .7f : 0f;
            Texture2D picture = Frame("summon_pillar", t * 10f);
            if (!picture) return;
            float wide = part == Part.Answer ? Mathf.Max(.04f, 1f - age / .7f) : 1f;                 // when it dies it closes to a thread
            float w = Mathf.Round(picture.width * 1.3f * wide * .5f) * 2f;
            Put(raw, picture, new Rect(0f, 0f, 1f, 1f), Middle - w * .5f, Ground + 4f - picture.height, w, picture.height, Faint(Glow, a));
        }

        private void Zincrae(RawImage raw, float t)
        {
            bool quiet = part == Part.Answer && hero == null;
            float a = part == Part.Listen ? 1f : part == Part.Call ? 1f - age / .5f : quiet ? Mathf.Clamp01((age - .7f) / .5f) : 0f;
            bool shut = part != Part.Answer ? age < SummonRules.Words[1].at - .1f || part == Part.Call : age < 2.6f || Mathf.Repeat(age, 3.6f) > 3.45f;      // she listens with her eyes shut
            float beat = part == Part.Listen ? SummonRules.Beat(age, 1.15f) : 0f;
            (Texture2D picture, Rect of) = HeroPortrait.Large(HeroPortrait.Zincrae, shut);
            if (picture) Put(raw, picture, of, SeerLeft, SeerTop + Mathf.Round(.9f * Mathf.Sin(t * 1.6f)), picture.width * .5f, picture.height,
                Faint(Color.Lerp(new Color(.88f, .86f, .97f), new Color(1f, .86f, .90f), beat), a));
            else raw.enabled = false;
        }

        private void Heart(RawImage raw)
        {
            if (part != Part.Listen && (part != Part.Call || age >= SummonRules.Rising)) { raw.enabled = false; return; }
            bool rising = part == Part.Call;
            float up = rising ? Mathf.SmoothStep(0f, 1f, age / SummonRules.Rising) : 0f, beat = SummonRules.Beat(age, rising ? Mathf.Lerp(.6f, .18f, up) : 1.15f);
            Texture2D picture = Frame("summon_heart", Mathf.Round(beat * 2f));
            if (!picture) return;
            Vector2 at = Vector2.Lerp(InHands, High, up) + new Vector2(rising ? Mathf.Round(Mathf.Sin(age * 60f) * up * 1.6f) : 0f, 0f);
            Put(raw, picture, at.x - picture.width * .5f, at.y - picture.height * .5f + (rising ? 0f : Mathf.Round(.9f * Mathf.Sin(stage.Age * 1.6f))), Color.white);
        }

        // Three are in sight: the one in the light, the one before and the one to come.
        private void Shape(RawImage raw, int beside)
        {
            float run = Running;
            if (run < 0f || callers.Count == 0) { raw.enabled = false; return; }
            float gone_ = SummonRules.Gone(run, stays);
            int which = Mathf.RoundToInt(gone_) + beside;
            float off = which - gone_, near = Mathf.Clamp01(1f - Mathf.Abs(off));
            string who = callers[(which % callers.Count + callers.Count) % callers.Count];
            float only = Mathf.Clamp01((run - SummonRules.Running) / SummonRules.Holding);           // the last one stands alone
            Put(raw, HeroPortrait.Shade(who), Middle - HeroPortrait.Width * .5f + off * Apart, Floor - HeroPortrait.Height + 1f + Mathf.Round((1f - near) * 10f),
                Faint(Color.Lerp(Glow, Color.white, .15f + .6f * only), Mathf.Clamp01(run / .2f) * (.25f + .75f * near) * (beside == 0 ? 1f : 1f - only)));
        }

        // ---- the one who comes -------------------------------------------------------------------------------------------------------------

        // A slit of light that opens on two eyes; they come a little nearer all the while.
        private void Eyes(RawImage raw)
        {
            Texture2D picture = part == Part.Eyes ? First("summon_eyes_" + hero) : null;
            if (!picture) { raw.enabled = false; return; }
            float open = Slit, slide = Mathf.Round(46f * Mathf.Pow(1f - Mathf.Clamp01(age / .5f), 3f) - 7f * age), near = 1f + .05f * age;
            float w = 1f / near, h = open / picture.height / near;
            Put(raw, picture, new Rect((1f - w) * .5f - slide / 480f, (1f - h) * .5f, w, h), 0f, High.y + 18f - open * .5f, 480f, open, Color.white);
        }

        private float Slit => Mathf.Round(SummonRules.EyesHigh * Mathf.SmoothStep(.02f, 1f, age / SummonRules.EyesOpen) * .5f) * 2f;

        private void Edge(RawImage raw, int n)
        {
            float half = Slit * .5f + 1f;
            Put(raw, Texture2D.whiteTexture, new Rect(0f, 0f, 1f, 1f), 0f, High.y + 18f + (n == 0 ? -half - 2f : half - 1f), 480f, 3f, Faint(Color.Lerp(Glow, Color.white, .25f), part == Part.Eyes ? 1f : 0f));
        }

        private float Since => skipped ? age : Mathf.Max(0f, age - .04f);

        // The place that belongs to them; it comes to rest behind them and then sways a little the other way.
        private void Sky(RawImage raw, float t)
        {
            Texture2D picture = part == Part.Answer && hero != null ? First("summon_sky_" + hero) : null;
            if (!picture) { raw.enabled = false; return; }
            float near = 1.03f + .22f * Mathf.Pow(1f - Mathf.Clamp01(Since / .7f), 3f), w = picture.width * near, h = picture.height * near;
            Put(raw, picture, new Rect(0f, 0f, 1f, 1f), (480f - w) * .5f + 3f * Mathf.Sin(t * .6f), (270f - h) * .4f, w, h, Color.white);
        }

        // The ring that runs out from where they land.
        private void Wave(RawImage raw)
        {
            Texture2D picture = First("summon_circle");
            float since = Since, k = since / .55f;
            if (!picture || part != Part.Answer || hero == null || k >= 1f) { raw.enabled = false; return; }
            float w = picture.width * (.5f + 1.9f * k), h = picture.height * (.5f + 1.9f * k);
            Put(raw, picture, new Rect(0f, 0f, 1f, 1f), Middle - w * .5f, Ground - 6f - h * .5f, w, h, Faint(Color.Lerp(Color.white, Glow, k), 1.2f * (1f - k)));
        }

        private void Answers(RawImage raw, float t)
        {
            if (part != Part.Answer || hero == null) { raw.enabled = false; return; }
            (Texture2D picture, Rect of) = HeroPortrait.Large(hero, Mathf.Repeat(age, 3.3f) > 3.14f);
            if (!picture) (picture, of) = HeroPortrait.Get(hero);
            float wide = picture.width * of.width, high = picture.height, near = SummonRules.Landing(Since), top = picture.height > HeroPortrait.Height ? HeroTop : Floor - high + 1f;
            bool shape = Since < .13f;                                                              // for a moment only a shape of light
            if (shape && HeroPortrait.LargeShade(hero) is { } shade) (picture, of) = (shade, new Rect(0f, 0f, 1f, 1f));
            float w = wide * near, h = high * near, breath = near == 1f ? Mathf.Round(1.2f * Mathf.Sin(t * 1.7f)) : 0f;
            Put(raw, picture, of, Middle - w * .5f - 3f, top + (high - h) * .45f + breath, w, h, shape ? Color.Lerp(Glow, Color.white, .7f) : Color.white);
        }

        // Before: motes that rise in the light. After: what the light bursts into. Nobody came: a little ash.
        private void Spark(RawImage raw, int n, float t)
        {
            float a = Mathf.Repeat(n * .6180f, 1f), b = Mathf.Repeat(n * .7549f, 1f), x, y, alpha;
            if (part == Part.Answer && hero != null)
            {
                Mote(raw, n, a, b);
                return;
            }

            if (part == Part.Call)
            {
                float life = Mathf.Repeat(age * (.5f + .7f * b) + a, 1f), wide = Running < 0f ? 150f * (1f - age / SummonRules.Rising * .8f) : 84f;     // drawn in, then carried up
                x = Middle + Mathf.Sin(a * 40f + age * 2.4f) * wide * (.3f + .7f * b);
                y = Ground - life * (Running < 0f ? 100f : 190f);
                alpha = Mathf.Sin(life * Mathf.PI);
            }
            else if (part == Part.Answer)
            {
                x = Middle + (a - .5f) * 130f + 8f * Mathf.Sin(age * 1.7f + n);
                y = 80f + 120f * b + age * (14f + 12f * a);
                alpha = Mathf.Clamp01(1.9f - age - .4f * b);
            }
            else { raw.enabled = false; return; }

            float size = n % 5 == 0 ? 3f : n % 2 == 0 ? 2f : 1f;
            Put(raw, Texture2D.whiteTexture, new Rect(0f, 0f, 1f, 1f), x, y, size, size, Faint(Color.Lerp(Glow, Color.white, .45f), alpha));
        }

        // Thrown out from the middle when they land, then carried on by the air of their own place.
        private void Mote(RawImage raw, int n, float a, float b)
        {
            Texture2D sheet = First("summon_mote_" + hero);
            if (!sheet) { raw.enabled = false; return; }
            float since = Since, way = a * Mathf.PI * 2f, thrown = 1f - Mathf.Pow(1f - Mathf.Clamp01(since / 1.1f), 3f), far = (90f + 190f * b) * thrown;
            (float right, float down, float sway) = SummonRules.Drift(hero);
            float speed = .7f + .6f * Mathf.Repeat(n * .381f, 1f), free = Mathf.Max(0f, since - .35f);
            float x = Middle + Mathf.Cos(way) * far * 1.2f + right * speed * free + sway * Mathf.Sin(since * (1.1f + b) + n), y = 112f + Mathf.Sin(way) * far * .72f + down * speed * free;
            x = Mathf.Repeat(x + 20f, 520f) - 20f;                                                  // out on one side, in on the other
            y = Mathf.Repeat(y + 16f, 258f) - 16f;
            float high = sheet.height, size = high * (n >= Behind && n % 4 == 0 ? 2f : 1f);          // a few are very near
            int turn = (int)Mathf.Repeat(since * (3f + 3f * b) + n, 4f);
            Put(raw, sheet, new Rect(turn * .25f, 0f, .25f, 1f), x - size * .5f, y - size * .5f, size, size, Faint(Color.white, since * 12f));
        }
    }
}
