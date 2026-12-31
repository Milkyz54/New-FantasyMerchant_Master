using System.Collections.Generic;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.Rendering;

namespace FantasyMerchant.Pawprint
{
    /// <summary>What is on at the plaza in the evening. The numbers belong to the talks "act_1" to "act_7".</summary>
    public enum PawAct { None, Dance, Lyre, Choir, Somersaults, Sweets, Jars, Shadows }

    /// <summary>
    /// The show on the Tail-Up Plaza: every evening from six until ten, and every evening of the week another one, then from the beginning again. In soot nobody
    /// sings or jumps, so the shadows play. Nothing here costs or brings anything; Doc/Dev/PixelArt/paw_shows.py paints what the cats play with.
    /// </summary>
    [DefaultExecutionOrder(507)]
    public sealed class PawShow : MonoBehaviour
    {
        public const int From = 18, Until = 22;
        /// <summary>How high the boards of the stage are over its foot, and how far a paw carries things over them.</summary>
        private const float Boards = 1.25f, Ball = 28f / 24f;

        private static readonly PawAct[] Week = { PawAct.Dance, PawAct.Somersaults, PawAct.Lyre, PawAct.Sweets, PawAct.Choir, PawAct.Jars, PawAct.Shadows };
        public static int Evenings => Week.Length;
        public static PawAct ActOf(int day, PawAir air) => air == PawAir.Soot ? PawAct.Shadows : Week[(day % Week.Length + Week.Length) % Week.Length];
        public static bool Plays(float hour) => hour >= From && hour < Until;
        /// <summary>The talk on the board beside the stage.</summary>
        public static string Board(int day, PawAir air) => "act_" + (air == PawAir.Soot ? 0 : (int)ActOf(day, air));

        private static readonly string[] Dancers = { "s1", "s4", "s7", "s10", "s13", "s16" }, Singers = { "r_kid0", "s3", "r_kid1", "s12" }, Listeners = { "s5", "s6", "s8", "s11", "s14" };
        private static readonly string[] Throwers = { "s13", "s15", "s9" }, Vanishing = { "s1", "s4", "s16" };
        private static readonly Color Shade = new(.24f, .11f, .25f, .94f), Lit = new(.42f, .23f, .35f, .5f);

        private sealed class Actor
        {
            public Transform Node;
            public SpriteRenderer Picture, Under;
            public string Who;
        }

        private readonly List<Actor> cast = new(), house = new();
        private readonly Dictionary<string, SpriteRenderer> things = new();
        private readonly List<(SpriteRenderer Picture, float Left, Vector2 Way)> notes = new();
        private SpriteRenderer light;
        private Transform stage, glow;
        private float nextNote, since, cheer, quiet;
        private int sung, trick;

        /// <summary>What is on at this moment; nothing by day.</summary>
        public PawAct Now { get; private set; }
        public int Cast => cast.Count;

        private static Transform Group(Transform parent, string name, Vector2 at)
        {
            var node = new GameObject(name);
            node.transform.SetParent(parent, false);
            node.transform.localPosition = at;
            node.AddComponent<SortingGroup>().sortingOrder = WorldArt.Standing;
            return node.transform;
        }

        private static Vector2 Dots(float x, float y) => new(Mathf.Round(x * WorldArt.PixelsPerUnit) / WorldArt.PixelsPerUnit, Mathf.Round(y * WorldArt.PixelsPerUnit) / WorldArt.PixelsPerUnit);
        private static Sprite Of(string id, float beat) => PawArt.Frames(id) is { Length: > 0 } all ? all[(int)Mathf.Repeat(beat, all.Length) % all.Length] : PawArt.Get(id);

