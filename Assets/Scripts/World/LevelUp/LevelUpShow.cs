using System.Collections.Generic;
using FantasyMerchant.Combat;
using FantasyMerchant.Combat.BossHeart;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.World
{
    /// <summary>
    /// The light a hero stands in when a level goes up: a seal under the feet, two ribbons that wind up round them, a tube of light, a star that bursts
    /// on the chord of the tune while both arms go up, and the words over their head. A skill has leaves or bubbles instead. It waits until the hero
    /// can be seen: for a window, the night or the scene of a boss to be over, and for a greater tune to end. Only to be seen and heard: the level has
    /// gone up already, and nobody is held fast. How it goes is told by <see cref="LevelUpRules"/>, the pictures are drawn by Doc/Dev/PixelArt/glory.py.
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(600)] // by then the hero's picture is where it is to be seen
    public sealed class LevelUpShow : MonoBehaviour
    {
        public const string ObjectName = "LevelUpShow", LightName = "LevelUpLight";
        /// <summary>Over the night and the dark of the dungeon, as the blows of the heroes are: what goes round behind the hero, the tube, the hero in its light, what goes round in front, the star.</summary>
        public const int Order = WorldStrike.Order;
        private const int TubeOrder = Order + 1, LitOrder = Order + 2, FrontOrder = Order + 3, StarOrder = Order + 4;
        private const int Ribbons = 2, Beads = 12, Threads = 20, Carried = 12, Glints = 18, Coins = 14;
        private const float Px = 1f / WorldArt.PixelsPerUnit, Fps = 60f, Look = .5f, Arrives = .6f, Breath = .3f, Patience = 8f, FoeNear = 8f, Goes = .35f;

        private readonly struct News
        {
            public readonly int Level, Most;
            public readonly string Who;
            public News(int level, int most, string who) => (Level, Most, Who) = (level, most, who);
        }

        private sealed class Letter { public SpriteRenderer Art; public Sprite Own, Bright; public Vector2 At; public float From; }
        private sealed class Bit { public SpriteRenderer Art; public Sprite[] Turns; public Vector2 At, Speed; public float Age, Lasts, Falls, Floor, Spins; public bool Lies; }

        private static LevelUpShow live;

        private readonly SortedDictionary<LevelKind, News> news = new();
        private readonly SortedDictionary<LevelKind, News> told = new();
        private readonly List<Letter> letters = new();
        private readonly List<Bit> bits = new();
        private HeroProgressionSystem heroes;
        private SkillProgressionSystem skills;
        private MerchantProgressionSystem trade;
        private GameObject hero, light;
        private Transform words;
        private SpriteMask figure;
        private SpriteRenderer seal, shine, tube, lit, burst, wave, flash, star;
        private SpriteRenderer[] beads, threads, carried;
        private Sprite[] seals, tubes, bursts, waves, rays, strings, floats;
        private Camera view;
        private bool great, burstOpen;
        private float age, beat, dims, lasts, top, high, wide, hangs, from, next, since = -1f;

        /// <summary>The light is on, or its words are still to be read.</summary>
        public static bool On => live && live.light;

        /// <summary>How many news wait until the hero can be seen.</summary>
        public static int Waiting => live ? live.news.Count : 0;

        /// <summary>The colours of the light that is on or was on last, and its lines.</summary>
        public static string Dye { get; private set; }
        public static string Lines { get; private set; }

        /// <summary>Whether the tune of this message comes with the light, now or as soon as the hero can be seen.</summary>
        public static bool Sings(string message) => live && LevelUpRules.IsOfALevel(message) && WorldArt.Has("lv_seal_HR000");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Begin()
        {
            if (live) return;
            live = new GameObject(ObjectName).AddComponent<LevelUpShow>();
            DontDestroyOnLoad(live.gameObject);
        }

        private void Awake() => SceneManager.activeSceneChanged += Arrive;

        private void OnDestroy()
        {
            SceneManager.activeSceneChanged -= Arrive;
            if (heroes) heroes.OnHeroLevelUp -= OfHero;
            if (skills) skills.OnSkillLevelUp -= OfSkill;
            if (trade) trade.OnMerchantLevelUp -= OfTrade;
        }

        // ---- what there is to tell ---------------------------------------------------------------------------------------------------------------
        private void Join()
        {
            if (heroes != HeroProgressionSystem.Instance)
            {
                if (heroes) heroes.OnHeroLevelUp -= OfHero;
                heroes = HeroProgressionSystem.Instance;
                if (heroes) heroes.OnHeroLevelUp += OfHero;
            }
            if (skills != SkillProgressionSystem.Instance)
            {
                if (skills) skills.OnSkillLevelUp -= OfSkill;
                skills = SkillProgressionSystem.Instance;
                if (skills) skills.OnSkillLevelUp += OfSkill;
            }
            if (trade != MerchantProgressionSystem.Instance)
            {
                if (trade) trade.OnMerchantLevelUp -= OfTrade;
                trade = MerchantProgressionSystem.Instance;
                if (trade) trade.OnMerchantLevelUp += OfTrade;
            }
        }

        private static string Active => HeroUnlockStateSystem.Instance && !string.IsNullOrWhiteSpace(HeroUnlockStateSystem.Instance.ActiveHeroId)
            ? HeroUnlockStateSystem.Instance.ActiveHeroId.Trim() : HeroProgressionRules.MerchantHeroId;

        private void OfHero(string who, int level)
        {
            if (who == Active) Tell(LevelKind.Hero, level, HeroProgressionDataCatalog.HeroProgression is { } data ? data.maxLevel : int.MaxValue, who);
        }

        private void OfSkill(string who, SkillTrack track, int level)
        {
            if (who == Active) Tell(track == SkillTrack.Fishing ? LevelKind.Fishing : LevelKind.Farming, level, SkillProgressionRules.GetMaxLevel(track), who);
        }

        private void OfTrade(int level)
        {
            // A save that is put back is no news: what is stored comes to the same already.
            if (MerchantProgressionSaveBridge.TryPeekSavedTotalExp(out int stored) && stored == trade.GetTotalExp()) return;
            Tell(LevelKind.Merchant, level, MerchantProgressionRules.GetMaxLevel(), null);
        }

        private void Tell(LevelKind what, int level, int most, string who)
        {
            if (!Before) news[what] = new News(level, most, who);
        }

        /// <summary>The game has not begun yet; whatever goes up now comes out of a save.</summary>
        private static bool Before => StudioLogoScene.IsVisible || OnboardingTitleScreenModal.IsVisible || IntroStoryModal.IsVisible;

        // ---- when it can be seen -----------------------------------------------------------------------------------------------------------------
        private static bool Covered()
        {
            if (Before || SleepSequence.IsRunning || DailySummaryPanelVisibilityBridge.IsOpen || PhaseUnlockPopup.IsVisible || HeartJoy.On || BossIntroScene.IsVisible || SummonScene.IsVisible || WeddingScene.IsVisible) return true;
            foreach (PixelUiDrag window in PixelUiDrag.Open) if (SoundHands.IsSeen(window)) return true;
            return false;
        }

        private static WorldArtSkin Figure(GameObject who) => who && who.activeInHierarchy && WorldArtSkin.Of(who) is { } skin && skin.Picture && skin.Picture.enabled ? skin : null;

        // Whoever goes through a gate in the middle of it sees it on the other side, unless it has burst already.
        private void Arrive(Scene before, Scene now)
        {
            from = Time.unscaledTime + Arrives;
            if (light && age < beat) foreach (var (what, one) in told) news.TryAdd(what, one);
            Leave();
        }

        private void Update()
        {
            if (Time.unscaledTime >= next)
            {
                next = Time.unscaledTime + Look;
                Join();
            }
            if (light || news.Count == 0 || Time.unscaledTime < from) return;
            GameObject who = PlayerStats.Instance ? PlayerStats.Instance.gameObject : null;
            if (Time.timeScale <= 0f || !Figure(who) || Covered())
            {
                since = -1f;
                return;
            }
            if (since < 0f) since = Time.unscaledTime;
            if (SoundRules.GivesWay("levelup", SoundHost.PieceNow) && Time.unscaledTime - since < Patience) return;
            since = -1f;
            // Another hero has stepped in meanwhile. The message has told it, and this one has nothing to be glad about.
            foreach (LevelKind what in new[] { LevelKind.Hero, LevelKind.Farming, LevelKind.Fishing })
                if (news.TryGetValue(what, out News one) && one.Who != Active) news.Remove(what);
            if (news.Count > 0 && WorldArt.Has("lv_seal_HR000")) Show(who);
            else news.Clear();
        }

        // ---- the light ------------------------------------------------------------------------------------------------------------------------------
        private void Show(GameObject who)
        {
            hero = who;
            told.Clear();
            foreach (var (what, one) in news) told.Add(what, one);
            news.Clear();
            LevelKind first = LevelKind.Fishing;
            foreach (LevelKind what in told.Keys) if (what < first) first = what;
            great = LevelUpRules.Great(first);
            Dye = LevelUpRules.Dye(first, told[first].Who);
            (beat, dims, lasts, age, burstOpen) = (LevelUpRules.Beat(great), LevelUpRules.Dims(great), LevelUpRules.Lasts(great), 0f, false);

            seals = WorldArt.Frames("lv_seal_" + Dye);
            tubes = WorldArt.Frames("lv_pillar_" + Dye);
            bursts = WorldArt.Frames("lv_burst_" + Dye);
            rays = WorldArt.Frames("lv_ray_" + Dye);
            strings = WorldArt.Frames("lv_bead_" + Dye);
            waves = WorldArt.Frames("lv_wave");
            floats = great ? null : WorldArt.Frames(first == LevelKind.Fishing ? "lv_drop" : "lv_leaf");
            Color clear = LevelUpRules.Light(Dye);

            light = new GameObject(LightName);
            light.transform.SetParent(transform, false);
            figure = new GameObject("Figure").AddComponent<SpriteMask>();
            figure.transform.SetParent(light.transform, false);
            figure.alphaCutoff = .5f;
            seal = New("Seal", WorldArt.Flat + 1);
            WorldGlow.On(seal, "lv_seal_" + Dye);
            shine = New("Shine", Order, true);
            wave = New("Wave", Order);
            wave.color = clear;
            tube = great ? New("Tube", TubeOrder) : null;
            lit = New("Lit", LitOrder);
            star = great ? New("Star", StarOrder) : null;
            if (star) star.sprite = WorldArt.Get(first == LevelKind.Merchant ? "lv_purse" : "lv_star_" + Dye);
            burst = New("Burst", StarOrder);
            flash = New("Flash", WorldGlow.Order, true);
            flash.color = clear;
            beads = Many("Bead", great ? Ribbons * Beads : 0);
            threads = Many("Thread", great ? Threads : 0);
            carried = Many("Float", great ? 0 : Carried);

            words = new GameObject("Words").transform;
            words.SetParent(light.transform, false);
            wide = 0f;
            float y = great ? LevelUpRules.GreatWords : LevelUpRules.SmallWords, starts = great ? beat + .34f : beat;
            var lines = new List<string>();
            var kinds = new List<LevelKind>(told.Keys);
            for (int i = kinds.Count - 1; i >= 0; i--, y += LevelUpRules.LineHigh)
            {
                lines.Insert(0, LevelUpRules.Words(kinds[i], told[kinds[i]].Level, told[kinds[i]].Most));
                Write(lines[0], y, false, starts + .1f * i);
            }
            if (great)
            {
                Write(LevelUpRules.Cheer, y, true, beat + .02f);
                lines.Insert(0, LevelUpRules.Cheer);
                y += LevelUpRules.BigHigh;
            }
            (top, high, Lines) = (y, y - (great ? LevelUpRules.GreatWords : LevelUpRules.SmallWords), string.Join("\n", lines));

            SoundHost.Piece(great ? "levelup" : "skillup");
            SoundHost.Noise(great ? "shine" : "twinkle");
            Draw();
        }

        private SpriteRenderer New(string name, int order, bool adds = false)
        {
            var art = new GameObject(name).AddComponent<SpriteRenderer>();
            art.transform.SetParent(light.transform, false);
            art.sortingOrder = order;
            if (adds && WorldGlow.Shining is { } shining) art.sharedMaterial = shining;
            art.enabled = false;
            return art;
        }

        private SpriteRenderer[] Many(string name, int count)
        {
            var all = new SpriteRenderer[count];
            for (int i = 0; i < count; i++) all[i] = New(name, Order);
            return all;
        }

        // One line of words, its middle over the hero.
        private void Write(string line, float y, bool big, float starts)
        {
            float space = big ? 6f : 4f, x = 0f;
            int first = letters.Count;
            foreach (char sign in line)
            {
                if (sign == ' ')
                {
                    x += space;
                    continue;
                }
                string name = LevelUpRules.Letter(sign, big);
                if (WorldArt.Get(name) is not { } own) continue;
                SpriteRenderer art = New(name, WorldGlow.Order + 2);
                art.transform.SetParent(words, false);
                letters.Add(new Letter { Art = art, Own = own, Bright = big ? WorldArt.Get(name + "_w") : own, At = new Vector2(x + own.rect.width * .5f, y), From = starts + (letters.Count - first) * (big ? .032f : .014f) });
                x += own.rect.width - 1f; // the dark lines round two letters are one
            }
            for (int i = first; i < letters.Count; i++) letters[i].At.x -= x * .5f;
            wide = Mathf.Max(wide, x);
        }

        private void LateUpdate()
        {
            if (!light) return;
            if (Figure(hero) is not { } skin)
            {
                Leave();
                return;
            }
            age += Time.deltaTime;
            if (age >= lasts)
            {
                Leave();
                return;
            }
            if (!burstOpen && age >= beat)
            {
                burstOpen = true;
                Burst(skin);
            }
            Draw();
        }

        private void Leave()
        {
            if (light) Destroy(light);
            light = null;
            letters.Clear();
            bits.Clear();
            from = Mathf.Max(from, Time.unscaledTime + Breath);
        }

        private void Burst(WorldArtSkin skin)
        {
            Vector2 heart = (Vector2)skin.transform.position + Vector2.up * ((great ? LevelUpRules.StarHeart : LevelUpRules.SmallWords - 5f) * Px);
            Sprite[] glints = WorldArt.Frames("lv_glint_" + Dye);
            int many = great ? Glints : Glints / 2;
            for (int i = 0; i < many; i++)
            {
                float way = Mathf.Lerp(200f, -20f, (i + .5f) / many) * Mathf.Deg2Rad, speed = (great ? 1f : .6f) * Random.Range(80f, 170f);
                bits.Add(new Bit
                {
                    Art = New("Glint", StarOrder), Turns = glints, At = heart, Speed = new Vector2(Mathf.Cos(way), Mathf.Sin(way)) * (speed * Px), Falls = 170f * Px,
                    Lasts = Random.Range(.8f, great ? 1.7f : 1.2f), Floor = float.MinValue, Spins = Random.Range(9f, 16f)
                });
            }
            if (!great) return;
            if (told.ContainsKey(LevelKind.Merchant))
            {
                Sprite[] coins = WorldArt.Frames("lv_coin");
                for (int i = 0; i < Coins; i++)
                {
                    float across = Mathf.Lerp(-1f, 1f, (i + .5f) / Coins);
                    bits.Add(new Bit
                    {
                        Art = New("Coin", StarOrder), Turns = coins, At = heart, Speed = new Vector2(across * Random.Range(55f, 90f), Random.Range(90f, 190f)) * Px, Falls = 430f * Px,
                        Lasts = Random.Range(1.4f, 1.8f), Floor = skin.transform.position.y + Random.Range(-9f, 6f) * Px, Spins = Random.Range(22f, 34f)
                    });
                }
                SoundHost.Noise("coins_in", .8f);
            }
            if (Free(skin)) WorldArms.Work(hero, WorldToil.Catch, null, hero.transform.position);
        }

        // Both arms go up, unless the hero is on the way somewhere, at work, resting or near a foe: then the star goes up by itself.
        private bool Free(WorldArtSkin skin)
        {
            if (skin.Frame != 0 || skin.Seated || skin.Fallen || skin.Hurting || skin.TryGetComponent<WorldArms>(out var arms) && arms.Busy) return false;
            Vector2 here = hero.transform.position;
            foreach (SimpleEnemy foe in FindObjectsByType<SimpleEnemy>(FindObjectsSortMode.None)) if (foe.RemainingHp > 0f && Close(foe)) return false;
            foreach (RaidBossEnemy foe in FindObjectsByType<RaidBossEnemy>(FindObjectsSortMode.None)) if (foe.RemainingHp > 0f && Close(foe)) return false;
            return true;

            bool Close(Component foe) => ((Vector2)foe.transform.position - here).sqrMagnitude < FoeNear * FoeNear;
        }

        // ---- every picture of it --------------------------------------------------------------------------------------------------------------------
        private static Sprite Of(Sprite[] all, float seconds, float fps = Fps) => all.Length == 0 ? null : all[(int)(Mathf.Max(0f, seconds) * fps) % all.Length];

        private static Sprite Once(Sprite[] all, float seconds) => seconds >= 0f && (int)(seconds * Fps) < all.Length ? all[(int)(seconds * Fps)] : null;

        private static void Put(SpriteRenderer art, Sprite picture, Vector2 at, float size, float alpha, float tall = 1f, bool behind = false)
        {
            art.enabled = picture && alpha > .01f && size > .01f;
            if (!art.enabled) return;
            art.sprite = picture;
            art.transform.localPosition = at * Px;
            art.transform.localScale = new Vector3(size, size * tall, 1f);
            art.maskInteraction = behind ? SpriteMaskInteraction.VisibleOutsideMask : SpriteMaskInteraction.None;
            Color color = art.color;
            color.a = alpha;
            art.color = color;
        }

        private void Draw()
        {
            SpriteRenderer stands = WorldArtSkin.Of(hero).Picture;
            Vector2 feet = stands.transform.position;
            light.transform.position = feet;
            // What goes round behind the hero is not drawn where the hero is.
            figure.sprite = stands.sprite;
            figure.transform.position = feet;
            figure.transform.localScale = Vector3.Scale(stands.transform.lossyScale, new Vector3(stands.flipX ? -1f : 1f, 1f, 1f));

            float after = age - beat, gone = Mathf.Clamp01((age - dims) / Goes), left = 1f - gone, full = great ? 1f : .74f;
            Sprite turning = Of(seals, age);
            float size = full * LevelUpRules.Pop(age / .22f) * (1f + .14f * gone);
            Put(seal, turning, Vector2.zero, size, left);
            Put(shine, turning, Vector2.zero, size, left * .5f * WorldMood.Darkness);
            Put(wave, Once(waves, after), Vector2.zero, full, 1f);
            // The light falls on whoever stands in it: they are seen as by day, and through the tube.
            float falls = Mathf.Clamp01(age / beat) * left * (great ? 1f : WorldMood.Darkness);
            Put(lit, stands.enabled ? stands.sprite : null, Vector2.zero, 1f, falls * stands.color.a);
            lit.flipX = stands.flipX;
            lit.transform.localScale = stands.transform.lossyScale;
            Put(burst, Once(bursts, after), Vector2.up * (great ? LevelUpRules.StarHeart : LevelUpRules.SmallWords - 5f), great ? 1f : .7f, 1f);
            float bright = after < 0f ? 0f : 1f - Mathf.Clamp01(after / .5f);
            Put(flash, WorldArt.Get("lv_halo"), Vector2.up * 32f, 2f * full, .5f * full * bright * bright);
            if (great) Rise(after, gone, left);
            else Carry();
            Fly(feet);
            Read(feet);
        }

        // The tube of light shoots up while the ribbons climb, stands as long as the star is held up, and closes to a thread.
        private void Rise(float after, float gone, float left)
        {
            float up = Mathf.Clamp01((age - .06f) / (beat - .06f));
            Put(tube, up > 0f ? Of(tubes, age) : null, Vector2.zero, 1f, left * (after < 0f ? .6f + .2f * up : .7f + .3f * Mathf.Clamp01(1f - after / .4f)), Mathf.Lerp(.06f, 1f, up * up));
            if (tube.enabled) tube.transform.localScale = new Vector3(1f - .93f * gone * gone, tube.transform.localScale.y, 1f);

            for (int i = 0; i < beads.Length; i++)
            {
                float way = (age - i % Beads * .014f) / beat;
                Vector2 at = LevelUpRules.Ribbon(i / Beads, Mathf.Pow(Mathf.Clamp01(way), 1.25f), out bool behind);
                Put(beads[i], way is > 0f and < 1f ? strings[Mathf.Min(strings.Length - 1, i % Beads * strings.Length / Beads)] : null, at, 1f, 1f, 1f, behind);
                beads[i].sortingOrder = behind ? Order : FrontOrder;
            }

            for (int i = 0; i < threads.Length; i++)
            {
                float time = .42f + .07f * (i % 3), begun = age - .05f - Mathf.Repeat(i * .618f, 1f) * time;
                int round = Mathf.FloorToInt(begun / time);
                float way = begun / time - round, turn = (i * .382f + round * .236f) * Mathf.PI * 2f, far = 26f + (i * 5 + round * 3) % 9, high = 84f * way;
                Sprite ray = begun >= 0f && age - way * time < dims ? rays[(i + round) % rays.Length] : null;
                bool behind = Mathf.Sin(turn) > 0f;
                Put(threads[i], ray, new Vector2(Mathf.Cos(turn) * far, Mathf.Sin(turn) * far * LevelUpRules.Flat + high), 1f, Mathf.Sqrt(Mathf.Sin(way * Mathf.PI)), ray ? Mathf.Min(1f, high / ray.rect.height) : 1f, behind);
                threads[i].sortingOrder = behind ? Order : FrontOrder;
            }

            // It is there with the chord, trembles a little in the raised hands and goes out with a last leap.
            float held = Mathf.Clamp01((age - dims) / .2f), bob = after > .25f && (int)(age * 7f) % 2 == 0 ? 1f : 0f;
            Put(star, star.sprite, Vector2.up * (LevelUpRules.StarFoot - bob + 12f * held), LevelUpRules.Pop((after + .05f) / .2f) * (1f - held * held), after > -.05f ? 1f : 0f);
        }

        // Leaves of the field or bubbles of the lake, carried up round whoever has learned something.
        private void Carry()
        {
            for (int i = 0; i < carried.Length; i++)
            {
                float way = (age - i * .045f) / .95f, turn = (i * .382f + 1.35f * way) * Mathf.PI * 2f, far = 15f + 11f * way;
                bool behind = Mathf.Sin(turn) > 0f;
                Put(carried[i], way is > 0f and < 1f ? Of(floats, age + i * .13f, 14f) : null, new Vector2(Mathf.Cos(turn) * far, Mathf.Sin(turn) * far * LevelUpRules.Flat + 4f + 58f * way), 1f,
                    Mathf.Clamp01(Mathf.Min(way, 1f - way) * 6f), 1f, behind);
                carried[i].sortingOrder = behind ? Order : FrontOrder;
            }
        }

        // Sparks and coins fly where they like; they do not go with the hero.
        private void Fly(Vector2 feet)
        {
            for (int i = bits.Count - 1; i >= 0; i--)
            {
                Bit bit = bits[i];
                bit.Age += Time.deltaTime;
                if (bit.Age >= bit.Lasts)
                {
                    Destroy(bit.Art.gameObject);
                    bits.RemoveAt(i);
                    continue;
                }
                if (!bit.Lies)
                {
                    bit.Speed.y -= bit.Falls * Time.deltaTime;
                    bit.Speed *= 1f - Mathf.Min(.5f, 1.1f * Time.deltaTime);
                    bit.At += bit.Speed * Time.deltaTime;
                    if (bit.At.y <= bit.Floor && bit.Speed.y < 0f)
                    {
                        bit.At.y = bit.Floor;
                        bit.Lies = bit.Speed.y > -3f;
                        bit.Speed = new Vector2(bit.Speed.x * .6f, -bit.Speed.y * .4f);        // a coin hops once
                    }
                }
                bool blinks = bit.Lasts - bit.Age < .3f && (int)(bit.Age * 18f) % 2 == 0;
                Put(bit.Art, blinks ? null : bit.Lies ? bit.Turns[0] : Of(bit.Turns, bit.Age, bit.Spins), (bit.At - feet) / Px, 1f, 1f);
            }
        }

        private void Read(Vector2 feet)
        {
            if (!view || !view.isActiveAndEnabled) view = Camera.main;
            Vector2 aside = Vector2.zero;
            if (view && view.orthographic)
            {
                const float Edge = .25f, Beside = .08f;
                Vector2 eye = view.transform.position, see = new(view.orthographicSize * view.aspect, view.orthographicSize);
                float across = wide * .5f * Px, over = eye.y + see.y - feet.y - Edge, aisle = see.x - Edge - across;
                // Where they hang is settled before they come: the message about the same level is at the top of the screen by then.
                if (!burstOpen)
                {
                    float message = eye.y + see.y - 2f * see.x * LevelUpRules.MessageEnds - feet.y - Beside;
                    bool under = Mathf.Abs(feet.x - eye.x) < 2f * see.x * LevelUpRules.MessageHalf + across;
                    hangs = LevelUpRules.Moved(top, high, (under ? message : over) / Px, (feet.y - eye.y + see.y - Edge) / Px) * Px;
                }
                aside.y = Mathf.Min(hangs, over - top * Px);
                if (aisle > 0f) aside.x = Mathf.Clamp(feet.x, eye.x - aisle, eye.x + aisle) - feet.x;
            }
            words.localPosition = aside;
            Vector2 heart = Vector2.up * LevelUpRules.StarHeart - aside / Px;
            float goes = Mathf.Clamp01((age - lasts + .3f) / .3f);
            foreach (Letter one in letters)
            {
                float own = age - one.From, come = Mathf.Clamp01(own / .18f), ripple = own - .62f;
                Vector2 at = Vector2.Lerp(great ? heart + Vector2.right * (one.At.x * .3f) : one.At - new Vector2(one.At.x * .7f, 8f), one.At, 1f - (1f - come) * (1f - come));
                if (ripple is > 0f and < .22f && one.Bright != one.Own) at.y += 3f * Mathf.Sin(ripple / .22f * Mathf.PI);
                Put(one.Art, own <= 0f ? null : own < .07f || ripple is > 0f and < .07f ? one.Bright : one.Own, at + Vector2.up * (7f * goes), LevelUpRules.Pop(own / .2f), 1f - goes);
            }
        }
    }
}
