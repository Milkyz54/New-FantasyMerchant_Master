using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// The Maybe Tuesday as it is seen: hull, deck, sails, wheel, lamp, and Captain Wake asleep in his hammock. The same boat lies at the
    /// lake's pier and sails the open sea. Its own point is where the mast stands on the deck; the hero walks around that point.
    /// </summary>
    public sealed class SeaBoat : MonoBehaviour
    {
        private const float P = WorldArt.PixelsPerUnit;
        private const float TurnSeconds = .42f, FoamFps = 7f, SailFps = 6f, BreathFps = 1.6f;

        /// <summary>Where feet can go on the deck, for a boat that looks to the right.</summary>
        public const float SternX = -5.5f, BowX = 4.75f, NearY = -.95f, FarY = 1.35f;
        public static readonly Vector2 WheelAt = new(3.7f, -.12f), HelmAt = new(2.62f, -.22f), WakeAt = new(-3.2f, .80f), LampAt = new(-5.5f, .32f), GullAt = new(5.9f, 1.0f), BookAt = new(1.95f, 1.14f), GlassAt = new(.72f, 1.70f);

        private Transform sway;
        private SpriteRenderer deck, rig, side, foam, wake, wheel, lamp, gull, book;
        private readonly List<(Transform node, Vector2 at)> kept = new();
        private readonly List<(BoxCollider2D box, Vector2 at)> blocks = new();
        private int way = 1, goal = 1;
        private float turn = 1f, clock, spun, shake;

        /// <summary>The deck of a boat that lies at zero, as far as feet can go.</summary>
        public static Bounds DeckBounds(int way) => new(new Vector3((SternX + BowX) * .5f * way, (NearY + FarY) * .5f), new Vector3(BowX - SternX, FarY - NearY, 1f));

        /// <summary>The walls of the scene are built once and do not turn with the boat: they are as wide as the stern on both sides, and the bow closes its own end.</summary>
        public static Bounds Room => new(new Vector3(0f, (NearY + FarY) * .5f), new Vector3(-2f * SternX, FarY - NearY, 1f));

        /// <summary>1 when the bow is to the right, -1 to the left.</summary>
        public int Way => way;
        public bool Turning => turn < 1f;
        /// <summary>How wide the boat is seen while it comes about.</summary>
        public float Breadth { get; private set; } = 1f;
        public bool SailsSet { get; set; }
        public bool Running { get; set; }
        /// <summary>How much the water moves the boat: 0 at the pier, then 1 to 4.</summary>
        public float Sea { get; set; }
        /// <summary>The gull on the bow is somewhere else.</summary>
        public bool Deserted { get; set; }
        /// <summary>Turns of the wheel, in either direction.</summary>
        public float Wheel { get; set; }
        public Transform Captain => wake ? wake.transform : transform;
        public Transform WheelPost => wheel ? wheel.transform : transform;

        public static SeaBoat Build(Transform parent, Vector2 at, bool solid)
        {
            if (!WorldArt.Has("lb_deck_r")) return null;
            var boat = new GameObject("MaybeTuesday").AddComponent<SeaBoat>();
            boat.transform.SetParent(parent, false);
            boat.transform.localPosition = at;
            boat.Make(solid);
            return boat;
        }

        private void Make(bool solid)
        {
            sway = new GameObject("Sway").transform;
            sway.SetParent(transform, false);
            // Everything stands on its own line on the deck, so the hero passes behind the mast and in front of the hammock.
            deck = Part("Deck", new Vector2(0f, 34f / P));
            side = Part("Side", new Vector2(0f, -30f / P));
            foam = Part("Foam", new Vector2(0f, -32f / P));
            rig = Part("Rig", Vector2.zero);
            wheel = Part("Wheel", WheelAt);
            wake = Part("CaptainWake", WakeAt);
            lamp = Part("Lamp", LampAt);
            gull = Part("Interest", GullAt);
            book = Part("SeaBook", BookAt);
            book.sprite = WorldArt.Get("lb_book");
            var glass = Part("Spyglass", GlassAt);      // on the far rail, where nobody walks
            glass.sprite = WorldArt.Get("lb_glass");
            lamp.sprite = WorldArt.Get("lb_lamp");
            WorldGlow.On(lamp, "lb_lamp");
            kept.Add((wheel.transform, WheelAt));
            kept.Add((wake.transform, WakeAt));
            kept.Add((lamp.transform, LampAt));
            kept.Add((gull.transform, GullAt));
            kept.Add((book.transform, BookAt));
            kept.Add((glass.transform, GlassAt));
            if (solid)
            {
                Solid("MastBlock", new Vector2(0f, .38f), new Vector2(.36f, .16f));      // room for the widest hero between the mast and the rail
                Solid("WheelBlock", WheelAt + new Vector2(0f, .06f), new Vector2(.7f, .2f));
                Solid("HammockBlock", WakeAt + new Vector2(0f, .12f), new Vector2(4.3f, .3f));
                Solid("BookBlock", BookAt + new Vector2(0f, .06f), new Vector2(.7f, .2f));
                Solid("LampBlock", LampAt + new Vector2(0f, .05f), new Vector2(.3f, .2f));
                Solid("BowBlock", new Vector2(BowX + .55f, .2f), new Vector2(.9f, 3f));
            }
            Show();
        }

        private SpriteRenderer Part(string part, Vector2 at) => SeaArt.Put(sway, part, null, at, WorldArt.Standing);

        private void Solid(string part, Vector2 at, Vector2 size)
        {
            var node = new GameObject(part);
            node.transform.SetParent(transform, false);
            node.transform.localPosition = at;
            blocks.Add((WorldArt.Block(node, size, Vector2.zero), at));
        }

        /// <summary>Turns the boat about. At once when nobody is to see it.</summary>
        public void Face(int to, bool atOnce = false)
        {
            to = to < 0 ? -1 : 1;
            if (to != goal)
            {
                goal = to;
                turn = turn < 1f ? 1f - turn : 0f;
            }
            if (!atOnce) return;
            turn = 1f;
            way = goal;
            Breadth = 1f;
            Show();
        }

        /// <summary>A knock from the side.</summary>
        public void Shake(float strength) => shake = Mathf.Max(shake, strength);

        /// <summary>A point of the deck as seen now, with the boat about and the swell under it.</summary>
        public Vector2 Deck(Vector2 at) => transform.TransformPoint(sway.localPosition + sway.localRotation * new Vector3(at.x * way * Breadth, at.y));

        /// <summary>The same point with the boat lying still, which is where feet are; the picture rides the swell by itself.</summary>
        public Vector2 Stand(Vector2 at) => (Vector2)transform.position + new Vector2(at.x * way * Breadth, at.y);

        /// <summary>How far the swell has moved this point of the deck.</summary>
        public Vector2 Swell(Vector2 world)
        {
            Vector3 at = transform.InverseTransformPoint(world);
            return sway.localPosition + sway.localRotation * at - at;
        }

        private void LateUpdate()
        {
            float dt = Time.deltaTime;
            clock += dt;
            if (turn < 1f)
            {
                turn = Mathf.Min(1f, turn + dt / TurnSeconds);
                if (turn >= .5f) way = goal;
                Breadth = Mathf.Max(.12f, Mathf.Abs(Mathf.Cos(turn * Mathf.PI)));
                if (turn >= 1f) Breadth = 1f;
            }
            shake = Mathf.MoveTowards(shake, 0f, dt * .9f);
            float calm = UI.ReduceMotion.Rocking, heave = calm * Mathf.Lerp(.02f, .16f, Mathf.InverseLerp(0f, 4f, Sea)), roll = calm * Mathf.Lerp(0f, 2.6f, Mathf.InverseLerp(1f, 4f, Sea)) + UI.ReduceMotion.Shaking * shake * 5f;
            float slow = Mathf.Lerp(1.1f, 1.9f, Mathf.InverseLerp(1f, 4f, Sea));
            // Whole pixels, so the drawing stays sharp.
            sway.localPosition = new Vector3(0f, Mathf.Round(Mathf.Sin(clock * slow) * heave * P) / P, 0f);
            sway.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(clock * slow * .8f + .7f) * roll);
            Show();
        }

        private void Show()
        {
            string s = way > 0 ? "_r" : "_l";
            deck.sprite = WorldArt.Get("lb_deck" + s);
            side.sprite = WorldArt.Get("lb_side" + s);
            var cloth = Cloth(SailsSet, way);
            rig.sprite = cloth.Length == 0 ? null : cloth[(int)(clock * SailFps) % cloth.Length];
            foam.sprite = Frame((Running ? "lb_run" : "lb_foam") + s, clock * (Running ? FoamFps * 1.5f : FoamFps * .5f));
            wake.sprite = Frame("lb_wake", clock * BreathFps);
            wheel.sprite = Frame("lb_wheel", Mathf.Repeat(Wheel, 1f) * 4f);
            gull.sprite = Frame("gullstand", clock * .7f);
            gull.flipX = way < 0;
            gull.enabled = !Deserted;
            var wide = new Vector3(Breadth, 1f, 1f);
            sway.localScale = wide;
            foreach (var (node, at) in kept) node.localPosition = new Vector3(at.x * way, at.y);
            foreach (var (box, at) in blocks) if (box) box.transform.localPosition = new Vector3(at.x * way, at.y);
        }

        /// <summary>Her sails as they are set or furled: her own striped ones, or those Noland sewed from a Sunset Sailfish.</summary>
        internal static Sprite[] Cloth(bool set, int way)
        {
            string s = way > 0 ? "_r" : "_l";
            if (SeaSaveBridge.Now.sunSails && SeaArt.Frames((set ? "lb_sunsail" : "lb_sunrig") + s) is { Length: > 0 } evening) return evening;
            return WorldArt.Frames((set ? "lb_sail" : "lb_rig") + s);
        }

        private static Sprite Frame(string id, float at)
        {
            var frames = WorldArt.Frames(id);
            return frames.Length == 0 ? null : frames[(int)at % frames.Length];
        }

        /// <summary>Everything the boat is drawn with, for the pictures that fade in and out.</summary>
        public IEnumerable<SpriteRenderer> Pictures => new[] { deck, side, foam, rig, wheel, wake, lamp, gull, book };
    }
}
