using System.Collections.Generic;
using FantasyMerchant.NPC;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Plays the wedding when a proposal is accepted and then gives the game back. It only listens to
    /// <see cref="MarriageSystem.OnProposalAccepted"/>; the marriage itself is already made and saved when the pictures start.
    /// The game stands still meanwhile. Any key goes to the next shot, Esc ends it.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WeddingScene : MonoBehaviour
    {
        private const int Order = short.MaxValue - 3;
        private const float Fade = .55f, TopBar = 72f, WordsBar = 176f;       // bars in reference pixels, four to a drawn one

        private static WeddingScene live;

        private readonly Dictionary<string, Texture2D> pictures = new();
        private readonly List<string> guests = new();
        private WeddingShot[] shots;
        private IntroStoryStage stage;
        private Text words, title, names;
        private Image veil;
        private AudioSource voice;
        private MerchantChoice look;
        private string spouse, heroName, spouseName, line = string.Empty;
        private int at = -1, shown, spoken = -1, prepared;
        private float age, wordsAge, leaving = -1f, before = 1f;
        private bool ending;

        public static bool IsVisible => live != null;

        /// <summary>Which shot is open, from 0; -1 when there is no wedding.</summary>
        public static int ShotIndex => live ? live.at : -1;

        public static float ShotAge => live ? live.age : 0f;

        /// <summary>Starts the wedding with this person. False when they cannot be shown; the marriage counts all the same.</summary>
        public static bool Show(string npcId)
        {
            if (!Application.isPlaying || live || !WeddingLook.Knows(npcId)) return false;
            var host = new GameObject("__WeddingScene");
            DontDestroyOnLoad(host);
            live = host.AddComponent<WeddingScene>();
            live.Begin(npcId.Trim());
            return true;
        }

        private void Begin(string npcId)
        {
            before = Time.timeScale <= 0f ? 1f : Time.timeScale;
            Time.timeScale = 0f;
            spouse = npcId;
            look = MerchantLook.Current;
            heroName = OnboardingCharacterCreateSaveBridge.DisplayName;
            spouseName = NPCRelationshipSystem.Instance && NPCRelationshipSystem.Instance.TryGetNPCData(npcId, out NPCData data) && !string.IsNullOrWhiteSpace(data?.nameEn) ? data.nameEn : npcId;
            shots = WeddingRules.Shots(npcId);
            foreach (string who in WeddingRules.GuestList)
                if (guests.Count < WeddingRules.Guests.Length && who != "npc_" + npcId && WorldArt.Has(who + "-0")) guests.Add(who);
            voice = gameObject.AddComponent<AudioSource>();
            voice.playOnAwake = false;
            voice.ignoreListenerPause = true;
            stage = IntroStoryStage.Create(transform, Order);
            stage.Direct = Move;
            Build();
            Open(0);
        }

        private void OnDestroy()
        {
            foreach (Texture2D picture in pictures.Values) if (picture) Destroy(picture);
            WeddingLook.Forget();
            if (live != this) return;
            live = null;
            if (Time.timeScale == 0f) Time.timeScale = before;
        }

        private void Build()
        {
            Canvas front = PixelUi.Overlay(transform, "WeddingWords", Order + 1);
            Bar(front, "BarTop", 1f, TopBar);
            Image low = Bar(front, "BarLow", 0f, WordsBar);
            words = PixelUi.Label(low.transform, "Line", string.Empty, PixelUi.HeadText, PixelUi.Cream, TextAnchor.MiddleCenter);
            PixelUi.Stretch(words.rectTransform, 150f, 18f, 150f, 18f);
            words.lineSpacing = 1.12f;
            title = PixelUi.Label(low.transform, "Title", WeddingRules.Title, PixelUi.HeadText * 2, PixelUi.Cream, TextAnchor.MiddleCenter);
            PixelUi.Stretch(title.rectTransform, 60f, 16f, 60f, 74f);
            names = PixelUi.Label(low.transform, "Names", string.Empty, PixelUi.HeadText, PixelUi.Cream, TextAnchor.MiddleCenter);
            PixelUi.Stretch(names.rectTransform, 60f, 104f, 60f, 22f);
            title.enabled = names.enabled = false;
            Button skip = PixelUi.Press(front.transform, "Skip", WeddingRules.SkipLabel, PixelUi.Skin.Wood);
            var corner = (RectTransform)skip.transform;
            corner.anchorMin = corner.anchorMax = corner.pivot = Vector2.one;
            corner.anchoredPosition = new Vector2(-34f, -9f);
            corner.sizeDelta = new Vector2(190f, 54f);
            skip.onClick.AddListener(Skip);
            veil = PixelUi.Box(front.transform, "Veil", Color.black);
            PixelUi.Stretch(veil.rectTransform);
            veil.raycastTarget = false;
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

        private void Open(int shot)
        {
            at = shot;
            age = 0f;
            leaving = -1f;
            Say(-1);
            stage.Show(shots[shot].Page);
        }

        private void Say(int which)
        {
            spoken = which;
            wordsAge = 0f;
            shown = 0;
            line = which < 0 ? string.Empty : WeddingRules.Tell(shots[at].Words[which].line, heroName, spouseName);
            words.text = string.Empty;
        }

        /// <summary>On to the next shot; from the last one, back to the game.</summary>
        public void Next()
        {
            if (leaving < 0f) leaving = 0f;
        }

        public void Skip()
        {
            ending = true;
            Next();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape)) Skip();
            else if (Input.anyKeyDown && !OverSkip() && age > Fade) Next();
            Step(Mathf.Min(.1f, Time.unscaledDeltaTime));
        }

        private static bool OverSkip()
        {
            var events = UnityEngine.EventSystems.EventSystem.current;
            return Input.GetMouseButtonDown(0) && events && events.IsPointerOverGameObject();
        }

        private void Step(float dt)
        {
            age += dt;
            Prepare();
            WeddingShot shot = shots[at];
            if (age >= shot.Seconds) Next();
            float dark = 1f - Mathf.Clamp01(age / Fade);
            if (leaving >= 0f)
            {
                leaving += dt;
                dark = Mathf.Max(dark, Mathf.Clamp01(leaving / Fade));
                if (leaving >= Fade)
                {
                    if (ending || at + 1 >= shots.Length) { Finish(); return; }
                    Open(at + 1);
                    dark = 1f;
                }
            }
            Color tone = at == WeddingRules.Ring && leaving >= 0f || at == WeddingRules.Kiss && leaving < 0f ? new Color(1f, .93f, .86f) : Color.black;   // into the kiss through light
            tone.a = dark;
            veil.color = tone;
            Speak(dt);
            bool wed = at == WeddingRules.Kiss && age >= WeddingRules.TitleAt;
            if (title.enabled != wed)
            {
                title.enabled = names.enabled = wed;
                names.text = WeddingRules.Tell("{0}  &  {1}", heroName, spouseName);
            }
            if (!wed) return;
            float rise = Mathf.SmoothStep(0f, 1f, (age - WeddingRules.TitleAt) / .7f);
            title.color = new Color(1f, .95f, .81f, rise);
            names.color = new Color(1f, .86f, .72f, rise);
        }

        private void Speak(float dt)
        {
            var lines = shots[at].Words;
            for (int i = spoken + 1; i < lines.Length; i++) if (age >= lines[i].at) Say(i);
            if (spoken < 0) return;
            wordsAge += dt;
            int now = IntroStoryRules.LettersAt(line, wordsAge);
            if (now == shown) return;
            if (now - shown < 6 && now % 2 == 0) RetroTextBlip.Speak(voice, line[now - 1]);
            shown = now;
            words.text = shown >= line.Length ? line : line.Substring(0, shown) + "<color=#00000000>" + line.Substring(shown) + "</color>";
        }

        private void Finish()
        {
            TrophyBook.Did(38);
            Destroy(gameObject);
            live = null;
            Time.timeScale = before;
            WeddingSceneHost.CloseProposal();
        }

        // ---- the actors ------------------------------------------------------------------------------------------------------

        private void Move(string actor, RawImage raw, float t)
        {
            int cut = actor.IndexOf(':');
            string kind = actor.Substring(0, cut), who = actor.Substring(cut + 1);
            switch (kind)
            {
                case "guest": Guest(raw, int.Parse(who), t); break;
                case "walk": Walker(raw, who == "hero", t); break;
                case "stand": Stander(raw, who == "hero", t); break;
                case "hand": Hand(raw, who == "giving", t); break;
                case "ring": Band(raw, who == "front", t); break;
                case "flash": Flash(raw, int.Parse(who), t); break;
                case "close": Lover(raw, who == "hero", t); break;
                case "heart": Heart(raw, int.Parse(who), t); break;
            }
        }

        private Texture2D Picture(string key, System.Func<Texture2D> make)
        {
            if (!pictures.TryGetValue(key, out Texture2D picture)) pictures[key] = picture = make();
            return picture;
        }

        private static void Put(RawImage raw, Texture2D picture, float left, float top, bool flip = false)
        {
            raw.enabled = picture;
            if (!picture) return;
            raw.texture = picture;
            raw.uvRect = flip ? new Rect(1f, 0f, -1f, 1f) : new Rect(0f, 0f, 1f, 1f);
            raw.rectTransform.sizeDelta = new Vector2(picture.width, picture.height);
            raw.rectTransform.anchoredPosition = new Vector2(Mathf.Round(left), -Mathf.Round(top));
        }

        // Figures of the town are 34 by 46 with their feet on row 44, and look to the right.
        private const int FigureWidth = 34, FigureFoot = 44;

        private void Guest(RawImage raw, int n, float t)
        {
            Sprite sprite = n < guests.Count ? WorldArt.Get(guests[n] + "-0") : null;
            raw.enabled = sprite;
            if (!sprite) return;
            Vector2 foot = WeddingRules.Guests[n];
            float couple = WeddingRules.Walk(t).at.x;
            bool cheering = Mathf.Abs(couple - foot.x) < 64f || t > 8.2f;
            float hop = cheering ? Mathf.Round(4f * Mathf.Abs(Mathf.Sin(t * 5.2f + n * 1.7f))) : Mathf.Round(.6f + .6f * Mathf.Sin(t * 2f + n));
            Texture2D atlas = sprite.texture;
            Rect cell = sprite.textureRect;
            bool flip = couple < foot.x;
            raw.texture = atlas;
            raw.uvRect = new Rect((flip ? cell.xMax : cell.x) / atlas.width, cell.y / atlas.height, (flip ? -cell.width : cell.width) / atlas.width, cell.height / atlas.height);
            raw.rectTransform.sizeDelta = cell.size;
            raw.rectTransform.anchoredPosition = new Vector2(Mathf.Round(foot.x - cell.width * .5f), -Mathf.Round(foot.y - FigureFoot - hop));
        }

        private void Walker(RawImage raw, bool hero, float t)
        {
            var (foot, walking) = WeddingRules.Walk(t);
            int beat = walking ? (int)(t / .17f) % 4 : 0, step = beat == 1 ? 1 : beat == 3 ? 2 : 0;
            Texture2D picture = hero ? Picture("hero_walk" + step, () => MerchantLook.WeddingWalk(look, step)) : Picture("spouse_walk" + step, () => WeddingLook.SpouseWalk(spouse, step));
            Put(raw, picture, foot.x + (hero ? -14f : 14f) - FigureWidth * .5f, foot.y - FigureFoot + (hero ? 1f : 0f), !hero && !walking);
        }

        private void Stander(RawImage raw, bool hero, float t)
        {
            float beat = Mathf.Repeat(t + (hero ? 0f : 1.3f), 3.4f);
            var pose = beat > 3.22f || !hero && t > 5.0f && t < 6.0f ? WeddingLook.Pose.Blink : WeddingLook.Pose.Stand;   // the answer comes after a breath
            float breath = Mathf.Round(.9f * Mathf.Sin(t * 1.7f + (hero ? 0f : 1f))), near = Mathf.Round(8f * Mathf.SmoothStep(0f, 1f, t / 9f));
            float top = IntroStoryRules.StageHeight - WordsBar / 4f - WeddingLook.StandHeight + 1f + breath;
            if (hero) Put(raw, Picture("hero" + pose, () => WeddingLook.Hero(look, pose)), 50f + near, top);
            else Put(raw, Picture("spouse" + pose, () => WeddingLook.Spouse(spouse, pose)), IntroStoryRules.StageWidth - 50f - near - WeddingLook.StandWidth, top, true);
        }

        // Both hands and the ring hang together, so they breathe together. Never to the left: the sleeve ends at the edge of the stage.
        private static Vector2 Breath(float t) => new(.6f + .6f * Mathf.Sin(t * .9f), 1.3f * Mathf.Sin(t * 1.5f));

        private void Hand(RawImage raw, bool giving, float t)
        {
            var (_, give, take) = WeddingRules.RingAt(t);
            var frame = WeddingRules.HandFrames(t);
            RectInt box = giving ? WeddingLook.Giving : WeddingLook.Taking;
            Glide(raw, giving ? GivingHand(frame.giving) : TakingHand(frame.taking), box.position + (giving ? give : take) + Breath(t));
        }

        private Texture2D GivingHand(int frame) => Picture("giving" + frame, () => WeddingLook.GivingHand(look, frame));

        private Texture2D TakingHand(int frame) => Picture("taking" + frame, () => WeddingLook.TakingHand(spouse, frame));

        /// <summary>Cuts and dyes the hands and the kiss one frame at a time while the first shots play, so the later ones start without a hitch.</summary>
        private void Prepare()
        {
            const int hands = WeddingLook.HandFrames * 3, all = hands + WeddingLook.KissFrames * 2;
            if (prepared > all) return;
            if (prepared < WeddingLook.HandFrames) GivingHand(prepared);
            else if (prepared < hands) TakingHand(prepared - WeddingLook.HandFrames);
            else if (prepared < hands + WeddingLook.KissFrames) HeroKiss(prepared - hands);
            else if (prepared < all) SpouseKiss(prepared - hands - WeddingLook.KissFrames);
            else WeddingLook.Forget();
            prepared++;
        }

        private void Band(RawImage raw, bool front, float t)
        {
            if (t >= WeddingRules.RingOn) { raw.enabled = false; return; }     // from here on the ring is painted on the finger
            Glide(raw, Picture("ring" + front, () => WeddingLook.Ring(front)), WeddingRules.RingAt(t).ring - Vector2.one * (WeddingLook.RingSize * .5f) + Breath(t));
        }

        /// <summary>For large things that move slowly: a quarter of a drawn pixel at a time instead of a whole one.</summary>
        private static void Glide(RawImage raw, Texture2D picture, Vector2 at, bool flip = false)
        {
            Put(raw, picture, 0f, 0f, flip);
            if (picture) raw.rectTransform.anchoredPosition = new Vector2(Mathf.Round(at.x * 4f) * .25f, -Mathf.Round(at.y * 4f) * .25f);
        }

        private void Flash(RawImage raw, int n, float t)
        {
            float since = t - WeddingRules.RingOn - n * 1.5f;
            Texture2D[] frames = IntroStoryStage.Load("wed_flash");
            int f = (int)(since * 9f);
            if (since < 0f || f >= frames.Length) { raw.enabled = false; return; }
            Glide(raw, frames[f], WeddingRules.RingAtHome - new Vector2(frames[f].width * .5f, frames[f].height * .5f + WeddingRules.StoneUp) + Breath(t));
        }

        private void Lover(RawImage raw, bool hero, float t)
        {
            var (frame, gap) = WeddingRules.KissAt(t);
            Texture2D picture = hero ? HeroKiss(frame) : SpouseKiss(frame);
            float lips = IntroStoryRules.StageWidth * .5f - gap * .5f, top = IntroStoryRules.StageHeight - WordsBar / 4f - WeddingLook.KissHeight + 1f;
            float left = hero ? lips - WeddingLook.LipsColumn : IntroStoryRules.StageWidth - lips + WeddingLook.LipsColumn - WeddingLook.KissWidth;
            Glide(raw, picture, new Vector2(left, top + .7f * Mathf.Sin(t * 1.5f)), !hero);
        }

        private Texture2D HeroKiss(int frame) => Picture("hero_kiss" + frame, () => WeddingLook.HeroKiss(look, frame));

        private Texture2D SpouseKiss(int frame) => Picture("spouse_kiss" + frame, () => WeddingLook.SpouseKiss(spouse, frame));

        private void Heart(RawImage raw, int n, float t)
        {
            float since = t - WeddingRules.LipsMeet - n * .42f;
            Texture2D[] picture = IntroStoryStage.Load(n % 3 == 0 ? "wed_heart_a" : "wed_heart_b");
            if (since < 0f || picture.Length == 0) { raw.enabled = false; return; }
            float life = Mathf.Repeat(since, 5f), x = IntroStoryRules.StageWidth * .5f + (n % 2 == 0 ? -1f : 1f) * (16f + n * 9f) + 7f * Mathf.Sin(life * 1.8f + n);
            Put(raw, picture[0], x - picture[0].width * .5f, 112f - life * 23f);
            raw.color = new Color(1f, 1f, 1f, Mathf.Clamp01(life * 3f) * Mathf.Clamp01(4.6f - life));
        }
    }
}
