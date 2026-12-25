using System.Collections.Generic;
using FantasyMerchant.Hero;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Shows how a hero answers a boss's heart, or that nobody does, and then gives the game back. Zincrae listens to the heart, it bursts
    /// into light, the shapes of all who could come run past in it, and one stays. The game stands still meanwhile. Skip or Esc goes straight
    /// to the answer; what is shown was drawn and saved before. The pictures are painted by Doc/Dev/PixelArt/summon.py and heroes.py.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SummonScene : MonoBehaviour
    {
        public enum Part { Listen, Call, Answer }

        private const int Order = short.MaxValue - 3;
        private const float TopBar = 72f, WordsBar = 176f, Fade = .45f;                             // bars in reference pixels, four to a drawn one
        private const float Middle = 240f, Ground = 206f, Floor = 270f - WordsBar / 4f;             // the circle, and where the words begin, on the stage
        private const float Apart = 118f;                                                           // between two shapes that run past
        private const int Sparks = 40;
        private static readonly Vector2 InHands = new(243f, 178f), High = new(240f, 104f);          // where the heart is held, and where it bursts

        private static readonly Color Gilt = new(1f, .85f, .48f), Dark = new(.05f, .04f, .12f);
        private static readonly string[] Drop = { "back", "dark", "rays", "circle", "pillar", "zincrae", "shape:0", "shape:1", "shape:2", "hero", "heart" };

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
        private bool leaving;

        public static bool IsVisible => live != null;
        public static Part Now => live ? live.part : Part.Listen;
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
            foreach (string actor in Drop) layers.Add(new StoryLayer(actor, StoryLayer.Move.Actor, 0f, 0f));
            for (int i = 0; i < Sparks; i++) layers.Add(new StoryLayer("spark:" + i, StoryLayer.Move.Actor, 0f, 0f));
            layers.Add(new StoryLayer("summon_front", StoryLayer.Move.Sway, 0f, 0f));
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
            // While they talk the line has the whole bar; under a name it has its own row.
            Place(words, answer ? 88f : 0f, answer ? 42f : WordsBar);
            Place(title, came ? 34f : 20f, came ? 56f : 60f);
            foreach (Image star in stars) star.enabled = came;
            Say(part == Part.Call ? SummonRules.Calling : part == Part.Listen ? string.Empty : came ? SummonRules.Welcome(heroName) : SummonRules.Quiet);
            if (!answer) return;
            lamp = came ? rank : SummonRules.Lights.Length - 1;
            title.text = came ? heroName : SummonRules.QuietTitle;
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
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.E)) return true;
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
                if (age >= SummonRules.CallSeconds) Open(Part.Answer);
            }
            else Star();

            Speak(dt);
            float dark = Mathf.Max(part == Part.Listen ? 1f - age / Fade : 0f, leaving ? gone / Fade : 0f);
            float white = part == Part.Answer && hero != null ? 1f - age / SummonRules.FlashSeconds : part == Part.Call ? .8f * (1f - Mathf.Abs(age - SummonRules.Rising) / .22f) : 0f;
            Color tone = dark > 0f ? Color.black : Color.white;
            tone.a = Mathf.Clamp01(Mathf.Max(dark, white));
            veil.color = tone;
            float shake = part == Part.Answer && hero != null ? Mathf.Clamp01(1f - age / .4f) : part == Part.Call ? Mathf.Clamp01((age - SummonRules.CallSeconds + SummonRules.Holding) / SummonRules.Holding) * .6f : 0f;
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

        private void Note(float pitch)
        {
            voice.pitch = pitch;
            voice.PlayOneShot(RetroTextBlip.Clip, .6f);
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
            float a = part == Part.Answer && hero != null ? Mathf.Clamp01((age - .05f) / .3f) * (.86f + .14f * Mathf.Sin(t * 2.3f)) : 0f;
            Put(raw, Frame("summon_rays", t * 7f), 0f, 0f, Faint(Glow, a));
        }

        private void Circle(RawImage raw, float t)
        {
            float a = part switch
            {
                Part.Listen => .10f + .22f * SummonRules.Beat(age, 1.15f),                          // it already answers the heart a little
                Part.Call => Mathf.Lerp(.35f, 1f, age / SummonRules.Rising),
                _ => hero != null ? .9f : Mathf.Lerp(.7f, 0f, age / 1.6f)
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
            (Texture2D picture, Rect of) = HeroPortrait.Get(HeroPortrait.Zincrae, shut);
            Put(raw, picture, of, 150f, Floor - HeroPortrait.Height + 1f + Mathf.Round(.9f * Mathf.Sin(t * 1.6f)), HeroPortrait.Width, HeroPortrait.Height,
                Faint(Color.Lerp(new Color(.86f, .84f, .96f), new Color(1f, .82f, .84f), beat), a));
        }

        private void Heart(RawImage raw)
        {
            if (part == Part.Answer || part == Part.Call && age >= SummonRules.Rising) { raw.enabled = false; return; }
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

        private void Answers(RawImage raw, float t)
        {
            if (part != Part.Answer || hero == null) { raw.enabled = false; return; }
            float grown = Mathf.Clamp01((age - .04f) / .36f), hop = Mathf.Round(10f * Mathf.Sin(grown * Mathf.PI)), breath = Mathf.Round(.9f * Mathf.Sin(t * 1.7f));
            (Texture2D picture, Rect of) = HeroPortrait.Get(hero, Mathf.Repeat(age, 3.3f) > 3.14f);
            Put(raw, picture, of, Middle - HeroPortrait.Width * .5f, Floor - HeroPortrait.Height + 1f + breath - (grown < 1f ? hop : 0f), HeroPortrait.Width, HeroPortrait.Height, Color.white);
        }

        // Before: motes that rise in the light. After: what the light bursts into. Nobody came: a little ash.
        private void Spark(RawImage raw, int n, float t)
        {
            float a = Mathf.Repeat(n * .6180f, 1f), b = Mathf.Repeat(n * .7549f, 1f), x, y, alpha;
            if (part == Part.Answer && hero != null)
            {
                float since = age - .05f, first = 1.5f;
                if (since < first)
                {
                    float way = a * Mathf.PI * 2f, far = (60f + 190f * b) * (1f - Mathf.Pow(1f - Mathf.Clamp01(since / first), 3f));
                    x = Middle + Mathf.Cos(way) * far * 1.25f;
                    y = 118f + Mathf.Sin(way) * far * .8f + 26f * since * since;
                    alpha = Mathf.Clamp01(since * 20f) * Mathf.Clamp01((first - since) * 2f);
                }
                else
                {
                    float life = Mathf.Repeat(since * (.18f + .12f * b) + a, 1f);
                    x = 20f + 440f * a + 9f * Mathf.Sin(since * 1.3f + n);
                    y = 10f + life * 214f;
                    alpha = Mathf.Sin(life * Mathf.PI) * (.5f + .5f * Mathf.Sin(since * 7f + n * 2f)) * Mathf.Clamp01(since - first);
                }
            }
            else if (part == Part.Call)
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
    }
}
