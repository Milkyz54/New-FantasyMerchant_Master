using System;
using System.Collections.Generic;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.Rendering;

namespace FantasyMerchant.Plumhollow
{
    /// <summary>
    /// The merchants who row their goods along the river. Everybody has a stretch of their own, keeps to the right, waits behind a slower one, rests at the
    /// end and rows back. They go under the bridges, and whoever stands on the bank can call them.
    /// </summary>
    public sealed class PlumBoats : MonoBehaviour
    {
        private const float Pace = 1.15f, Right = 1.05f, Bow = 7.4f, Call = 4.4f;

        /// <summary>What a boat carries, who rows it, its stretch of the river, and where on it the day begins.</summary>
        public static readonly (string Cargo, string Rower, float From, float To, float Start)[] Fleet =
        {
            ("fruit", "c8", 140f, 209f, 182f), ("lantern", "peng", 150f, 209f, 202f), ("dumpling", "c4", 121f, 178f, 146f), ("silk", "c3", 46f, 131f, 78f), ("jars", "c13", 44f, 74f, 60f), ("spice", "c5", 44f, 82f, 49f),
        };

        private static readonly float Across = PlumMap.RiverHalf.x - PlumMap.RiverCorner, Up = PlumMap.RiverHalf.y - PlumMap.RiverCorner, Bend = PlumMap.RiverCorner * Mathf.PI * .5f;

        /// <summary>Once round the market.</summary>
        public static readonly float Length = 4f * (Across + Up + Bend);

        /// <summary>The middle of the river, so many units from the south bridge on: first east, then north. Where one is, and where the river goes there.</summary>
        public static (Vector2 At, Vector2 Way) Line(float s)
        {
            s = Mathf.Repeat(s, Length);
            float angle = 0f;
            Vector2 at = new(0f, -PlumMap.RiverHalf.y);
            for (int side = 0; side < 5; side++)
            {
                Vector2 way = new(Mathf.Round(Mathf.Cos(angle)), Mathf.Round(Mathf.Sin(angle)));
                float far = side is 0 or 4 ? Across : side == 2 ? Across * 2f : Up * 2f;
                if (s <= far || side == 4) return (PlumMap.River + at + way * s, way);
                (at, s) = (at + way * far, s - far);
                Vector2 left = new(-way.y, way.x), middle = at + left * PlumMap.RiverCorner;
                if (s <= Bend)
                {
                    float turned = s / PlumMap.RiverCorner;
                    Vector2 out_ = -left * Mathf.Cos(turned) + way * Mathf.Sin(turned);
                    return (PlumMap.River + middle + out_ * PlumMap.RiverCorner, new Vector2(-out_.y, out_.x));
                }
                (at, s, angle) = (middle + way * PlumMap.RiverCorner, s - Bend, angle + Mathf.PI * .5f);
            }
            return (PlumMap.River + at, Vector2.right);
        }

        /// <summary>Under a bridge, or so near that the picture reaches under it.</summary>
        public static bool Beneath(Vector2 at) => at.y > 5f && Mathf.Abs(at.x) < 6.9f || at.y < -20f && Mathf.Abs(at.x) < 6.5f || Mathf.Abs(at.x) > 28f && at.y > -14.5f && at.y < 3.2f;

        public sealed class Boat
        {
            public string Cargo;
            public float From, To, At, Side, Speed, Rest, Beat;
            public int Way = 1;
            public bool Long;
            public Transform Node;
            public SortingGroup Group;
            public SpriteRenderer Hull, Man, Oar, Wake, Lamp;
            public SeaSpot Spot;
            public Vector2 Place => Node.localPosition;
        }

        private readonly List<Boat> all = new();
        public IReadOnlyList<Boat> All => all;

        /// <summary>What happens when somebody on the bank calls a boat.</summary>
        public Action<Boat> Hailed { get; set; }
        public Func<bool> May { get; set; }

        private void Start()
        {
            foreach (var (cargo, rower, from, to, start) in Fleet)
            {
                var boat = new Boat { Cargo = cargo, From = from, To = to, At = start, Beat = start, Node = new GameObject("Boat_" + cargo).transform };
                boat.Node.SetParent(transform, false);
                var body = new GameObject("Body").transform;
                body.SetParent(boat.Node, false);
                boat.Group = body.gameObject.AddComponent<SortingGroup>();
                boat.Wake = PlumArt.Put(body, "Wake", PlumArt.Get("b_wake"), Vector2.zero, 0);
                boat.Hull = PlumArt.Put(body, "Hull", null, Vector2.zero, 1);
                boat.Oar = PlumArt.Put(body, "Oar", PlumArt.Get("b_oar"), Vector2.zero, 2);
                boat.Man = PlumArt.Put(body, "Rower", PlumArt.Get("hf_" + rower), Vector2.zero, 3);
                boat.Lamp = PlumArt.Put(boat.Node, "Lamp", null, Vector2.zero, WorldArt.Standing);
                boat.Way = start - from > (to - from) * .5f ? -1 : 1;
                boat.Side = boat.Way * Right;
                boat.Spot = SeaSpot.Put(boat.Node, "Hail", Vector2.zero, PlumWords.Hail(cargo), Call, 14, () => (May == null || May()) && !Beneath(boat.Place), () => Hailed?.Invoke(boat), 1.4f);
                Paint(boat, true);
                all.Add(boat);
            }
        }

