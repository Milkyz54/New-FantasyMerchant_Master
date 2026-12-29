using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// The edge of something that is in the way, in units from its own point. The painters measure these edges from the pictures and write them to a list
    /// (name, then x and y of every corner), so what is seen and what stops somebody are the same.
    /// </summary>
    public sealed class SolidEdge
    {
        public readonly Vector2[] Points;
        public readonly Rect Room;

        public SolidEdge(Vector2[] points)
        {
            Points = points;
            Vector2 low = points[0], high = points[0];
            foreach (var one in points) (low, high) = (Vector2.Min(low, one), Vector2.Max(high, one));
            Room = Rect.MinMaxRect(low.x, low.y, high.x, high.y);
        }

        /// <summary>The same, seen in a mirror.</summary>
        public SolidEdge Turned()
        {
            var other = new Vector2[Points.Length];
            for (int i = 0; i < other.Length; i++) other[i] = new Vector2(-Points[other.Length - 1 - i].x, Points[other.Length - 1 - i].y);
            return new SolidEdge(other);
        }

        /// <summary>Whether a place lies inside, or closer to the edge than this.</summary>
        public bool Near(Vector2 at, float margin)
        {
            if (at.x < Room.xMin - margin || at.x > Room.xMax + margin || at.y < Room.yMin - margin || at.y > Room.yMax + margin) return false;
            for (int i = 0, j = Points.Length - 1; i < Points.Length; j = i++)
                if (Off(at, Points[j], Points[i]) < margin * margin) return true;
            return Holds(at);
        }

        /// <summary>Whether any part of a straight thing from a to b lies inside, or closer to the edge than this.</summary>
        public bool Near(Vector2 a, Vector2 b, float margin)
        {
            if (Mathf.Max(a.x, b.x) < Room.xMin - margin || Mathf.Min(a.x, b.x) > Room.xMax + margin || Mathf.Max(a.y, b.y) < Room.yMin - margin || Mathf.Min(a.y, b.y) > Room.yMax + margin) return false;
            for (int i = 0, j = Points.Length - 1; i < Points.Length; j = i++)
            {
                Vector2 c = Points[j], d = Points[i];
                if (Side(a, b, c) * Side(a, b, d) < 0f && Side(c, d, a) * Side(c, d, b) < 0f) return true;
                if (Mathf.Min(Mathf.Min(Off(a, c, d), Off(b, c, d)), Mathf.Min(Off(c, a, b), Off(d, a, b))) < margin * margin) return true;
            }
            return Holds(a);
        }

        private bool Holds(Vector2 at)
        {
            bool inside = false;
            for (int i = 0, j = Points.Length - 1; i < Points.Length; j = i++)
            {
                Vector2 a = Points[j], b = Points[i];
                if (a.y > at.y != b.y > at.y && at.x < (b.x - a.x) * (at.y - a.y) / (b.y - a.y) + a.x) inside = !inside;
            }
            return inside;
        }

        private static float Side(Vector2 a, Vector2 b, Vector2 at) => (b.x - a.x) * (at.y - a.y) - (b.y - a.y) * (at.x - a.x);

        // How far a place is from the line between two others, squared.
        private static float Off(Vector2 at, Vector2 a, Vector2 b)
        {
            Vector2 way = b - a;
            float k = way.sqrMagnitude > 0f ? Mathf.Clamp01(Vector2.Dot(at - a, way) / way.sqrMagnitude) : 0f;
            return (at - a - way * k).sqrMagnitude;
        }

        /// <summary>Every edge of a list out of Resources. A name can be there more than once.</summary>
        public static IEnumerable<(string Name, SolidEdge Edge)> List(string file)
        {
            var text = Resources.Load<TextAsset>(file);
            if (!text) yield break;
            foreach (var line in text.text.Split('\n'))
            {
                var part = line.Trim().Split(' ');
                if (part.Length < 7) continue;
                var points = new Vector2[(part.Length - 1) / 2];
                for (int i = 0; i < points.Length; i++) points[i] = new Vector2(float.Parse(part[1 + i * 2], CultureInfo.InvariantCulture), float.Parse(part[2 + i * 2], CultureInfo.InvariantCulture));
                yield return (part[0], new SolidEdge(points));
            }
        }
    }
}
