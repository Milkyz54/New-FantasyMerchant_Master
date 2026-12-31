using System.Collections.Generic;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Pawprint
{
    /// <summary>
    /// The cats without a name. They walk, wash, sleep, chase a ball of yarn, look at the moon and come along for a while; nobody bumps into them, and none of
    /// them sits where a door or a task is. They are only there to be there, and can be stroked.
    /// </summary>
    public sealed class PawStrays : MonoBehaviour
    {
        public const int Looks = 18;
        public enum Doing { Walk, Wash, Sleep, Chase, Follow, Moon }

        /// <summary>How often each is chosen, out of a hundred, and for how many seconds.</summary>
        public static readonly (Doing What, int Weight, float From, float To)[] Ways =
        {
            (Doing.Walk, 35, 3f, 9f), (Doing.Wash, 20, 4f, 8f), (Doing.Sleep, 20, 10f, 20f), (Doing.Chase, 10, 3f, 6f), (Doing.Follow, 8, 8f, 12f), (Doing.Moon, 7, 5f, 10f),
        };

        public const float Pace = 2.25f;           // a tile and a half in a second, and a tile is a unit and a half

        private sealed class Stray
        {
            public int Look;
            public SpriteRenderer Picture, Yarn;
            public Sprite[] Front, Side, Back, Sit, Sleep, Wash;
            public SeaSpot Spot;
            public Vector2 At, To, Way;
            public Doing Now;
            public float Left, Beat, Glad;
        }

        private readonly List<Stray> all = new();
        private readonly System.Random dice = new();
        private int most;
        private float quiet = 3f;

        public int Count => all.FindAll(one => one.Picture.enabled).Count;

        /// <summary>By a number from 0 to 99, so that every way comes as often as it should.</summary>
        public static Doing Choose(int roll)
        {
            foreach (var one in Ways) if ((roll -= one.Weight) < 0) return one.What;
            return Doing.Walk;
        }

        private float Between(float a, float b) => a + (b - a) * (float)dice.NextDouble();

        /// <summary>A free place, away from doors, tasks and whoever has a name.</summary>
        public static bool Good(Vector2 at)
        {
            if (!PawGround.Open(at, .5f)) return false;
            foreach (var door in PawMap.Doors) if ((door.At + Vector2.down * .3f - at).sqrMagnitude < 2.2f) return false;
            foreach (var one in PawNeighbours.All) if ((one.At - at).sqrMagnitude < 1.8f) return false;
            foreach (var one in new[] { PawMap.HarborBell, PawMap.Boat, PawMap.NinthBell, PawMap.StampedDoor, PawMap.Yard, PawMap.Steps, PawMap.ShopCrate, PawMap.FishRack, PawMap.Tally }) if ((one - at).sqrMagnitude < 2.6f) return false;
            foreach (string who in PawPeople.All) for (int i = 0; i < 3; i++) if ((PawPeople.Place(who, i).At - at).sqrMagnitude < 2.2f) return false;
            return true;
        }

        private Vector2 Somewhere(Vector2 near, float from, float to)
        {
            for (int i = 0; i < 24; i++)
            {
                float turn = Between(0f, Mathf.PI * 2f);
                Vector2 at = near + new Vector2(Mathf.Cos(turn), Mathf.Sin(turn) * .7f) * Between(from, to);
                if (Good(at)) return at;
            }
            return near;
        }

        /// <summary>In winter the whole street moves up to the stove.</summary>
        private static Vector2 Home(int i) => SeaNow.Winter && PawHarbor.Live.Air < PawAir.Grey ? new Vector2(-18f, -20.6f) : Homes[i % Homes.Length];

        private static readonly Vector2[] Homes = { new(-22f, -8f), new(18f, -7f), new(12f, -24.4f), new(33f, -19.6f), new(-13f, 18.8f), new(-10f, -27.4f), new(6f, 27.4f), new(14f, 6.6f), new(-29f, 14.6f), new(-20f, -19.6f), new(24.4f, 6.4f), new(-8f, -6.2f) };

        private void Add()
        {
            int look = 0;
            for (int i = 0; i < 40; i++) if (!all.Exists(one => one.Look == (look = dice.Next(Looks)))) break;
            string id = "pc_s" + look;
            var stray = new Stray
            {
                Look = look, Front = PawArt.Frames(id), Side = PawArt.Frames(id + "_side"), Back = PawArt.Frames(id + "_back"), Sit = PawArt.Frames(id + "_sit"), Sleep = PawArt.Frames(id + "_sleep"), Wash = PawArt.Frames(id + "_groom"),
                At = Somewhere(Home(all.Count), 1f, 9f), Beat = Between(0f, 5f),
            };
            stray.Picture = PawArt.Put(transform, "Stray", PawArt.Get(id), stray.At, WorldArt.Standing);
            stray.Yarn = PawArt.Put(transform, "Yarn", PawArt.Get("pp_ball"), stray.At, WorldArt.Standing);
            stray.Yarn.enabled = false;
            stray.Spot = SeaSpot.Put(stray.Picture.transform, "Pet", Vector2.zero, PawWords.Pet, 1.25f, 6, () => stray.Picture.enabled && !PawHarbor.Live.Telling, () => Stroke(stray), .5f);
            all.Add(stray);
            Next(stray);
        }

        private void Next(Stray one, Doing? what = null)
        {
            one.Now = what ?? Choose(dice.Next(100));
            foreach (var way in Ways) if (way.What == one.Now) one.Left = Between(way.From, way.To);
            one.Yarn.enabled = false;
            one.To = one.At;
            if (one.Now is Doing.Walk or Doing.Chase)
            {
                one.To = Somewhere(one.At, 2f, one.Now == Doing.Chase ? 4f : 7f);
                if (!PawLand.Own.Way(one.At, one.To)) (one.Now, one.To, one.Left) = (Doing.Wash, one.At, 5f);
                else if (one.Now == Doing.Chase) (one.Yarn.enabled, one.Yarn.transform.localPosition) = (true, one.At + (one.To - one.At).normalized * .9f);
            }
        }

        private void Stroke(Stray one)
        {
            one.Glad = 1.8f;
            (one.Now, one.Left, one.To) = (Doing.Wash, 5f, one.At);
            Purr(one.Look, one.At);
        }

        /// <summary>One of them is stroked, in the street or in a house.</summary>
        public static void Purr(int look, Vector2 at)
        {
            SoundHost.Noise("paw_purr", .8f, 1f + (look % 5 - 2) * .06f);
            PawHarbor.Live.Hud.Sound(PawWords.Told("pet_" + UnityEngine.Random.Range(1, 7)), 2.6f);
            PawHarbor.Live.Heart(at + Vector2.up * 1.5f);
        }

        /// <summary>Out of sight while something is told, so that nobody walks through the picture.</summary>
        public bool Hidden { get; set; }

        private void Update()
        {
            var town = PawHarbor.Live;
            if (!town) return;
            most = PawRules.Strays(SeaNow.Hour, town.Air);
            while (all.Count < most) Add();
            float dt = PawHarbor.Step;
            var hero = PlayerStats.Instance;
            Vector2 feet = hero ? (Vector2)hero.transform.position + WorldBodies.HeroFeet : Vector2.one * 999f;
            for (int i = 0; i < all.Count; i++)
            {
                var one = all[i];
                // Whoever is too many goes home when nobody is looking.
                bool on = !Hidden && (i < most || (one.At - feet).sqrMagnitude < 260f && one.Picture.enabled);
                if (one.Picture.enabled != on) one.Picture.enabled = on;
                if (!on) { one.Yarn.enabled = false; continue; }
                Move(one, dt, feet);
                Paint(one);
            }
            if ((quiet -= dt) <= 0f && !town.Telling) Mischief(feet);
        }

        /// <summary>Now and then one of them has something to say, and now and then something falls over. Whoever sleeps is quiet.</summary>
        private void Mischief(Vector2 feet)
        {
            quiet = Between(4f, 10f);
            var near = all.FindAll(one => one.Picture.enabled && one.Now != Doing.Sleep && (one.At - feet).sqrMagnitude < 90f);
            if (near.Count == 0) return;
            var who = near[dice.Next(near.Count)];
            float voice = 1f + (who.Look % 5 - 2) * .05f;
            int roll = dice.Next(100);
            SoundHost.NoiseAt(who.Now == Doing.Chase || roll < 30 ? "paw_mrrp" : roll < 84 ? "paw_mew" + who.Look % 4 : roll < 94 ? "paw_giggle" : "paw_tumble", who.At, .8f, voice);
            if (who.Now is Doing.Wash or Doing.Moon) who.Glad = Mathf.Max(who.Glad, 1.8f);
        }

        private void Move(Stray one, float dt, Vector2 feet)
        {
            one.Beat += dt;
            one.Glad -= dt;
            one.Left -= dt;
            one.Way = Vector2.zero;
            if (one.Now == Doing.Follow)
            {
                Vector2 to = feet - one.At;
                if (to.magnitude > 12f) one.Left = 0f;
                else if (to.magnitude > 1.7f) Go(one, one.At + to.normalized, Pace * 1.25f, dt);
            }
            else if ((one.To - one.At).sqrMagnitude > .01f)
            {
                Go(one, one.To, one.Now == Doing.Chase ? Pace * 1.6f : Pace, dt);
                if (one.Now == Doing.Chase) one.Yarn.transform.localPosition = Vector2.MoveTowards(one.Yarn.transform.localPosition, one.To, Pace * 1.7f * dt);
                if ((one.To - one.At).sqrMagnitude > .01f) one.Left = Mathf.Max(one.Left, .4f);
            }
            if (one.Left <= 0f) Next(one);
        }

        private static void Go(Stray one, Vector2 to, float pace, float dt)
        {
            Vector2 next = Vector2.MoveTowards(one.At, to, pace * dt);
            if (!PawGround.Open(next, .15f)) { (one.To, one.Left) = (one.At, 0f); return; }
            one.Way = next - one.At;
            one.At = next;
        }

        private static Sprite Of(Sprite[] all, float beat) => all.Length > 0 ? all[(int)Mathf.Repeat(beat, all.Length) % all.Length] : null;

        private static void Paint(Stray one)
        {
            Sprite now;
            if (one.Way.sqrMagnitude > 1e-7f)
            {
                bool along = Mathf.Abs(one.Way.x) > Mathf.Abs(one.Way.y) * .8f;
                now = along ? Of(one.Side, one.Beat * 8f) : one.Way.y > 0f ? Of(one.Back, one.Beat * 7f) : Of(one.Front, one.Beat * 7f);
                if (along) one.Picture.flipX = one.Way.x < 0f;
            }
            else now = one.Now switch { Doing.Sleep => Of(one.Sleep, one.Beat * .7f), Doing.Wash => Of(one.Wash, one.Beat * 3f), Doing.Moon => one.Back.Length > 0 ? one.Back[0] : null, _ => Of(one.Sit, one.Beat * .6f) };
            if (now) one.Picture.sprite = now;
            one.Picture.transform.localPosition = one.At + Vector2.up * (one.Glad > 1.4f ? Mathf.Sin((1.8f - one.Glad) / .4f * Mathf.PI) * .2f : 0f);
        }
    }
}