        private void Awake()
        {
            // The stage has its own light as long as somebody is on it.
            light = new GameObject("StageLight").AddComponent<SpriteRenderer>();
            light.transform.SetParent(transform, false);
            light.transform.localPosition = PawMap.Stage;
            WorldGlow.With(light, new[] { new WorldGlow.Lamp(new Vector2(-1.5f, 2.1f), 1.7f, 'l'), new WorldGlow.Lamp(new Vector2(0f, 2.4f), 2.2f, 'v'), new WorldGlow.Lamp(new Vector2(1.5f, 2.1f), 1.7f, 'l'), new WorldGlow.Lamp(PawMap.Plaza - PawMap.Stage, 3f, 'w') });
            light.gameObject.SetActive(false);
            bool Free() => !PawHarbor.Live.Telling;
            SeaSpot.Put(transform, "Programme", new Vector2(10.6f, -19.4f), PawWords.Programme, 1.3f, TownFolk.Weight + 1, Free, () => PawWords.Say(null, Board(SeaSaveBridge.Day, PawHarbor.Live.Air), "act_week"), 1.2f);
            // At the lower end of the plaza, so that its sign does not hang before the stage.
            SeaSpot.Put(transform, "Clap", PawMap.Plaza + new Vector2(0f, -1.7f), PawWords.Clap, 1.6f, TownFolk.Weight - 6, () => Free() && Now != PawAct.None && Now != PawAct.Dance && quiet <= 0f, Clap, .8f);
        }

        /// <summary>One claps, and everybody claps along.</summary>
        public void Clap()
        {
            quiet = 2.6f;
            if (PlayerStats.Instance) PawHarbor.Live.Heart((Vector2)PlayerStats.Instance.transform.position + Vector2.up * 1.2f);
            Cheer();
        }

        private void Cheer()
        {
            cheer = 1.9f;
            if (!PawFair.Riding) SoundHost.NoiseAt("paw_clap", PawMap.Plaza, .6f, 1f);
            PawHarbor.Live.Heart(PawMap.Plaza + new Vector2(Mathf.Sin(PawHarbor.Beat * 7f) * 2.4f, 1.1f));
        }

        private void Update()
        {
            float dt = PawHarbor.Step, hour = SeaNow.Hour;
            var tonight = Plays(hour) ? ActOf(SeaSaveBridge.Day, PawHarbor.Live.Air) : PawAct.None;
            if (tonight != Now)
            {
                bool opens = Now == PawAct.None && hour < From + .2f;
                Now = tonight;
                Clear();
                if (Now != PawAct.None) SetUp();
                if (opens && Now != PawAct.None && !PawHarbor.Live.Telling && PawHarbor.Live.Room == null) PawHarbor.Live.Hud.Sound(PawWords.Told("show_begins"), 5f);
            }
            bool on = Now != PawAct.None;
            if (light.gameObject.activeSelf != on) light.gameObject.SetActive(on);
            since += dt;
            cheer = Mathf.Max(0f, cheer - dt);
            quiet = Mathf.Max(0f, quiet - dt);
            switch (Now)
            {
                case PawAct.Dance: Dance(); break;
                case PawAct.Lyre: Lyre(); break;
                case PawAct.Choir: Choir(); break;
                case PawAct.Somersaults: Somersaults(dt); break;
                case PawAct.Sweets: Sweets(); break;
                case PawAct.Jars: Jars(); break;
                case PawAct.Shadows: Shadows(); break;
            }
            for (int i = 0; i < house.Count; i++) Listen(house[i], i);
            Notes(dt, on);
        }

        private void Clear()
        {
            foreach (var one in cast) if (one.Node != stage) Destroy(one.Node.gameObject);
            foreach (var one in house) Destroy(one.Node.gameObject);
            if (stage) Destroy(stage.gameObject);
            if (glow) Destroy(glow.gameObject);
            stage = glow = null;
            cast.Clear();
            house.Clear();
            things.Clear();
            (since, cheer, trick) = (0f, 0f, -1);
        }

        // Whoever is on the stage shares one place in front and behind; those on the plaza each have their own.
        private Actor Player(string who, int order, float x = 0f, float up = Boards)
        {
            var one = new Actor { Node = stage, Who = who, Picture = PawArt.Put(stage, "Act_" + who, PawArt.Get("pc_" + who), new Vector2(x, up), order) };
            cast.Add(one);
            return one;
        }

        private Actor Outside(string who, Vector2 at, List<Actor> to)
        {
            var node = Group(transform, "Act_" + who, at);
            var one = new Actor { Node = node, Who = who, Picture = PawArt.Put(node, who, PawArt.Get("pc_" + who), Vector2.zero, 1) };
            to.Add(one);
            return one;
        }

        private SpriteRenderer Thing(string name, string art, int order, float x = 0f, float up = Boards) => things[name] = PawArt.Put(stage, name, PawArt.Get(art), new Vector2(x, up), order);

