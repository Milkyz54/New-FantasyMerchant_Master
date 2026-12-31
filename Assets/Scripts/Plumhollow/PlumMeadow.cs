using System.Collections.Generic;
using FantasyMerchant.Environment;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Sea;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Plumhollow
{
    /// <summary>
    /// The meadows round Plumhollow and the wind that goes over them (owner, 1 January 2027): grasses, reeds and closed buds high enough to bend, a breeze that
    /// moves every tree of the town even on a still day, and petals of paper that it carries off the plum trees. Nothing here is solid and nobody is hidden by it.
    /// The painted grass itself is in Ground_Hollow.png (Doc/Dev/PixelArt/hollow_meadow.py).
    /// </summary>
    [DefaultExecutionOrder(525)]
    public sealed class PlumMeadow : MonoBehaviour
    {
        /// <summary>How many tufts there are at most, and how many of them stand along the water.</summary>
        public const int Most = 520, Reeds = 120;
        /// <summary>The wind there always is, and what a gust adds to it. The weather of the day can only make it stronger.</summary>
        public const float Breeze = .42f, Gust = .46f;
        /// <summary>How much further the grass and the trees of this town lean than those of a town without a wind of its own.</summary>
        public const float Grasses = 5f, Crowns = 2f;
        private const int Petals = 18;
        private const float Room = .32f, Apart = .62f, People = 1.15f;

        private static readonly int Wind = Shader.PropertyToID("_WorldWind"), Sway = Shader.PropertyToID("_Sway"), Over = Shader.PropertyToID("_Meadow");
        private static readonly string[][] Drifts =
        {
            new[] { "m_silver0", "m_silver1", "m_tall1", "m_low0" }, new[] { "m_tall0", "m_tall1", "m_tall2", "m_low1", "m_low2" }, new[] { "m_gold0", "m_gold1", "m_low2", "m_tall0" },
            new[] { "m_bud0", "m_bud1", "m_low0", "m_tall2" }, new[] { "m_bud2", "m_bud3", "m_low1", "m_low0" }, new[] { "m_bud4", "m_bud3", "m_tall1", "m_low2" },
        };

        private sealed class Petal { public SpriteRenderer Picture; public Vector2 At; public float Pace, Own; }

        private readonly List<SpriteRenderer> plants = new();
        private readonly List<Petal> petals = new();
        private Camera eye;

        /// <summary>Everything that was put up, for whoever counts or looks.</summary>
        public IReadOnlyList<SpriteRenderer> Plants => plants;
        /// <summary>How hard it blows at this moment, 0 to 1.</summary>
        public float Blows { get; private set; }
        /// <summary>How many petals are in the air.</summary>
        public int Flying { get; private set; }

        public static PlumMeadow Grow(Transform root, IReadOnlyList<SpriteRenderer> trees)
        {
            var node = new GameObject("Meadow");
            node.transform.SetParent(root, false);
            var meadow = node.AddComponent<PlumMeadow>();
            foreach (var one in Places()) meadow.plants.Add(PlumArt.Stand(node.transform, one.Art, one.At));
            // The pictures of one sheet share a material, and these sheets hold nothing but this town: every willow, pine and bamboo leans with the plum trees.
            Lean(meadow.plants, Grasses);
            Lean(trees, Crowns);
            if (root.Find("Ground_Hollow") is { } land && land.GetComponent<SpriteRenderer>().sharedMaterial is { } grass && grass.HasProperty(Over)) grass.SetFloat(Over, 1f);
            return meadow;

            static void Lean(IReadOnlyList<SpriteRenderer> pictures, float far)
            {
                foreach (var one in pictures) if (one.sharedMaterial && one.sharedMaterial.HasProperty(Sway) && one.sharedMaterial.GetFloat(Sway) > .5f) one.sharedMaterial.SetFloat(Sway, far);
            }
        }

        // ---- where something grows ---------------------------------------------------------------------------------------------------------

        /// <summary>How far a place lies outside the river; below 0 it is in it, or on the paved island.</summary>
        public static float Outside(Vector2 at)
        {
            Vector2 to = at - PlumMap.River, q = new Vector2(Mathf.Abs(to.x), Mathf.Abs(to.y)) - PlumMap.RiverHalf + Vector2.one * PlumMap.RiverCorner;
            return new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f)).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - PlumMap.RiverCorner - PlumMap.RiverBreadth;
        }

        /// <summary>Whether grass grows here: outside the river, beside the streets, the beds, the raked garden and everything that stands, and short of the mist.</summary>
        public static bool Grass(Vector2 at, float room = Room)
        {
            if (Outside(at) < room || PlumMap.WaterAt(at) < room || PlumMap.StreetAt(at) < room || PlumMap.DeckAt(at) > -room) return false;
            if (at.x > PlumMap.Last.x - 1f || at.y > PlumMap.CliffFoot - 1f) return false;
            if (PlumMap.Within(at, PlumMap.Garden.x - 4.9f, PlumMap.Garden.y - 3f, PlumMap.Garden.x + 4.9f, PlumMap.Garden.y + 3f) > 0f) return false;
            Vector2 tower = at - PlumMap.Pagoda;
            if (new Vector2(tower.x / 1.25f, tower.y).magnitude < 3.4f + room) return false;
            foreach (var bed in PlumMap.Beds) if (PlumMap.Within(at, bed[0], bed[1], bed[2], bed[3]) > -room) return false;
            foreach (var one in PlumFolk.All) if ((one.At - at).sqrMagnitude < People * People) return false;
            return PlumGround.Open(at, room);
        }

        /// <summary>Every tuft and its place: drifts of a kind over the meadows, reeds and silver grass along the outer bank. The same ones every day.</summary>
        public static List<(string Art, Vector2 At)> Places()
        {
            var found = new List<(string, Vector2)>();
            var near = new Dictionary<Vector2Int, List<Vector2>>();
            var dice = new System.Random(2701);
            float Any(float a, float b) => a + (b - a) * (float)dice.NextDouble();
            bool Put(string art, Vector2 at)
            {
                var cell = Vector2Int.FloorToInt(at);
                for (int x = -1; x <= 1; x++)
                    for (int y = -1; y <= 1; y++)
                        if (near.TryGetValue(cell + new Vector2Int(x, y), out var others))
                            foreach (var other in others) if ((other - at).sqrMagnitude < Apart * Apart) return false;
                if (!near.TryGetValue(cell, out var own)) near[cell] = own = new List<Vector2>();
                own.Add(at);
                found.Add((art, at));
                return true;
            }
            var land = PlumMap.Painted;
            for (int i = 0; i < 9000 && found.Count < Reeds; i++)
            {
                var at = new Vector2(Any(land.xMin + 1f, land.xMax - 4f), Any(land.yMin + 1f, PlumMap.CliffFoot - 1f));
                if (PlumMap.WaterAt(at) > .95f || !Grass(at)) continue;
                Put(dice.Next(5) switch { 0 => "m_silver" + dice.Next(3), 1 => "m_low" + dice.Next(3), 2 => "m_tall" + dice.Next(3), _ => "m_reed" + dice.Next(3) }, at);
            }
            for (int i = 0; i < 1400 && found.Count < Most; i++)
            {
                var middle = new Vector2(Any(land.xMin + 1f, land.xMax - 4f), Any(land.yMin + 1f, PlumMap.CliffFoot - 1f));
                if (!Grass(middle)) continue;
                var kinds = Drifts[dice.Next(Drifts.Length)];
                for (int k = dice.Next(4, 9); k > 0 && found.Count < Most; k--)
                {
                    float turn = Any(0f, Mathf.PI * 2f), far = Any(0f, 2.1f);
                    Vector2 at = middle + new Vector2(Mathf.Cos(turn) * far * 1.4f, Mathf.Sin(turn) * far);
                    if (Grass(at)) Put(kinds[dice.Next(kinds.Length)], at);
                }
            }
            return found;
        }

        // ---- the wind ----------------------------------------------------------------------------------------------------------------------

        /// <summary>The wind of the town by itself: it never quite lies down, and gusts come and go within half a minute.</summary>
        public static float WindAt(float seconds) =>
            Breeze + Gust * Mathf.Clamp01(.5f + .5f * Mathf.Sin(seconds * .37f) * Mathf.Sin(seconds * .113f + 1.3f) + .28f * Mathf.Sin(seconds * .83f));

        // After the weather, which says every picture anew how hard it blows.
        private void LateUpdate()
        {
            if (!eye || !eye.isActiveAndEnabled) eye = Camera.main;
            bool outside = eye && eye.transform.position.y < PlumMap.Gallery.yMax + 12f;
            Blows = Mathf.Max(Shader.GetGlobalFloat(Wind), outside ? WindAt(PlumTown.Beat) : 0f);
            Shader.SetGlobalFloat(Wind, Blows);
            Fly(outside && SeaNow.Sky is SkyKind.Sunny or SkyKind.Hot or SkyKind.Cloudy or SkyKind.Cool or SkyKind.ThinFog);
        }

        // Petals of paper, always the same few: whoever leaves the picture on one side comes back on the other.
        private void Fly(bool dry)
        {
            Flying = 0;
            if (!eye || !dry && petals.Count == 0) return;
            float high = eye.orthographicSize + 1f, wide = eye.orthographicSize * eye.aspect + 1f;
            Vector2 middle = eye.transform.position;
            for (int i = petals.Count; i < Petals; i++)
            {
                float own = Mathf.Repeat(i * .618f, 1f);
                petals.Add(new Petal
                {
                    Picture = PlumArt.Put(transform, "Petal", PlumArt.Get("s_petal" + i % 3), Vector2.zero, WorldArt.Standing + 1), Own = own, Pace = .8f + .6f * Mathf.Repeat(i * .383f, 1f),
                    At = middle + new Vector2(Mathf.Lerp(-wide, wide, own), Mathf.Lerp(-high, high, Mathf.Repeat(i * .757f, 1f))),
                });
            }
            foreach (var one in petals)
            {
                one.Picture.enabled = dry;
                if (!dry) continue;
                float t = PlumTown.Beat * (1.7f + one.Own) + one.Own * 20f;
                one.At += new Vector2((.5f + 2.6f * Blows) * one.Pace + .5f * Mathf.Sin(t), -.42f * one.Pace + .55f * Mathf.Sin(t * .63f + 2f) * Blows) * PlumTown.Step;
                one.At.x = middle.x - wide + Mathf.Repeat(one.At.x - middle.x + wide, wide * 2f);
                one.At.y = middle.y - high + Mathf.Repeat(one.At.y - middle.y + high, high * 2f);
                float px = WorldArt.PixelsPerUnit;
                one.Picture.transform.position = new Vector3(Mathf.Round(one.At.x * px) / px, Mathf.Round(one.At.y * px) / px);
                one.Picture.flipX = Mathf.Sin(t * 1.4f) > 0f;
                Flying++;
            }
        }
    }
}
