using System;
using System.Collections;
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
    /// <summary>What is on at the plaza in the evening.</summary>
    public enum PawAct { None, Dance, Fiddle, Choir }

    /// <summary>
    /// The isle of the fish: the Whisker Wheel, the Merry-Meow-Round and the Tail-Up Plaza. It puts together what was painted in parts, keeps it turning, dot
    /// by dot, and lets the hero have a ride or a dance. None of it costs or brings anything. In a grey air everything goes slower, and in soot it stands still.
    /// </summary>
    [DefaultExecutionOrder(506)]
    public sealed class PawFair : MonoBehaviour
    {
        /// <summary>In dots of the painter (Doc/Dev/PixelArt/paw_fair.py): how far the cups hang from the hub, and how high the hub is over the foot.</summary>
        public const float Radius = 76f / 24f, Hub = 135f / 24f;
        public const int Cups = 10, Spokes = 20, Steps = 8, Mounts = 6;
        /// <summary>Seconds for one turn.</summary>
        public const float WheelTurn = 34f, RoundTurn = 13f;
        private const float RoundX = 2.5f, RoundY = .5f, Roof = 96f / 24f, Rider = 44f / 24f;
        public const int From = 18, Until = 22;

        private static readonly string[] Riders = { "s2", "r_kid0", null, "s9", null, null };
        private static readonly string[] Dancers = { "s1", "s4", "s7", "s10", "s13", "s16" }, Singers = { "r_kid0", "s3", "r_kid1", "s12" }, Listeners = { "s5", "s6", "s8", "s11", "s14" };

        /// <summary>The hero rides or dances. The evening goes on meanwhile, and nobody else is talked to.</summary>
        public static bool Riding { get; private set; }

        /// <summary>Every evening something else.</summary>
        public static PawAct ActOf(int day, PawAir air) => air == PawAir.Soot ? PawAct.None : (PawAct)(1 + ((day % 3) + 3) % 3);
        public static bool Plays(float hour) => hour >= From && hour < Until;
        /// <summary>How fast everything goes in this air.</summary>
        public static float Pace(PawAir air) => air switch { PawAir.Grey => .55f, PawAir.Soot => 0f, _ => 1f };

        private sealed class Actor
        {
            public Transform Node;
            public SpriteRenderer Picture;
            public string Who;
            public Vector2 At;
        }

        private readonly SpriteRenderer[] cups = new SpriteRenderer[Cups], mounts = new SpriteRenderer[Mounts], riders = new SpriteRenderer[Mounts];
        private readonly List<SpriteRenderer> wheel = new(), round = new();
        private readonly List<Actor> cast = new();
        private readonly List<(SpriteRenderer Picture, float Left, Vector2 Way)> notes = new();
        private SpriteRenderer rim, roof, passenger, stageLight;
        private Transform shine;
        private float turn, went, speed, nextNote, wheelInk = 1f, roundInk = 1f;
        private int sung;
        private PawAct act;
        private bool on;

        private static Transform Group(Transform parent, string name, Vector2 at)
        {
            var node = new GameObject(name);
            node.transform.SetParent(parent, false);
            node.transform.localPosition = at;
            node.AddComponent<SortingGroup>().sortingOrder = WorldArt.Standing;
            return node.transform;
        }

        private void Awake()
        {
            float pace = Pace(PawRules.Air(PawHarbor.Carbon));
            speed = pace;
            var foot = Group(transform, "WhiskerWheel", PawMap.Wheel);
            var hub = Vector2.up * Hub;
            wheel.Add(PawArt.Put(foot, "BackLegs", PawArt.Get("pw_backlegs"), hub, 0));
            wheel.Add(rim = PawArt.Put(foot, "Rim", PawArt.Get("pw_rim-0"), hub, 1));
            for (int i = 0; i < Cups; i++) wheel.Add(cups[i] = PawArt.Put(foot, "Cup" + i, PawArt.Get("pw_cup" + i), hub, 3 + i));
            wheel.Add(Hard(PawArt.Put(foot, "Legs", PawArt.Get("pw_legs"), Vector2.zero, 20), "pw_legs"));
            Light("WheelLight", PawMap.Wheel, "pw_legs", pace);
            shine = new GameObject("RimLight").transform;
            shine.SetParent(transform, false);
            shine.localPosition = PawMap.Wheel + hub;
            if (pace > 0f)
            {
                var lamps = new List<WorldGlow.Lamp>();
                for (int i = 0; i < 10; i++) lamps.Add(new WorldGlow.Lamp(new Vector2(Mathf.Cos(i * Mathf.PI * .2f), Mathf.Sin(i * Mathf.PI * .2f)) * (82f / 24f), 1.15f, "lvcw"[i % 4]));
                lamps.Add(new WorldGlow.Lamp(Vector2.zero, 2.6f, 'v'));
                WorldGlow.With(shine.gameObject.AddComponent<SpriteRenderer>(), lamps);
            }

            var floor = Group(transform, "MerryMeowRound", PawMap.Carousel);
            round.Add(Hard(PawArt.Put(floor, "MeowBoards", PawArt.Get("pw_floor"), Vector2.zero, 0), "pw_floor"));
            for (int i = 0; i < Mounts; i++)
            {
                round.Add(mounts[i] = PawArt.Put(floor, "Mount" + i, PawArt.Get("pw_mount" + i), Vector2.zero, 2));
                round.Add(riders[i] = PawArt.Put(floor, "Rider" + i, Riders[i] == null ? null : PawArt.Get("pc_" + Riders[i] + "_sit"), Vector2.zero, 2));
            }
            round.Add(PawArt.Put(floor, "Pillar", PawArt.Get("pw_pillar"), Vector2.zero, 10));
            round.Add(roof = PawArt.Put(floor, "Roof", PawArt.Get("pw_roof-0"), Vector2.up * Roof, 30));
            Light("RoundLight", PawMap.Carousel + Vector2.up * Roof, "pw_roof-0", pace);
            Light("PillarLight", PawMap.Carousel, "pw_pillar", pace);

            // The stage has its own light as long as somebody is on it.
            stageLight = new GameObject("StageLight").AddComponent<SpriteRenderer>();
            stageLight.transform.SetParent(transform, false);
            stageLight.transform.localPosition = PawMap.Stage;
            WorldGlow.With(stageLight, new[] { new WorldGlow.Lamp(new Vector2(-1.5f, 2.1f), 1.7f, 'l'), new WorldGlow.Lamp(new Vector2(0f, 2.4f), 2.2f, 'v'), new WorldGlow.Lamp(new Vector2(1.5f, 2.1f), 1.7f, 'l'), new WorldGlow.Lamp(PawMap.Plaza - PawMap.Stage, 3f, 'w') });
            stageLight.gameObject.SetActive(false);
            Rails(transform);
            const int Same = TownFolk.Weight;
            bool Free() => !PawHarbor.Live.Telling;
            SeaSpot.Put(transform, "RideWheel", PawMap.Wheel + new Vector2(.2f, -.5f), PawWords.RideWheel, 1.7f, Same, Free, () => Ride(true), 1f);
            SeaSpot.Put(transform, "RideRound", PawMap.Carousel + new Vector2(0f, -1.7f), PawWords.RideRound, 1.7f, Same, Free, () => Ride(false), 1f);
            SeaSpot.Put(transform, "Programme", new Vector2(10.6f, -19.4f), PawWords.Programme, 1.3f, Same + 1, Free, () => PawWords.Say(null, "act_" + (int)ActOf(SeaSaveBridge.Day, PawHarbor.Live.Air)), 1.2f);
            SeaSpot.Put(transform, "Dance", PawMap.Plaza + new Vector2(0f, .3f), PawWords.JoinDance, 1.6f, Same - 6, () => Free() && on && act == PawAct.Dance, () => { if (!Riding) StartCoroutine(Dancing()); }, .8f);
        }

        /// <summary>Posts with a light at the corners of the bridges: four where the bridge is long, two where it is short.</summary>
        private static void Rails(Transform root)
        {
            for (int i = PawMap.Piers; i < PawMap.Decks.Length; i++)
            {
                var one = PawMap.Decks[i];
                Vector2 a = new(one[0], one[1]), b = new(one[2], one[3]), way = (b - a).normalized, side = new Vector2(-way.y, way.x) * one[4];
                bool wide = (b - a).magnitude > 5.5f;
                string art = "pt_rail" + i % 3;
                foreach (float s in new[] { -1f, 1f })
                {
                    if (wide || s < 0f) PawArt.Stand(root, art, a - way * .2f + side * s);
                    if (wide || s > 0f) PawArt.Stand(root, art, b + way * .2f + side * s);
                }
            }
        }

        // The lights lie over the evening; inside the group of a thing they would lie under it.
        private void Light(string name, Vector2 at, string art, float pace)
        {
            if (pace <= 0f) return;
            var node = new GameObject(name);
            node.transform.SetParent(transform, false);
            node.transform.localPosition = at;
            WorldGlow.With(node.AddComponent<SpriteRenderer>(), PawArt.Lamps(art));
        }

        private static SpriteRenderer Hard(SpriteRenderer picture, string art)
        {
            var lines = new List<Vector2[]>();
            foreach (var one in PawGround.Of(art)) lines.Add(one.Points);
            if (lines.Count == 0) return picture;
            picture.gameObject.tag = WorldMovementTagDefinitions.Solid;
            var wall = picture.gameObject.AddComponent<PolygonCollider2D>();
            wall.pathCount = lines.Count;
            for (int i = 0; i < lines.Count; i++) wall.SetPath(i, lines[i]);
            wall.offset = Vector2.up * PawGround.Lift;
            return picture;
        }

        private void OnDestroy()
        {
            if (Riding) Hold(false);
            Riding = false;
        }

        // ---- turning -----------------------------------------------------------------------------------------------------------------------

        private void Update()
        {
            float dt = PawHarbor.Step;
            turn = Mathf.Repeat(turn + dt * speed / WheelTurn, 1f);
            went = Mathf.Repeat(went + dt * Pace(PawHarbor.Live.Air) / RoundTurn, 1f);
            Wheel();
            Round();
            Behind(dt);
            Show(dt);
        }

        /// <summary>Where a cup hangs, from the hub.</summary>
        private Vector2 Cup(int i)
        {
            float a = (turn + i / (float)Cups) * Mathf.PI * 2f - Mathf.PI * .5f;
            return new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Radius;
        }

        private static Vector2 Dots(Vector2 at) => new(Mathf.Round(at.x * WorldArt.PixelsPerUnit) / WorldArt.PixelsPerUnit, Mathf.Round(at.y * WorldArt.PixelsPerUnit) / WorldArt.PixelsPerUnit);

        private void Wheel()
        {
            // Twenty spokes look alike, so eight pictures from one to the next are enough. The painter turns with the clock's hands, the wheel against them.
            int frame = (int)Mathf.Repeat(-turn * Spokes * Steps, Steps);
            rim.sprite = PawArt.Get("pw_rim-" + frame);
            shine.localRotation = Quaternion.Euler(0f, 0f, turn * 360f);
            for (int i = 0; i < Cups; i++)
            {
                Vector2 at = Cup(i);
                cups[i].transform.localPosition = Dots(Vector2.up * Hub + at);
            }
        }

        private void Round()
        {
            float beat = PawHarbor.Beat;
            for (int i = 0; i < Mounts; i++)
            {
                float a = (went + i / (float)Mounts) * Mathf.PI * 2f, back = Mathf.Sin(a);
                Vector2 at = new(Mathf.Cos(a) * RoundX, back * RoundY);
                float up = Pace(PawHarbor.Live.Air) > 0f ? .16f * Mathf.Sin(a * 3f + i * 2.1f) : 0f;
                var mount = mounts[i];
                mount.transform.localPosition = Dots(at + Vector2.up * up);
                mount.flipX = back > 0f;
                mount.sortingOrder = back > 0f ? 4 : 14;
                Color far = Color.Lerp(Color.white, new Color(.78f, .72f, .86f), Mathf.Clamp01(back));
                mount.color = new Color(far.r, far.g, far.b, mount.color.a);
                var rider = riders[i];
                if (!rider.sprite) continue;
                rider.transform.localPosition = Dots(at + Vector2.up * (up + Rider));
                rider.flipX = back > 0f;
                rider.sortingOrder = mount.sortingOrder + 1;
                rider.color = new Color(far.r, far.g, far.b, rider.color.a);
            }
            roof.sprite = PawArt.Get("pw_roof-" + (int)Mathf.Repeat(went * 16f, 4f));
        }

        // Whoever stands behind the wheel or the carousel is seen through them.
        private void Behind(float dt)
        {
            var hero = PlayerStats.Instance;
            Vector2 feet = hero ? (Vector2)hero.transform.position + WorldBodies.HeroFeet : Vector2.one * 999f;
            Fade(wheel, ref wheelInk, !Riding && Mathf.Abs(feet.x - PawMap.Wheel.x) < 4f && feet.y > PawMap.Wheel.y + .5f && feet.y < PawMap.Wheel.y + 8f, dt);
            Fade(round, ref roundInk, !Riding && Mathf.Abs(feet.x - PawMap.Carousel.x) < 3.6f && feet.y > PawMap.Carousel.y + .3f && feet.y < PawMap.Carousel.y + 7f, dt);
        }

        private static void Fade(List<SpriteRenderer> all, ref float ink, bool behind, float dt)
        {
            float to = behind ? .42f : 1f;
            if (ink == to && all[0].color.a == to) return;
            ink = Mathf.MoveTowards(ink, to, dt * 3.4f);
            foreach (var one in all) one.color = new Color(one.color.r, one.color.g, one.color.b, ink);
        }

        // ---- the evening on the plaza --------------------------------------------------------------------------------------------------------

        private void Show(float dt)
        {
            bool now = Plays(SeaNow.Hour);
            var tonight = now ? ActOf(SeaSaveBridge.Day, PawHarbor.Live.Air) : PawAct.None;
            if (tonight != act)
            {
                act = tonight;
                foreach (var one in cast) Destroy(one.Node.gameObject);
                cast.Clear();
                if (act == PawAct.Dance) for (int i = 0; i < Dancers.Length; i++) Add(Dancers[i], PawMap.Plaza);
                if (act == PawAct.Fiddle) Add("r_fiddler", PawMap.Stage + new Vector2(0f, -.02f), 1.25f);
                if (act == PawAct.Choir) for (int i = 0; i < Singers.Length; i++) Add(Singers[i], PawMap.Stage + new Vector2((i - 1.5f) * 1.15f, -.02f), 1.25f);
                if (act is PawAct.Fiddle or PawAct.Choir) for (int i = 0; i < Listeners.Length; i++) Add(Listeners[i], PawMap.Plaza + new Vector2((i - 2f) * 1.35f, i % 2 == 0 ? -.1f : -.75f));
            }
            on = act != PawAct.None;
            if (stageLight.gameObject.activeSelf != on) stageLight.gameObject.SetActive(on);
            float beat = PawHarbor.Beat;
            for (int i = 0; i < cast.Count; i++) Act(cast[i], i, beat);
            Notes(dt);
        }

        private void Add(string who, Vector2 at, float up = 0f)
        {
            var node = Group(transform, "Act_" + who, at);
            cast.Add(new Actor { Node = node, Who = who, At = at, Picture = PawArt.Put(node, who, PawArt.Get("pc_" + who), Vector2.up * up, 0) });
        }

        private static Sprite Of(string id, float beat) => PawArt.Frames(id) is { Length: > 0 } all ? all[(int)Mathf.Repeat(beat, all.Length) % all.Length] : null;

        private void Act(Actor one, int i, float beat)
        {
            string id = "pc_" + one.Who;
            float hop = Mathf.Abs(Mathf.Sin(beat * 4.2f + i * .5f));
            if (act == PawAct.Dance)
            {
                // Once round the face in the middle, a hop on every beat, and now and then all of them turn about.
                bool about = Mathf.Repeat(beat, 12f) > 8f;
                float a = (about ? -1f : 1f) * beat * .42f + i * Mathf.PI * 2f / Dancers.Length, s = Mathf.Sin(a) * (about ? -1f : 1f);
                Vector2 at = PawMap.Plaza + new Vector2(Mathf.Cos(a) * 2.9f, Mathf.Sin(a) * 1.55f);
                one.Node.localPosition = at;
                one.Picture.transform.localPosition = Dots(Vector2.up * (hop * .28f));
                one.Picture.flipX = s > 0f;
                if (Of(id + "_side", beat * 6f + i) is { } step) one.Picture.sprite = step;
                return;
            }
            bool stage = i < (act == PawAct.Fiddle ? 1 : Singers.Length);
            if (stage)
            {
                one.Picture.transform.localPosition = Dots(Vector2.up * (1.25f + (act == PawAct.Choir ? hop * .16f * (Mathf.Repeat(beat * .67f, Singers.Length) < i + 1 && Mathf.Repeat(beat * .67f, Singers.Length) >= i ? 2f : .3f) : hop * .06f)));
                one.Picture.flipX = act == PawAct.Fiddle && Mathf.Repeat(beat, 6f) > 3f;
                if (Of(id, act == PawAct.Fiddle ? beat * 3f : beat * 1.5f + i) is { } sings) one.Picture.sprite = sings;
                return;
            }
            // Those who listen show their backs, and their tails keep time.
            one.Picture.transform.localPosition = Dots(Vector2.up * (Mathf.Max(0f, Mathf.Sin(beat * 2.1f + i * 1.7f) - .8f) * .5f));
            if (PawArt.Get(id + "_back") is { } back) one.Picture.sprite = back;
        }

        // The tune of the town, by steps from a C: it never gets to its last note, not even here.
        private static readonly int[] Tune = { 9, 12, 9, 5, 0, 2, 5, 9, 7, 5, 10, 9, 7, 2, 5, 7, 4, 0, 7, 7 };

        /// <summary>What is heard from the stage: a string of the lyre, or one kitten after the other. One hears it near the plaza only.</summary>
        private void Sing()
        {
            if (Riding || SoundHost.PieceNow != null) return;
            float high = Mathf.Pow(2f, (Tune[sung % Tune.Length] - 5) / 12f);
            if (act == PawAct.Fiddle) SoundHost.NoiseAt("paw_lyre", PawMap.Stage, .7f, high);
            else if (act == PawAct.Choir && sung % 2 == 0) SoundHost.NoiseAt("paw_mew" + sung / 2 % Singers.Length, PawMap.Stage, .5f, high);
            else if (act == PawAct.Dance && sung % 9 == 0) SoundHost.NoiseAt("paw_giggle", PawMap.Plaza, .5f, 1f + .04f * (sung % 4));
            sung++;
        }

        private void Notes(float dt)
        {
            if (on && (nextNote -= dt) <= 0f)
            {
                nextNote = .55f;
                Sing();
                Vector2 from = act == PawAct.Dance ? PawMap.Plaza + new Vector2(Mathf.Sin(PawHarbor.Beat * 3.1f) * 2.6f, 1.6f) : PawMap.Stage + new Vector2(Mathf.Sin(PawHarbor.Beat * 2.3f) * 1.6f, 3.1f);
                notes.Add((PawArt.Put(transform, "Note", PawArt.Get("pw_note" + notes.Count % 3), from, WorldMood.Order + 6), 2.2f, new Vector2(.35f * Mathf.Sin(PawHarbor.Beat * 5f), .8f)));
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

        // ---- the hero takes part ---------------------------------------------------------------------------------------------------------------

        /// <summary>The clothes and the hair the hero wears, as one picture for each way to look; the upper part alone for whoever sits in something.</summary>
        private static Sprite Hero(string way, int upper)
        {
            var hero = PlayerStats.Instance;
            var skin = hero ? WorldArtSkin.Of(hero.gameObject) : null;
            string id = skin ? skin.Id : "hero";
            var frames = WorldArt.Frames(id + way);
            var whole = frames.Length > 0 ? frames[0] : WorldArt.Get(id);
            if (!whole || upper <= 0) return whole;
            var box = whole.rect;
            float high = Mathf.Min(upper, box.height);
            var half = Sprite.Create(whole.texture, new Rect(box.x, box.yMax - high, box.width, high), new Vector2(whole.pivot.x / box.width, 0f), WorldArt.PixelsPerUnit, 0, SpriteMeshType.FullRect);
            half.name = "HeroSits";
            return half;
        }

        private readonly List<SpriteRenderer> hidden = new();
        private PlayerController walker;

        // Whoever sits in a cup does not walk about below it.
        private void Hold(bool still)
        {
            if (still && PlayerStats.Instance && PlayerStats.Instance.TryGetComponent(out PlayerController found) && found.CanMove) (walker = found).CanMove = false;
            else if (!still && walker)
            {
                walker.CanMove = true;
                walker = null;
            }
        }

        private void Away(bool gone)
        {
            if (!gone)
            {
                foreach (var one in hidden) if (one) one.enabled = true;
                hidden.Clear();
                return;
            }
            var hero = PlayerStats.Instance;
            if (!hero) return;
            foreach (var one in hero.GetComponentsInChildren<SpriteRenderer>())
            {
                if (!one.enabled) continue;
                one.enabled = false;
                hidden.Add(one);
            }
        }

        public void Ride(bool high)
        {
            if (Riding) return;
            if (Pace(PawHarbor.Live.Air) <= 0f) { PawHarbor.Live.Hud.Sound(PawWords.FairStill, 4f); return; }
            Riding = true;
            StartCoroutine(high ? Up() : Around());
        }

        private static bool Enough(float since) => Time.unscaledTime - since > .6f && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape));

        /// <summary>Into the empty cup, up to where the whole harbor lies below, and down again.</summary>
        private IEnumerator Up()
        {
            var town = PawHarbor.Live;
            float usual = speed, since;
            Hold(true);
            SoundHost.Piece("paw_ride");
            // The wheel brings the empty cup down first.
            speed = usual * 14f;
            while (Mathf.Abs(Mathf.DeltaAngle(turn * 360f, 0f)) > 7f) yield return null;
            speed = 0f;
            turn = 0f;
            Away(true);
            passenger = PawArt.Put(cups[0].transform.parent, "Passenger", Hero("", 25), Vector2.zero, 3);
            wheel.Add(passenger);
            cups[0].sortingOrder = 4;
            since = Time.unscaledTime;
            bool told = false;
            while (turn < .995f)
            {
                float k = turn;
                speed = usual * (k < .06f ? Mathf.Lerp(.7f, 3.1f, k / .06f) : k > .46f && k < .54f ? .8f : k > .92f ? Mathf.Lerp(3.1f, .7f, (k - .92f) / .08f) : 3.1f);
                Vector2 at = Vector2.up * Hub + Cup(0);
                passenger.transform.localPosition = Dots(at + Vector2.down * (36f / 24f));
                town.Eye.Look = PawMap.Wheel + at + Vector2.right * 4f;
                town.Eye.Far = Mathf.SmoothStep(0f, 1f, Mathf.Sin(k * Mathf.PI) * 1.25f);
                if (!told && k > .42f)
                {
                    told = true;
                    SoundHost.Noise("paw_guide", .5f, 1.2f);
                    town.Hud.Sound(PawWords.Told(SeaNow.Winter ? "wheel_winter" : "wheel_top"), 5f);
                }
                if (Enough(since) && k > .02f) break;
                yield return null;
                if (turn < k - .5f) break;                                                  // once round
            }
            speed = usual;
            Done(cups[0], 3);
        }

        /// <summary>Two times round on the swan.</summary>
        private IEnumerator Around()
        {
            var town = PawHarbor.Live;
            Hold(true);
            SoundHost.Piece("paw_carousel");
            Away(true);
            const int swan = 2;
            var side = Hero("_side", 27);
            riders[swan].sprite = side;
            float left = RoundTurn * 1.6f, since = Time.unscaledTime;
            float nextHeart = 1f;
            while (left > 0f && !Enough(since))
            {
                left -= PawHarbor.Step;
                town.Eye.Look = PawMap.Carousel + Vector2.up * 2.2f;
                town.Eye.Far = -.35f * Mathf.Clamp01((RoundTurn * 1.6f - left) * .8f);
                if ((nextHeart -= PawHarbor.Step) <= 0f)
                {
                    nextHeart = 1.7f;
                    town.Heart(PawMap.Carousel + (Vector2)mounts[swan].transform.localPosition + Vector2.up * 3f);
                }
                yield return null;
            }
            riders[swan].sprite = null;
            Done(null, 0);
        }

        /// <summary>The hero in the ring with the others: round about, a turn, and hearts.</summary>
        private IEnumerator Dancing()
        {
            var town = PawHarbor.Live;
            Riding = true;
            Hold(true);
            SoundHost.Piece("paw_dance");
            Away(true);
            var node = Group(transform, "HeroDances", PawMap.Plaza);
            var picture = PawArt.Put(node, "Hero", Hero("", 0), Vector2.zero, 0);
            var ways = new[] { Hero("", 0), Hero("_side", 0), Hero("_back", 0), Hero("_side", 0) };
            float since = Time.unscaledTime, t = 0f, nextHeart = .4f;
            while (t < 7f && !Enough(since))
            {
                t += PawHarbor.Step;
                int way = (int)(t * 3.4f) % 4;
                picture.sprite = ways[way];
                picture.flipX = way == 3;
                picture.transform.localPosition = Dots(Vector2.up * (Mathf.Abs(Mathf.Sin(PawHarbor.Beat * 4.2f)) * .3f));
                town.Eye.Look = PawMap.Plaza + Vector2.up * 1.2f;
                town.Eye.Far = -.3f * Mathf.Clamp01(t);
                if ((nextHeart -= PawHarbor.Step) <= 0f)
                {
                    nextHeart = .8f;
                    town.Heart(PawMap.Plaza + new Vector2(Mathf.Sin(t * 5f) * 1.4f, 2f));
                }
                yield return null;
            }
            Destroy(node.gameObject);
            Done(null, 0);
        }

        private void Done(SpriteRenderer cup, int order)
        {
            var town = PawHarbor.Live;
            SoundHost.EndPiece(.8f);
            if (cup) cup.sortingOrder = order;
            if (passenger)
            {
                wheel.Remove(passenger);
                Destroy(passenger.gameObject);
            }
            Away(false);
            (town.Eye.Look, town.Eye.Far) = (null, 0f);
            Riding = false;
            Hold(false);
        }
    }
}