        private void SetUp()
        {
            stage = Group(transform, "ShowStage", PawMap.Stage + new Vector2(0f, -.02f));
            if (Now == PawAct.Dance)
            {
                foreach (string who in Dancers) Outside(who, PawMap.Plaza, cast);
                return;
            }
            for (int i = 0; i < Listeners.Length; i++) Outside(Listeners[i], PawMap.Plaza + new Vector2((i - 2f) * 1.35f, i % 2 == 0 ? -.1f : -.75f), house);
            switch (Now)
            {
                case PawAct.Lyre: Player("r_fiddler", 2); break;
                case PawAct.Choir: for (int i = 0; i < Singers.Length; i++) Player(Singers[i], 2, (i - 1.5f) * 1.15f); break;
                case PawAct.Somersaults:
                    Thing("HoopFar", "pw_show_hoop0", 1);
                    Player("s2", 2);
                    Thing("HoopNear", "pw_show_hoop1", 3);
                    Shine("pw_show_hoop1");
                    foreach (string who in new[] { "s0", "s9" })
                    {
                        var one = Outside(who, PawMap.Plaza + Vector2.up * 1.4f, cast);
                        one.Under = PawArt.Put(one.Node, "Ball", PawArt.Get("pw_show_ball" + (cast.Count - 2) + "-0"), Vector2.zero, 0);
                    }
                    break;
                case PawAct.Sweets:
                    for (int i = 0; i < Throwers.Length; i++)
                    {
                        Player(Throwers[i], 2, (i - 1) * 1.95f);
                        for (int n = 0; n < Many(i); n++) Thing("Sweet" + i + n, "pw_show_toss" + (n + i) % 4, 5);
                    }
                    for (int n = 0; n < 2; n++) Thing("Far" + n, "pw_show_toss0", 4);
                    break;
                case PawAct.Jars:
                    Player("s15", 2);
                    foreach (string who in Vanishing) Player(who, 3);
                    Thing("Jar0", "pw_show_jar0", 6, -1.95f);
                    Thing("Jar1", "pw_show_jar1", 6, 1.95f);
                    Thing("Puff0", "pw_show_puff-0", 8, -1.95f, Boards + 1.5f).enabled = false;
                    Thing("Puff1", "pw_show_puff-0", 8, 1.95f, Boards + 1.5f).enabled = false;
                    break;
                case PawAct.Shadows:
                    Player("s15", 0, 1.6f, Boards + 1.9f);
                    Thing("Sheet", "pw_show_sheet", 1);
                    Shine("pw_show_sheet");
                    Player("s2", 4).Picture.color = Shade;
                    Thing("Moon", "pw_show_moon", 2).color = Color.Lerp(Color.white, Lit, .1f);
                    Thing("Boat", "pw_show_boat", 3);
                    Thing("Fish", "pw_show_fish", 3);
                    Thing("Waves", "pw_show_waves", 5, 0f, Boards + .32f);
                    // The sticks end where the sheet does.
                    var edge = new GameObject("Edge").AddComponent<SpriteMask>();
                    edge.transform.SetParent(things["Sheet"].transform, false);
                    edge.sprite = things["Sheet"].sprite;
                    foreach (var one in new[] { cast[1].Picture, things["Moon"], things["Boat"], things["Fish"], things["Waves"] }) one.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                    break;
            }
        }

        // What shines lies over the evening; inside the group of the stage it would lie under it.
        private void Shine(string art)
        {
            glow = new GameObject("ShowLight").transform;
            glow.SetParent(transform, false);
            glow.localPosition = PawMap.Stage + Vector2.up * Boards;
            WorldGlow.With(glow.gameObject.AddComponent<SpriteRenderer>(), PawArt.Lamps(art));
        }

        private static int Many(int thrower) => thrower == 1 ? 5 : 3;

        // ---- what they do --------------------------------------------------------------------------------------------------------------------------

        // Those who listen show their backs, and their tails keep time. When something has gone well they hop.
        private void Listen(Actor one, int i)
        {
            float beat = PawHarbor.Beat, up = cheer > 0f ? Mathf.Abs(Mathf.Sin(beat * 9f + i * 1.3f)) * .22f : Mathf.Max(0f, Mathf.Sin(beat * 2.1f + i * 1.7f) - .8f) * .5f;
            one.Picture.transform.localPosition = Dots(0f, up);
            if (PawArt.Get("pc_" + one.Who + "_back") is { } back) one.Picture.sprite = cheer > 0f ? Of("pc_" + one.Who + "_back", beat * 6f + i) : back;
        }

