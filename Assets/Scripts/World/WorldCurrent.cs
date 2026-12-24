using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// Water that runs: a ribbon laid along a painted stream, on which light, tongues and foam drift down round every bend, slowly
    /// (owner, 2026-12-25), and a sheet of wandering ripples for a pond. Without the shader a stream carries flecks of light instead.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WorldCurrent : MonoBehaviour
    {
        /// <summary>Pixels a second; there are 24 to a step of the hero.</summary>
        public const float Pace = 11f, PondPace = 1.6f;
        /// <summary>Half the ribbon, a little more than half the painted stream.</summary>
        private const float Half = 1.05f, Beyond = .6f;
        private const float Apart = 1.25f, Fading = 1.2f, Reach = .42f;
        private static Sprite fleck;
        private static Shader shader;
        private readonly List<Vector2> way = new();
        private readonly List<float> along = new();
        private SpriteRenderer[] flecks = System.Array.Empty<SpriteRenderer>();
        private Mesh mesh;
        private Material water;

        public IReadOnlyList<SpriteRenderer> Flecks => flecks;

        /// <summary>The moving water itself; null where the shader or the painted ground is missing.</summary>
        public MeshRenderer Water { get; private set; }

        /// <summary>The stream runs from its upper end to its lower one, whichever way the line was drawn.</summary>
        public static WorldCurrent Run(Transform layer, WorldPath stream)
        {
            WorldCurrent current = Node(layer, "Current");
            current.way.AddRange(stream.Line);
            if (current.way[0].y < current.way[current.way.Count - 1].y) current.way.Reverse();
            float length = 0f;
            current.along.Add(0f);
            for (int i = 1; i < current.way.Count; i++) current.along.Add(length += Vector2.Distance(current.way[i - 1], current.way[i]));
            if (Shown()) current.Ribbon(length);
            else current.Drift(length);
            return current;
        }

        /// <summary>Ripples over a pond, a pool or a lake that is painted on the ground.</summary>
        public static WorldCurrent Still(Transform layer, Vector2 middle, Vector2 size)
        {
            if (!Shown()) return null;
            WorldCurrent current = Node(layer, "Ripples");
            Vector3 a = middle - size * .5f, b = middle + size * .5f;
            current.Show(new[] { a, new Vector3(b.x, a.y), new Vector3(a.x, b.y), b }, new Vector2[4], new[] { 0, 2, 1, 1, 2, 3 }, new Vector4(PondPace, 0f, 1f));
            return current;
        }

        private static WorldCurrent Node(Transform layer, string name)
        {
            var node = new GameObject(name);
            node.transform.SetParent(layer, false);
            node.transform.position = Vector3.zero;
            return node.AddComponent<WorldCurrent>();
        }

        private static bool Shown()
        {
            if (!shader) shader = Resources.Load<Shader>("PixelArt/WorldRiver");
            return Application.isPlaying && shader && shader.isSupported && WorldArt.Country && WorldArt.Country.sprite;
        }

        private void Ribbon(float length)
        {
            // It begins and ends a little beyond the line, as the painted stream does.
            var line = new List<Vector2>(way);
            line.Insert(0, way[0] + (way[0] - way[1]).normalized * Beyond);
            line.Add(way[way.Count - 1] + (way[way.Count - 1] - way[way.Count - 2]).normalized * Beyond);
            var points = new Vector3[line.Count * 2];
            var places = new Vector2[points.Length];
            var faces = new int[(line.Count - 1) * 6];
            float far = 0f, px = WorldArt.PixelsPerUnit;
            for (int i = 0; i < line.Count; i++)
            {
                if (i > 0) far += Vector2.Distance(line[i - 1], line[i]);
                Vector2 ahead = (line[Mathf.Min(i + 1, line.Count - 1)] - line[Mathf.Max(0, i - 1)]).normalized, across = new Vector2(-ahead.y, ahead.x) * Half;
                points[i * 2] = line[i] - across;
                points[i * 2 + 1] = line[i] + across;
                places[i * 2] = new Vector2(-Half * px, far * px);
                places[i * 2 + 1] = new Vector2(Half * px, far * px);
                if (i == 0) continue;
                int f = (i - 1) * 6, v = (i - 1) * 2;
                faces[f] = v; faces[f + 1] = v + 1; faces[f + 2] = v + 2;
                faces[f + 3] = v + 1; faces[f + 4] = v + 3; faces[f + 5] = v + 2;
            }
            Show(points, places, faces, new Vector4(Pace, far * px, 0f));
        }

        private void Show(Vector3[] points, Vector2[] places, int[] faces, Vector4 run)
        {
            mesh = new Mesh { name = name, vertices = points, uv = places, triangles = faces };
            mesh.RecalculateBounds();
            gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            Texture2D land = WorldArt.Country.sprite.texture;
            Vector2 middle = WorldArt.Country.transform.position;
            water = new Material(shader) { name = "WorldRiver", mainTexture = land };
            water.SetVector("_Land", new Vector4(Mathf.Round(middle.x * WorldArt.PixelsPerUnit - land.width * .5f), Mathf.Round(middle.y * WorldArt.PixelsPerUnit - land.height * .5f), land.width, land.height));
            water.SetVector("_Run", run);
            Water = gameObject.AddComponent<MeshRenderer>();
            Water.sharedMaterial = water;
            Water.sortingOrder = WorldArt.Path + 1;
        }

        private void OnDestroy()
        {
            if (mesh) Destroy(mesh);
            if (water) Destroy(water);
        }

        // ------------------------------------------------------------------ without the shader

        private void Drift(float length)
        {
            if (!fleck) fleck = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), Vector2.one * .5f, 4f);
            flecks = new SpriteRenderer[Mathf.Max(1, Mathf.FloorToInt(length / Apart))];
            for (int i = 0; i < flecks.Length; i++)
            {
                var sr = new GameObject("Fleck").AddComponent<SpriteRenderer>();
                sr.transform.SetParent(transform, false);
                sr.sprite = fleck;
                sr.sortingOrder = WorldArt.Path + 2;
                flecks[i] = sr;
            }
        }

        private void Update()
        {
            if (flecks.Length == 0) return;
            float length = along[along.Count - 1], px = WorldArt.PixelsPerUnit;
            for (int i = 0; i < flecks.Length; i++)
            {
                float own = Mathf.Repeat(i * .618f, 1f), at = Mathf.Repeat(i * Apart + Time.time * Pace / px * (.8f + .4f * own), length);
                int k = along.BinarySearch(at);
                if (k < 0) k = ~k;
                k = Mathf.Clamp(k, 1, way.Count - 1);
                Vector2 step = (way[k] - way[k - 1]).normalized;
                Vector2 spot = Vector2.Lerp(way[k - 1], way[k], Mathf.InverseLerp(along[k - 1], along[k], at))
                    + new Vector2(-step.y, step.x) * (Reach * (2f * own - 1f) + .06f * Mathf.Sin(Time.time * 2f + i));
                // On whole pixels, lying along or down the water, never aslant.
                flecks[i].transform.position = new Vector3(Mathf.Round(spot.x * px) / px, Mathf.Round(spot.y * px) / px, transform.position.z);
                float run = (4f + Mathf.Floor(own * 6f)) / px, thin = 1f / px;
                flecks[i].transform.localScale = Mathf.Abs(step.x) > Mathf.Abs(step.y) ? new Vector3(run, thin, 1f) : new Vector3(thin, run, 1f);
                flecks[i].color = new Color(.88f, .98f, 1f, .7f * Mathf.Clamp01(at / Fading) * Mathf.Clamp01((length - at) / Fading));
            }
        }
    }
}
