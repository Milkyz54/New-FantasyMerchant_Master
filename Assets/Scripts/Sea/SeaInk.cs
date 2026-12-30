using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Fishing;
using FantasyMerchant.Inventory;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// Samut and his dragon-horse Ink. On one boat day in five small bells come over the water, he gallops once round the boat and stays at the rail for a
    /// while. He runs on water only: where land is in his way he dives, for he is half a fish. His hooves leave marks of ink that do not go away.
    /// </summary>
    [DefaultExecutionOrder(515)]    // after the voyage has moved the boat
    public sealed class SeaInk : MonoBehaviour
    {
        private enum Does { Away, Bells, Comes, Rounds, Stays, Goes, Dives }

        /// <summary>His way round the boat: half as wide and half as deep as that, round a point a little below the mast. Everything on it is counted from the boat.</summary>
        private static readonly Vector2 Ring = new(10f, 4.9f), Middle = new(0f, -.4f);
        private const float Far = 4f, Gallop = 11.5f, Trot = 6.5f, Stride = 1.25f, StaysFor = 100f, BellsFor = 2.6f, WaitsForGap = 18f, UnderFor = .7f;
        private const int OnWater = 3, Prints = 240;

        /// <summary>Where he stands, in turns of his ring for a boat that looks to the right, and from where on deck one talks to him there: at the near rail, else behind the stern, before the bow, or beyond the boat.</summary>
        private static readonly (float Turn, Vector2 Deck)[] Places =
        {
            (-116f * Mathf.Deg2Rad, new Vector2(-.95f, -.62f)), (180f * Mathf.Deg2Rad, new Vector2(-4.5f, -.45f)), (0f, new Vector2(3.9f, -.75f)), (100f * Mathf.Deg2Rad, new Vector2(.5f, 1.05f)),
        };

        public static SeaInk Live { get; private set; }

        /// <summary>He comes as soon as there is room, whatever the day's dice say. For tests, for pictures and for the menu that tries things out.</summary>
        public static bool Called { get; set; }

        private SeaVoyage voyage;
        private SpriteRenderer body;
        private Transform head;
        private SeaSpot spot, again;
        private readonly Queue<SpriteRenderer> prints = new();
        private Does does, then;
        private Vector2 trod;
        private float waited, look, since, turn, far, gone, lap, stayed, gap, walked, beat, moodFor, sneeze, blink, still, under, parting, silent;
        private int side = 1, foot, talk;
        private string mood = "";
        private bool greeted, blessed, busy, dirty;

        /// <summary>He is on his way or here; nobody else comes by meanwhile.</summary>
        public bool Present => does != Does.Away;
        /// <summary>He stands beside the boat and may be talked to.</summary>
        public bool Beside => does == Does.Stays;
        public bool Busy => busy;
        /// <summary>How many times he has gone all the way round the boat.</summary>
        public int Rounds { get; private set; }
        /// <summary>Where he is, from the middle of the sea.</summary>
        public Vector2 At => voyage ? voyage.At + On(turn, far) : default;
        public bool Seen => body && body.enabled;
        public int Marks => prints.Count;
        public SeaSpot Spot => spot;

        private void Awake() => Live = this;

        private void Start()
        {
            voyage = SeaVoyage.Live;
            talk = SeaSaveBridge.Day;
        }

        private static int Carbon => City.CityScoreManager.Instance ? City.CityScoreManager.Instance.GetLastNetCarbon() : 0;

        private static Vector2 On(float turn, float far = 1f) => Middle + new Vector2(Mathf.Cos(turn) * Ring.x, Mathf.Sin(turn) * Ring.y) * far;

        /// <summary>How many units he runs for one radian of the ring here.</summary>
        private static float Along(float turn) => new Vector2(Mathf.Sin(turn) * Ring.x, Mathf.Cos(turn) * Ring.y).magnitude;

        /// <summary>Whether four hooves have water under them there.</summary>
        private bool Water(Vector2 off) => SeaShores.Open(voyage.At + off, 1.9f, .8f, voyage.NoNameThere);

        private void Update()
        {
            if (!voyage || !voyage.Ship) return;
            float dt = Time.deltaTime;
            if (does == Does.Away)
            {
                if (dt > 0f) Wait(dt);
                return;
            }
            if (dt > 0f) Go(dt);
            if (does != Does.Away) Draw(dt > 0f ? dt : Mathf.Min(Time.unscaledDeltaTime, .05f));
        }

        // ---- when he comes ----------------------------------------------------------------------------------------------------------

        private void Wait(float dt)
        {
            if (voyage.Telling || voyage.Fleet && voyage.Fleet.Present) return;
            waited += dt;
            if (Time.time < look) return;
            look = Time.time + .5f;
            var log = SeaSaveBridge.Now;
            int day = SeaSaveBridge.Day;
            float hour = SeaNow.Hour;
            if (!Called)
            {
                if (!log.InkIsDue(day) || hour < SeaRules.InkFrom || hour >= SeaRules.InkUntil) return;
                if (waited < SeaRules.InkAfter(log.seed, day) && !(hour > SeaRules.InkUntil - .7f && waited > 15f)) return;
            }
            if (!SeaNow.Free || !Plan()) return;
            Called = false;
            does = Does.Bells;
            (since, gap, stayed) = (0f, 0f, 0f);
            (greeted, blessed) = (false, false);
            SoundHost.Noise("hoof_far", .8f);
            SeaTalk.Caption("", SeaWords.Bells, 2.2f);
        }

        /// <summary>Which way he comes, and whether there is room for a lap. False when he could not stand beside the boat at all.</summary>
        private bool Plan()
        {
            if (Goal() is not { } goal) return false;
            far = Far;
            lap = 0f;
            then = Does.Comes;
            bool round = true;
            for (int i = 0; i < 48 && round; i++) round = Water(On(i * Mathf.PI / 24f));
            // From the side, where one sees him coming; else from wherever the water is open; else he comes up from below.
            float[] ways = { 192f, -12f, 168f, 12f, 205f, -25f, 225f, -45f, 150f, 30f, 250f, -70f, 270f, 90f };
            int first = Random.Range(0, 2);
            for (int i = 0; i < ways.Length; i++)
            {
                float way = ways[i ^ first] * Mathf.Deg2Rad;
                bool open = true;
                for (float k = 1f; k <= Far && open; k += .05f) open = Water(On(way, k));
                if (!open) continue;
                float reach = Turned(way, goal);
                if (!round && !Walks(way, goal)) continue;
                turn = way;
                // Once round, past the near side first, and on to where he will stand.
                lap = round ? reach + (reach >= 0f ? 1f : -1f) * Mathf.PI * 2f : reach;
                return true;
            }
            turn = goal;
            then = Does.Stays;
            return true;
        }

        /// <summary>The short way from one place of the ring to another, in radians.</summary>
        private static float Turned(float from, float to) => Mathf.DeltaAngle(from * Mathf.Rad2Deg, to * Mathf.Rad2Deg) * Mathf.Deg2Rad;

        private bool Walks(float from, float to)
        {
            float way = Turned(from, to);
            for (int i = 0; i <= 12; i++) if (!Water(On(from + way * i / 12f))) return false;
            return true;
        }

        private int place;

        /// <summary>Where he may stand now, the near rail before all others.</summary>
        private float? Goal()
        {
            for (int i = 0; i < Places.Length; i++)
            {
                float there = voyage.Ship.Way > 0 ? Places[i].Turn : Mathf.PI - Places[i].Turn;
                if (!Water(On(there))) continue;
                place = i;
                return there;
            }
            return null;
        }

        // ---- what he does -----------------------------------------------------------------------------------------------------------

        private void Go(float dt)
        {
            since += dt;
            switch (does)
            {
                case Does.Bells: Jingle(dt); break;
                case Does.Comes:
                    far -= Gallop * dt / Mathf.Max(1f, On(turn).magnitude);
                    if (far > 1f)
                    {
                        if (!Water(On(turn, far))) Dive(Does.Stays);       // the boat has sailed on, and now land lies on his way
                        break;
                    }
                    far = 1f;
                    does = Does.Rounds;
                    gone = 0f;
                    break;
                case Does.Rounds:
                    float step = Mathf.Min(Gallop * dt / Along(turn), Mathf.Abs(lap));
                    turn += Mathf.Sign(lap) * step;
                    lap -= Mathf.Sign(lap) * step;
                    gone += step;
                    if (!Water(On(turn))) Dive(Does.Stays);
                    else if (Mathf.Abs(lap) < 1e-4f) Arrive();
                    break;
                case Does.Stays: Stay(dt); break;
                case Does.Goes:
                    far += Gallop * dt / Mathf.Max(1f, On(turn).magnitude);
                    if (far >= Far) Gone();
                    else if (!Water(On(turn, far))) Dive(Does.Away);
                    break;
                case Does.Dives:
                    under += dt;
                    if (under < UnderFor) break;
                    if (then == Does.Away) { Gone(); break; }
                    if (Goal() is { } up) turn = up;
                    far = 1f;
                    Splash(On(turn));
                    Arrive();
                    break;
            }
        }

        // The bells are heard before he is seen. The first time he comes is told in pictures, in the next gap between two casts; whoever never lays the rod down gets him without.
        private void Jingle(float dt)
        {
            if (since < BellsFor) return;
            bool first = !SeaSaveBridge.Now.inkMet;
            if (first && since < BellsFor + WaitsForGap)
            {
                gap = SeaNow.Free && !FishingLakePlaySession.IsActive && !voyage.Spinning && !SeaSunset.IsOpen ? gap + dt : 0f;
                if (gap < .8f) return;
                busy = true;
                if (Goal() is { } goal) turn = goal;
                far = 1f;
                Arrive(false);
                Rounds++;
                PearlStage.Show(SeaTales.Ink, Talk);
                return;
            }
            does = then == Does.Stays ? Does.Dives : then;
            if (does != Does.Dives) return;
            under = 0f;
            Splash(On(turn));
        }

        private void Arrive(bool hails = true)
        {
            does = Does.Stays;
            if (gone > Mathf.PI * 1.9f) Rounds++;
            gone = stayed = parting = 0f;
            side = voyage.Ship.Way;
            trod = At;
            dirty = Carbon > 100;
            sneeze = 2.2f;
            if (hails) HeroSpeechBubbleVisualRules.Spawn(head ? head : transform, SeaWords.SamutHail, 4f, 0f, voyage.Aloud);
        }

        private void Stay(float dt)
        {
            if (Goal() is not { } goal) { Dive(Does.Away); return; }
            float way = Turned(turn, goal);
            if (Mathf.Abs(way) > .01f)
            {
                float step = Mathf.Min((Trot + voyage.Way.magnitude) * dt / Along(turn), Mathf.Abs(way));
                float next = turn + Mathf.Sign(way) * step;
                if (Water(On(next))) turn = next;
                else { Dive(Does.Stays); return; }
            }
            else if (!Water(On(turn))) { Dive(Does.Stays); return; }
            if (busy)
            {
                // Whatever has ended the talk before its last word: he does not wait for it for ever.
                silent = SeaNow.Free ? silent + dt : 0f;
                if (silent > 1f) Enough();
                return;
            }
            voyage.Glance = At + Vector2.up * 1.9f;         // a little lower than usual: all four hooves are to be seen
            if (parting > 0f)
            {
                parting -= dt;
                if (parting <= 0f) Leave();
                return;
            }
            stayed += dt;
            if (dirty && (sneeze -= dt) <= 0f)
            {
                sneeze = 5f + 3f * Random.value;
                Look("sneeze", .5f);
                SoundHost.NoiseAt("ink_sneeze", On(turn), .8f);
            }
            if (stayed > (blessed ? 3.2f : StaysFor) || voyage.Leaving || SeaNow.Hour >= SeaRules.InkUntil + 2f) Bow();
        }

        /// <summary>A word first.</summary>
        private void Bow()
        {
            parting = 2.4f;
            SeaSaveBridge.Now.inkDay = SeaSaveBridge.Day;
            HeroSpeechBubbleVisualRules.Spawn(head ? head : transform, SeaWords.InkGoes, 3f, 0f, voyage.Aloud);
            SoundHost.NoiseAt("ink_call", On(turn), .7f);
        }

        /// <summary>Off he goes, straight out over open water, or down.</summary>
        private void Leave()
        {
            voyage.Glance = null;
            for (int i = 0; i < 9; i++)
            {
                float way = turn + (i + 1) / 2 * (i % 2 == 0 ? 1f : -1f) * .16f;
                bool open = true;
                for (float k = 1f; k <= Far && open; k += .05f) open = Water(On(way, k));
                if (!open) continue;
                turn = way;
                does = Does.Goes;
                return;
            }
            Dive(Does.Away);
        }

        private void Dive(Does after)
        {
            Splash(On(turn, far));
            does = Does.Dives;
            then = after;
            under = 0f;
        }

        private void Gone()
        {
            does = Does.Away;
            waited = 0f;
            voyage.Glance = null;
            if (body) body.enabled = false;
            SeaSaveBridge.Now.inkDay = SeaSaveBridge.Day;
        }

        // ---- the talk ---------------------------------------------------------------------------------------------------------------

        private bool Reachable => does == Does.Stays && !busy && !blessed && parting <= 0f && !voyage.Steering && !voyage.Telling && !FishingLakePlaySession.IsActive;

        /// <summary>Good day, and then the card.</summary>
        public void Talk()
        {
            if (does != Does.Stays) return;
            busy = true;
            HeroSpeechBubbleSingleActiveGuardRules.ClearActive();
            var log = SeaSaveBridge.Now;
            string hello = greeted ? null : !log.inkMet ? "ink_first" : dirty ? "ink_sneeze" : "ink_again_" + talk % 3;
            greeted = log.inkMet = true;
            Watch(true);
            if (hello == null) Ask();
            else SeaPeople.Say(hello, Ask);
        }

        private void Ask() => SeaBoardingPanel.AskInk(PearlMarket.Count(SeaFavour.Shell), Give, () => SeaPeople.Say("ink_talk_" + talk++ % 5, () =>
        {
            Look("sad", 3.4f);
            SoundHost.NoiseAt("ink_sigh", On(turn), .9f);
            SeaTalk.Caption("", SeaWords.InkSighs, 2.4f);
            Enough();
        }));

        private void Give()
        {
            var bag = HeroInventorySystem.Instance;
            if (!bag || !bag.TryRemoveItem(NpcShopHeroBagSellBridge.ResolveActiveHeroId(), SeaFavour.Shell, SeaFavour.Shells))
            {
                Enough();
                return;
            }
            var log = SeaSaveBridge.Now;
            bool first = !log.inkShells;
            log.inkShells = true;
            log.Bless(SeaSaveBridge.Day);
            HeroInventorySaveBridge.CaptureAndSave();
            Look("munch", 60f);
            SoundHost.Noise("ink_munch", .9f);
            SeaPeople.Say(first ? "ink_deal" : "ink_deal_again", () =>
            {
                Look("glad", 4f);
                SoundHost.Noise("ink_call", .8f);
                blessed = true;
                stayed = 0f;
                Enough();
            });
        }

        private void Enough()
        {
            busy = false;
            silent = 0f;
            Watch(false);
        }

        // The box lies over the lower part of the picture while they talk, so the view goes down until he stands above it.
        private void Watch(bool on) => voyage.Glance = on ? At + Vector2.down * (place == 3 ? 1f : 5.2f) : null;

        private void Look(string how, float seconds) => (mood, moodFor) = (how, seconds);

        // ---- how he is seen ---------------------------------------------------------------------------------------------------------

        private void Raise()
        {
            body = SeaArt.Put(voyage.transform, "Ink", SeaArt.Get("ink_r"), On(turn, far), WorldArt.Standing);
            head = new GameObject("Samut").transform;
            head.SetParent(body.transform, false);
            // The first word with them is worth more than the captain's; after that he has his place back.
            spot = SeaSpot.Put(voyage.transform, "TalkToSamut", Vector2.zero, SeaWords.TalkSamut, 3.4f, 29, () => Reachable && !greeted, Talk);
            again = SeaSpot.Put(voyage.transform, "TalkToSamutAgain", Vector2.zero, SeaWords.TalkSamut, 2.2f, 26, () => Reachable && greeted, Talk);
        }

        private void Draw(float dt)
        {
            if (!body) Raise();
            body.enabled = does is Does.Comes or Does.Rounds or Does.Stays or Does.Goes;
            if (!body.enabled)
            {
                trod = At;
                return;
            }
            Vector2 off = On(turn, far), now = At, step = now - trod;
            trod = now;
            float speed = Time.deltaTime > 0f ? step.magnitude / Time.deltaTime : 0f;
            if (speed > .6f && Mathf.Abs(step.x) > .35f * step.magnitude) side = step.x > 0f ? 1 : -1;
            else if (speed <= .6f && does == Does.Stays) side = voyage.Ship.Way;
            still = speed > .6f ? 0f : still + dt;
            bool runs = still < .15f && does != Does.Stays || speed > .6f;
            string s = side > 0 ? "ink_r" : "ink_l";
            moodFor -= dt;
            if (moodFor <= 0f) mood = "";
            if (runs)
            {
                beat += dt * Mathf.Clamp(speed * 1.45f, 6f, 17f);
                var frames = SeaArt.Frames(s + "_run");
                body.sprite = frames[(int)beat % frames.Length];
                Trod(off, step.magnitude, speed);
            }
            else if (mood.Length > 0)
            {
                // He eats with his whole head.
                bool up = mood == "munch" && Mathf.Repeat(Time.unscaledTime * 3.2f, 1f) < .45f;
                body.sprite = SeaArt.Get(up ? s + "_glad" : s + "_" + mood);
            }
            else
            {
                beat += dt * 5.5f;
                blink -= dt;
                if (blink < -.14f) blink = 2.4f + 2f * Random.value;
                var frames = SeaArt.Frames(s);
                body.sprite = blink < 0f ? SeaArt.Get(s + "_calm") : frames[(int)beat % frames.Length];
            }
            float bob = runs ? 0f : Mathf.Round(Mathf.Sin(Time.time * 1.7f) * 1.4f) / WorldArt.PixelsPerUnit;
            body.transform.localPosition = off + Vector2.up * bob;
            head.localPosition = new Vector3(-4.4f * side, 3.4f);       // beside Samut, where no prompt of the deck lies over the words
            Vector2 deck = voyage.Ship.Stand(Places[place].Deck);
            spot.transform.localPosition = again.transform.localPosition = deck;
        }

        // At every stride a bell, a little foam, and a mark that stays.
        private void Trod(Vector2 off, float way, float speed)
        {
            walked += way;
            if (walked < Stride) return;
            walked %= Stride;
            foot++;
            float pan = Mathf.Clamp(off.x / 16f, -.8f, .8f), near = Mathf.Lerp(1f, .25f, Mathf.InverseLerp(9f, 34f, off.magnitude));
            SoundHost.Noise("hoof_bell", near * (speed > 8f ? .75f : .45f), .94f + .04f * (foot % 4), pan);
            var mark = prints.Count >= Prints ? prints.Dequeue() : SeaArt.Put(voyage.Map, "InkPrint", null, Vector2.zero, OnWater);
            mark.sprite = SeaArt.Get("ink_print-" + foot % 2);
            mark.transform.localPosition = voyage.At + off + new Vector2(foot % 2 * .7f - .35f - side * .4f, foot % 2 * .34f - .12f);
            prints.Enqueue(mark);
            if (foot % 2 == 0 && speed > 7f) Crown(off + new Vector2(side * 1.4f, .1f), false);
        }

        private void Splash(Vector2 off)
        {
            SoundHost.NoiseAt("splash", off, .9f, .8f);
            for (int i = -1; i <= 1; i++) Crown(off + new Vector2(i * 1.3f, i == 0 ? -.15f : .1f), true);
        }

        private void Crown(Vector2 off, bool large) => voyage.Life.Crown(voyage.At + off, large ? 2f : 1f);

        private void OnDestroy()
        {
            if (Live == this) Live = null;
        }
    }
}
