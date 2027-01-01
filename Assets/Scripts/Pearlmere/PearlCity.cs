using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using FantasyMerchant.Environment;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Pearlmere
{
    /// <summary>
    /// Pearlmere, the city on the back of a sleeping whale. Builds it from <see cref="PearlMap"/>, keeps its people, its light and its hours, and
    /// lets <see cref="PearlTale"/> tell the story in it.
    /// </summary>
    [DefaultExecutionOrder(510)]
    public sealed class PearlCity : MonoBehaviour
    {
        public const string Scene = "Pearlmere";
        private const float HallView = 7.4f;

        public static PearlCity Live { get; private set; }

        /// <summary>The city's own seconds: they go on while somebody talks and stand still in the Hush.</summary>
        public static float Beat { get; private set; }

        /// <summary>How many of them went by since the last picture.</summary>
        public static float Step { get; private set; }

        private static readonly int Blue = Shader.PropertyToID("_PearlBlue"), Net = Shader.PropertyToID("_PearlLight"), Clock = Shader.PropertyToID("_PearlTime");

        // Where everybody is when the story wants them nowhere else, and how far they stroll.
        private static readonly (string Id, Vector2 At, float Roam)[] Homes =
        {
            ("maelis", new Vector2(-1.6f, 69.9f), 0f), ("lune", new Vector2(-18f, 11.2f), 1f), ("pip", new Vector2(-4.4f, -5.2f), 3f), ("galen", new Vector2(18.8f, 6f), 1.6f), ("cowrie", new Vector2(-16.6f, -6.8f), 1.2f),
            ("murrow", new Vector2(4.8f, -4.4f), 1.8f), ("dulse", new Vector2(19.4f, -13.2f), .8f), ("puff", new Vector2(4.4f, 6.4f), 1.2f), ("glim", new Vector2(-24f, 4f), 2.4f), ("needle", new Vector2(1.8f, 11.6f), 0f),
            ("bibb", new Vector2(-10.5f, 5f), .8f), ("post", new Vector2(9f, 1.6f), 3.4f), ("silk", new Vector2(-25.4f, -6.4f), 2f), ("eelkid", new Vector2(-27.6f, -6.2f), 2f), ("veil", new Vector2(29.4f, -8.9f), 1.6f),
            ("ottoline", new Vector2(21.6f, 9.6f), 0f), ("brine", new Vector2(-5.4f, -3f), 0f),
            ("c0", new Vector2(8f, -7.4f), 4f), ("c1", new Vector2(-14f, 3.2f), 4f), ("c2", new Vector2(28.4f, 6f), 4f), ("c3", new Vector2(-29.2f, 8f), 3f), ("c4", new Vector2(14f, 3.8f), 4f), ("c5", new Vector2(-21f, -7f), 4f),
        };

        private readonly Dictionary<string, TownFolk> folk = new();
        private readonly List<SpriteRenderer> rays = new();
        private static readonly Color Drowned = new(.66f, .78f, .90f);
        private SpriteRenderer hush, shutGate, openGate, arch, bakery, king;
        private readonly List<(SpriteRenderer House, SpriteRenderer Dark, PearlDebt Debt)> homes = new();
        private float nextWindow;
        private GameObject bar;
        private PearlFade fade;
        private Camera view;
        private PearlChart chart;
        private bool frozen, holds, leaving, inHall, warned, announced, low;
        private float usual, blueWide, shake, shakes, dark, stood;
        private Vector2 blueFrom, stoodAt;
        private Coroutine ring;
        private int hushDay = -1;

        public PearlTale Tale { get; private set; }
        public PearlHud Hud { get; private set; }
        public TownFolk Nerissa { get; private set; }
        /// <summary>How many small talks there were, so the same line does not come twice in a row.</summary>
        public int Chats { get; set; }
        public bool GateOpen => openGate && openGate.enabled;
        public bool Hushed => frozen;
        /// <summary>What an ear would call the place: the throne hall, the drowned street, the city without its blue, or null for the city as it is.</summary>
        public string Part => PearlHall.Choice ?? (inHall ? "hall" : low ? "old" : Log.Missing(PearlDebt.Blue) ? "grey" : null);
        /// <summary>Something is told or on its way: the keys are the scene's.</summary>
        public bool Telling => leaving || frozen || fade && fade.Moving || Tale && Tale.Busy;

        public TownFolk Who(string id) => id == "nerissa" ? Nerissa : folk.TryGetValue(id, out var one) && one.Picture.enabled ? one : null;
        public IEnumerable<TownFolk> Everybody => folk.Values;

        private static PearlLog Log => SeaSaveBridge.Now.Pearl;

        private void Awake()
        {
            Live = this;
            Log.inside = true;
            Hud = PearlHud.Build(transform);
            Lay();
            Tale = PearlTale.Build(this);
            MiniMap.Guide = chart = new PearlChart(this);
        }

        private void Start()
        {
            view = Camera.main;
            usual = view ? view.orthographicSize : 8f;
            if (view) view.backgroundColor = new Color(.03f, .10f, .20f);
            var hero = PlayerStats.Instance;
            Vector2 at = hero ? hero.transform.position : PearlMap.OldStreet;
            Nerissa = TownFolk.Put(PearlLand.Own, transform, "nerissa", "nerissa", PearlLand.Own.Beside(at + WorldBodies.HeroFeet), 0f, string.Format(PearlWords.TalkTo, PearlWords.Name("nerissa")), Tale.Talk);
            // She is beside one all the time: her sign only hangs out when she is needed, or when one stops for her.
            Nerissa.May = () => Log.Told || stood > 2.2f || Tale.Now is { } step && Array.IndexOf(step.Who, "nerissa") >= 0;
            OpenGate(PearlStory.GateOpen(Log));
            Tale.Begin();
            Spots();
        }

        private void OnDestroy()
        {
            Let();
            if (Live == this) Live = null;
            if (MiniMap.Guide == chart) MiniMap.Guide = null;
            Shader.SetGlobalVector(Blue, Vector4.zero);
            if (!SeaVoyage.Live) PearlArt.Forget();
        }

        // ---- what is built ------------------------------------------------------------------------------------------------------------

        private void Lay()
        {
            var ground = WorldArt.LayGround(transform, "Pearl", PearlMap.Painted.center);
            if (ground && PearlArt.Water) ground.sharedMaterial = PearlArt.Water;
            PearlLand.Own.Ways.Learn();
            foreach (var house in PearlMap.Houses)
            {
                var picture = PearlArt.Stand(transform, house.Art, house.At);
                Hard(picture, house.Art);
                if (PearlMap.Owes(house) is not { } debt || PearlArt.Get(house.Art + "_dark") is not { } night) continue;
                // Its windows without a light, laid over the picture; whoever walks past in front of the house is in front of them too.
                var dark = PearlArt.Put(picture.transform, "Dark", night, new Vector2(0f, -.01f), WorldArt.Standing);
                dark.enabled = false;
                homes.Add((picture, dark, debt));
            }
            Windows(true);
            foreach (var house in PearlMap.OldHouses)
            {
                var picture = PearlArt.Stand(transform, house.Art, house.At);
                picture.color = Drowned;
                Hard(picture, house.Art);
                if (house.Art == "o_bakery") bakery = picture;
            }
            foreach (var thing in PearlMap.Things)
            {
                bool flat = thing.Art is "p_airbase" || thing.Art.StartsWith("p_star", StringComparison.Ordinal) || thing.Art.StartsWith("p_shell", StringComparison.Ordinal);
                Hard(PearlArt.Stand(transform, thing.Art, thing.At, flat ? WorldArt.Flat : WorldArt.Standing, thing.Speed), thing.Art);
            }
            var walls = new GameObject("Walls").transform;
            walls.SetParent(transform, false);
            foreach (var line in PearlMap.Walls())
            {
                var wall = new GameObject("Wall") { tag = WorldMovementTagDefinitions.Solid };
                wall.transform.SetParent(walls, false);
                wall.AddComponent<PolygonCollider2D>().points = line;
            }
            Gate();
            PearlArt.Stand(transform, "p_air", PearlMap.Air, WorldArt.Standing, 9f);
            PearlArt.Stand(transform, "p_airbase", PearlMap.OldAir, WorldArt.Flat);
            PearlArt.Stand(transform, "p_air", PearlMap.OldAir, WorldArt.Standing, 9f);
            Hall();
            Enthrone();
            People();
            gameObject.AddComponent<PearlLife>();
            if (WorldGlow.Shining)
                for (int i = 0; i < 9; i++)
                {
                    var ray = PearlArt.Put(transform, "Ray", PearlLights.Shaft, new Vector2(-44f + i * 11f, 33f), WorldMood.Order + 6);
                    ray.sharedMaterial = WorldGlow.Shining;
                    ray.transform.localScale = new Vector3(1.5f + i % 3 * .6f, 5.4f + i % 2, 1f);
                    ray.transform.localRotation = Quaternion.Euler(0f, 0f, 13f - i * 1.4f);
                    rays.Add(ray);
                }
            hush = PearlArt.Put(transform, "Hush", PearlLights.Ring, Vector2.zero, WorldMood.Order + 40);
            hush.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
            hush.transform.localScale = Vector3.one * 5.2f;
            hush.enabled = false;
            fade = PearlFade.Build(transform);
        }

        /// <summary>Nobody walks through what the picture shows, from its foot to its top. Kelp, bubbles and light have no edge.</summary>
        private static void Hard(SpriteRenderer picture, string art)
        {
            if (PearlSolids.Of(art) is { } edge) Hard(picture.gameObject, edge);
        }

        private static void Hard(GameObject node, params SolidEdge[] edges)
        {
            node.tag = WorldMovementTagDefinitions.Solid;
            var wall = node.AddComponent<PolygonCollider2D>();
            wall.pathCount = edges.Length;
            for (int i = 0; i < edges.Length; i++) wall.SetPath(i, edges[i].Points);
        }

        private void Gate()
        {
            shutGate = PearlArt.Stand(transform, "h_gate", PearlMap.Gate);
            openGate = PearlArt.Stand(transform, "h_gate_open", PearlMap.Gate);
            arch = PearlArt.Stand(transform, "h_gate_arch", PearlMap.Gate + Vector2.up * .01f);
            GameObject Part(string name)
            {
                var part = new GameObject(name);
                part.transform.SetParent(transform, false);
                part.transform.localPosition = PearlMap.Gate;
                return part;
            }
            if (PearlSolids.Of("h_gate") is { } pillar) Hard(Part("Pillars"), pillar, pillar.Turned());
            bar = Part("Wings");
            WorldArt.Block(bar, new Vector2(6f, 4f), new Vector2(0f, 2f));
        }

        public void OpenGate(bool open)
        {
            shutGate.enabled = !open;
            openGate.enabled = arch.enabled = open;
            bar.SetActive(!open);
        }

        private void Hall()
        {
            var sheet = Resources.Load<Texture2D>("PixelArt/Pearl_Hall");
            if (sheet) PearlArt.Put(transform, "ThroneHall", Sprite.Create(sheet, new Rect(0, 0, sheet.width, sheet.height), Vector2.one * .5f, WorldArt.PixelsPerUnit, 0, SpriteMeshType.FullRect), PearlMap.Throne, WorldArt.Ground);
            PearlArt.Put(transform, "Painting", PearlArt.Get("p_painting") ? PearlArt.Get("p_painting") : PearlArt.Get("i_painting"), PearlMap.Painting, WorldArt.Path);
            var room = PearlMap.ThroneRoom;
            var walls = new GameObject("HallWalls").transform;
            walls.SetParent(transform, false);
            void Side(float x, float y, float w, float h)
            {
                var wall = new GameObject("Side");
                wall.transform.SetParent(walls, false);
                wall.transform.localPosition = new Vector2(x, y);
                WorldArt.Block(wall, new Vector2(w, h), Vector2.zero);
            }
            Side(room.center.x, room.yMax + 1f, room.width + 4f, 2f);
            Side(room.center.x, room.yMin - 1f, room.width + 4f, 2f);
            Side(room.xMin - 1f, room.center.y, 2f, room.height + 4f);
            Side(room.xMax + 1f, room.center.y, 2f, room.height + 4f);
            foreach (float x in new[] { -10.8f, -7.7f, 7.6f, 10.7f })
                foreach (var tone in new[] { 1.5f })
                {
                    var lamp = PearlArt.Put(transform, "HallLamp", null, new Vector2(x, 75.6f), WorldArt.Standing);
                    WorldGlow.With(lamp, new[] { new WorldGlow.Lamp(Vector2.zero, tone, 'l') });
                }
            var glass = PearlArt.Put(transform, "Glass", null, new Vector2(0f, 75.4f), WorldArt.Standing);
            WorldGlow.With(glass, new[] { new WorldGlow.Lamp(Vector2.zero, 3f, 'w') });
        }

        /// <summary>The oyster with the crown on the top step, once he was given to the Queen.</summary>
        public void Enthrone()
        {
            if (king || !Log.king) return;
            king = PearlArt.Put(transform, "King", PearlArt.Get("s_king"), PearlMap.King, WorldArt.Standing);
        }

        /// <summary>
        /// The people of twelve houses go without light as long as something is missing in the city that they had: four for each thing. The windows come back
        /// one after the other, and for the blue as its ring goes over them.
        /// </summary>
        private void Windows(bool atOnce = false)
        {
            if (!atOnce && Time.unscaledTime < nextWindow) return;
            foreach (var (house, dark, debt) in homes)
            {
                bool dim = Log.Missing(debt) || debt == PearlDebt.Blue && ring != null && Vector2.Distance(blueFrom, house.transform.localPosition) > blueWide;
                if (dim == dark.enabled) continue;
                dark.enabled = dim;
                WorldGlow.With(house, dim ? Array.Empty<WorldGlow.Lamp>() : PearlArt.Lamps(house.name));
                if (atOnce) continue;
                nextWindow = Time.unscaledTime + (debt == PearlDebt.Blue ? .05f : .28f);
                return;
            }
        }

        /// <summary>How many of the houses have no light now.</summary>
        public int Asleep => homes.FindAll(home => home.Dark.enabled).Count;

        private void People()
        {
            foreach (var (id, at, roam) in Homes)
            {
                string name = PearlWords.Name(id);
                folk[id] = TownFolk.Put(PearlLand.Own, transform, id, id, at, roam, name.Length > 0 ? string.Format(PearlWords.TalkTo, name) : PearlWords.TalkToSomebody, one => Tale.Talk(one));
            }
        }

        private void Spots()
        {
            const float Over = 1f;      // whoever stands on the spot itself keeps their face
            const int Same = TownFolk.Weight;      // as much as a person: E is for whichever of the two is nearer
            bool Told() => Log.Told;
            void Look(string name, Vector2 at, string talk, float reach = 1.8f, Func<bool> when = null) => SeaSpot.Put(transform, name, at, PearlWords.Look, reach, 12, when ?? (() => !Telling), () => PearlTalk.Play(talk, null), Over);
            SeaSpot.Put(transform, "StairOfAir", PearlMap.Air + new Vector2(0f, -.6f), PearlWords.GoUp, 2.6f, Same, () => !Telling, AskUp, Over);
            SeaSpot.Put(transform, "OldStair", PearlMap.OldAir + new Vector2(0f, -.6f), PearlWords.GoUp, 2.4f, Same, () => !Telling, AskUp, Over);
            SeaSpot.Put(transform, "PalaceDoor", PearlMap.PalaceDoor, PearlWords.Enter, 2f, Same, () => !Telling && PearlStory.Past(Log, "r3_door"), () => GoHall(true, null));
            SeaSpot.Put(transform, "ThroneDoor", PearlMap.ThroneDoor, PearlWords.Leave, 2f, Same, () => !Telling, () => GoHall(false, null), -2f);
            SeaSpot.Put(transform, "Counter", PearlMap.Shop + new Vector2(-1.4f, -.8f), PearlWords.Counter, 2f, Same, () => !Telling && Tale.Now?.Id is not ("r2_market" or "r2_silk1" or "r2_silk2" or "r2_silk3" or "r2_book"), PearlShop.Browse, Over);
            SeaSpot.Put(transform, "Noodles", PearlMap.Noodles + new Vector2(0f, -.8f), PearlWords.Noodles, 2f, Same, () => !Telling, AskNoodles, Over);
            SeaSpot.Put(transform, "TideBoard", PearlMap.Board + new Vector2(-.6f, -.8f), PearlWords.Tides, 1.7f, Same, () => !Telling, () => PearlBoard.Read(Log, SeaSaveBridge.Day), Over);
            // She keeps the hall; while she is somewhere else, it is shut.
            SeaSpot.Put(transform, "HallOfSongs", PearlMap.Hall + new Vector2(0f, -.4f), PearlWords.HallOfSongs, 2f, Same, () => !Telling && Who("lune") is { } keeper && Vector2.Distance(keeper.At, PearlMap.Hall) < 5f, () => PearlHall.Enter(), Over);
            Look("LookKing", new Vector2(PearlMap.King.x, 68.4f), "look_king", 1.7f, () => !Telling && king);
            Look("LookPool", PearlMap.Pool + new Vector2(5.6f, -1.6f), "look_pool");
            Look("LookBell", PearlMap.Bell + new Vector2(0f, -.6f), "look_bell");
            Look("LookStage", PearlMap.Stage + new Vector2(2.6f, -1.2f), "look_stage");
            Look("LookPainting", new Vector2(PearlMap.Painting.x, 68.4f), "look_painting", 1.7f, () => !Telling && Log.Has(PearlClue.Painting));
            Vector2 Old(float x) => new(x, -23.9f);
            Look("LookBakery", Old(PearlMap.Bakery.x), "look_bakery", 2f, () => !Telling && !Told());
            SeaSpot.Put(transform, "Loaf", Old(PearlMap.Bakery.x), string.Format(PearlWords.Loaf, PearlRules.LoafStamina), 2f, Same, () => !Telling && Told() && Log.loafDay != SeaSaveBridge.Day, () =>
            {
                if (PearlMarket.TryLoaf(Log, SeaSaveBridge.Day)) HeroSpeechBubbleVisualRules.Spawn(folk["cowrie"].transform, PearlWords.Crack, 3f, 2.7f);
            }, Over);
            // With the loaf in one's hand the last page can be read once more, also by whoever finished the story before there was one.
            SeaSpot.Put(transform, "TwoLoaves", Old(PearlMap.Bakery.x), PearlWords.Look, 2f, 12, () => !Telling && Told() && Log.loafDay == SeaSaveBridge.Day, () => PearlStage.Show(PearlSeat.Rings, null), Over);
            Look("LookFishing", Old(-34.4f), "look_fishing");
            Look("LookHouse", Old(-27f), "look_house");
            PearlAccounts.Place(this);
            Look("LookSeed", Old(-41f), "look_seed");
            Look("LookSign", Old(-4.6f), "look_sign");
        }

        private void AskNoodles()
        {
            var purse = PearlMarket.Purse;
            bool had = Log.noodleDay == SeaSaveBridge.Day;
            int more = PearlRules.Noodles(SeaNow.Sky);
            string words = had ? PearlWords.NoodlesDone : !purse || purse.Gold < PearlRules.NoodlePrice ? PearlWords.NoGold : PearlWords.NoodlesQuote;
            PearlCard.Ask(PearlWords.Noodles, words, new[] { (PearlWords.Price, PearlRules.NoodlePrice + " G"), (PearlWords.Stamina, "+" + more) }, PearlWords.Eat, PearlWords.NotNow,
                !had && purse && purse.Gold >= PearlRules.NoodlePrice, () => PearlMarket.TryEat(Log, SeaSaveBridge.Day), PearlArt.Get("p_pot"));
        }

        // ---- who is where -------------------------------------------------------------------------------------------------------------

        /// <summary>Everybody home, and those the step needs to where it needs them.</summary>
        public void Cast(PearlStep step)
        {
            int out_ = City.CityRepute.Out(PearlRules.Crowd(SeaNow.Sky, SeaNow.Hour));
            foreach (var (id, at, roam) in Homes)
            {
                var one = folk[id];
                Vector2 to = at;
                float around = roam;
                bool dash = false, here = id[0] != 'c' || id.Length > 2 || id[1] - '0' < out_;
                if (Log.Told && id == "cowrie") (to, around) = (new Vector2(PearlMap.Bakery.x + 2.6f, -24f), .6f);
                if (step != null)
                    foreach (string row in step.Cast)
                    {
                        var part = row.Split(' ');
                        if (part[0] != id) continue;
                        here = part.Length > 2;
                        if (!here) break;
                        to = new Vector2(float.Parse(part[1], CultureInfo.InvariantCulture), float.Parse(part[2], CultureInfo.InvariantCulture));
                        around = 0f;
                        dash = part.Length > 3;
                        break;
                    }
                if (here) one.Live(to, around, dash);
                else one.Show(false);
            }
            // She has a great deal to show; when all is told she is at home on her own street.
            var hero = PlayerStats.Instance;
            if (!Nerissa) return;
            if (Log.Told) { Nerissa.Follow(null); Nerissa.Live(new Vector2(PearlMap.Bakery.x - 3.4f, -24.4f), 1.6f); }
            else if (hero) Nerissa.Follow(hero.transform);
            if (bakery && Log.Told && PearlArt.Get("o_bakery_lit") is { } lit && bakery.sprite != lit)
            {
                (bakery.sprite, bakery.color) = (lit, Color.white);
                WorldGlow.With(bakery, PearlArt.Lamps("o_bakery_lit"));
            }
        }

        /// <summary>The nearer one of the two ways up.</summary>
        public Vector2 WayUp(Vector2 from) => Vector2.Distance(from, PearlMap.OldAir) < Vector2.Distance(from, PearlMap.Air) && (from.y < -18f || !GateOpen) ? PearlMap.OldAir : PearlMap.Air;

        /// <summary>The hero and whoever is with them, to another place at once.</summary>
        public void Bring(Vector2 to)
        {
            ZoneSceneTeleport.ApplyToPlayer(to);
            if (!Log.Told) Nerissa.Stand(PearlLand.Own.Beside(to + WorldBodies.HeroFeet));
            inHall = PearlMap.InHall(to);
            if (view && !inHall)
            {
                view.orthographicSize = usual;
                if (view.TryGetComponent<CameraFollow2D>(out var follow)) follow.ForceSnapToTarget();
            }
        }

        public void GoHall(bool enter, Action then)
        {
            if (fade.Moving) return;
            SoundHost.Noise("gate", .5f, 1.1f);
            fade.Through(() => Bring(enter ? PearlMap.ThroneDoor + Vector2.up * .6f : PearlMap.PalaceDoor + Vector2.down * .6f), then);
        }

        // ---- what the page takes, and what comes back ---------------------------------------------------------------------------------------

        /// <summary>The lamps go out and everything stands still, water and all. When it goes on, one thing less is there.</summary>
        public void Hush(PearlDebt what, Action then) => StartCoroutine(Hushing(what, then));

        private IEnumerator Hushing(PearlDebt? what, Action then)
        {
            hushDay = SeaSaveBridge.Day;
            float hour = SeaNow.Hour;
            bool late = hour >= PearlRules.HushHour + 1;
            if (what.HasValue && !late) PearlClock.Until(PearlRules.HushHour, PearlRules.HushMinute);
            if (what.HasValue && late)
            {
                bool said = false;
                PearlTalk.Play("hush_late", () => said = true);
                while (!said) yield return null;
            }
            MenuPause.Hold();
            frozen = holds = true;
            SoundHost.Hush(0f, 4.4f);
            SoundHost.Noise("hush", 1f);
            hush.enabled = true;
            for (float t = 0f; t < .7f; t += Mathf.Min(Time.unscaledDeltaTime, .05f))
            {
                dark = Mathf.Floor(t / .7f * 6f) / 6f;
                yield return null;
            }
            dark = 1f;
            if (what is { } debt) Log.Take(debt);
            Hud.Sound(PearlWords.NothingAtAll, 2.6f);
            for (float t = 0f; t < 2.9f; t += Mathf.Min(Time.unscaledDeltaTime, .05f)) yield return null;
            frozen = false;
            for (float t = 0f; t < 1.3f; t += Mathf.Min(Time.unscaledDeltaTime, .05f))
            {
                dark = 1f - Mathf.Floor(t / 1.3f * 6f) / 6f;
                yield return null;
            }
            dark = 0f;
            hush.enabled = false;
            Let();
            if (what.HasValue && !late) PearlClock.Forward(1);
            then?.Invoke();
        }

        // Also when the city is left in the middle of it: the clock must not stand still for good.
        private void Let()
        {
            if (holds) MenuPause.Release();
            holds = false;
        }

        /// <summary>What was bought back comes home; the blue in a ring that goes over the whole city.</summary>
        public void Return(PearlDebt what, Action then)
        {
            SoundHost.Piece("pearl_back");
            if (what != PearlDebt.Blue)
            {
                then?.Invoke();
                return;
            }
            blueFrom = folk.TryGetValue("brine", out var brine) ? brine.At : PearlMap.Board;
            if (ring != null) StopCoroutine(ring);
            ring = StartCoroutine(Ring(then));
        }

        private IEnumerator Ring(Action then)
        {
            bool told = false;
            for (blueWide = .6f; blueWide < 96f; blueWide += Mathf.Min(Time.unscaledDeltaTime, .05f) * (6f + blueWide * .55f))
            {
                if (!told && blueWide > 26f)
                {
                    told = true;
                    then?.Invoke();
                }
                yield return null;
            }
            blueWide = 0f;
            ring = null;
        }

        public void Quake(Action then) => StartCoroutine(Quaking(then));

        private IEnumerator Quaking(Action then)
        {
            SoundHost.Noise("crumble", .9f, .6f);
            SoundHost.Noise("whale", 1f, .7f);
            Hud.Sound(PearlWords.FloorMoves, 2.4f);
            for (float t = 0f; t < 2.6f; t += Mathf.Min(Time.unscaledDeltaTime, .05f))
            {
                shake = .16f * ReduceMotion.Shaking * Mathf.Sin(t / 2.6f * Mathf.PI);
                yield return null;
            }
            shake = 0f;
            then?.Invoke();
        }

        // ---- the hours ----------------------------------------------------------------------------------------------------------------

        private void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, .05f);
            var sky = SeaNow.Sky;
            Step = frozen ? 0f : dt;
            Beat = Mathf.Repeat(Beat + Step * PearlRules.Current(sky), 3600f);
            Light(sky, SeaNow.Hour);
            Windows();
            Hud.Missing(Log);
            Arch(dt);
            if (Telling || !SeaNow.Free) return;
            var hero = PlayerStats.Instance;
            if (!hero) return;
            Vector2 at = hero.transform.position;
            stood = (at - stoodAt).sqrMagnitude < .01f ? stood + dt : 0f;
            stoodAt = at;
            low = at.y < (low ? -15.5f : -18f);     // the tune does not turn round with every step in the gate
            Places(at);
            float hour = SeaNow.Hour;
            if (hour >= PearlRules.LastRide)
            {
                LastRide();
                return;
            }
            if (!warned && hour >= PearlRules.LastRide - .5f)
            {
                warned = true;
                HeroSpeechBubbleVisualRules.Spawn(Nerissa.transform, PearlWords.Soon, 4f, 2.6f);
            }
            if (!announced && folk["puff"] is var puff && puff.Picture.enabled && Vector2.Distance(at, puff.At) < 7f)
            {
                announced = true;
                HeroSpeechBubbleVisualRules.Spawn(puff.transform, PearlWords.Above(sky), 5f, 2.4f);
            }
            // The last minute before nine belongs to the page, until it is burnt. After the lullaby it is the city's own again, and it sings.
            if (hushDay != SeaSaveBridge.Day && hour >= PearlRules.HushHour + PearlRules.HushMinute / 60f && hour < PearlRules.HushHour + 1.2f && Tale.Now?.Id is not ("r1_hush" or "r2_silk3" or "r5_waking"))
            {
                hushDay = SeaSaveBridge.Day;
                if (!Log.Told) StartCoroutine(Hushing(null, null));
                else if (Log.ending == 2)
                {
                    SoundHost.Piece("pearl_song");
                    Hud.Sound(PearlWords.CitySings, 5f);
                }
            }
        }

        private void Places(Vector2 at)
        {
            if (PearlMap.InHall(at))
            {
                Hud.Arrive(PearlWords.ThroneHall);
                return;
            }
            string best = null;
            float near = 5.5f;
            foreach (var (name, place) in PearlWords.Places)
            {
                float far = Vector2.Distance(at, place) - (name == PearlWords.Places[1].Name ? 2f : 0f);
                if (far < near) (near, best) = (far, name);
            }
            if (at.y < -23f && best == null) best = PearlWords.Places[PearlWords.Places.Length - 1].Name;
            if (best != null) Hud.Arrive(best);
        }

        /// <summary>The colour of everything: green light by day, deep blue at night, and the warm lamps of the throne hall.</summary>
        public static Color Tint(float hour)
        {
            float night = WorldMood.DarknessAt(hour);
            return Live && Live.inHall ? Color.Lerp(new Color(1f, .96f, .93f), new Color(.86f, .78f, .88f), night) : Color.Lerp(new Color(.82f, .96f, .98f), new Color(.46f, .54f, .86f), night);
        }

        /// <summary>What the city above sends down the river; the throne hall keeps its doors shut.</summary>
        public static Color Murk => Live && Live.inHall ? Color.white : SeaRules.Murk(City.CityRepute.Carbon);

        /// <summary>How brightly the lamps show. It is never quite day down here, and never quite night.</summary>
        public static float Dark(float hour) => Live && Live.inHall ? .45f + .3f * WorldMood.DarknessAt(hour) : .30f + .62f * WorldMood.DarknessAt(hour);

        private void Light(SkyKind sky, float hour)
        {
            float day = 1f - WorldMood.DarknessAt(hour), above = PearlRules.Light(sky) * City.CityRepute.Clear(City.CityRepute.Carbon);
            if (inHall) (day, above) = (.3f, .4f);
            var tone = Color.Lerp(new Color(.38f, .52f, 1f), new Color(.80f, 1f, .92f), day);
            Shader.SetGlobalVector(Net, new Vector4(tone.r, tone.g, tone.b, frozen ? 0f : Mathf.Lerp(.30f, 1.05f, day) * (.35f + .65f * above)));
            Shader.SetGlobalFloat(Clock, Beat);
            bool missing = Log.Missing(PearlDebt.Blue);
            Shader.SetGlobalVector(Blue, missing ? new Vector4(0f, 0f, -20f, 1f) : ring != null ? new Vector4(blueFrom.x, blueFrom.y, blueWide, 1f) : Vector4.zero);
            for (int i = 0; i < rays.Count; i++)
            {
                rays[i].enabled = !inHall;
                float sway = Mathf.Sin(Beat * .23f + i * 1.9f);
                rays[i].transform.localPosition = new Vector3(-44f + i * 11f + sway * 1.6f, 33f);
                rays[i].color = new Color(tone.r * .5f, tone.g * .62f, tone.b * .6f, Mathf.Max(0f, (.10f + .06f * Mathf.Sin(Beat * .4f + i * 2.3f)) * above * Mathf.Lerp(.30f, 1f, day)));
            }
        }

        /// <summary>Whoever walks under the shell of the Sea Gate is seen through it.</summary>
        private void Arch(float dt)
        {
            var hero = PlayerStats.Instance;
            if (!hero || !arch.enabled) return;
            Vector2 at = (Vector2)hero.transform.position - PearlMap.Gate;
            bool under = Mathf.Abs(at.x) < 3.2f && at.y > 2f && at.y < 8.6f;
            var ink = arch.color;
            ink.a = Mathf.MoveTowards(ink.a, under ? .34f : 1f, dt * 4f);
            if (ink.a != arch.color.a) arch.color = ink;
        }

        private void LateUpdate()
        {
            var hero = PlayerStats.Instance;
            if (!view || !hero) return;
            Vector2 at = hero.transform.position;
            bool hall = PearlMap.InHall(at);
            if (hall)
            {
                var room = PearlMap.ThroneHall;
                view.orthographicSize = Mathf.Min(HallView, room.width * .5f / view.aspect, room.height * .5f);
                var half = new Vector2(view.orthographicSize * view.aspect, view.orthographicSize);
                Vector2 eye = CameraFollow2D.Within(at + Vector2.up * 3.4f, half, room);
                view.transform.position = new Vector3(eye.x, eye.y, view.transform.position.z);
            }
            else if (inHall) view.orthographicSize = usual;
            inHall = hall;
            if (shake > 0f)
            {
                shakes += Mathf.Min(Time.unscaledDeltaTime, .05f);
                view.transform.position += new Vector3(Mathf.Round(Mathf.Sin(shakes * 47f) * shake * 24f) / 24f, Mathf.Round(Mathf.Cos(shakes * 39f) * shake * 24f) / 24f);
            }
            if (hush.enabled)
            {
                hush.transform.position = at + Vector2.up * .8f;
                hush.color = new Color(.01f, .02f, .05f, dark * .97f);
            }
        }

        // ---- the way up ---------------------------------------------------------------------------------------------------------------

        private void AskUp()
        {
            bool boat = PearlTravel.ToBoat(SeaSaveBridge.Now, SeaNow.Hour);
            PearlCard.Ask(PearlWords.Travel, PearlWords.UpAsk, new[] { (PearlWords.Where, boat ? PearlWords.ToBoat : PearlWords.ToPier) }, PearlWords.GoUpShort, PearlWords.Stay, true, () =>
            {
                leaving = true;
                PearlStage.Show("up", () => PearlTravel.Up());
            });
        }

        private void LastRide()
        {
            leaving = true;
            HeroSpeechBubbleVisualRules.Spawn(Nerissa.transform, PearlWords.LastRide, 3f, 2.6f);
            StartCoroutine(Riding());
        }

        private IEnumerator Riding()
        {
            for (float t = 0f; t < 1.8f; t += Time.unscaledDeltaTime) yield return null;
            PearlStage.Show("up", () => PearlTravel.Home());
        }
    }

    /// <summary>The picture goes dark for a moment and comes back somewhere else.</summary>
    public sealed class PearlFade : MonoBehaviour
    {
        private UnityEngine.UI.Image cover;

        public bool Moving { get; private set; }

        public static PearlFade Build(Transform parent)
        {
            var fade = new GameObject("PearlFade").AddComponent<PearlFade>();
            fade.transform.SetParent(parent, false);
            var canvas = PixelUi.Overlay(fade.transform, "Cover", 30580);
            fade.cover = PixelUi.Box(canvas.transform, "Dark", Color.clear);
            PixelUi.Stretch(fade.cover.rectTransform);
            fade.cover.raycastTarget = false;
            fade.cover.enabled = false;
            return fade;
        }

        public void Through(Action inTheDark, Action then) => StartCoroutine(Go(inTheDark, then));

        private IEnumerator Go(Action inTheDark, Action then)
        {
            Moving = cover.enabled = true;
            for (float t = 0f; t < .28f; t += Mathf.Min(Time.unscaledDeltaTime, .05f))
            {
                cover.color = new Color(.02f, .05f, .10f, t / .28f);
                yield return null;
            }
            cover.color = new Color(.02f, .05f, .10f);
            inTheDark();
            yield return null;
            yield return null;
            for (float t = 0f; t < .34f; t += Mathf.Min(Time.unscaledDeltaTime, .05f))
            {
                cover.color = new Color(.02f, .05f, .10f, 1f - t / .34f);
                yield return null;
            }
            Moving = cover.enabled = false;
            then?.Invoke();
        }
    }

    /// <summary>What swims over the roofs: small fish together, a manta now and then, a turtle, and lantern jellies when it is dark.</summary>
    public sealed class PearlLife : MonoBehaviour
    {
        private const int Order = WorldMood.Order - 40;

        private sealed class Swimmer
        {
            public SpriteRenderer Picture;
            public Sprite[] Frames;
            public Vector2 Off, From, Way;
            public float Beat, Fps, Sway, Loop;
            public bool Lamp;
        }

        private readonly List<Swimmer> all = new();

        private void Start()
        {
            var dice = new System.Random(77);
            float Between(float a, float b) => a + (b - a) * (float)dice.NextDouble();
            for (int school = 0; school < 9; school++)
            {
                float speed = Between(1.6f, 2.8f) * (school % 2 == 0 ? 1f : -1f), y = Between(-13f, 25f), start = Between(0f, 60f);
                for (int i = 0; i < 6 + school % 4; i++)
                    Add("s_fish" + school % 5, new Vector2(Between(0f, 4.4f), Between(0f, 2.2f)), new Vector2(-54f, y), new Vector2(speed, 0f), start, 7f, .18f, dice);
            }
            Add("s_manta", Vector2.zero, new Vector2(-54f, 17f), new Vector2(-1.5f, .05f), 38f, 4f, .5f, dice);
            Add("s_manta", Vector2.zero, new Vector2(-54f, -7f), new Vector2(1.2f, .04f), 20f, 4f, .5f, dice);
            Add("s_turtle", Vector2.zero, new Vector2(-54f, 5f), new Vector2(.85f, -.03f), 60f, 3f, .4f, dice);
            for (int i = 0; i < 12; i++)
            {
                var one = Add("s_jelly" + i % 3, Vector2.zero, new Vector2(Between(-40f, 40f), Between(-13f, 26f)), Vector2.zero, 0f, 4f, 1.1f, dice);
                one.Lamp = true;
                WorldGlow.With(one.Picture, PearlArt.Lamps("s_jelly" + i % 3).Count > 0 ? PearlArt.Lamps("s_jelly" + i % 3) : new[] { new WorldGlow.Lamp(Vector2.zero, 1.5f, i % 3 == 0 ? 'c' : i % 3 == 1 ? 'v' : 'l') });
            }
            for (int i = 0; i < 26; i++) Add("s_bubble" + i % 4, Vector2.zero, new Vector2(Between(-42f, 42f), Between(-14f, 20f)), new Vector2(0f, Between(.7f, 1.4f)), Between(0f, 9f), 0f, .14f, dice).Loop = Between(6f, 10f);
        }

        private Swimmer Add(string art, Vector2 off, Vector2 from, Vector2 way, float start, float fps, float sway, System.Random dice)
        {
            var one = new Swimmer { Picture = PearlArt.Put(transform, art, PearlArt.Get(art), from, Order), Frames = PearlArt.Frames(art), Off = off, From = from, Way = way, Beat = start, Fps = fps, Sway = sway, Loop = way.x == 0f ? 0f : 112f / Mathf.Abs(way.x) };
            one.Beat += way.x == 0f ? (float)dice.NextDouble() * 40f : 0f;
            all.Add(one);
            return one;
        }

        private void Update()
        {
            float night = WorldMood.Darkness;
            foreach (var one in all)
            {
                float t = PearlCity.Beat + one.Beat;
                if (one.Frames.Length > 1) one.Picture.sprite = one.Frames[(int)(t * one.Fps + one.Off.x * 3f) % one.Frames.Length];
                float gone = one.Loop > 0f ? Mathf.Repeat(t, one.Loop) : 0f;
                Vector2 at = one.From + one.Off + (one.Way.x < 0f ? new Vector2(108f, 0f) : Vector2.zero) + one.Way * gone;
                at.y += Mathf.Sin(t * .8f + one.Off.x * .9f + one.Off.y) * one.Sway;
                if (one.Lamp) at.x += Mathf.Sin(t * .31f) * 2.2f;
                one.Picture.transform.localPosition = new Vector3(Mathf.Round(at.x * 24f) / 24f, Mathf.Round(at.y * 24f) / 24f);
                one.Picture.flipX = one.Way.x < 0f;
                float seen = one.Lamp ? Mathf.InverseLerp(.35f, .75f, night) : one.Way.x == 0f ? Mathf.Clamp01(Mathf.Min(gone, one.Loop - gone)) * .9f : 1f;
                one.Picture.color = new Color(1f, 1f, 1f, seen);
                one.Picture.enabled = seen > .01f;
            }
        }
    }

    /// <summary>What the small map shows of the city.</summary>
    public sealed class PearlChart : IMiniMapGuide
    {
        private readonly PearlCity city;
        public PearlChart(PearlCity city) => this.city = city;

        /// <summary>In the throne hall one stands, for the map, at the palace door.</summary>
        public Vector2 Hero
        {
            get
            {
                var hero = PlayerStats.Instance;
                if (!hero) return PearlMap.Square;
                Vector2 at = hero.transform.position;
                return PearlMap.InHall(at) ? PearlMap.PalaceDoor : at;
            }
        }

        public float Sight => 0f;

        public IEnumerable<(string Name, string Mark, Vector2 At)> Marks
        {
            get
            {
                yield return ("Stair", "map_air", PearlMap.Air + Vector2.up);
                yield return ("Shop", "map_shell", PearlMap.Shop);
                yield return ("Noodles", "map_bowl", PearlMap.Noodles);
                if (!city || !city.Tale || city.Tale.Target(city.Tale.Now) is not { } goal) yield break;
                yield return ("Goal", "map_star", PearlMap.InHall(goal) ? PearlMap.PalaceDoor : goal - Vector2.up * 2f);
            }
        }
    }
}