        // Once round the face in the middle, a hop on every beat, and now and then all of them turn about.
        private void Dance()
        {
            float beat = PawHarbor.Beat;
            bool about = Mathf.Repeat(beat, 12f) > 8f;
            for (int i = 0; i < cast.Count; i++)
            {
                var one = cast[i];
                float a = (about ? -1f : 1f) * beat * .42f + i * Mathf.PI * 2f / cast.Count, s = Mathf.Sin(a) * (about ? -1f : 1f);
                one.Node.localPosition = PawMap.Plaza + new Vector2(Mathf.Cos(a) * 2.9f, Mathf.Sin(a) * 1.55f);
                one.Picture.transform.localPosition = Dots(0f, Mathf.Abs(Mathf.Sin(beat * 4.2f + i * .5f)) * .28f);
                one.Picture.flipX = s > 0f;
                one.Picture.sprite = Of("pc_" + one.Who + "_side", beat * 6f + i);
            }
        }

        private void Lyre()
        {
            float beat = PawHarbor.Beat;
            cast[0].Picture.flipX = Mathf.Repeat(beat, 6f) > 3f;
            cast[0].Picture.sprite = Of("pc_" + cast[0].Who, beat * 3f);
            Every(24f, 21f);
        }

        // One after the other hops when it is his turn.
        private void Choir()
        {
            float beat = PawHarbor.Beat, turn = Mathf.Repeat(beat * .67f, Singers.Length);
            for (int i = 0; i < cast.Count; i++)
            {
                float hop = Mathf.Abs(Mathf.Sin(beat * 4.2f + i * .5f)) * .16f * (turn >= i && turn < i + 1 ? 2f : .3f);
                cast[i].Picture.transform.localPosition = Dots((i - 1.5f) * 1.15f, Boards + hop);
                cast[i].Picture.sprite = Of("pc_" + cast[i].Who, beat * 1.5f + i);
            }
            Every(20f, 17f);
        }

        /// <summary>One jumps through the hoop, there and back. Two walk about before the stage, each on a ball.</summary>
        private void Somersaults(float dt)
        {
            const float Run = 3.1f, Far = 2.3f;
            float beat = PawHarbor.Beat, t = Mathf.Repeat(since, Run * 2f), k = t % Run / Run;
            bool back = t >= Run;
            var one = cast[0];
            // A little wait at the end, a run, the leap, and out the other side.
            float x = k < .22f ? 0f : (k - .22f) / .78f, air = Mathf.InverseLerp(.32f, .68f, x);
            bool leaps = air > 0f && air < 1f;
            one.Picture.transform.localPosition = Dots(Mathf.Lerp(-Far, Far, x) * (back ? -1f : 1f), Boards + (leaps ? Mathf.Sin(air * Mathf.PI) * 1.05f : 0f));
            one.Picture.flipX = back != (k < .1f);
            one.Picture.sprite = leaps ? PawArt.Get("pc_s2_jump") : k < .22f ? Of("pc_s2", beat * 2f) : Of("pc_s2_side", beat * 11f);
            int jump = (int)(since / Run);
            if (x > .68f && jump != trick)
            {
                trick = jump;
                if (!PawFair.Riding) SoundHost.NoiseAt("paw_mrrp", PawMap.Stage, .5f, 1.1f);
                if (jump % 2 == 1) Cheer();
            }
            for (int i = 1; i < cast.Count; i++)
            {
                var walker = cast[i];
                float a = beat * .55f + i * Mathf.PI, at = Mathf.Sin(a) * 2.5f, way = Mathf.Cos(a);
                walker.Node.localPosition = PawMap.Plaza + new Vector2(at, 1.45f + way * .28f);
                // It rolls as far as it goes: six pictures for a third of a turn.
                walker.Under.sprite = PawArt.Get($"pw_show_ball{i - 1}-{(int)Mathf.Repeat(at * 24f / 13f / (Mathf.PI * 2f / 3f) * 6f, 6f) % 6}");
                walker.Picture.transform.localPosition = Dots(Mathf.Sin(beat * 5f + i) * .05f, Ball + (Mathf.Abs(way) < .16f ? .16f * (1f - Mathf.Abs(way) / .16f) : 0f));
                walker.Picture.flipX = way > 0f;                                           // backwards, as one does on a ball
                walker.Picture.sprite = Of("pc_" + walker.Who + "_side", beat * 7f * Mathf.Abs(way));
            }
        }

