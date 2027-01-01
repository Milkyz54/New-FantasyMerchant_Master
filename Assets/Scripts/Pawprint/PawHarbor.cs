using System;
using System.Collections.Generic;
using FantasyMerchant.City;
using FantasyMerchant.Map;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Pawprint
{
    /// <summary>
    /// Pawprint Harbor, a town on a pier in the shape of the moon, to which one comes only in the fog. Builds it from <see cref="PawMap"/>, keeps its cats and
    /// its hours, and lets <see cref="PawTale"/> tell the story in it.
    /// </summary>
    [DefaultExecutionOrder(505)]
    public sealed class PawHarbor : MonoBehaviour
    {
        public const string Scene = "PawprintHarbor";

        public static PawHarbor Live { get; private set; }

        /// <summary>The town's own seconds. They stand still while the game does, except for whoever walks about as a shadow.</summary>
        public static float Beat { get; private set; }
        public static float Step { get; private set; }

        /// <summary>The hero walks about in a borrowed shadow, or in a dream: the clock stands still, and the town does not.</summary>
        public static bool Wanders => PawWalker.Live;

        private readonly Dictionary<string, TownFolk> folk = new();
        private readonly Dictionary<string, int> said = new();
        private readonly Dictionary<string, PawBody> bodies = new();
        private readonly Dictionary<string, SpriteRenderer> beds = new();
        private readonly List<(SpriteRenderer Picture, float Left)> hearts = new();
        private PearlFade fade;
        private PawChart chart;
        private int part = -1;
        private bool leaving, knocks;
        private string near;

        public PawBuild Built { get; private set; }
        public PawEye Eye { get; private set; }
        public PawHud Hud { get; private set; }
        public PawTale Tale { get; private set; }
        public PawStrays Strays { get; private set; }
        public PawDrops Drops { get; private set; }
        public PawFair Fair { get; private set; }
        public PawShow Show { get; private set; }
        public PawAir Air { get; private set; }
        /// <summary>The house the hero is in, or null in the streets.</summary>
        public PawRoom Room { get; private set; }
        /// <summary>The door the hero went in at.</summary>
        public PawMap.Door Door { get; private set; }
        /// <summary>The hero is inside the Tally House.</summary>
        public bool Inside => Room != null && Room == PawRooms.Tally;

        public static PawLog Log => SeaSaveBridge.Now.Paw;
        public static int Carbon => CityScoreManager.Instance ? CityScoreManager.Instance.GetLastNetCarbon() : 0;

        /// <summary>What an ear would call the place.</summary>
        public string Part => PawWalker.Live is { Dreams: true } ? "dream" : Room == null ? null : Room.Warm ? "hearth" : "room";
        /// <summary>Something is told or on its way: the keys are the scene's.</summary>
        public bool Telling => leaving || knocks || fade && fade.Moving || Wanders || PawFair.Riding || Tale && Tale.Busy;

        /// <summary>It is always evening there, and the lanterns are lit. The later it gets, the deeper the blue.</summary>
        // Gold, then rose, then violet, and then a blue night in which the windows and the lamps are the brightest things there are.
        private static readonly (float Hour, Color Tint, float Dark)[] Evening =
        {
            (0f, new Color(.60f, .66f, .98f), 1f), (5f, new Color(.66f, .70f, .98f), .95f), (6.5f, new Color(1f, .90f, .90f), .6f), (9f, new Color(1f, .98f, .95f), .45f), (15f, new Color(1.02f, .99f, .93f), .45f),
            (17f, new Color(1.04f, .95f, .86f), .55f), (18.5f, new Color(1.02f, .86f, .82f), .7f), (20f, new Color(.84f, .77f, .97f), .85f), (21.5f, new Color(.64f, .69f, 1f), 1f), (24f, new Color(.60f, .66f, .98f), 1f),
        };

        private static (Color Tint, float Dark) At(float hour)
        {
            hour = Mathf.Repeat(hour, 24f);
            int i = 1;
            while (i < Evening.Length - 1 && hour > Evening[i].Hour) i++;
            float k = Mathf.InverseLerp(Evening[i - 1].Hour, Evening[i].Hour, hour);
            return (Color.Lerp(Evening[i - 1].Tint, Evening[i].Tint, k), Mathf.Lerp(Evening[i - 1].Dark, Evening[i].Dark, k));
        }

        public static Color Tint(float hour) => Live && Live.Room != null ? Color.white : At(hour).Tint;
        public static float Dark(float hour) => At(hour).Dark;

        public TownFolk Who(string id) => folk.TryGetValue(id, out var one) && one.gameObject.activeSelf ? one : null;
        public PawBody Body(string id) => bodies.TryGetValue(id, out var one) ? one : null;
        public IEnumerable<TownFolk> Everybody => folk.Values;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            SceneManager.sceneLoaded -= Enter;
            SceneManager.sceneLoaded += Enter;
            Enter(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        private static void Enter(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == Scene) Put<PawHarbor>(scene, "PawHarbor");
            else if (scene.name == LakeNavContext.LakeSceneName)
            {
                Put<PawPier>(scene, "PawPier");
                Put<PawShelter>(scene, "PawShelter");
            }
        }

        private static void Put<T>(Scene scene, string name) where T : MonoBehaviour
        {
            foreach (var known in FindObjectsByType<T>(FindObjectsSortMode.None)) if (known.gameObject.scene == scene) return;
            var host = new GameObject(name);
            SceneManager.MoveGameObjectToScene(host, scene);
            host.AddComponent<T>();
        }

        private void Awake()
        {
            Live = this;
            Beat = 0f;
            Log.inside = true;
            Air = PawRules.Air(Carbon);
            Built = new PawBuild(transform, Log, Air);
            PawLand.Own.Ways.Learn();
            Eye = gameObject.AddComponent<PawEye>();
            Hud = PawHud.Build(transform);
            Strays = gameObject.AddComponent<PawStrays>();
            Drops = gameObject.AddComponent<PawDrops>();
            Fair = gameObject.AddComponent<PawFair>();
            Show = gameObject.AddComponent<PawShow>();
            gameObject.AddComponent<PawSky>();
            Tale = gameObject.AddComponent<PawTale>();
            fade = PearlFade.Build(transform);
            MiniMap.Guide = chart = new PawChart();
        }

        private void Start()
        {
            foreach (string who in PawPeople.All)
            {
                Add(who, PawPeople.Place(who, PawPeople.PartOf(SeaNow.Hour)).At);
            }
            foreach (var one in PawNeighbours.All)
                PawBody.On(TownFolk.Put(PawLand.Own, transform, one.Id, one.Id, one.At, one.Roam, string.Format(PawWords.TalkTo, one.Name), Chat)).Pose = one.Pose;
            foreach (string who in new[] { PawPeople.Thimble, PawPeople.Smudge })
                beds[who] = PawArt.Stand(transform, "pc_" + who + "_sleep", Vector2.zero, WorldArt.Standing + 1, .7f);
            Spots();
            Wake();
            Cast(true);
            Eye.Snap();
            Tale.Begin();
        }

        private void Add(string who, Vector2 at)
        {
            folk[who] = TownFolk.Put(PawLand.Own, transform, who, who, at, 0f, string.Format(PawWords.TalkTo, PawPeople.Called(who)), Tale.Talk);
            bodies[who] = PawBody.On(folk[who]);
        }

        /// <summary>One of the townspeople has something to say: two things by turns, and at last how it is to be called by one's own name.</summary>
        private void Chat(TownFolk one)
        {
            if (Telling) return;
            said.TryGetValue(one.Id, out int at);
            said[one.Id] = at + 1;
            int all = PawNeighbours.Sayings + (Log.NamesBack ? 1 : 0);
            // Whoever has a name again says so first.
            int now = Log.NamesBack ? (at + PawNeighbours.Sayings) % all : at % all;
            var hero = PlayerStats.Instance;
            if (hero) one.Look(hero.transform.position.x);
            PawWords.Say(null, one.Id + "_" + (now + 1));
        }

        private void OnDestroy()
        {
            if (Live == this) Live = null;
            if (MiniMap.Guide == chart) MiniMap.Guide = null;
            if (!FindFirstObjectByType<PawPier>()) PawArt.Forget();
        }

        // ---- who is where ---------------------------------------------------------------------------------------------------------------

        /// <summary>Everybody to where they are at this hour, and those the story waits for to where it waits.</summary>
        public void Cast(bool atOnce = false)
        {
            part = PawPeople.PartOf(SeaNow.Hour);
            foreach (string who in PawPeople.All)
            {
                var one = folk[who];
                bool gone = Log.ending == PawEnding.Break && who is PawPeople.Sal or PawPeople.Pepper && Log.ending == PawEnding.Break && Log.crossingsDone > Log.chapterCrossing;
                one.gameObject.SetActive(!gone);
                if (gone) continue;
                var place = Tale.Place(who) ?? PawPeople.Place(who, part);
                bool sleeps = PawPeople.Bed(who, part).HasValue && Tale.Place(who) == null;
                bodies[who].Pose = place.Pose;
                if (atOnce || sleeps != !one.Picture.enabled) one.Stand(place.At);
                one.Live(place.At, place.Roam);
                // Whoever sleeps high up is seen there, and talked to from below.
                one.Picture.enabled = !sleeps;
                if (one.TryGetComponent<Collider2D>(out var solid)) solid.enabled = !sleeps;
                if (one.Spot) one.Spot.gameObject.SetActive(!sleeps);
                if (!beds.TryGetValue(who, out var bed)) continue;
                bed.enabled = sleeps;
                if (PawPeople.Bed(who, part) is { } high) bed.transform.localPosition = high;
            }
        }

        /// <summary>He has a name now, and it is written over his head.</summary>
        public void Rename()
        {
            Vector2 at = folk[PawPeople.Kitten].At;
            Destroy(folk[PawPeople.Kitten].gameObject);
            Add(PawPeople.Kitten, at);
        }

        // ---- places at which E does something --------------------------------------------------------------------------------------------

        private void Spots()
        {
            const int Same = TownFolk.Weight;
            bool Free() => !Telling;
            SeaSpot.Put(transform, "HarborBell", PawMap.HarborBell + new Vector2(0f, -.4f), PawWords.GoBack, 1.9f, Same, Free, AskHome, 1f);
            foreach (string who in new[] { PawPeople.Thimble, PawPeople.Smudge })
            {
                string id = who;
                SeaSpot.Put(transform, "Bed_" + id, PawPeople.Place(id, 0).At, string.Format(PawWords.TalkTo, PawPeople.Name(id)), 2f, Same, () => !Telling && beds[id].enabled, () => Tale.Talk(folk[id]));
            }
            foreach (var one in PawMap.Doors)
            {
                var door = one;
                if (door.Room == "tally")
                {
                    SeaSpot.Put(transform, "TallyDoor", door.At, PawWords.Enter, 1.3f, 14, () => !Telling && Tale.TallyOpen, () => Enter(door, null), .6f);
                    continue;
                }
                bool faint = Log.ending == PawEnding.Choose && Array.IndexOf(PawMap.Faint, door.House) >= 0;
                SeaSpot.Put(transform, "Door" + door.House, door.At, faint ? PawWords.Knock : PawWords.Enter, 1.25f, Same, () => !Telling && !Tale.WantsDoor(door.House), () =>
                {
                    if (!faint) { Enter(door, null); return; }
                    SoundHost.Noise("paw_knock", .7f);
                    PawWords.Say(null, "house_faded");
                }, .6f);
            }
            foreach (var room in PawRooms.Houses.Values)
            {
                var here = room;
                SeaSpot.Put(transform, "WayOut_" + here.Name, here.Door - WorldBodies.HeroFeet, PawWords.Leave, .8f, Same + 1, () => !Telling && Room == here, () => GoOut(null));
            }
            SeaSpot.Put(transform, "Fountain", PawMap.Fountain + new Vector2(0f, -.4f), PawWords.Drink, 2.6f, 10, Free, () =>
            {
                SoundHost.Noise("eat", .5f, 1.3f);
                Hud.Sound(PawWords.MilkCold);
            }, 1f);
            SeaSpot.Put(transform, "Register", PawRooms.Register, PawWords.RegisterSpot, 1.8f, Same, () => !Telling && Inside, Tale.Read, 1.6f);
            SeaSpot.Put(transform, "Drawer", PawRooms.Drawer, PawWords.Drawer, 1.7f, Same, () => !Telling && Inside, Tale.OpenDrawer, 1f);
        }

        public void AskHome()
        {
            Built.RingHarbor();
            SoundHost.Noise("paw_bell_harbor", .9f);
            PawBoard.Ask(PawWords.BackTitle, PawWords.BackAsk, new[] { (PawWords.BackRow, string.Format("{0:00}:{1:00}", Mathf.Min(23, (int)SeaNow.Hour + 1), (int)(SeaNow.Hour % 1f * 60f))) }, PawWords.BackGo, PawWords.Stay, true, () => Home(), PawArt.Get("pf_oar"));
        }

        /// <summary>Back over the water. The last boat goes by itself, and the day ends as every other day does.</summary>
        public void Home(bool last = false)
        {
            if (leaving) return;
            leaving = true;
            Tale.Leave();
            bool tells = PawSeat.Tells(Log);
            void Row()
            {
                Log.GoHome();
                PearlClock.Forward(PawRules.TravelMinutes);
                PawPier.Back(last);
                ZoneSceneTeleport.LoadSceneWithSpawn(LakeNavContext.LakeSceneName, PawPier.Ashore);
            }
            void Go()
            {
                if (tells) PearlStage.Show(PawSeat.Joke, Row);
                else Row();
            }
            if (!last) { Go(); return; }
            Built.RingHarbor();
            SoundHost.Noise("paw_bell_harbor", 1f);
            SeaTalk.Play(Go, ("", PawWords.LastBoat));
        }

        /// <summary>The hero to another place at once.</summary>
        public void Bring(Vector2 feet)
        {
            ZoneSceneTeleport.ApplyToPlayer(feet - WorldBodies.HeroFeet);
            Eye.Snap();
        }

        /// <summary>A game closed in one of the houses opens there again. The room has to be put up, or one stands in the dark and the way out is shut.</summary>
        private void Wake()
        {
            var hero = PlayerStats.Instance;
            if (!hero || PawRooms.Of((Vector2)hero.transform.position + WorldBodies.HeroFeet) is not { } room) return;
            int at = Log.door - 1;
            if (at < 0 || at >= PawMap.Doors.Length || PawMap.Doors[at].Room != room.Name) at = Array.FindIndex(PawMap.Doors, one => one.Room == room.Name);
            if (at < 0) return;
            (Room, Door) = (room, PawMap.Doors[at]);
            Room.Open(transform);
            Eye.Enter(Room.View);
        }

        /// <summary>Into the Tally House, or out of it again.</summary>
        public void GoIn(bool inside, Action then)
        {
            if (inside) Enter(PawMap.Doors[0], then);
            else GoOut(then);
        }

        /// <summary>Into one of the houses. Whoever lives there is heard first.</summary>
        public void Enter(PawMap.Door door, Action then)
        {
            if (PawRooms.For(door.Room) == null || knocks) return;
            if (door.Told == null) Go();
            else StartCoroutine(Knock());

            System.Collections.IEnumerator Knock()
            {
                knocks = true;
                if (door.House >= 0) Built.Blink(door.House);
                SoundHost.Noise("paw_knock", .7f);
                Hud.Sound(PawWords.Told(door.Told), 2.8f);
                yield return PawTale.Wait(1.5f);
                knocks = false;
                Go();
            }

            void Go()
            {
                SoundHost.Noise("door", .7f);
                fade.Through(() =>
                {
                    (Room, Door) = (PawRooms.For(door.Room), door);
                    Log.door = Array.IndexOf(PawMap.Doors, door) + 1;
                    Room.Open(transform);
                    Bring(Room.Inwards);
                    Eye.Enter(Room.View);
                    if (Inside) Cast(true);
                }, then);
            }
        }

        /// <summary>Out into the street again, in front of the door one came in at.</summary>
        public void GoOut(Action then)
        {
            SoundHost.Noise("door", .7f);
            fade.Through(() =>
            {
                bool tally = Inside;
                Room = null;
                Log.door = 0;
                Bring(Door.At + new Vector2(0f, -.5f));
                Eye.Enter(null);
                if (tally) Cast(true);
            }, then);
        }

        /// <summary>Through the dark to something else.</summary>
        public void Through(Action inTheDark, Action then) => fade.Through(inTheDark, then);

        // ---- small things ---------------------------------------------------------------------------------------------------------------

        public void Heart(Vector2 at)
        {
            var one = PawArt.Put(transform, "Heart", PawArt.Get("pp_heart"), at, WorldMood.Order + 20);
            hearts.Add((one, 1.4f));
        }

        private void Hearts(float dt)
        {
            for (int i = hearts.Count - 1; i >= 0; i--)
            {
                var (one, left) = hearts[i];
                left -= dt;
                if (left <= 0f)
                {
                    Destroy(one.gameObject);
                    hearts.RemoveAt(i);
                    continue;
                }
                one.transform.localPosition += Vector3.up * (dt * .7f);
                one.color = new Color(1f, 1f, 1f, Mathf.Clamp01(left * 2f));
                hearts[i] = (one, left);
            }
        }

        private void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, .05f);
            Step = MenuPause.GameStandsStill && !Wanders ? 0f : dt;
            Beat = Mathf.Repeat(Beat + Step, 3600f);
            Hearts(dt);
            var hero = PlayerStats.Instance;
            Vector2 feet = hero ? (Vector2)hero.transform.position + WorldBodies.HeroFeet : PawMap.Arrival;
            Built.Step(Step, Beat, feet, PawWalker.Live ? PawWalker.Live.At : feet);
            Behind(PawWalker.Live ? PawWalker.Live.At : feet, dt);
            if (PawPeople.PartOf(SeaNow.Hour) != part && !Telling) Cast();
            if (!hero || !SeaNow.Free || leaving || PawFair.Riding) return;
            Arrive(feet);
            if (ShortcutKeys.Down(KeyCode.O)) PawPage.Show();
            if (SeaNow.Hour >= PawRules.LastRide || SeaNow.Danger) Home(true);
        }

        private void Arrive(Vector2 feet)
        {
            if (Room != null)
            {
                Hud.Arrive(PawWords.Rooms[Room.Name]);
                near = null;
                return;
            }
            string closest = near;
            float best = 6f * 6f;
            foreach (var (name, at) in PawMap.Places) if ((at - feet).sqrMagnitude < best) (closest, best) = (name, (at - feet).sqrMagnitude);
            if (closest == near || closest == null) return;
            near = closest;
            Hud.Arrive(near);
        }

        /// <summary>Whatever the hero stands behind is seen through.</summary>
        private void Behind(Vector2 at, float dt)
        {
            foreach (var tall in Built.Talls)
            {
                var ink = tall.Picture.color;
                float to = tall.Behind.Contains(at) ? .42f : tall.Picture.name.StartsWith("ph_boat", StringComparison.Ordinal) && ink.b > .99f && ink.r < .95f ? .42f : 1f;
                if (ink.a == to) continue;
                ink.a = Mathf.MoveTowards(ink.a, to, dt * 3.4f);
                tall.Picture.color = ink;
            }
        }
    }

    /// <summary>What the small map shows of the town.</summary>
    public sealed class PawChart : IMiniMapGuide
    {
        public Vector2 Hero => PawWalker.Live ? PawWalker.Live.At : PawHarbor.Live && PawHarbor.Live.Room != null ? PawHarbor.Live.Door.At : PlayerStats.Instance ? (Vector2)PlayerStats.Instance.transform.position : PawMap.Arrival;
        public float Sight => 0f;

        public IEnumerable<(string Name, string Mark, Vector2 At)> Marks
        {
            get
            {
                yield return ("Boat", "map_boat", PawMap.HarborBell);
                yield return ("Exchange", "map_market", PawMap.Exchange);
                yield return ("Loft", "map_market", PawMap.Loft);
                yield return ("Kitchen", "map_market", PawMap.Kitchen);
                if (PawHarbor.Live && PawHarbor.Live.Tale.Goal is { } goal) yield return ("Goal", "map_star", goal);
            }
        }
    }
}
