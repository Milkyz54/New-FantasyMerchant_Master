using System.Collections;
using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Fishing;
using FantasyMerchant.Inventory;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Player;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// The Overdue Fleet, a tax office that floats. First an accordion and a drum over the water, then three hulls with red sails and twenty seconds in which
    /// five balls are on their way, each with a red ring on the water before it. Whoever is hit is rowed home and has lost the rest of the day, and nothing else.
    /// </summary>
    [DefaultExecutionOrder(516)]    // after the voyage has moved the boat
    public sealed class SeaFleet : MonoBehaviour
    {
        private enum Does { Away, Warns, Hunts, Leaves, Caught }

        // What one has to see to get away lies above the dark of the night, the rain and the fog, and keeps its colours.
        private const int OnWater = 4, InTheAir = 41, Warning = WorldMood.Order + 5, Coming = Warning + 1;
        private const float SailsIn = 2.6f, FromAfar = 34f, KeepsOff = 12f, KeepsOffDeep = 4f;

        // Where they want to be, from the boat, when they come from the right: the flagship on that side, one before the bow, one round on the other side.
        private static readonly Vector2[] Stations = { new(16f, 2.6f), new(12.5f, -6.4f), new(-14.5f, 5.6f) };
        private static readonly (string Kind, string Name)[] Hulls = { ("big", "FinalNotice"), ("small", "FirstReminder"), ("small", "SecondReminder") };

        private sealed class Ball
        {
            public Vector2 from, to;
            public float age;
            public bool first;
            public SpriteRenderer ring, ball, shade;
        }

        private sealed class Bill
        {
            public SpriteRenderer paper;
            public Vector2 at, going;
            public float high, rising, age;
        }

        public static SeaFleet Live { get; private set; }

        /// <summary>They come as soon as there is room, whatever the day's dice say. For tests, for pictures and for the menu that tries things out.</summary>
        public static bool Called { get; set; }

        private SeaVoyage voyage;
        private SeaSpot spot;
        private Image flash;
        private readonly List<SeaShip> ships = new();
        private readonly List<Ball> balls = new();
        private readonly List<Bill> bills = new();
        private readonly List<(SpriteRenderer art, Sprite[] frames, float since)> shows = new();
        private readonly List<SpriteRenderer> border = new();
        private readonly System.Random dice = new();
        private Does does;
        private SeaLog log;
        private float waited, look, since, white, echoIn, shine, shot;
        private bool explained;
        private int side = 1, fired;
        private Vector2 last, going;
        private (Transform who, string words)? echo;

        /// <summary>Their music is heard or they are in sight; nobody else comes by meanwhile.</summary>
        public bool Present => does != Does.Away;
        /// <summary>From the first tone until they turn away.</summary>
        public bool Near => does is Does.Warns or Does.Hunts or Does.Caught;
        public bool Hunting => does == Does.Hunts;
        /// <summary>Somebody is rowed home.</summary>
        public bool Took => does == Does.Caught;
        public IReadOnlyList<SeaShip> Ships => ships;
        /// <summary>Balls that are still to come, and rings that are on the water now.</summary>
        public int Left => SeaFleetRules.Shots.Length - fired;
        public int Rings => balls.Count;
        public Vector2? Ring => balls.Count > 0 ? balls[0].to : null;

        private void Awake() => Live = this;

        private void Start() => voyage = SeaVoyage.Live;

        private void Update()
        {
            if (!voyage || !voyage.Ship) return;
            float dt = Time.deltaTime;
            Whiten();
            if (dt <= 0f) return;
            going = (voyage.At - last) / dt;
            if (going.sqrMagnitude > 100f) going = Vector2.zero;       // another save was loaded, or the boat was put somewhere else
            last = voyage.At;
            if (does != Does.Away && !ReferenceEquals(log, SeaSaveBridge.Now)) Disband();
            switch (does)
            {
                case Does.Away: Wait(dt); break;
                case Does.Warns: Warn(dt); break;
                case Does.Hunts: Chase(dt); break;
                case Does.Leaves: Part(dt); break;
            }
            Fly(dt);
            Shows(dt);
            Shine(dt);
            voyage.Life.Scared = Near;
            voyage.Ship.Deserted = Near;
            // Whoever stands on deck sees where the music comes from.
            if (Near && does != Does.Caught) voyage.Glance = !voyage.Steering && ships.Count > 0 && Vector2.Distance(ships[0].At, voyage.At) < 30f ? ships[0].At : null;
        }

        // ---- when they come ---------------------------------------------------------------------------------------------------------

        private void Wait(float dt)
        {
            if (voyage.Telling) return;
            bool theirs = SeaFleetRules.TheirWaters(voyage.At);
            waited += theirs ? dt * SeaFleetRules.Hurry : dt;
            if (Time.time < look) return;
            look = Time.time + .5f;
            log = SeaSaveBridge.Now;
            int day = SeaSaveBridge.Day;
            if (!Called)
            {
                if (log.fleetDay == day || SeaNow.Hour >= SeaFleetRules.Closes || SeaNow.Danger) return;
                if (!SeaFleetRules.Comes(log.seed, day, log.trips, theirs) || waited < SeaFleetRules.After(log.seed, day)) return;
            }
            if (!SeaNow.Free || SeaSunset.IsOpen || voyage.CrestComes || voyage.Spinning || SeaFleetRules.Safe(voyage.At) || SeaInk.Live && SeaInk.Live.Present) return;
            if (SeaShoal.SongTonight && Vector2.Distance(voyage.At, SeaPlaces.Middle(SeaMap.Shoal)) < 24f) return;      // whoever sings there is not to be shot at
            if (!Muster()) return;
            Called = false;
            does = Does.Warns;
            since = 0f;
            fired = 0;
            explained = false;
            SeaTalk.Caption("", SeaWords.Accordion, 3f);
        }

        /// <summary>Three places out of sight with open water; the flagship on the left if there is room, where nothing of the screen lies over her. False where she finds none.</summary>
        private bool Muster()
        {
            foreach (int way in new[] { -1, 1 })
            {
                if (Mathf.Abs(voyage.At.x + way * Stations[0].x) > SeaMap.Painted.xMax - 6f || Found(way, 0) is not { } first) continue;
                side = way;
                for (int i = 0; i < Hulls.Length; i++)
                {
                    var at = i == 0 ? first : Found(way, i) ?? Behind(first, i) ?? first;
                    ships.Add(SeaShip.Build(voyage.Map, Hulls[i].Kind, Hulls[i].Name, at, at.x > voyage.At.x ? -1 : 1));
                }
                return true;
            }
            return false;
        }

        private Vector2? Found(int way, int ship)
        {
            var station = Stations[ship];
            float x = voyage.At.x + Mathf.Sign(station.x) * way * FromAfar;
            foreach (float up in new[] { 0f, 4f, -4f, 8f, -8f, 13f, -13f })
                if (SeaShip.Floats(new Vector2(x, voyage.At.y + station.y + up), ship == 0 ? 1f : .66f, voyage.NoNameThere)) return new Vector2(x, voyage.At.y + station.y + up);
            return null;
        }

        private Vector2? Behind(Vector2 flagship, int ship)
        {
            foreach (float up in new[] { -8f, 8f, 0f })
            {
                var at = flagship + new Vector2(side * 11f * ship, up);
                if (SeaShip.Floats(at, .66f, voyage.NoNameThere)) return at;
            }
            return null;
        }

        // ---- the hunt ---------------------------------------------------------------------------------------------------------------

        private void Warn(float dt)
        {
            float before = since;
            since += dt;
            if (before < 1.4f && since >= 1.4f) HeroSpeechBubbleVisualRules.Spawn(voyage.Ship.Captain, SeaWords.HideReceipts, 3.4f, 0f, voyage.Aloud);
            if (since > SailsIn) Close(dt);
            if (Ends()) return;
            if (since < SeaFleetRules.Warning || !SeaNow.Free) return;
            bool told = log.fleetMet;
            log.fleetMet = true;
            if (told) Begin(SeaWords.YouAreOverdue);
            else PearlStage.Show(SeaTales.Fleet, () => Begin(null));
        }

        private void Begin(string words)
        {
            if (!this || does != Does.Warns) return;
            does = Does.Hunts;
            since = 0f;
            shot = -SeaFleetRules.Reload;
            Say(words, SeaWords.OverdueEcho);
        }

        private void Chase(float dt)
        {
            since += dt;
            Close(dt);
            if (Ends()) return;
            if (SeaFleetRules.Due(fired, since, shot)) Fire();
            if (!explained && since > 7.4f)
            {
                explained = true;
                Say(SeaWords.NotPirates, SeaWords.FloatsEcho);
            }
            if (since >= SeaFleetRules.Hunt && balls.Count == 0) Turn(SeaWords.HoursOver, SeaWords.HoursEcho);
        }

        // The voyage is over, or the boat is in another district.
        private bool Ends()
        {
            if (voyage.Telling) Turn(null, null);
            else if (SeaFleetRules.Safe(voyage.At)) Turn(SeaWords.District, SeaWords.DistrictEcho);
            else return false;
            return true;
        }

        /// <summary>Each to its place beside the boat, as fast as it can and never too near.</summary>
        private void Close(float dt)
        {
            var boat = voyage.At;
            for (int i = 0; i < ships.Count; i++)
            {
                var ship = ships[i];
                var to = boat + new Vector2(Stations[i].x * side, Stations[i].y) + going * .5f - ship.At;
                float far = to.magnitude;
                // Whoever has to come round the boat goes round it.
                if (far > 12f && Mathf.Sign(boat.x - ship.At.x) == Mathf.Sign(to.x) && Mathf.Abs(ship.At.y - boat.y) < 8f) to += Vector2.up * (Mathf.Sign(Stations[i].y) * 14f);
                ship.Sail(Vector2.ClampMagnitude(going + to * .9f, far > 9f ? 7.5f : 5.4f), dt, voyage.NoNameThere);
                for (int n = 0; n < ships.Count; n++) if (n != i) Apart(ship, ships[n].At, 9f, 3.4f);
                Apart(ship, boat, KeepsOff, KeepsOffDeep);
            }
        }

        /// <summary>Two hulls are never in the same water: this one makes room, along the edge when land is behind it.</summary>
        private void Apart(SeaShip ship, Vector2 other, float wide, float deep)
        {
            var off = ship.At - other;
            var round = new Vector2(off.x / wide, off.y / deep);
            if (round.sqrMagnitude >= 1f) return;
            float turn = Mathf.Atan2(round.y, round.x);
            for (int i = 0; i < 14; i++)
            {
                float a = turn + (i + 1) / 2 * (i % 2 == 0 ? .16f : -.16f);
                if (ship.Yield(other + new Vector2(Mathf.Cos(a) * wide, Mathf.Sin(a) * deep), voyage.NoNameThere)) return;
            }
        }

        private float Roll() => (float)dice.NextDouble();

        /// <summary>The next ball: a puff at a gun, and a red ring where it will come down.</summary>
        public void Fire()
        {
            SeaShip gun = null;
            for (int i = 0; i < ships.Count && !gun; i++)
                if (ships[(fired + i) % ships.Count] is var one && Vector2.Distance(one.At, voyage.At) <= SeaFleetRules.Range) gun = one;
            if (!gun) return;      // an island lies between them: they wait until somebody is near enough
            var to = SeaFleetRules.Aim(voyage.At, going, fired, Roll);
            if (!SeaShores.Open(to, 1f, .2f, voyage.NoNameThere)) to = voyage.At + SeaFleetRules.Waterline + (fired == 0 ? Vector2.down * 4f : Vector2.zero);
            var ball = new Ball
            {
                from = gun.Gun, to = to, first = fired == 0,
                ring = SeaArt.Put(voyage.Map, "Ring", SeaArt.Get("lf_ring-0"), to, Warning),
                ball = SeaArt.Put(voyage.Map, "Ball", SeaArt.Get("lf_ball-0"), gun.Gun, Coming),
                shade = SeaArt.Put(voyage.Map, "BallShade", SeaArt.Get("lf_shade"), gun.Gun, OnWater),
            };
            balls.Add(ball);
            fired++;
            shot = since;
            Play("lf_puff", gun.Gun + Vector2.up * .3f, InTheAir - 1);
            SoundHost.NoiseAt("fleet_gun", gun.At - voyage.At, 1.4f, .95f + .1f * Roll());
        }

        private void Fly(float dt)
        {
            var rings = SeaArt.Frames("lf_ring");
            var turns = SeaArt.Frames("lf_ball");
            for (int i = balls.Count - 1; i >= 0; i--)
            {
                var one = balls[i];
                one.age += dt;
                float t = Mathf.Clamp01(one.age / SeaFleetRules.RingSeconds);
                if (rings.Length > 0) one.ring.sprite = rings[Mathf.Min(rings.Length - 1, (int)(t * rings.Length))];
                var on = Vector2.Lerp(one.from, one.to, t);
                float high = (4.5f + .10f * Vector2.Distance(one.from, one.to)) * 4f * t * (1f - t) + .6f * (1f - t);
                one.ball.transform.localPosition = on + Vector2.up * high;
                one.ball.flipX = one.to.x < one.from.x;
                if (turns.Length > 0) one.ball.sprite = turns[(int)(one.age * 14f) % turns.Length];
                one.shade.transform.localPosition = on;
                if (t < 1f) continue;
                balls.RemoveAt(i);
                Drop(one);
                Come(one);
            }
            for (int i = bills.Count - 1; i >= 0; i--)
            {
                var one = bills[i];
                one.age += dt;
                one.rising -= 9f * dt;
                one.high = Mathf.Max(0f, one.high + Mathf.Max(one.rising, -1.5f) * dt);     // paper falls slowly
                if (one.high > 0f) one.at += (one.going + Vector2.right * (.9f * Mathf.Sin(one.age * 5f + i))) * dt;
                one.paper.transform.localPosition = one.at + Vector2.up * one.high;
                one.paper.sprite = SeaArt.Get("lf_bill-" + (one.high > 0f ? (int)(one.age * 8f + i) % 4 : 0));
                one.paper.color = new Color(1f, 1f, 1f, Mathf.Ceil(Mathf.Clamp01((5f - one.age) * .8f) * 4f) / 4f);
                if (one.age < 5f) continue;
                Destroy(one.paper.gameObject);
                bills.RemoveAt(i);
            }
        }

        private static void Drop(Ball one)
        {
            Destroy(one.ring.gameObject);
            Destroy(one.ball.gameObject);
            Destroy(one.shade.gameObject);
        }

        /// <summary>The ball is down: water, paper, and perhaps a boat.</summary>
        private void Come(Ball one)
        {
            Play("lf_spout", one.to, WorldArt.Standing);
            SoundHost.NoiseAt("splash", one.to - voyage.At, 1f, .7f);
            for (int i = 0; i < 9; i++)
                bills.Add(new Bill
                {
                    paper = SeaArt.Put(voyage.Map, "Bill", SeaArt.Get("lf_bill-0"), one.to, InTheAir), at = one.to, going = new Vector2(Roll() * 5f - 2.5f, Roll() * 2f - 1f), high = 1f, rising = 4f + 3f * Roll(), age = .8f * Roll(),
                });
            if (does != Does.Hunts) return;
            if (!one.first && SeaFleetRules.Hits(one.to, voyage.At)) StartCoroutine(Catch());
            else if ((one.to - voyage.At).magnitude < 8f) voyage.Ship.Shake(.3f);
        }

        private void Play(string id, Vector2 at, int order)
        {
            var frames = SeaArt.Frames(id);
            if (frames.Length > 0) shows.Add((SeaArt.Put(voyage.Map, id, frames[0], at, order), frames, Time.time));
        }

        private void Shows(float dt)
        {
            for (int i = shows.Count - 1; i >= 0; i--)
            {
                var (art, frames, since) = shows[i];
                int n = (int)((Time.time - since) * 12f);
                if (n < frames.Length)
                {
                    art.sprite = frames[n];
                    continue;
                }
                Destroy(art.gameObject);
                shows.RemoveAt(i);
            }
            if (echo is not { } next || (echoIn -= dt) > 0f) return;
            echo = null;
            if (next.who) HeroSpeechBubbleVisualRules.Spawn(next.who, next.words, 2f, 0f, voyage.Aloud);
        }

        /// <summary>As long as they are near, gold glints on the water show where another district begins.</summary>
        private void Shine(float dt)
        {
            float before = shine;
            shine = Mathf.MoveTowards(shine, does is Does.Warns or Does.Hunts ? 1f : 0f, dt * .9f);
            if (shine <= 0f && before <= 0f) return;
            var frames = SeaArt.Frames("lf_glint");
            if (frames.Length == 0) return;
            if (border.Count == 0)
                foreach (var at in SeaFleetRules.Border())
                    if (SeaShores.Open(at, .6f, .3f, voyage.NoNameThere)) border.Add(SeaArt.Put(voyage.Map, "Glint", frames[0], at, OnWater));
            for (int i = 0; i < border.Count; i++)
            {
                border[i].enabled = shine > 0f;
                border[i].sprite = frames[(int)(Time.time * 3f + i * 1.7f) % frames.Length];
                border[i].color = new Color(1f, 1f, 1f, Mathf.Ceil(shine * (.78f + .22f * Mathf.Sin(Time.time * 2.2f + i * 2.1f)) * 5f) / 5f);
            }
        }

        // The captain says it, and her bosun says the end of it once more.
        private void Say(string words, string again)
        {
            if (ships.Count == 0) return;
            if (words != null) HeroSpeechBubbleVisualRules.Spawn(ships[0].Of(SeaPeople.Margo), words, 2.6f, .5f, voyage.Aloud);
            echo = (ships[0].Of(SeaPeople.Ditto), again);
            echoIn = words != null ? 1.9f : .5f;
        }

        // ---- how it ends ------------------------------------------------------------------------------------------------------------

        private void Turn(string words, string again)
        {
            if (does == Does.Hunts || does == Does.Warns && since > SailsIn) log.fleetDay = SeaSaveBridge.Day;
            does = Does.Leaves;
            since = 0f;
            voyage.Glance = null;
            foreach (var one in balls) Drop(one);
            balls.Clear();
            if (words == null) return;
            Say(words, again);
            SoundHost.Noise("fleet_off", .8f);
        }

        private void Part(float dt)
        {
            since += dt;
            bool gone = true;
            foreach (var ship in ships)
            {
                // Out of the light the way they came, and past the boat only at a distance.
                var off = ship.At - voyage.At;
                ship.Sail(new Vector2(Mathf.Sign(off.x), .12f * Mathf.Sign(off.y)) * Mathf.Min(8f, 1.5f + since * 3f), dt, voyage.NoNameThere);
                Apart(ship, voyage.At, KeepsOff, KeepsOffDeep);
                gone &= Mathf.Abs(off.x) > FromAfar || Mathf.Abs(off.y) > 26f;
            }
            if (gone || since > 14f) Disband();
        }

        private void Disband()
        {
            foreach (var ship in ships) if (ship) Destroy(ship.gameObject);
            ships.Clear();
            foreach (var one in balls) Drop(one);
            balls.Clear();
            does = Does.Away;
            waited = 0f;
            echo = null;
            voyage.Glance = null;
        }

        // Everything is white, somebody is very polite, and the day is over.
        private IEnumerator Catch()
        {
            does = Does.Caught;
            since = 0f;
            foreach (var one in balls) Drop(one);
            balls.Clear();
            white = 1f;
            SoundHost.Noise("fleet_hit");
            RodIn();
            voyage.Glance = null;
            voyage.Taken();
            voyage.Ship.Shake(1f);
            yield return new WaitForSeconds(1.5f);
            if (does != Does.Caught) yield break;             // another save was loaded meanwhile
            int times = log.fleetCaught++;
            SeaPeople.Say(times == 0 ? "fleet_caught" : "fleet_caught_" + (times - 1) % 4, null);
            while (PearlTalk.IsOpen) yield return null;       // however the talk ends, it ends at home
            if (does == Does.Caught) Home();
        }

        /// <summary>The line comes in at once; what was on the hook goes back into the bag.</summary>
        private static void RodIn()
        {
            if (FishingLakePlaySession.PutAway() is { Length: > 0 } bait && HeroInventorySystem.Instance)
                HeroInventorySystem.Instance.TryAddItem(NpcShopHeroBagSellBridge.ResolveActiveHeroId(), bait, 1);
        }

        private void Home()
        {
            log.fleetDay = SeaSaveBridge.Day;
            log.homeDue = true;
            log.Land();
            HeroInventorySaveBridge.CaptureAndSave();
            if (StaminaDepletionHandler.Instance) StaminaDepletionHandler.Instance.TakeHome(SeaWords.RowedHome);
            else SeaCrossing.Go(Map.LakeNavContext.LakeSceneName, SeaDock.Ashore);       // a scene that was opened by itself has no bed to go to
        }

        private void Whiten()
        {
            if (white <= 0f)
            {
                if (flash) flash.enabled = false;
                return;
            }
            if (!flash)
            {
                flash = PixelUi.Box(PixelUi.Overlay(transform, "Flash", 30900).transform, "White", Color.white);
                flash.raycastTarget = false;
                PixelUi.Stretch(flash.rectTransform);
            }
            flash.enabled = true;
            flash.color = new Color(1f, 1f, 1f, Mathf.Min(1f, white * 1.3f) * ReduceMotion.Light);
            white -= Mathf.Min(Time.unscaledDeltaTime, .05f) / .8f;
        }

        // ---- the wheel --------------------------------------------------------------------------------------------------------------

        // Wherever the hero is on deck, E is the wheel now, also with a line in the water.
        private void LateUpdate()
        {
            if (!voyage || !voyage.Ship) return;
            if (!spot) spot = SeaSpot.Put(voyage.transform, "TakeWheelNow", voyage.Ship.Stand(SeaBoat.WheelAt), SeaWords.TakeWheelNow, 40f, 80, () => (does is Does.Warns or Does.Hunts) && !voyage.Steering && !voyage.Telling && !FishingLakePlaySession.IsActive, voyage.TakeWheel);
            if (PlayerStats.Instance) spot.transform.position = PlayerStats.Instance.transform.position;       // the prompt hangs where one looks
            bool fishing = (does is Does.Warns or Does.Hunts) && FishingLakePlaySession.IsActive;
            // A new line is not cast while they are near.
            if (voyage.Fishing && voyage.Fishing.gameObject.activeSelf == (Near && !FishingLakePlaySession.IsActive)) voyage.Fishing.gameObject.SetActive(!voyage.Fishing.gameObject.activeSelf);
            voyage.Hud.Hunt(does == Does.Hunts && SeaNow.Free, Left, SeaFleetRules.Refuge(voyage.At), fishing && SeaNow.Free);
            if (fishing && SeaNow.Free && ShortcutKeys.Down(KeyCode.E)) ToTheWheel();
        }

        /// <summary>From wherever they stand and whatever they hold: hands on the wheel, and the bait is not lost.</summary>
        public void ToTheWheel()
        {
            RodIn();
            voyage.TakeWheel();
        }

        private void OnDestroy()
        {
            if (Live == this) Live = null;
        }
    }
}