        /// <summary>Three who throw what others eat. The one in the middle has five of them in the air, and the outer two throw each other a fish.</summary>
        private void Sweets()
        {
            float beat = PawHarbor.Beat;
            for (int i = 0; i < Throwers.Length; i++)
            {
                float middle = (i - 1) * 1.95f, high = i == 1 ? 1.75f : 1.1f, pace = i == 1 ? .42f : .5f;
                cast[i].Picture.transform.localPosition = Dots(middle, Boards + Mathf.Abs(Mathf.Sin(beat * 5f + i)) * .06f);
                cast[i].Picture.sprite = Of("pc_" + cast[i].Who, beat * 4f + i);
                for (int n = 0; n < Many(i); n++)
                {
                    // There in a bow, and back in a bow the other way.
                    float u = Mathf.Repeat(beat * pace + n / (float)Many(i), 1f) * 2f, s = u % 1f, side = u < 1f ? 1f : -1f;
                    var sweet = things["Sweet" + i + n];
                    sweet.transform.localPosition = Dots(middle + Mathf.Lerp(-.5f, .5f, s) * side, Boards + .62f + high * 4f * s * (1f - s));
                    sweet.flipX = side < 0f;
                }
            }
            for (int n = 0; n < 2; n++)
            {
                float u = Mathf.Repeat(beat * .34f + n * .5f, 1f), way = n == 0 ? 1f : -1f;
                things["Far" + n].transform.localPosition = Dots(Mathf.Lerp(-1.6f, 1.6f, u) * way, Boards + .7f + (n == 0 ? 7.6f : 5.4f) * u * (1f - u));
                things["Far" + n].flipX = n == 1;
            }
            Every(13f, 11f);
        }

        /// <summary>Into the one jar goes one cat, and out of the other comes another. Next time it goes back the same way, and comes out as a third.</summary>
        private void Jars()
        {
            const float Turn = 8.4f, Jar = 1.95f;
            int round = (int)(since / Turn);
            float t = since - round * Turn, beat = PawHarbor.Beat, side = round % 2 == 0 ? -1f : 1f;
            var master = cast[0];
            master.Picture.transform.localPosition = Dots(0f, Boards + (t > 3f && t < 4.2f ? Mathf.Abs(Mathf.Sin((t - 3f) * 5.2f)) * .35f : 0f));
            master.Picture.sprite = Of("pc_" + master.Who, beat * 2f);
            master.Picture.flipX = t < 3f ? side < 0f : side > 0f;
            int enters = round % Vanishing.Length, leaves = (round + 1) % Vanishing.Length;
            for (int i = 0; i < Vanishing.Length; i++)
            {
                var one = cast[1 + i];
                string id = "pc_" + one.Who;
                float jar, k;
                bool seen;
                if (i == enters && t < 3f) (jar, k, seen) = (side * Jar, t < 1.5f ? 0f : t < 2.3f ? (t - 1.5f) / .8f : 1f + (t - 2.3f) / .6f, t < 2.9f);
                else if (i == leaves && t >= 3.9f) (jar, k, seen) = (-side * Jar, t < 4.7f ? 2f - (t - 3.9f) / .8f : t < 5.2f ? 1f : Mathf.Max(0f, 1f - (t - 5.2f) / .8f), true);
                else { one.Picture.enabled = false; continue; }
                one.Picture.enabled = seen;
                // 0 beside the jar, 1 over its mouth, 2 on its ground.
                float inner = jar * .5f, x = Mathf.Lerp(inner, jar, Mathf.Clamp01(k)), up = k <= 1f ? Mathf.Sin(k * Mathf.PI * .62f) * 1.45f : Mathf.Lerp(1.32f, .15f, k - 1f);
                one.Picture.sortingOrder = k >= .8f ? 5 : 7;
                one.Picture.transform.localPosition = Dots(x, Boards + (k <= 0f ? 0f : up));
                one.Picture.flipX = i == enters ? side < 0f : side > 0f;
                one.Picture.sprite = k >= .8f ? PawArt.Get(id + "_peek") : k > 0f ? PawArt.Get(id + "_jump") : t > 6f ? Of(id, beat * 3f) : Of(id + "_sit", beat * 2f);
            }
            Puff(side < 0f ? "Puff0" : "Puff1", t - 2.8f);
            Puff(side < 0f ? "Puff1" : "Puff0", t - 3.8f);
            if (t > 2.8f && trick < round * 3) Trick(round * 3, "paw_poof", side * Jar, 1f);
            if (t > 3.8f && trick < round * 3 + 1) Trick(round * 3 + 1, "paw_poof", -side * Jar, 1.2f);
            if (t > 6f && trick < round * 3 + 2)
            {
                trick = round * 3 + 2;
                Cheer();
            }
        }

