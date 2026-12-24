using System;
using System.Collections.Generic;
using FantasyMerchant.Environment;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// The last stretch of the way to a great gate. The gates stand at the far edges of the land, and what lines the way tells
    /// where it leads: broken columns and cold fire before the dungeon, markers of the deep before the lake, glowing toadstools
    /// before the forest, flags and paper lanterns before the market, roses before home. Mist and small lights drift over it.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GateWalk : MonoBehaviour
    {
        /// <summary>How far before a gate its way begins.</summary>
        public const float Long = 17f;
        public const string NamePrefix = "Way_";
        private const float Gap = 3.5f, Strip = 1.9f, FireFps = 7f;

        private readonly struct Look
        {
            public readonly string[] Behind, Before;
            public readonly string Wisp;
            public readonly Color Haze;

            public Look(string wisp, Color haze, string[] behind, string[] before)
            {
                Wisp = wisp;
                Haze = haze;
                Behind = behind;
                Before = before;
            }
        }

        // Tall things stand behind the way; what stands in front of it is low, so that nobody is lost behind it.
        private static readonly Dictionary<string, Look> Looks = new(StringComparer.Ordinal)
        {
            ["gate_dungeon"] = new("wisp_v", new(.70f, .66f, .90f), new[] { "way_knight", "way_brazier", "way_pillar0", "way_knight", "way_pillar0" }, new[] { "way_brazier", "way_pillar1", "way_pillar1" }),
            ["gate_forest"] = new("wisp_g", new(.78f, .95f, .84f), new[] { "way_shroom0", "way_root", "toro", "way_shroom0", "way_root" }, new[] { "way_shroom1", "toro", "way_shroom1" }),
            ["gate_lake"] = new("wisp_c", new(.76f, .92f, 1f), new[] { "way_marker", "way_lotus", "way_marker" }, new[] { "way_lotus", "toro" }),
            ["gate_market"] = new("wisp_l", new(1f, .92f, .80f), new[] { "way_flag0", "way_lampion", "way_flag1", "way_lampion" }, new[] { "hydrangea1", "bush1", "hydrangea2" }),
            ["gate_home"] = new("wisp_l", new(.96f, .95f, .92f), new[] { "way_rose", "hydrangea0", "way_rose" }, new[] { "hydrangea1", "bush0", "hydrangea2" }),
        };

        private static readonly Dictionary<string, Vector2> Feet = new(StringComparer.Ordinal)
        {
            ["way_pillar0"] = new(1.1f, .5f), ["way_pillar1"] = new(2.3f, .5f), ["way_knight"] = new(1.3f, .5f), ["way_brazier"] = new(.8f, .35f), ["way_marker"] = new(1f, .4f), ["way_lotus"] = new(2f, .6f),
            ["way_shroom0"] = new(1.7f, .4f), ["way_shroom1"] = new(1.8f, .4f), ["way_root"] = new(1.1f, .45f), ["way_flag0"] = new(1.1f, .4f), ["way_flag1"] = new(1.1f, .4f), ["way_lampion"] = new(.7f, .3f),
            ["way_rose"] = new(.8f, .3f), ["toro"] = new(.7f, .3f), ["bush0"] = new(1f, .45f), ["bush1"] = new(1f, .45f), ["hydrangea0"] = new(1.2f, .45f), ["hydrangea1"] = new(1.2f, .45f), ["hydrangea2"] = new(1.2f, .45f),
        };

        private readonly struct Drift
        {
            public readonly SpriteRenderer Body;
            public readonly Vector2 Home, Reach;
            public readonly float Beat, Phase;
            public readonly bool Mist;

            public Drift(SpriteRenderer body, Vector2 home, Vector2 reach, float beat, float phase, bool mist)
            {
                Body = body;
                Home = home;
                Reach = reach;
                Beat = beat;
                Phase = phase;
                Mist = mist;
            }
        }

        private readonly List<Drift> drifting = new();
        private GameClock clock;

        /// <summary>True beside the last stretch of a way, where only what belongs to it may stand.</summary>
        public static bool Beside(Vector2 gate, IEnumerable<WorldPath> ways, Vector2 point)
        {
            if ((point - gate).sqrMagnitude > Long * Long) return false;
            foreach (WorldPath way in ways) if (way.Near(point, Strip)) return true;
            return false;
        }

        /// <summary>1 around the way to a gate, for a wood that closes in on whoever walks there, and 0 elsewhere.</summary>
        public static float Closing(Vector2 gate, Vector2 point) =>
            Mathf.Abs(point.x - gate.x) < Long && Mathf.Abs(point.y - gate.y) < 9f ? 1f - Mathf.InverseLerp(6f, 9f, Mathf.Abs(point.y - gate.y)) * .7f : 0f;

        /// <summary>What grows there instead near a ruin: dead trees and dark firs for a green wood, weeds for flowers.</summary>
        public static string Withered(Vector2 ruin, string plant, Vector2 point)
        {
            if ((point - ruin).sqrMagnitude > Long * Long || !WorldArt.Has("snag0")) return plant;
            int pick = Mathf.Abs(Mathf.RoundToInt(point.x * 7f) + Mathf.RoundToInt(point.y * 5f));
            if (plant.StartsWith("grand", StringComparison.Ordinal) || plant.StartsWith("fir", StringComparison.Ordinal) || plant == "birch")
                return pick % 5 < 2 ? "fir" + pick % 2 : "snag" + pick % 2;
            if (plant.StartsWith("hydrangea", StringComparison.Ordinal)) return "bush0";
            return plant.StartsWith("bed", StringComparison.Ordinal) || plant.StartsWith("flowers", StringComparison.Ordinal) ? pick % 3 == 0 ? "toadstools" : pick % 3 == 1 ? "fern" : "tallgrass" : plant;
        }

        /// <summary>Lines the way with its things, in pairs, and lets the mist in.</summary>
        /// <param name="put">Plants one picture on a foot of that size, or returns null when the place is taken.</param>
        public static GateWalk Lay(Transform root, string art, Vector2 gate, IEnumerable<WorldPath> ways, float half, Func<string, Vector2, Vector2, SpriteRenderer> put)
        {
            if (!Looks.TryGetValue(art, out Look look) || !WorldArt.Has(look.Behind[0])) return null;
            var walk = new GameObject(NamePrefix + art).AddComponent<GateWalk>();
            walk.transform.SetParent(root, false);
            var all = new List<WorldPath>(ways);
            int behind = 0, before = 0, mist = 0;
            Vector2 walls = ZoneGate.Solid(art);
            float clear = Mathf.Max(walls.x * .5f, 2.4f) + .6f, open = walls == Vector2.zero ? 2f : 4f;
            foreach (WorldPath way in all)
            {
                float since = Gap, since2 = 2f;
                for (int i = 1; i + 1 < way.Line.Count; i++)
                {
                    Vector2 p = way.Line[i];
                    since += Vector2.Distance(p, way.Line[i - 1]);
                    since2 += Vector2.Distance(p, way.Line[i - 1]);
                    if ((p - gate).sqrMagnitude > Long * Long) continue;
                    if (since2 >= 5.5f)
                    {
                        since2 = 0f;
                        walk.Haze(look, p, mist++);
                    }
                    // The open ground right before the gate stays open.
                    if (since < Gap || Mathf.Abs(p.x - gate.x) < clear && Mathf.Abs(p.y - gate.y) < open) continue;
                    Vector2 along = (way.Line[i + 1] - way.Line[i - 1]).normalized;
                    var up = new Vector2(-along.y, along.x);
                    if (up.y < 0f) up = -up;
                    bool level = up.y > .6f;
                    bool stood = Stand(look.Behind[behind % look.Behind.Length], p + up * (half + (level ? .45f : 1.1f)));
                    if (stood) behind++;
                    string low = level ? look.Before[before % look.Before.Length] : look.Behind[behind % look.Behind.Length];
                    if (Stand(low, p - up * (half + (level ? 1.5f : 1.1f))))
                    {
                        stood = true;
                        if (level) before++;
                        else behind++;
                    }
                    if (stood) since = 0f;
                }
            }
            return walk;

            bool Stand(string id, Vector2 at)
            {
                Vector2 foot = Feet[id];
                foreach (WorldPath way in all)
                    for (int s = -1; s <= 1; s++)
                        if (way.Near(at + new Vector2(s * foot.x * .5f, 0f), .1f)) return false;
                if (put(id, at, foot) is not { } thing || !thing) return false;
                if (WorldArt.Has(id + "-0")) WorldArtLoop.Play(thing, id, FireFps, at.x);
                walk.Wisps(look, at, walk.drifting.Count);
                return true;
            }
        }

        private void Start() => clock = FindFirstObjectByType<GameClock>();

        private void Haze(Look look, Vector2 at, int n)
        {
            SpriteRenderer mist = WorldArt.Place(transform, "Mist" + n, "mist" + n % 3, at + new Vector2(0f, -.5f));
            if (!mist) return;
            mist.color = look.Haze;
            drifting.Add(new Drift(mist, mist.transform.position, new Vector2(1.7f, .16f), .11f + n % 3 * .03f, n * 1.9f, true));
        }

        private void Wisps(Look look, Vector2 by, int n)
        {
            for (int i = 0; i < 2; i++)
            {
                var home = by + new Vector2((i == 0 ? -1f : 1f) * (.9f + n % 3 * .25f), .9f + (n + i) % 3 * .5f);
                SpriteRenderer wisp = WorldArt.Place(transform, "Wisp" + n + "_" + i, look.Wisp, home);
                if (wisp) drifting.Add(new Drift(wisp, wisp.transform.position, new Vector2(.55f, .4f), .5f + (n + i) % 4 * .12f, n * .8f + i * 2.4f, false));
            }
        }

        private void Update()
        {
            if (drifting.Count == 0) return;
            float t = Time.time, dark = clock ? WorldMood.DarknessAt(clock.Hour + clock.Minute / 60f) : 0f;
            foreach (Drift d in drifting)
            {
                if (!d.Body) continue;
                float a = t * d.Beat + d.Phase;
                d.Body.transform.position = d.Home + new Vector2(Mathf.Sin(a) * d.Reach.x, Mathf.Sin(a * 1.7f + 1f) * d.Reach.y);
                Color c = d.Body.color;
                c.a = d.Mist ? (.42f + .16f * Mathf.Sin(a * 2.3f)) * Mathf.Lerp(1f, .8f, dark) : Mathf.Clamp01(.65f + .5f * Mathf.Sin(a * 1.9f)) * Mathf.Lerp(.75f, 1f, dark);
                d.Body.color = c;
            }
        }
    }
}
