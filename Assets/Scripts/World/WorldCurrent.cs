using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>Flecks of light that drift down a brook, so painted water is seen to run.</summary>
    [DisallowMultipleComponent]
    public sealed class WorldCurrent : MonoBehaviour
    {
        private const float Pace = 1.5f, Apart = 1.25f, Fading = 1.2f;
        private static Sprite fleck;
        private readonly List<Vector2> way = new();
        private readonly List<float> along = new();
        private float wide;
        private SpriteRenderer[] flecks = System.Array.Empty<SpriteRenderer>();

        public IReadOnlyList<SpriteRenderer> Flecks => flecks;

        /// <summary>The brook runs from its upper end to its lower one, whichever way the line was drawn.</summary>
        public static WorldCurrent Run(Transform layer, WorldPath stream, float reach = .42f)
        {
            var node = new GameObject("Current");
            node.transform.SetParent(layer, false);
            var current = node.AddComponent<WorldCurrent>();
            current.way.AddRange(stream.Line);
            if (current.way[0].y < current.way[current.way.Count - 1].y) current.way.Reverse();
            float length = 0f;
            current.along.Add(0f);
            for (int i = 1; i < current.way.Count; i++) current.along.Add(length += Vector2.Distance(current.way[i - 1], current.way[i]));
            if (!fleck) fleck = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), Vector2.one * .5f, 4f);
            current.flecks = new SpriteRenderer[Mathf.Max(1, Mathf.FloorToInt(length / Apart))];
            for (int i = 0; i < current.flecks.Length; i++)
            {
                var sr = new GameObject("Fleck").AddComponent<SpriteRenderer>();
                sr.transform.SetParent(node.transform, false);
                sr.sprite = fleck;
                sr.sortingOrder = WorldArt.Path + 2;
                current.flecks[i] = sr;
            }
            current.wide = reach;
            return current;
        }

        private void Update()
        {
            float length = along[along.Count - 1];
            for (int i = 0; i < flecks.Length; i++)
            {
                float own = Mathf.Repeat(i * .618f, 1f), at = Mathf.Repeat(i * Apart + Time.time * Pace * (.8f + .4f * own), length);
                int k = along.BinarySearch(at);
                if (k < 0) k = ~k;
                k = Mathf.Clamp(k, 1, way.Count - 1);
                Vector2 step = (way[k] - way[k - 1]).normalized;
                Vector2 spot = Vector2.Lerp(way[k - 1], way[k], Mathf.InverseLerp(along[k - 1], along[k], at))
                    + new Vector2(-step.y, step.x) * (wide * (2f * own - 1f) + .06f * Mathf.Sin(Time.time * 2f + i));
                // On whole pixels, lying along or down the water, never aslant.
                float px = WorldArt.PixelsPerUnit;
                flecks[i].transform.position = new Vector3(Mathf.Round(spot.x * px) / px, Mathf.Round(spot.y * px) / px, transform.position.z);
                float run = (4f + Mathf.Floor(own * 6f)) / px, thin = 1f / px;
                flecks[i].transform.localScale = Mathf.Abs(step.x) > Mathf.Abs(step.y) ? new Vector3(run, thin, 1f) : new Vector3(thin, run, 1f);
                flecks[i].color = new Color(.88f, .98f, 1f, .7f * Mathf.Clamp01(at / Fading) * Mathf.Clamp01((length - at) / Fading));
            }
        }
    }
}