        private void Trick(int which, string noise, float x, float high)
        {
            trick = which;
            if (!PawFair.Riding) SoundHost.NoiseAt(noise, PawMap.Stage + new Vector2(x, 1f), .6f, high);
        }

        private void Puff(string which, float t)
        {
            var puff = things[which];
            puff.enabled = t >= 0f && t < .75f;
            if (puff.enabled) puff.sprite = PawArt.Get("pw_show_puff-" + Mathf.Min(4, (int)(t / .15f)));
        }

        /// <summary>The cat who wanted the moon. It runs after it, takes a boat, and in the end the moon comes down by itself and lies on its head.</summary>
        private void Shadows()
        {
            const float Tale = 26f;
            float t = Mathf.Repeat(since, Tale), beat = PawHarbor.Beat, k = t / Tale;
            SpriteRenderer moon = things["Moon"], boat = things["Boat"], fish = things["Fish"], waves = things["Waves"];
            var cat = cast[1].Picture;
            float moonX = Mathf.Lerp(-1.7f, 1.55f, Mathf.Clamp01(t / 18f)), moonY = 1.75f + .55f * Mathf.Sin(Mathf.Clamp01(t / 18f) * Mathf.PI);
            float sea = Mathf.Clamp01(Mathf.Min(t - 8f, 17f - t)), x, up = .28f;
            string pose = "pc_s2_side";
            float step = beat * 7f;
            if (t < 8f)
            {
                x = Mathf.Lerp(-2.0f, -.75f, t / 8f);
                float leap = Mathf.Repeat(t, 2.4f) - 1.6f;
                if (leap > 0f) (up, pose) = (up + Mathf.Sin(leap / .8f * Mathf.PI) * .75f, "pc_s2_jump");
            }
            else if (t < 17f)
            {
                x = Mathf.Lerp(-.75f, 1.0f, (t - 8f) / 9f);
                (up, pose) = (.28f + sea * .42f + Mathf.Sin(beat * 1.7f) * .05f, "pc_s2_sit");
            }
            else (x, pose) = (1.0f, t < 21f ? "pc_s2_sit" : "pc_s2_sleep");
            if (t > 18f)
            {
                float down = Mathf.SmoothStep(0f, 1f, (t - 18f) / 3f);
                (moonX, moonY) = (Mathf.Lerp(1.55f, 1.05f, down), Mathf.Lerp(1.75f, t < 21f ? 1.75f : 1.15f, down));
            }
            // At the end the lamp goes down, and up again for the beginning.
            float ink = Mathf.Clamp01(Mathf.Min(t / .8f, (Tale - t) / .8f));
            cat.sprite = Of(pose, step);
            cat.flipX = false;
            cat.transform.localPosition = Dots(x, Boards + up);
            cat.color = new Color(Shade.r, Shade.g, Shade.b, Shade.a * ink);
            moon.transform.localPosition = Dots(moonX, Boards + moonY);
            boat.transform.localPosition = Dots(x, Boards + .62f + Mathf.Sin(beat * 1.7f) * .05f);
            float swim = Mathf.Repeat(t, 3f) / 3f;
            fish.transform.localPosition = Dots(Mathf.Lerp(-1.6f, 1.8f, Mathf.Repeat(t * .137f, 1f)), Boards + .2f + Mathf.Sin(swim * Mathf.PI) * .95f);
            waves.transform.localPosition = new Vector2(0f, Boards + Mathf.Lerp(-.1f, .3f, sea) + Mathf.Sin(beat * 1.3f) * .03f);
            moon.color = new Color(1f, 1f, 1f, ink);
            boat.color = fish.color = waves.color = new Color(1f, 1f, 1f, ink * sea);
            // Now and then the one who holds the sticks has to see whether anybody is still there.
            float look = Mathf.Repeat(since, 11f) - 9f;
            cast[0].Picture.sprite = PawArt.Get("pc_s15_peek");
            cast[0].Picture.enabled = look > 0f;
            cast[0].Picture.transform.localPosition = Dots(1.6f, Boards + 2.3f + Mathf.Sin(Mathf.Clamp01(look / 2f) * Mathf.PI) * .62f);
            Every(Tale, 23f);
        }

