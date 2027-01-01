using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Plumhollow
{
    /// <summary>
    /// The water of Plumhollow runs (owner, 1 January 2027): two brooks hurry down from the falls, and the river goes round the market, on and on, and never
    /// leaves. Ribbons along the painted water carry its light and its foam; the water keeps the colours it was painted in, which <see cref="WorldCurrent"/>
    /// with the blues of the main city would not.
    /// </summary>
    public sealed class PlumStream : MonoBehaviour
    {
        /// <summary>Pixels a second in the river, in the brooks and in the bay with the landing; there are 24 to a step of the hero.</summary>
        public const float River = 17f, Brook = 34f, Bay = 6f;
        private const float Hem = .9f, Bend = .5f;
        private static Shader shader;
        private readonly List<Object> made = new();

        public readonly List<MeshRenderer> Waters = new();

        public static PlumStream Run(Transform root)
        {
            var node = new GameObject("RunningWater");
            node.transform.SetParent(root, false);
            var stream = node.AddComponent<PlumStream>();
            if (!shader) shader = Resources.Load<Shader>("PixelArt/PlumStream");
            if (!Application.isPlaying || !shader || !shader.isSupported || !WorldArt.Country || !WorldArt.Country.sprite) return stream;
            stream.Lay("River", Ring(), PlumMap.RiverBreadth + Hem, River, false);
            foreach (var one in PlumMap.Brooks) stream.Lay("Brook", new List<Vector2> { new(one[0], one[1] - .8f), new(one[2], one[3] - 1.2f) }, one[4] + .5f, Brook, false);
            Vector2 bay = PlumMap.Lake, half = PlumMap.LakeHalf;
            stream.Lay("Bay", new List<Vector2> { new(bay.x - half.x, bay.y), new(bay.x + half.x, bay.y) }, half.y, Bay, true);
            return stream;
        }

        /// <summary>The middle of the river, once round with the sun: it begins and ends under the great bridge, where nobody sees the seam.</summary>
        public static List<Vector2> Ring()
        {
            Vector2 middle = PlumMap.River, half = PlumMap.RiverHalf;
            float corner = PlumMap.RiverCorner, top = middle.y + half.y;
            var way = new List<Vector2> { new(PlumMap.GrandBridge.x, top) };
            void Turn(float x, float y, float from)
            {
                int steps = Mathf.CeilToInt(corner * Mathf.PI * .5f / Bend);
                for (int i = 0; i <= steps; i++)
                {
                    float a = (from - 90f * i / steps) * Mathf.Deg2Rad;
                    way.Add(new Vector2(x + Mathf.Cos(a) * corner, y + Mathf.Sin(a) * corner));
                }
            }
            float right = middle.x + half.x - corner, left = middle.x - half.x + corner, high = top - corner, low = middle.y - half.y + corner;
            Turn(right, high, 90f);
            Turn(right, low, 0f);
            Turn(left, low, -90f);
            Turn(left, high, -180f);
            way.Add(way[0]);
            return way;
        }

        private void Lay(string name, List<Vector2> line, float half, float pace, bool bay)
        {
            var points = new Vector3[line.Count * 2];
            var places = new Vector2[points.Length];
            var faces = new int[(line.Count - 1) * 6];
            float far = 0f, px = WorldArt.PixelsPerUnit;
            bool ring = line[0] == line[line.Count - 1];
            for (int i = 0; i < line.Count; i++)
            {
                if (i > 0) far += Vector2.Distance(line[i - 1], line[i]);
                Vector2 before = i > 0 ? line[i - 1] : ring ? line[line.Count - 2] : line[0], after = i < line.Count - 1 ? line[i + 1] : ring ? line[1] : line[i];
                Vector2 ahead = (after - before).normalized, across = new Vector2(-ahead.y, ahead.x) * half;
                points[i * 2] = line[i] - across;
                points[i * 2 + 1] = line[i] + across;
                places[i * 2] = new Vector2(-half * px, far * px);
                places[i * 2 + 1] = new Vector2(half * px, far * px);
                if (i == 0) continue;
                int f = (i - 1) * 6, v = (i - 1) * 2;
                faces[f] = v; faces[f + 1] = v + 1; faces[f + 2] = v + 2;
                faces[f + 3] = v + 1; faces[f + 4] = v + 3; faces[f + 5] = v + 2;
            }
            var mesh = new Mesh { name = name, vertices = points, uv = places, triangles = faces };
            mesh.RecalculateBounds();
            var node = new GameObject(name);
            node.transform.SetParent(transform, false);
            node.AddComponent<MeshFilter>().sharedMesh = mesh;
            Texture2D land = WorldArt.Country.sprite.texture;
            Vector2 middle = WorldArt.Country.transform.position;
            var water = new Material(shader) { name = "PlumStream" + name, mainTexture = land };
            water.SetVector("_Land", new Vector4(Mathf.Round(middle.x * px - land.width * .5f), Mathf.Round(middle.y * px - land.height * .5f), land.width, land.height));
            water.SetVector("_Run", new Vector4(pace, far * px, half * px, ring ? 1f : 0f));
            // The bay leaves the band of the river to the river.
            Vector2 round = PlumMap.River * px, wide = PlumMap.RiverHalf * px;
            water.SetVector("_Ring", new Vector4(round.x, round.y, wide.x, wide.y));
            int dirt = City.CityRepute.Carbon;
            water.SetVector("_Murk", new Vector4(.16f, .17f, .07f, dirt <= 50 ? 0f : dirt <= 100 ? .36f : .62f));
            water.SetVector("_Band", new Vector4(PlumMap.RiverCorner * px, bay ? PlumMap.RiverBreadth * px : 0f));
            var picture = node.AddComponent<MeshRenderer>();
            picture.sharedMaterial = water;
            picture.sortingOrder = WorldArt.Path + 1;
            made.Add(mesh);
            made.Add(water);
            Waters.Add(picture);
        }

        private void OnDestroy()
        {
            foreach (var one in made) if (one) Destroy(one);
        }
    }
}