        private void Update()
        {
            float dt = PlumTown.Step;
            if (dt <= 0f || Time.timeScale <= 0f) return;
            foreach (var boat in all)
            {
                boat.Beat += dt;
                Row(boat, dt);
                Paint(boat, false);
            }
        }

        private void Row(Boat boat, float dt)
        {
            float left = boat.Way > 0 ? boat.To - boat.At : boat.At - boat.From, wanted = 0f;
            if (boat.Rest > 0f)
            {
                boat.Rest -= dt;
                if (boat.Rest <= 0f && left < .05f) boat.Way = -boat.Way;
            }
            else if (left < .05f) boat.Rest = 5f + boat.Beat % 4f;
            else if (!Behind(boat)) wanted = Mathf.Min(Pace, .25f + left * .5f);
            boat.Speed = Mathf.MoveTowards(boat.Speed, wanted, dt * .9f);
            boat.At = Mathf.Clamp(boat.At + boat.Way * boat.Speed * dt, boat.From, boat.To);
            // The dragon barge of the governor lies along the north bank: before it everybody keeps to the other side.
            float side = boat.At is > 86f and < 119f ? -Right : boat.Way * Right;
            boat.Side = Mathf.MoveTowards(boat.Side, side, dt * .42f);
        }

        // Somebody who goes the same way is right in front.
        private bool Behind(Boat boat)
        {
            foreach (var other in all)
            {
                if (other == boat || other.Way != boat.Way) continue;
                float ahead = Mathf.Repeat((other.At - boat.At) * boat.Way + Length * .5f, Length) - Length * .5f;
                if (ahead > 0f && ahead < Bow) return true;
            }
            return false;
        }

        private static void Paint(Boat boat, bool first)
        {
            var (at, way) = Line(boat.At);
            way *= boat.Way;
            at += new Vector2(way.y, -way.x) * (boat.Side * boat.Way);
            float bob = Mathf.Round(Mathf.Sin(boat.Beat * 1.5f) * 1.3f) / WorldArt.PixelsPerUnit;
            boat.Node.localPosition = new Vector3(Mathf.Round(at.x * WorldArt.PixelsPerUnit) / WorldArt.PixelsPerUnit, Mathf.Round(at.y * WorldArt.PixelsPerUnit) / WorldArt.PixelsPerUnit);
            bool along = Mathf.Abs(way.y) > .64f, turned = !along && way.x < 0f;
            if (first || along != boat.Long || turned != boat.Hull.flipX)
            {
                boat.Long = along;
                string art = "b_" + boat.Cargo + (along ? "_long" : "");
                boat.Hull.sprite = PlumArt.Get(art);
                boat.Hull.flipX = boat.Lamp.flipX = boat.Wake.flipX = turned;
                // Whoever rows stands at the stern; along the river that is, seen from here, always the far end.
                boat.Man.flipX = turned;
                boat.Oar.flipX = turned;
                float to = turned ? -1f : 1f;
                boat.Man.transform.localPosition = along ? new Vector2(0f, 1.35f) : new Vector2(-2.3f * to, .62f);
                boat.Oar.transform.localPosition = along ? new Vector2(-.1f, 2f) : new Vector2(-1.95f * to, 1.42f);
                WorldGlow.With(boat.Lamp, PlumArt.Lamps(art));
            }
            var body = boat.Group.transform;
            body.localPosition = new Vector3(0f, bob);
            boat.Lamp.transform.localPosition = body.localPosition;
            boat.Group.sortingOrder = Beneath(at) ? PlumBuild.Under : WorldArt.Standing;
            var oars = PlumArt.Frames("b_oar");
            var wakes = PlumArt.Frames("b_wake");
            if (oars.Length > 0) boat.Oar.sprite = oars[boat.Speed > .1f ? (int)(boat.Beat * 3.4f) % oars.Length : 0];
            if (wakes.Length > 0) boat.Wake.sprite = wakes[(int)(boat.Beat * 5f) % wakes.Length];
            boat.Wake.enabled = !boat.Long && boat.Speed > .15f;
            boat.Wake.color = new Color(1f, 1f, 1f, Mathf.Clamp01(boat.Speed / Pace) * .8f);
        }

        /// <summary>A boat that somebody talks to lies still.</summary>
        public static void Hold(Boat boat, float seconds)
        {
            boat.Rest = Mathf.Max(boat.Rest, seconds);
            boat.Speed = 0f;
        }

        /// <summary>How far a boat pushes aside what floats here.</summary>
        public Vector2 Push(Vector2 at)
        {
            Vector2 push = Vector2.zero;
            foreach (var boat in all)
            {
                Vector2 off = at - boat.Place;
                float room = boat.Long ? 2.2f : 3.6f, far = new Vector2(off.x, off.y * (boat.Long ? .5f : 1.6f)).magnitude;
                if (far < room) push += (off.sqrMagnitude > .001f ? off.normalized : Vector2.up) * (room - far) * .42f;
            }
            return push;
        }

        /// <summary>The boat nearest to the hero, or null when none is near.</summary>
        public Boat Nearest(float within)
        {
            var hero = PlayerStats.Instance;
            Boat best = null;
            if (!hero) return null;
            foreach (var boat in all)
            {
                float far = Vector2.Distance(boat.Place, hero.transform.position);
                if (far < within) (best, within) = (boat, far);
            }
            return best;
        }
    }
}
