using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// A winding footpath or brook through the given points. The same line is used to paint it and to keep trees,
    /// stones and gather spots off it, so the two can never drift apart.
    /// </summary>
    public sealed class WorldPath
    {
        private const float Step = .5f;
        private const int Layers = 3;
        private const int Variants = 3;

        public readonly bool Wide;
        private readonly List<Vector2> line = new();

        public WorldPath(bool wide, params Vector2[] through)
        {
            Wide = wide;
            for (int i = 0; i + 1 < through.Length; i++)
            {
                Vector2 a = through[Mathf.Max(0, i - 1)], b = through[i], c = through[i + 1], d = through[Mathf.Min(through.Length - 1, i + 2)];
                int steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(b, c) / Step));
                for (int k = 0; k < steps; k++) line.Add(Curve(a, b, c, d, k / (float)steps));
            }
            line.Add(through[through.Length - 1]);
        }

        public IReadOnlyList<Vector2> Line => line;
        public float HalfWidth => Wide ? 1.05f : .7f;

        public bool Near(Vector2 point, float margin)
        {
            float reach = HalfWidth + margin;
            foreach (Vector2 p in line) if ((p - point).sqrMagnitude < reach * reach) return true;
            return false;
        }

        /// <summary>Paints the path from round stamps in three layers, lowest first: rim, edge and floor.</summary>
        public void Lay(Transform parent, string objectName, string theme, int order = WorldArt.Path)
        {
            if (parent.Find(objectName)) return;
            Transform root = new GameObject(objectName).transform;
            root.SetParent(parent, false);
            string size = (Wide ? "trail_" : "lane_") + theme;
            for (int i = 0; i < line.Count; i++)
                for (int layer = 0; layer < Layers; layer++)
                    WorldArt.Place(root, layer + "_" + i, size + layer + (i * 7 + layer) % Variants, line[i], order + layer);
        }

        private static Vector2 Curve(Vector2 a, Vector2 b, Vector2 c, Vector2 d, float t) =>
            .5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * (t * t) + (3f * b - a - 3f * c + d) * (t * t * t));
    }
}