        // Applause once in so many seconds.
        private void Every(float round, float at)
        {
            int which = (int)((since - at + round) / round);
            if (which <= 0 || which == trick) return;
            trick = which;
            Cheer();
        }

        // ---- what one hears of it ------------------------------------------------------------------------------------------------------------------

        // The tune of the town, by steps from a C: it never gets to its last note, not even here.
        private static readonly int[] Tune = { 9, 12, 9, 5, 0, 2, 5, 9, 7, 5, 10, 9, 7, 2, 5, 7, 4, 0, 7, 7 };

        /// <summary>A string of the lyre, or one kitten after the other. One hears it near the plaza only.</summary>
        private void Sing()
        {
            if (PawFair.Riding || SoundHost.PieceNow != null) return;
            float high = Mathf.Pow(2f, (Tune[sung % Tune.Length] - 5) / 12f);
            switch (Now)
            {
                case PawAct.Lyre: SoundHost.NoiseAt("paw_lyre", PawMap.Stage, .7f, high); break;
                case PawAct.Choir: if (sung % 2 == 0) SoundHost.NoiseAt("paw_mew" + sung / 2 % Singers.Length, PawMap.Stage, .5f, high); break;
                case PawAct.Dance: if (sung % 9 == 0) SoundHost.NoiseAt("paw_giggle", PawMap.Plaza, .5f, 1f + .04f * (sung % 4)); break;
                case PawAct.Somersaults: case PawAct.Sweets: SoundHost.NoiseAt("paw_lyre", PawMap.Stage, .42f, high * (sung % 2 == 0 ? 1.5f : 1.12f)); break;
                case PawAct.Jars: if (sung % 2 == 0) SoundHost.NoiseAt("paw_lyre", PawMap.Stage, .4f, high * .75f); break;
                case PawAct.Shadows: if (sung % 3 == 0) SoundHost.NoiseAt("paw_lyre", PawMap.Stage, .5f, high * .75f); break;
            }
            sung++;
        }

        private void Notes(float dt, bool on)
        {
            if (on && (nextNote -= dt) <= 0f)
            {
                nextNote = Now is PawAct.Somersaults or PawAct.Sweets ? .36f : .55f;
                Sing();
                float beat = PawHarbor.Beat;
                Vector2 from = Now == PawAct.Dance ? PawMap.Plaza + new Vector2(Mathf.Sin(beat * 3.1f) * 2.6f, 1.6f) : PawMap.Stage + new Vector2(Mathf.Sin(beat * 2.3f) * 1.6f, Now == PawAct.Shadows ? 4.6f : 3.1f);
                if (sung % 2 == 0 || nextNote > .5f) notes.Add((PawArt.Put(transform, "Note", PawArt.Get("pw_note" + notes.Count % 3), from, WorldMood.Order + 6), 2.2f, new Vector2(.35f * Mathf.Sin(beat * 5f), .8f)));
            }
            for (int i = notes.Count - 1; i >= 0; i--)
            {
                var (picture, left, way) = notes[i];
                left -= dt;
                if (left <= 0f)
                {
                    Destroy(picture.gameObject);
                    notes.RemoveAt(i);
                    continue;
                }
                picture.transform.localPosition += (Vector3)(way + Vector2.right * (.4f * Mathf.Sin(left * 5f))) * dt;
                picture.color = new Color(1f, 1f, 1f, Mathf.Clamp01(left * 1.4f));
                notes[i] = (picture, left, way);
            }
        }
    }
}
