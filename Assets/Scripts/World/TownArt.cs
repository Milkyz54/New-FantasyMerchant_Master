using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FantasyMerchant.World
{
    /// <summary>
    /// The sheets that only one town has: its people, houses, things and painted scenes. They are large, so they are read when somebody goes there and let
    /// go afterwards.
    /// </summary>
    public sealed class TownArt
    {
        private readonly (string Kind, string Sheet)[] sheets;
        private readonly Func<float> beat;
        private readonly Action<SpriteRenderer, string> dress;
        private readonly Dictionary<string, Sprite> pictures = new();
        private readonly Dictionary<string, Sprite[]> frames = new();
        private readonly Dictionary<string, List<WorldGlow.Lamp>> lamps = new();
        private readonly HashSet<string> read = new();

        /// <param name="beat">The town's own seconds, by which everything in it moves.</param>
        /// <param name="dress">What is done to every picture that is put up, by its name.</param>
        /// <param name="sheets">With which letters the names of a sheet begin; the last one takes all the others.</param>
        public TownArt(Func<float> beat, Action<SpriteRenderer, string> dress, params (string Kind, string Sheet)[] sheets) => (this.beat, this.dress, this.sheets) = (beat, dress, sheets);

        public Sprite Get(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            Read(id);
            if (pictures.TryGetValue(id, out var one) && one) return one;
            return pictures.TryGetValue(id + "-0", out one) && one ? one : null;
        }

        /// <summary>All pictures of a movement, or the one picture there is.</summary>
        public Sprite[] Frames(string id)
        {
            if (frames.TryGetValue(id, out var known) && known.Length > 0 && known[0]) return known;
            Read(id);
            var list = new List<Sprite>();
            while (pictures.TryGetValue(id + "-" + list.Count, out var one) && one) list.Add(one);
            if (list.Count == 0 && Get(id) is { } single) list.Add(single);
            return frames[id] = list.ToArray();
        }

        public IReadOnlyList<WorldGlow.Lamp> Lamps(string id)
        {
            Read(id);
            return lamps.TryGetValue(id, out var list) || lamps.TryGetValue(id + "-0", out list) ? list : Array.Empty<WorldGlow.Lamp>();
        }

        public SpriteRenderer Put(Transform parent, string name, Sprite sprite, Vector2 at, int order)
        {
            var picture = new GameObject(name).AddComponent<SpriteRenderer>();
            picture.transform.SetParent(parent, false);
            picture.transform.localPosition = at;
            picture.sprite = sprite;
            picture.sortingOrder = order;
            picture.spriteSortPoint = SpriteSortPoint.Pivot;
            dress?.Invoke(picture, name);
            return picture;
        }

        /// <summary>A picture that stands in the town, with its lamps, and moving when it has more than one frame.</summary>
        public SpriteRenderer Stand(Transform parent, string id, Vector2 at, int order = WorldArt.Standing, float speed = 0f)
        {
            var picture = Put(parent, id, Get(id), at, order);
            WorldGlow.With(picture, Lamps(id));
            if (speed > 0f && Frames(id).Length > 1) picture.gameObject.AddComponent<TownLoop>().Set(picture, Frames(id), speed, at.x * 1.7f + at.y, beat);
            return picture;
        }

        public void Forget()
        {
            var used = new HashSet<Texture2D>();
            foreach (var one in pictures.Values)
            {
                if (!one) continue;
                used.Add(one.texture);
                if (Application.isPlaying) Object.Destroy(one);
            }
            pictures.Clear();
            frames.Clear();
            lamps.Clear();
            read.Clear();
            if (!Application.isPlaying) return;
            foreach (var sheet in used) Resources.UnloadAsset(sheet);
        }

        private void Read(string id)
        {
            string path = Array.Find(sheets, one => id.StartsWith(one.Kind, StringComparison.Ordinal)).Sheet;
            if (path == null || read.Contains(path) && pictures.Count > 0) return;
            var sheet = Resources.Load<Texture2D>(path);
            var list = Resources.Load<TextAsset>(path);
            if (!sheet || !list) return;
            read.Add(path);
            foreach (var line in list.text.Split('\n'))
            {
                var part = line.Trim().Split(' ');
                if (part.Length >= 5 && part[0] == "@")
                {
                    if (!lamps.TryGetValue(part[1], out var lit)) lamps[part[1]] = lit = new List<WorldGlow.Lamp>();
                    float N(int i) => float.Parse(part[i], CultureInfo.InvariantCulture) / WorldArt.PixelsPerUnit;
                    lit.Add(new WorldGlow.Lamp(new Vector2(N(2), N(3)), N(4), part.Length > 5 ? part[5][0] : 'l'));
                    continue;
                }
                if (part.Length != 7) continue;
                var n = new int[6];
                for (int i = 0; i < 6; i++) n[i] = int.Parse(part[i + 1], CultureInfo.InvariantCulture);
                var one = Sprite.Create(sheet, new Rect(n[0], sheet.height - n[1] - n[3], n[2], n[3]), new Vector2((float)n[4] / n[2], 1f - (float)n[5] / n[3]), WorldArt.PixelsPerUnit, 0, SpriteMeshType.FullRect);
                one.name = part[0];
                pictures[part[0]] = one;
            }
        }
    }

    /// <summary>Plays the frames of something that moves by itself: weed, water, a fire, a fish.</summary>
    public sealed class TownLoop : MonoBehaviour
    {
        private SpriteRenderer picture;
        private Sprite[] frames;
        private float speed, start;
        private Func<float> beat;

        public void Set(SpriteRenderer on, Sprite[] of, float perSecond, float from, Func<float> by) => (picture, frames, speed, start, beat) = (on, of, perSecond, from, by);

        private void Update()
        {
            if (frames is { Length: > 1 }) picture.sprite = frames[(int)Mathf.Repeat(beat() * speed + start, frames.Length) % frames.Length];
        }
    }
}
