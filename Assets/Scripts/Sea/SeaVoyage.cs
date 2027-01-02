using System.Collections;
using System.Collections.Generic;
using FantasyMerchant.Environment;
using FantasyMerchant.Fishing;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// The Long Blue. The boat lies still at the middle of the scene and the sea is drawn past it, so the hero walks the deck as they walk
    /// any floor, and a save at sea remembers a place on the deck. This keeps the way of the boat, the wheel, the view, and the way home.
    /// </summary>
    [DefaultExecutionOrder(510)]
    public sealed class SeaVoyage : MonoBehaviour
    {
        public const float DeckView = 8f, WheelView = 13.5f, FogView = 8.6f, FarView = 33f;
        private const float ViewSeconds = 1.3f, FirstTour = 6f, NextTour = 2f, MumbleEvery = 9f;

        public static SeaVoyage Live { get; private set; }

        /// <summary>Which way the bow looks, for the rules that say how far feet can go.</summary>
        public static int Side => Live && Live.boat ? Live.boat.Way : 1;

        private SeaLog log;
        private SeaBoat boat;
        private SeaHands hands;
        private SeaLife life;
        private SeaHud hud;
        private SeaChart chart;
        private Transform sea, crest;
        private Material water;
        private SpriteRenderer sheet;
        private float nextTown;
        private Camera view;
        private readonly List<Transform> isles = new();
        private readonly Dictionary<Material, Material> covers = new();
        private Material soil;
        private SeaSpot wheel, captain, rail, book, glass, gull;
        private Vector2 at, way, wind, lead, crestGoes;
        private bool noName, steering, touring, leaving, warned, late, met, bumped;
        private Vector2 gazed;
        private float gazing;
        private float looking, asked, tour, took, spin, nextMumble, storm, nextCrest = SeaRules.StormWarning, arrived, rough, gold, aurora;
        private int waves, muttered;
        private readonly System.Random dice = new();

        public SeaBoat Ship => boat;
        public SeaHands Hands => hands;
        public SeaLife Life => life;
        public SeaFishing Fishing { get; private set; }
        public SeaInk Ink { get; private set; }
        public SeaFleet Fleet { get; private set; }
        public SeaGuests Guests { get; private set; }
        public SeaHud Hud => hud;
        public Vector2 At => at;
        public Vector2 Way => way;
        public bool Steering => steering;
        public bool Touring => touring;
        public bool Leaving => leaving;
        public bool Spinning => spin > 0f;
        public int Waves => waves;
        /// <summary>1 beside an island, 0 far out: how well its gulls are heard.</summary>
        public float Coast => SoundRules.Reach(SeaMap.NearestIsle(at, noName), 4f, 22f);
        public bool CrestComes => crest;
        public Vector2 CrestGoes => crestGoes;
        /// <summary>How many great waves have gone under the boat.</summary>
        public int WavesMet { get; private set; }

        /// <summary>Something on the sea that is worth a look while the wheel is loose. The view leans over until the hero and it are both in the picture.</summary>
        public Vector2? Gaze { get; set; }

        /// <summary>The same for somebody who comes by, as long as nothing else holds the view.</summary>
        public Vector2? Glance { get; set; }

        private Vector2? Watched => Gaze ?? Glance;

        /// <summary>The node whose children lie on the sea: it moves by as the boat sails.</summary>
        public Transform Map => sea;
        public bool NoNameThere => noName;

        /// <summary>A hand on the wheel other than the keys, for tests and for pictures.</summary>
        public Vector2? Helm { get; set; }

        private void Awake()
        {
            Live = this;
            log = SeaSaveBridge.Now;
            if (!log.aboard)
            {
                // Nobody gets here without the boat; a scene opened by itself starts where a voyage starts.
                log.aboard = true;
                log.Boat = SeaMap.Start;
            }
            int day = SeaSaveBridge.Day;
            noName = SeaRules.NoNameThere(log.seed, day);
            at = SeaShores.Afloat(log.Boat, noName);
            wind = SeaRules.Wind(log.seed, day);
            sea = new GameObject("Sea").transform;
            sea.SetParent(transform, false);
            LayWater();
            foreach (var isle in SeaMap.Isles) if (isle.Id != SeaMap.NoName || noName) Raise(isle);
            Grow();
            boat = SeaBoat.Build(transform, Vector2.zero, true);
            if (boat) boat.Face(log.facesLeft ? -1 : 1, true);
            if (boat) boat.gameObject.AddComponent<SeaBoatSounds>();
            life = SeaLife.Build(transform, sea, noName);
            life.Smoke(isles.Find(one => one.name == "Isle_teapot"));
            if (life.Ear(isles.Find(one => one.name == "Isle_cat")) is { } ear && ear) Soil(ear);
            MiniMap.Guide = chart = new SeaChart(this);
            hud = SeaHud.Build(transform);
            touring = SeaCrossing.Departing;
            Drift();
        }

        private void Start()
        {
            view = Camera.main;
            if (view) view.backgroundColor = new Color(.11f, .33f, .52f);
            var hero = PlayerStats.Instance;
            hands = SeaHands.On(hero ? hero.gameObject : null);
            if (hands) hands.Boat = boat;
            if (!boat) return;
            wheel = SeaSpot.Put(transform, "Wheel", boat.Stand(SeaBoat.WheelAt), SeaWords.TakeWheel, 1.6f, 30, () => Idle, TakeWheel);
            captain = SeaSpot.Put(transform, "Captain", boat.Stand(SeaBoat.WakeAt), SeaWords.Wake, 1.9f, 27, () => Idle, WakeUp);
            rail = SeaSpot.Put(transform, "Rail", boat.Stand(RailAt), SeaWords.WatchSunset, 1.5f, 25, () => Idle && SeaRules.Sunset(SeaNow.Sky, SeaNow.Hour), () => SeaSunset.Show(0f, null));
            book = SeaSpot.Put(transform, "Book", boat.Stand(SeaBoat.BookAt), SeaWords.ReadBook, 1.15f, 26, () => Idle, () => SeaBook.Open());
            // Small things for whoever looks round: what the lighthouse has on its window sill, and who sits on the bow.
            glass = SeaSpot.Put(transform, "Spyglass", boat.Stand(GlassAt), SeaWords.Spyglass, .75f, 26, () => Idle, () => SeaTalk.Caption("", Vector2.Distance(at, SeaMap.Isles[0].Middle) < 26f ? SeaWords.Teacups : SeaWords.FarOff, 3.6f));
            gull = SeaSpot.Put(transform, "Gull", boat.Stand(GullAt), SeaWords.TheGull, .95f, 31, () => Idle && !boat.Deserted, () => SeaPeople.Say("gull", null));
            Fishing = SeaFishing.Build(transform, boat);
            Ink = new GameObject("InkComesBy").AddComponent<SeaInk>();
            Ink.transform.SetParent(transform, false);
            Fleet = new GameObject("OverdueFleet").AddComponent<SeaFleet>();
            Fleet.transform.SetParent(transform, false);
            Guests = new GameObject("GuestsFromBelow").AddComponent<SeaGuests>();
            Guests.transform.SetParent(transform, false);
            if (touring) StartCoroutine(Tour());
        }

        private static readonly Vector2 RailAt = new(-.35f, 1.15f), GlassAt = new(.75f, 1.15f), GullAt = new(4.75f, .45f);

        private bool Idle => !steering && !Telling && !FishingLakePlaySession.IsActive;

        public bool Telling => touring || leaving;

        // ---- the sea ----------------------------------------------------------------------------------------------------------------

        private void LayWater()
        {
            const float Dots = 6f, Each = WorldArt.PixelsPerUnit / Dots;
            var map = Resources.Load<Texture2D>("PixelArt/Sea_LongBlue");
            var shader = Resources.Load<Shader>("PixelArt/WorldSea");
            if (!map || !shader || !shader.isSupported) return;
            sheet = SeaArt.Put(sea, "Water", Sprite.Create(map, new Rect(0, 0, map.width, map.height), Vector2.one * .5f, Dots, 0, SpriteMeshType.FullRect), SeaMap.Painted.center, WorldArt.Path);
            water = new Material(shader) { name = "LongBlue" };
            water.SetVector("_Size", new Vector4(map.width * Each, map.height * Each));
            water.SetVector("_Red", Spot(SeaMap.RedMargin, SeaMap.RedMarginHalf));
            foreach (var isle in SeaMap.Isles)
                if (isle.Id == SeaMap.NoName && !noName) water.SetVector("_Gone", Spot(isle.Middle, isle.Half + new Vector2(9f, 9f)));
            sheet.sharedMaterial = water;
        }

        private static Vector4 Spot(Vector2 middle, Vector2 half)
        {
            var from = (middle - SeaMap.Painted.min) * WorldArt.PixelsPerUnit;
            return new Vector4(from.x, from.y, half.x * WorldArt.PixelsPerUnit, half.y * WorldArt.PixelsPerUnit);
        }

        private void Raise(SeaIsle isle)
        {
            // The sand under the water is there before the land comes up, so the sea has no holes.
            if (SeaArt.Get("isle_" + isle.Id + "_bed") is { } sand) Soil(SeaArt.Put(sea, "Sand_" + isle.Id, sand, isle.Middle, WorldArt.Ground));
            var node = new GameObject("Isle_" + isle.Id).transform;
            node.SetParent(sea, false);
            node.localPosition = isle.Middle;
            if (SeaArt.Get("isle_" + isle.Id) is { } land) Soil(SeaArt.Put(node, "Land", land, Vector2.zero, WorldArt.Path + 1));
            isles.Add(node);
        }

        // Snow, rain and heat lie on the islands as on all ground of the game. What they draw has to be told how far the sea has moved,
        // or it would slide over the land as the boat sails by; so these pictures have materials of their own.
        private void Soil(SpriteRenderer ground)
        {
            if (!soil)
            {
                WorldWeather.TouchGround(ground);
                soil = ground.sharedMaterial;
                if (soil && soil.HasProperty(Away)) covers[soil] = soil;
            }
            ground.sharedMaterial = soil;
        }

        private void Own(SpriteRenderer thing)
        {
            var theirs = thing.sharedMaterial;
            if (!theirs || !theirs.HasProperty(Away)) return;
            if (!covers.TryGetValue(theirs, out var own)) covers[theirs] = own = new Material(theirs);
            thing.sharedMaterial = own;
        }

        private static readonly int Away = Shader.PropertyToID("_Away");

        private void Grow()
        {
            foreach (var tree in SeaMap.Trees())
            {
                var node = isles.Find(one => one.name == "Isle_" + tree.Isle);
                var picture = WorldArt.Has(tree.Art) ? WorldArt.Get(tree.Art) : SeaArt.Get(tree.Art);
                if (!node || !picture) continue;
                var thing = SeaArt.Put(node, tree.Art, picture, tree.At, WorldArt.Standing);
                if (!WorldArt.Has(tree.Art)) continue;
                WorldArt.Lit(thing, tree.Art);
                Own(thing);
                if (WorldArt.Frames(tree.Art).Length > 1) WorldArtLoop.Play(thing, tree.Art, 3f, tree.At.x);
            }
        }

        // ---- the way ----------------------------------------------------------------------------------------------------------------

        private void Update()
        {
            float dt = Time.deltaTime;
            if (!boat || !hands) return;
            if (dt <= 0f)
            {
                // The clock stands still while somebody on the rocks is talking, and the view goes on leaning over to them.
                if (Watched != null || gazing > 0f) Widen(SeaNow.Sky, Mathf.Min(Time.unscaledDeltaTime, .05f));
                return;
            }
            if (SeaSaveBridge.Now is var kept && kept != log && kept.aboard)
            {
                // Another save was loaded over this voyage: the boat is where that one left it.
                log = kept;
                at = SeaShores.Afloat(log.Boat, noName);
                way = Vector2.zero;
                boat.Face(log.facesLeft ? -1 : 1, true);
            }
            arrived += dt;
            var sky = SeaNow.Sky;
            float hour = SeaNow.Hour;
            waves = SeaRules.Waves(sky);
            rough = Mathf.MoveTowards(rough, waves, dt);
            boat.Sea = rough;
            Widen(sky, dt);
            if (touring || leaving) return;
            if (steering && ShortcutKeys.Down(KeyCode.E) && SeaNow.Free && Time.unscaledTime > took + .2f) LetGo();
            spin = Mathf.Max(0f, spin - dt);
            Vector2 wish = Vector2.zero;
            if (steering && spin <= 0f && !SeaSunset.IsOpen)
                wish = Helm ?? new Vector2(ShortcutKeys.Axis("Horizontal", KeyCode.A, KeyCode.D, "left", "right"), ShortcutKeys.Axis("Vertical", KeyCode.S, KeyCode.W, "down", "up"));
            Sail(wish, SeaRules.Speed * SeaRules.Pace(sky), dt);
            Weather(sky, dt);
            if (steering) hands.Hold(boat.Stand(SeaBoat.HelmAt));
            Spots();
            Afterwards(hour);
            Hours(sky, hour);
        }

        private void Sail(Vector2 wish, float top, float dt)
        {
            way = SeaRules.Sail(way, wish, top, dt, Fleet && Fleet.Near ? SeaFleetRules.Ramp : SeaRules.RampSeconds);
            var course = way;
            // At anchor the wind has nothing to push.
            if (steering && !SeaSunset.IsOpen) course += wind * (SeaRules.Speed * SeaRules.Push(waves));
            float near = SeaMap.Shallows(at, noName, out var away, out var isle);
            if (near > 0f)
            {
                float into = Mathf.Min(0f, Vector2.Dot(course, away));
                course += away * (-into * Mathf.Min(1f, near * 1.35f) + near * 1.6f);
                way += away * (-Mathf.Min(0f, Vector2.Dot(way, away)) * Mathf.Min(1f, near * 2f * dt * 4f));
                if (near > .4f && !isle.IsCoast && steering && !(Fleet && Fleet.Near)) Mumble(SeaWords.Private);
                if (near > .5f && into < -1.5f) Bump();
            }
            else bumped = false;
            Vector2 before = at;
            at += course * dt;
            var room = SeaMap.Sailed;
            bool strait = SeaMap.InTheStrait(at);
            // Only a hand on the wheel takes the boat home: one that glides on stays this side of the line.
            float west = !strait ? room.xMin : steering ? SeaMap.HomeLine - 1f : Mathf.Min(before.x, SeaMap.HomeLine + 1f);
            var kept = new Vector2(Mathf.Clamp(at.x, west, room.xMax), Mathf.Clamp(at.y, room.yMin, room.yMax));
            if ((kept - at).sqrMagnitude > 1e-6f && steering && !strait) Mumble(SeaWords.Edge);
            // Land and rock are hard: along the shore, or not at all.
            at = SeaShores.Keep(before, kept, noName, out bool aground);
            if (aground)
            {
                Vector2 into = (kept - at).normalized;
                way -= into * Mathf.Max(0f, Vector2.Dot(way, into));
                Bump();
            }
            if (Mathf.Abs(wish.x) > .3f) boat.Face(wish.x < 0f ? -1 : 1);
            boat.SailsSet = steering;
            boat.Running = way.magnitude > .7f;
            boat.Wheel += (spin > 0f ? 3.4f : (wish.x - wish.y) * .7f) * dt;
            log.Boat = at;
            log.facesLeft = boat.Way < 0;
            if (steering && strait && at.x < SeaMap.HomeLine) SailHome();
        }

        /// <summary>The hull meets the shallows: once, until the boat is off again.</summary>
        private void Bump()
        {
            if (bumped) return;
            bumped = true;
            boat.Shake(.3f);
            SoundHost.Noise("splash", .5f, .8f);
        }

        private void Drift()
        {
            sea.localPosition = -at;
            foreach (var own in covers.Values) own.SetVector(Away, at);
        }

        /// <summary>Hands on the wheel: the sails go up and the view steps back.</summary>
        public void TakeWheel()
        {
            if (!Idle || !hands || hands.Held) return;
            steering = true;
            took = Time.unscaledTime;
            hands.AtWheel = true;
            hands.Hold(boat.Stand(SeaBoat.HelmAt));
        }

        /// <summary>The boat glides on for a moment and drops its anchor by itself.</summary>
        public void LetGo()
        {
            if (!steering) return;
            steering = false;
            spin = 0f;
            hands.Hold(boat.Stand(SeaBoat.HelmAt));
            hands.Release();
        }

        private void Spots()
        {
            if (!wheel) return;
            wheel.transform.localPosition = boat.Stand(SeaBoat.WheelAt);
            captain.transform.localPosition = boat.Stand(SeaBoat.WakeAt);
            rail.transform.localPosition = boat.Stand(RailAt);
            book.transform.localPosition = boat.Stand(SeaBoat.BookAt);
            glass.transform.localPosition = boat.Stand(GlassAt);
            gull.transform.localPosition = boat.Stand(GullAt);
        }

        // ---- the weather ------------------------------------------------------------------------------------------------------------

        private void Weather(SkyKind sky, float dt)
        {
            if (sky != SkyKind.Storm)
            {
                storm = 0f;
                if (crest) Destroy(crest.gameObject);
                return;
            }
            storm += dt;
            if (!warned && (SeaSaveBridge.Now.stormSeen || Quiet))
            {
                warned = true;
                bool told = SeaSaveBridge.Now.stormSeen;
                SeaSaveBridge.Now.stormSeen = true;
                if (told) Warn();
                else Pearlmere.PearlStage.Show(SeaTales.Storm, Warn);
            }
            if (!crest)
            {
                if (storm >= nextCrest && !Fleet.Present) Swell(new Vector2(0f, dice.Next(2) == 0 ? 1f : -1f));
                return;
            }
            crest.localPosition += (Vector3)(crestGoes * (6.5f * dt)) + Vector3.right * (way.x * dt); // it is as broad as the sea, so it goes along with the boat
            float now = crest.position.y * crestGoes.y;
            if (!met && now >= -1f)     // once for each wave, also when the boat sails to meet it
            {
                met = true;
                Strike();
            }
            if (now > 22f) Destroy(crest.gameObject);
        }

        private void Warn() => HeroSpeechBubbleVisualRules.Spawn(boat.Captain, SeaWords.Storm, 5f, 0f, Aloud);

        /// <summary>Nobody else has the hero's attention: there is time to tell something.</summary>
        private bool Quiet => SeaNow.Free && !Telling && !FishingLakePlaySession.IsActive && !(Fleet && Fleet.Present) && !(Ink && Ink.Present) && !(Guests && Guests.Present);

        /// <summary>One great wave, from the north or the south, seen a good while before it is here.</summary>
        public void Swell(Vector2 goes)
        {
            crestGoes = goes;
            met = false;
            crest = new GameObject("GreatWave").transform;
            crest.SetParent(sea, false);
            crest.position = new Vector3(0f, -goes.y * 19f);
            for (int i = -4; i <= 4; i++)
                for (int row = 0; row < 2; row++)
                {
                    var part = SeaArt.Put(crest, "Crest", WorldArt.Get("lb_wave-0"), new Vector2(i * 8.4f + row * 4.2f, row * -.9f + .25f * Mathf.Sin(i * 1.7f)), WorldArt.Standing);
                    WorldArtLoop.Play(part, "lb_wave", 6f, i * .7f + row);
                }
            nextCrest = storm + 13f + (float)dice.NextDouble() * 6f;
        }

        // The bow into it, and it is a ride. From the side, and the wheel turns by itself for a while. Nothing is lost either way.
        private void Strike()
        {
            WavesMet++;
            SoundHost.Noise("splash", .9f, .6f);
            if (!steering)
            {
                boat.Shake(.5f);
                return;
            }
            if (SeaRules.BowToWave(way, crestGoes))
            {
                boat.Shake(.35f);
                Mumble(SeaWords.BowOn, true);
                return;
            }
            boat.Shake(1f);
            spin = SeaRules.SpinSeconds;
            way = way * .3f + crestGoes * 3.2f;
        }

        // ---- after the story of the city --------------------------------------------------------------------------------------------

        private bool waving, waved;
        private int songDay = -1;

        // What is left of it for whoever sails on: she waves on the Whale Road, or in the last minute before nine a whole town is heard far below.
        private void Afterwards(float hour)
        {
            bool quiet = SeaNow.Free && !SeaTalk.Shown && !FishingLakePlaySession.IsActive && !(Fleet && Fleet.Present);
            if (life.Waving != waving)
            {
                waving = life.Waving;
                if (waving && !waved && quiet) SeaTalk.Caption("", SeaWords.HerTail, 4.4f);
                else if (!waving && !waved)
                {
                    waved = true;
                    Mumble(SeaWords.BigSeal, true);
                }
            }
            int day = SeaSaveBridge.Day;
            if (log.Pearl.ending != 2 || songDay == day || hour < Pearlmere.PearlRules.HushHour + Pearlmere.PearlRules.HushMinute / 60f || hour > SeaRules.WarnHour + .1f || Fleet && Fleet.Present) return;
            songDay = day;
            SoundHost.Hush(.15f, 9f);
            SoundHost.Noise("song_far", 1f, .88f);
            if (quiet) SeaTalk.Caption("", SeaWords.SongBelow, 5.6f);
        }

        // ---- the hours --------------------------------------------------------------------------------------------------------------

        private void Hours(SkyKind sky, float hour)
        {
            if (hour >= SeaRules.HomeHour)
            {
                SailHome();
                return;
            }
            if (hour >= SeaRules.WarnHour + (songDay == SeaSaveBridge.Day ? .14f : 0f) && !late)     // the song is let finish first
            {
                late = true;
                Mumble(SeaWords.Late, true);
            }
            int day = SeaSaveBridge.Day;
            if (arrived < 4f || log.sunsetDay == day || !SeaRules.Sunset(sky, hour) || !SeaNow.Free || FishingLakePlaySession.IsActive || Fleet.Present) return;
            bool first = log.sunsetDay == 0;
            log.sunsetDay = day;
            SeaSunset.Show(first ? 10f : 2f, null);
        }

        private void Mumble(string line, bool now = false)
        {
            if (!now && Time.time < nextMumble) return;
            nextMumble = Time.time + MumbleEvery;
            HeroSpeechBubbleVisualRules.Spawn(boat.Captain, line, 3.2f, 0f, Aloud);
        }

        /// <summary>How large words over the water have to be written, so that they are read as well from the wheel as on deck.</summary>
        public float Aloud => view ? Mathf.Clamp(view.orthographicSize / DeckView, 1f, 1.6f) : 1f;

        private void WakeUp()
        {
            Mumble(SeaWords.Mumbles[muttered++ % SeaWords.Mumbles.Length], true);
            SeaBoardingPanel.AskHome(SailHome);
        }

        /// <summary>Wherever the boat is, the captain finds the way with his eyes shut.</summary>
        public void SailHome()
        {
            if (leaving || touring) return;
            leaving = true;
            if (Fishing) Destroy(Fishing.gameObject);       // a line that is still out comes in with it
            SeaSunset.Close();
            StartCoroutine(Homeward());
        }

        /// <summary>Somebody else brings the hero home: nothing on board answers any more, and the boat lies where it is.</summary>
        public void Taken()
        {
            if (leaving) return;
            leaving = true;
            steering = false;
            way = Vector2.zero;
            if (Fishing) Destroy(Fishing.gameObject);
            SeaSunset.Close();
            hands.AtWheel = false;
            hands.Hurt = true;
            hands.Hold(hands.transform.position);
            boat.SailsSet = boat.Running = false;
        }

        private IEnumerator Homeward()
        {
            Vector2 stands = hands.transform.position;
            steering = false;
            hands.Hold(stands);
            SeaTalk.Caption(SeaWords.Wake, SeaWords.Homeward, 2.4f);
            boat.SailsSet = boat.Running = true;
            for (float t = 0f; t < 1.6f; t += Time.deltaTime)
            {
                way = SeaRules.Sail(way, new Vector2(boat.Way, 0f), SeaRules.Speed, Time.deltaTime);
                if (SeaMap.Shallows(at, noName, out _, out _) <= 0f) at += way * Time.deltaTime;
                hands.Hold(stands);
                yield return null;
            }
            log.Land();
            SeaCrossing.Go(LakeNavContext.LakeSceneName, SeaDock.Ashore);
        }

        // ---- the view ---------------------------------------------------------------------------------------------------------------

        // From the pier the picture melts into the sea, rises until the whole of it lies there and its islands come up one after the other,
        // and comes down to the deck again. Any key ends it.
        private IEnumerator Tour()
        {
            bool first = log.trips <= 1;
            float whole = first ? FirstTour : NextTour;
            hands.Hold(boat.Stand(SeaBoat.HelmAt));
            hands.AtWheel = true;
            boat.SailsSet = boat.Running = true;
            foreach (var node in Risen()) node.localScale = Vector3.zero;
            while (SceneCurtain.Covers) yield return null;
            SeaTalk.Caption(SeaWords.Wake, SeaWords.Leaving, first ? 3.2f : 1f);
            for (float t = 0f; t < 1f; t += Time.deltaTime / whole)
            {
                if (t > .06f && (SeaTalk.Pressed || Input.GetKeyDown(KeyCode.Escape))) break;
                tour = ReduceMotion.On ? t < .85f ? 1f : 0f : Mathf.SmoothStep(0f, 1f, t / .34f) * (1f - Mathf.SmoothStep(0f, 1f, (t - .70f) / .30f));
                int n = 0;
                foreach (var node in Risen()) node.localScale = Vector3.one * Pop((t - .20f - .045f * n++) / .10f);
                at = SeaShores.Keep(at, at + Vector2.right * (1.1f * Time.deltaTime), noName, out _);
                hands.Hold(boat.Stand(SeaBoat.HelmAt));
                yield return null;
            }
            foreach (var node in Risen()) node.localScale = Vector3.one;
            tour = 0f;
            touring = SeaCrossing.Departing = false;
            hands.Release();
        }

        private IEnumerable<Transform> Risen()
        {
            foreach (var node in isles) if (node.name is not ("Isle_north" or "Isle_south")) yield return node;
        }

        private static float Pop(float t)
        {
            t = Mathf.Clamp01(t) - 1f;
            return 1f + 2.4f * t * t * t + 1.4f * t * t;
        }

        private void LateUpdate()
        {
            Drift();
            if (!boat || !hands) return;
            var sky = SeaNow.Sky;
            float dt = Mathf.Min(Time.deltaTime, .1f);
            lead = Vector2.Lerp(lead, way * .75f, 1f - Mathf.Exp(-1.6f * dt));
            if (view)
            {
                // The whole sea from above, with the boat still in the corner of it.
                var eye = Vector2.Lerp((Vector2)hands.transform.position * .55f + Vector2.up * 1.7f, lead + Vector2.up * 2.2f, Mathf.SmoothStep(0f, 1f, looking));
                eye = Vector2.Lerp(eye, (Vector2)hands.transform.position + Between(Apart) + Vector2.up * 1.2f, Mathf.SmoothStep(0f, 1f, gazing));
                eye = CameraFollow2D.Within(Vector2.Lerp(eye, new Vector2(-18f, 0f) - at, tour), Half, new Rect(SeaMap.Painted.position - at, SeaMap.Painted.size));
                view.transform.position = new Vector3(eye.x, eye.y, view.transform.position.z);
            }
            Rect sight = view ? new Rect((Vector2)view.transform.position - Half, Half * 2f) : new Rect(-20f, -12f, 40f, 24f);
            Town();
            (life.Fathom, life.Facing) = (log.Pearl.ending == 1, boat.Way);
            life.Step(at, touring || leaving ? Vector2.right * boat.Way * 3f : way, sky, SeaNow.Hour, sight);
            hud.Show(steering && SeaNow.Free && !SeaTalk.Shown, waves, wind, SeaRules.Push(waves), SeaNow.Hour);
            hud.Favour(SeaNow.Free && !Telling ? log.favour : 0f, steering, FishingLakePlaySession.LineInWater);
            if (!water) return;
            gold = SeaRules.Gold(sky, SeaNow.Hour);
            aurora = SeaNow.Winter && SeaNow.Hour is >= 18.5f or < 5f && sky is not (SkyKind.LightSnow or SkyKind.HeavySnow) ? Mathf.MoveTowards(aurora, 1f, dt * .4f) : 0f;
            // The road of light on the evening water goes with whoever looks at it.
            float road = (sight.center.x - 2.5f + at.x - SeaMap.Painted.xMin) * WorldArt.PixelsPerUnit;
            water.SetVector("_Open", new Vector4(Mathf.Max(0f, rough - 1f) / 3f, gold, aurora, Mathf.Max(1f, road)));
        }

        /// <summary>How the town is doing can be seen from out here.</summary>
        private void Town()
        {
            if (Time.unscaledTime < nextTown) return;
            nextTown = Time.unscaledTime + 1f;
            life.Carbon = City.CityScoreManager.Instance ? City.CityScoreManager.Instance.GetLastNetCarbon() : 0;
            if (sheet) sheet.color = SeaRules.Murk(life.Carbon);
        }

        private Vector2 Half => new(view.orthographicSize * view.aspect, view.orthographicSize);

        /// <summary>From the hero to whatever is being watched.</summary>
        private Vector2 Apart => gazed - at - (Vector2)hands.transform.position;

        /// <summary>
        /// The eye stands half-way between the two, and not so far that the boat lies under the map and the clock at the right. In a narrow window, or when
        /// the thing is very far off, that gives way: the thing itself has to be in the picture.
        /// </summary>
        private Vector2 Between(Vector2 apart)
        {
            float x = Mathf.Clamp(apart.x * .5f, -.28f * Half.x, .45f * Half.x), far = Mathf.Max(0f, Mathf.Abs(apart.x) - .93f * Half.x);
            return new Vector2(apart.x < 0f ? Mathf.Min(x, -far) : Mathf.Max(x, far), Mathf.Clamp(apart.y * .5f, -.4f * Half.y, .4f * Half.y));
        }

        // The follower of the hero sets the size with the player's own zoom on top; this only says what the usual size is, before it looks.
        private void Widen(SkyKind sky, float dt)
        {
            float step = ReduceMotion.On ? 1f : dt / ViewSeconds;
            looking = Mathf.MoveTowards(looking, steering ? 1f : 0f, step);
            if (Watched is { } there) gazed = gazing <= 0f || ReduceMotion.On ? there : Vector2.Lerp(gazed, there, 1f - Mathf.Exp(-3f * dt));
            gazing = Mathf.MoveTowards(gazing, Watched != null && !steering && !touring && !leaving ? 1f : 0f, step);
            if (!view) return;
            float size = Mathf.Lerp(DeckView, SeaRules.Foggy(sky) && !(Fleet && Fleet.Present) ? FogView : WheelView, Mathf.SmoothStep(0f, 1f, looking));
            var apart = Apart;
            float both = Mathf.Clamp(Mathf.Max(Mathf.Abs(apart.y) * .5f + 4.4f, Mathf.Abs(apart.x) / (apart.x < 0f ? 1.06f : .95f) / view.aspect), DeckView, WheelView);
            size = Mathf.Lerp(size, both, Mathf.SmoothStep(0f, 1f, gazing));
            size = Mathf.Lerp(size, FarView, tour);
            if (Mathf.Abs(size - asked) > .0005f) view.orthographicSize = asked = size;
        }

        private void OnDestroy()
        {
            if (Live == this) Live = null;
            if (MiniMap.Guide == chart) MiniMap.Guide = null;
            if (water) Destroy(water);
            foreach (var own in covers.Values) Destroy(own);
            SeaTalk.Close();
            SeaSunset.Close();
            SeaBoardingPanel.Close();
            SeaBook.Close();
            SeaCatchScene.Close();
            SeaCatchCard.Close();
            SeaArt.Forget();
        }
    }
}
